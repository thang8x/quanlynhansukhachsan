using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.DonNghiMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5C.4 – nhập tay, tính lại theo bộ phận, bảng chấm công ngày, chi tiết, công của tôi (module-5/02 §8, 04 §2.3 / §5).</summary>
public class ChamCongServiceTests
{
    private static readonly DateOnly Ngay = ChamCongMau.Ngay;
    private const int CaOff = 2;

    private static readonly (string, PhamViDuLieu)[] QuyenTbpCc =
    [
        (DanhSachQuyen.ChamCongXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.ChamCongSua, PhamViDuLieu.BoPhan),
        (DanhSachQuyen.DonTao, PhamViDuLieu.BoPhan),
    ];

    private sealed record KichBan(Vai Nv, Vai Tbp, Vai NvKhac, int CaS);

    private static async Task<Vai> VaiAsync(SqliteTestHost host, string bp, string cd, string ten, (string, PhamViDuLieu)[] quyen)
    {
        var nv = await NhanVienMau.ThemAsync(host, bp, cd, ten);
        return new Vai(await TaoNguoiDungAsync(host, ten, nv.Id), nv.Id, quyen);
    }

    private static async Task<KichBan> DungAsync(SqliteTestHost host) => new(
        await VaiAsync(host, "FO-LT", "LT-NV", "NV lễ tân", QuyenNv),
        await VaiAsync(host, "FO-LT", "LT-NV", "TBP lễ tân", QuyenTbpCc),
        await VaiAsync(host, "HK-BP", "HK-NVB", "NV buồng", QuyenNv),
        await ChamCongMau.CaAsync(host, "S", 6, 14));

    private static DateTime Gio(SqliteTestHost host, DateOnly ngay, int h) => host.Time.SangUtc(ngay.ToDateTime(new TimeOnly(h, 0)));

    private static Task<NgayCongDto> NhapAsync(SqliteTestHost host, Vai ai, int nv, DateOnly ngay, DateTime? vao, DateTime? ra,
        string? lyDo = "Máy chấm công hỏng")
    {
        host.La(ai);
        return host.GoiAsync<IChamCongService, NgayCongDto>(s => s.NhapThuCongAsync(new NhapChamCongLenh(nv, ngay, vao, ra, lyDo)));
    }

    private static async Task Loi(string ma, Func<Task> f) => Assert.Equal(ma, (await Assert.ThrowsAsync<LoiNghiepVuException>(f)).Ma);

