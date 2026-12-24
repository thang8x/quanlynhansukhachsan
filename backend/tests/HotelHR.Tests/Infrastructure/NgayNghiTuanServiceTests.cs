using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4A.3 – lưới lịch nghỉ tuần và khai báo của TBP / HR (FR-CH-02, TC-CH-07).</summary>
public class NgayNghiTuanServiceTests
{
    private static readonly DateOnly T2 = new(2026, 12, 7);
    private static readonly DateOnly CN = T2.AddDays(6);

    private static async Task<T> VoiAsync<T>(SqliteTestHost host, Func<INgayNghiTuanService, Task<T>> thaoTac)
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<INgayNghiTuanService>());
    }

    private static async Task<string> MaLoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    private static void DangNhapHR(SqliteTestHost host) =>
        host.CurrentUser.DangNhap(null, (DanhSachQuyen.DonDuyet, PhamViDuLieu.ToanKhachSan));

    [Fact]
    public async Task Khai_bao_doi_ngay_nghi_va_luoi_phan_biet_khai_bao_voi_quy_uoc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", "NV BO", n => n.NhomLaoDong = NhomLaoDong.BO);

        var hang = await VoiAsync(host, s => s.KhaiBaoAsync(nv.Id,
            [new(CN, LaNgayNghi: false), new(T2.AddDays(1), LaNgayNghi: true)]));
        Assert.Equal(LoaiNgayLich.NghiTuan, hang.Ngay[0].Loai);   // T3 khai báo nghỉ
        Assert.Equal(LoaiNgayLich.LamViec, hang.Ngay[^1].Loai);  // CN khai báo làm
        Assert.All(hang.Ngay.Where(n => n.Ngay == CN || n.Ngay == T2.AddDays(1)), n => Assert.True(n.DaKhaiBao));

        // Khai báo lại cùng ngày ⇒ cập nhật, không trùng khóa.
        await VoiAsync(host, s => s.KhaiBaoAsync(nv.Id, [new(CN, LaNgayNghi: true)]));

        var luoi = await VoiAsync(host, s => s.LichAsync(null, T2, CN));
        var dong = Assert.Single(luoi); // chỉ NV Xoay ca
        Assert.Equal(nv.Id, dong.NhanVienId);
        Assert.Equal(LoaiNgayLich.NghiTuan, dong.Ngay[6].Loai);
        Assert.False(dong.Ngay[0].DaKhaiBao);
    }

    [Fact]
    public async Task TC_CH_07_NV_nhom_BO_khong_khai_bao_duoc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var bo = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", tuyChinh: n => n.NhomLaoDong = NhomLaoDong.BO);
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() =>
            VoiAsync(host, s => s.KhaiBaoAsync(bo.Id, [new(CN, false)]))));
    }

    [Fact]
    public async Task TC_CH_07_TBP_khong_khai_bao_cho_bo_phan_khac()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "TBP lễ tân");
        var nvKhac = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "NV buồng");
        var nvCung = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "NV lễ tân");
        host.CurrentUser.DangNhap(tbp.Id, (DanhSachQuyen.DonDuyet, PhamViDuLieu.BoPhan));

        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, await MaLoiAsync(() =>
            VoiAsync(host, s => s.KhaiBaoAsync(nvKhac.Id, [new(CN, false)]))));
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, await MaLoiAsync(() =>
            VoiAsync(host, s => s.LichAsync(nvKhac.BoPhanId, T2, CN))));

        var luoi = await VoiAsync(host, s => s.LichAsync(null, T2, CN));
        Assert.Equal([tbp.Id, nvCung.Id], luoi.Select(r => r.NhanVienId).Order());
    }

    [Fact]
    public async Task Ngay_thuoc_ky_chot_bi_khoa()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await NghiPhepMau.ChotKyAsync(host, 2026, 11);

        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot, await MaLoiAsync(() =>
            VoiAsync(host, s => s.KhaiBaoAsync(nv.Id, [new(new DateOnly(2026, 11, 29), false)]))));
        var luoi = await VoiAsync(host, s => s.LichAsync(null, new DateOnly(2026, 11, 30), new DateOnly(2026, 12, 1)));
        Assert.Equal([true, false], luoi.Single().Ngay.Select(n => n.DaChot));
    }

    [Fact]
    public async Task Khoang_qua_62_ngay_hoac_trung_ngay_bi_tu_choi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() => VoiAsync(host, s => s.LichAsync(null, T2, T2.AddDays(62)))));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() =>
            VoiAsync(host, s => s.KhaiBaoAsync(nv.Id, [new(CN, false), new(CN, true)]))));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() => VoiAsync(host, s => s.KhaiBaoAsync(nv.Id, []))));
    }
}
