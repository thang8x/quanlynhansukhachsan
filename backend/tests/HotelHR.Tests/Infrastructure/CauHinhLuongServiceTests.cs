using HotelHR.Application.Common;
using HotelHR.Application.Services.Luong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.ChamCongMau;
using static HotelHR.Tests.Common.LuongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B6A – cấu hình lương: khoản lương, biểu thuế, tham số theo ngày hiệu lực (module-6/07 TC-CH).</summary>
public class CauHinhLuongServiceTests
{
    private static async Task<string> LoiAsync(Func<Task> f) => (await Assert.ThrowsAsync<LoiNghiepVuException>(f)).Ma;

    private static readonly BacThueLenh[] HaiBac = [new(1, 0, 20_000_000m, 5), new(2, 20_000_000m, null, 15)];

    [Fact]
    public async Task TC_CH_01_seed_va_tao_khoan_luong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();

        var ds = await GoiAsync<IKhoanLuongService, IReadOnlyList<KhoanLuongDto>>(host, s => s.DanhSachAsync(false));
        Assert.Equal(28, ds.Count);
        Assert.All(ds, k => Assert.True(k.LaHeThong && k.DaSuDung));

        // Seed M6 nối cuối ma trận quyền: 141 = PHIEU_LUONG.XEM cho vai trò 3 (phạm vi cá nhân).
        var vq = await DbAsync(host, db => db.VaiTroQuyen.Where(v => v.Id >= 141).Select(v => new { v.Id, v.QuyenId, v.PhamVi }).ToListAsync());
        var q141 = Assert.Single(vq);
        Assert.Equal(PhamViDuLieu.CaNhan, q141.PhamVi);
        Assert.Equal(DanhSachQuyen.PhieuLuongXem, await DbAsync(host, db => db.Quyen.Where(q => q.Id == q141.QuyenId).Select(q => q.Ma).SingleAsync()));