    [Fact]
    public async Task TC_CC_01_nhap_tay_tinh_du_cong_va_thay_log_nhap_tay_cu()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, Ngay, k.CaS);

        await NhapAsync(host, k.Tbp, k.Nv.NhanVienId, Ngay, Gio(host, Ngay, 7), null);
        var nc = await NhapAsync(host, k.Tbp, k.Nv.NhanVienId, Ngay, Gio(host, Ngay, 6), Gio(host, Ngay, 14));

        Assert.Equal((TrangThaiNgayCong.DuCong, true, "Máy chấm công hỏng"), (nc.TrangThai, nc.LaNhapTay, nc.LyDoDieuChinh));
        Assert.Equal(2, nc.Log.Count(l => l.Nguon == NguonChamCong.NhapTay));
        Assert.True(nc.ThaoTac.NhapTay);
        Assert.False(nc.ThaoTac.GiaiTrinh); // TBP xem ngày công của người khác
    }

    [Fact]
    public async Task TC_CC_02_nhap_tay_kiem_loi_quyen_ca_va_ky_chot()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, Ngay, k.CaS);
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, Ngay.AddDays(1), CaOff);
        await ChamCongMau.LichAsync(host, k.NvKhac.NhanVienId, Ngay, k.CaS);
        var nv = k.Nv.NhanVienId;

        await Loi(MaLoiNghiPhep.LyDoBatBuoc, () => NhapAsync(host, k.Tbp, nv, Ngay, Gio(host, Ngay, 6), null, ""));
        await Loi(MaLoiChamCong.ThieuGioDeNghi, () => NhapAsync(host, k.Tbp, nv, Ngay, null, null));
        await Loi(MaLoiChamCong.GioRaTruocGioVao, () => NhapAsync(host, k.Tbp, nv, Ngay, Gio(host, Ngay, 14), Gio(host, Ngay, 6)));
        await Loi(MaLoiChamCong.NgayKhongCoCa, () => NhapAsync(host, k.Tbp, nv, Ngay.AddDays(1), Gio(host, Ngay, 6), null));
        await Loi(PhamViDuLieuService.MaLoiKhongDuQuyen, () => NhapAsync(host, k.Tbp, k.NvKhac.NhanVienId, Ngay, Gio(host, Ngay, 6), null));
        await Loi(PhamViDuLieuService.MaLoiKhongDuQuyen, () => NhapAsync(host, k.Nv, nv, Ngay, Gio(host, Ngay, 6), null));

        await ChamCongMau.ChotKyAsync(host, 2026, 12);
        await Loi(MaLoiNghiPhep.KyDonTuDaChot, () => NhapAsync(host, k.Tbp, nv, Ngay, Gio(host, Ngay, 6), null));
    }

    [Fact]
    public async Task TC_CC_03_tinh_lai_gioi_han_31_ngay_va_pham_vi_bo_phan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, Ngay, k.CaS);
        await ChamCongMau.LogAsync(host, k.Nv.NhanVienId, Ngay, NguonChamCong.ImportExcel, (6, 0, 0), (14, 0, 0));
        var bp = await host.DocAsync(db => db.NhanVien.Where(n => n.Id == k.Nv.NhanVienId).Select(n => n.BoPhanId).SingleAsync());
        var bpKhac = await host.DocAsync(db => db.NhanVien.Where(n => n.Id == k.NvKhac.NhanVienId).Select(n => n.BoPhanId).SingleAsync());
        host.La(k.Tbp);
        Task<KetQuaTinhLaiDto> TinhLai(int? b, DateOnly tu, DateOnly den) =>
            host.GoiAsync<IChamCongService, KetQuaTinhLaiDto>(s => s.TinhLaiAsync(new TinhLaiNgayCongLenh(b, tu, den)));

        await Loi(MaLoiCaLich.KhoangNgayQuaDai, () => TinhLai(bp, new DateOnly(2026, 11, 1), new DateOnly(2026, 12, 2)));
        await Loi(PhamViDuLieuService.MaLoiKhongDuQuyen, () => TinhLai(null, Ngay, Ngay));
        await Loi(PhamViDuLieuService.MaLoiKhongDuQuyen, () => TinhLai(bpKhac, Ngay, Ngay));

        Assert.Equal(1, (await TinhLai(bp, Ngay, Ngay)).SoNgayCong);
    }

    [Fact]
    public async Task TC_CC_04_bang_ngay_theo_pham_vi_tong_trang_thai_va_co_mat_ngay_nghi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var tbpNv = k.Tbp.NhanVienId;
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, Ngay, k.CaS);
        await ChamCongMau.LogAsync(host, k.Nv.NhanVienId, Ngay, NguonChamCong.ImportExcel, (6, 0, 0));
        await ChamCongMau.LichAsync(host, k.NvKhac.NhanVienId, Ngay, k.CaS);
        await ChamCongMau.LogAsync(host, k.NvKhac.NhanVienId, Ngay, NguonChamCong.ImportExcel, (6, 0, 0), (14, 0, 0));
        await ChamCongMau.LogAsync(host, tbpNv, Ngay, NguonChamCong.ImportExcel, (9, 0, 0), (11, 0, 0)); // không lịch ⇒ W8041
        await host.GoiAsync<INgayCongService, KetQuaTinhLaiDto>(s => s.TinhLaiAsync(null, Ngay, Ngay));

        host.La(k.Tbp);
        var bang = await host.GoiAsync<IChamCongTruyVanService, BangChamCongNgayDto>(s => s.BangNgayAsync(Ngay, null, null, null));

        var dong = Assert.Single(bang.Dong);
        Assert.Equal((k.Nv.NhanVienId, TrangThaiNgayCong.ThieuCham), (dong.NhanVienId, dong.TrangThai));
        Assert.Equal(new SoLuongTrangThaiDto(TrangThaiNgayCong.ThieuCham, 1), Assert.Single(bang.TongTheoTrangThai));
        Assert.Equal(tbpNv, Assert.Single(bang.CoMatNgayNghi).NhanVienId);
        Assert.Empty((await host.GoiAsync<IChamCongTruyVanService, BangChamCongNgayDto>(
            s => s.BangNgayAsync(Ngay, null, [TrangThaiNgayCong.DuCong], null))).Dong);

        host.La(k.Nv);
        await Loi(PhamViDuLieuService.MaLoiKhongDuQuyen,
            () => host.GoiAsync<IChamCongTruyVanService, BangChamCongNgayDto>(s => s.BangNgayAsync(Ngay, null, null, null)));
    }

    [Fact]
    public async Task TC_CC_05_cong_cua_toi_va_chi_tiet_theo_pham_vi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, Ngay, k.CaS);
        await ChamCongMau.LogAsync(host, k.Nv.NhanVienId, Ngay, NguonChamCong.ImportExcel, (6, 0, 0));
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, Ngay.AddDays(1), k.CaS);
        await ChamCongMau.LogAsync(host, k.Nv.NhanVienId, Ngay.AddDays(1), NguonChamCong.ImportExcel, (6, 0, 0), (14, 0, 0));
        await host.GoiAsync<INgayCongService, KetQuaTinhLaiDto>(s => s.TinhLaiAsync(null, Ngay, Ngay.AddDays(1)));

        host.La(k.Nv);
        var thang = await host.GoiAsync<IChamCongTruyVanService, CongThangCuaToiDto>(s => s.CuaToiAsync(2026, 12));
        Assert.Equal(2, thang.Ngay.Count);
        Assert.Equal((1m, 1), (thang.Tong.SoCong, thang.Tong.SoNgayThieuCham));
        Assert.True(thang.Ngay[0].ThaoTac.GiaiTrinh);
        Assert.False(thang.Ngay[0].ThaoTac.NhapTay);

        var id = thang.Ngay[0].Id;
        Assert.NotEmpty((await host.GoiAsync<IChamCongTruyVanService, NgayCongDto?>(s => s.ChiTietAsync(id)))!.Log);
        host.La(k.NvKhac);
        Assert.Null(await host.GoiAsync<IChamCongTruyVanService, NgayCongDto?>(s => s.ChiTietAsync(id)));
    }
}