        var moi = await GoiAsync<IKhoanLuongService, KhoanLuongDto>(host,
            s => s.TaoAsync("THUONG_KPI", LoaiKhoanLuong.ThuNhap, new("Thưởng KPI", true, false, 300)));
        Assert.Equal((true, false, false), (moi.NhapTay, moi.LaHeThong, moi.DaSuDung));
        Assert.Equal(MaLoiLuong.KhoanLuongDaTonTai, await LoiAsync(() => GoiAsync<IKhoanLuongService, KhoanLuongDto>(host,
            s => s.TaoAsync("THUONG_KPI", LoaiKhoanLuong.ThuNhap, new("x", true, false, 1)))));
        Assert.Equal(MaLoiLuong.MaKhoanKhongHopLe, await LoiAsync(() => GoiAsync<IKhoanLuongService, KhoanLuongDto>(host,
            s => s.TaoAsync("thuong kpi", LoaiKhoanLuong.ThuNhap, new("x", true, false, 1)))));
    }

    [Fact]
    public async Task TC_CH_02_khoan_he_thong_chi_doi_ten_thu_tu()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var k = (await GoiAsync<IKhoanLuongService, IReadOnlyList<KhoanLuongDto>>(host, s => s.DanhSachAsync(false))).First(x => x.Ma == "THUONG");

        var sua = await GoiAsync<IKhoanLuongService, KhoanLuongDto>(host,
            s => s.CapNhatAsync(k.Id, k.RowVersion, new("Thưởng khác", k.ChiuThue, k.TinhBaoHiem, 5), true));
        Assert.Equal(("Thưởng khác", 5), (sua.Ten, sua.ThuTuHienThi));
        Assert.Equal(MaLoiLuong.KhoanLuongHeThong, await LoiAsync(() => GoiAsync<IKhoanLuongService, KhoanLuongDto>(host,
            s => s.CapNhatAsync(k.Id, sua.RowVersion, new("Thưởng", !k.ChiuThue, k.TinhBaoHiem, 5), true))));
    }

    [Fact]
    public async Task TC_CH_03_bieu_thue_lien_tuc_va_sau_ky_khoa()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        await KyAsync(host, 2026, 11, TrangThaiKyLuong.DaKhoa);
        var bang = await BangLuongAsync(host, await KyAsync(host, 2026, 12));

        var seed = Assert.Single(await GoiAsync<IBieuThueService, IReadOnlyList<PhienBanBieuThueDto>>(host, s => s.DanhSachAsync()));
        Assert.Equal((5, true), (seed.Bac.Count, seed.DaSuDung));

        Assert.Equal(MaLoiLuong.CauHinhDaSuDung, await LoiAsync(() => GoiAsync<IBieuThueService, PhienBanBieuThueDto>(host,
            s => s.CapNhatAsync(new DateOnly(2026, 11, 1), HaiBac))));
        Assert.Equal(MaLoiLuong.NgayHieuLucKhongHopLe, await LoiAsync(() => GoiAsync<IBieuThueService, PhienBanBieuThueDto>(host,
            s => s.CapNhatAsync(new DateOnly(2026, 12, 2), HaiBac))));

        var moi = await GoiAsync<IBieuThueService, PhienBanBieuThueDto>(host, s => s.CapNhatAsync(new DateOnly(2026, 12, 1), HaiBac));
        Assert.Equal((2, false), (moi.Bac.Count, moi.DaSuDung));
        Assert.True(await CanTinhLaiAsync(host, bang));

        var motBac = await GoiAsync<IBieuThueService, PhienBanBieuThueDto>(host,
            s => s.CapNhatAsync(new DateOnly(2026, 12, 1), [new(1, 0, null, 10)]));
        Assert.Single(motBac.Bac);
    }

    [Fact]
    public async Task TC_CH_04_tham_so_theo_ngay_hieu_luc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        await KyAsync(host, 2026, 11, TrangThaiKyLuong.DaKhoa);

        var ds = await GoiAsync<IThamSoLuongService, IReadOnlyList<ThamSoLuongDto>>(host, s => s.DanhSachAsync());
        Assert.Equal(ThamSoLuongDinhNghia.TatCa.Count, ds.Count);

        var kq = await GoiAsync<IThamSoLuongService, ThamSoLuongDto>(host,
            s => s.CapNhatAsync(MaThamSo.SvcHinhThucChiTra, "chi_rieng", new DateOnly(2027, 1, 1)));
        Assert.Contains(kq.LichSu, g => g.GiaTri == ThamSoLuongDinhNghia.SvcChiRieng && g.NgayHieuLuc == new DateOnly(2027, 1, 1));
        Assert.Equal(1, await DbAsync(host, db => db.ThamSoHeThong.CountAsync(t =>
            t.Ma == MaThamSo.SvcHinhThucChiTra && t.NgayHieuLuc == new DateOnly(2027, 1, 1))));

        Assert.Equal(MaLoiLuong.ThamSoKhongThuocNhomLuong, await LoiAsync(() => GoiAsync<IThamSoLuongService, ThamSoLuongDto>(host,
            s => s.CapNhatAsync(MaThamSo.CcImportToiDaDong, "10", new DateOnly(2027, 1, 1)))));
        Assert.Equal(MaLoiLuong.CauHinhDaSuDung, await LoiAsync(() => GoiAsync<IThamSoLuongService, ThamSoLuongDto>(host,
            s => s.CapNhatAsync(MaThamSo.LuongCoSo, "2600000", new DateOnly(2026, 11, 1)))));
        Assert.Equal(MaLoiLuong.GiaTriThamSoKhongHopLe, await LoiAsync(() => GoiAsync<IThamSoLuongService, ThamSoLuongDto>(host,
            s => s.CapNhatAsync(MaThamSo.BhTyLeBhxhNld, "120", new DateOnly(2027, 1, 1)))));
    }
}
