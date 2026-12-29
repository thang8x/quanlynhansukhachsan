using HotelHR.Application.Common;
using HotelHR.Application.Services.Luong;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using static HotelHR.Tests.Common.ChamCongMau;
using static HotelHR.Tests.Common.LuongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B6A – danh sách kỳ lương, quỹ service charge, hệ số lương hiệu quả (module-6/07 TC-BD-SVC / TC-BD-HS).</summary>
public class KyLuongLuongServiceTests
{
    private static async Task<string> LoiAsync(Func<Task> f) => (await Assert.ThrowsAsync<LoiNghiepVuException>(f)).Ma;

    [Fact]
    public async Task TC_KY_01_danh_sach_ky_co_hinh_thuc_svc_va_cho_phep_nhap()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var k12 = await KyAsync(host, 2026, 12);
        var k11 = await KyAsync(host, 2026, 11, TrangThaiKyLuong.DaKhoa);
        await BangLuongAsync(host, k12);

        var ds = await GoiAsync<IKyLuongLuongService, IReadOnlyList<KyLuongLuongTomTatDto>>(host, s => s.DanhSachKyLuongAsync(2026));

        Assert.Equal([k12, k11], ds.Select(d => d.Id));
        Assert.All(ds, d => Assert.Equal(ThamSoLuongDinhNghia.SvcGopKyLuong, d.HinhThucChiSVC));
        Assert.True(ds[0].ChoPhepNhapLieu);
        Assert.Equal(TrangThaiBangLuong.Nhap, ds[0].BangLuong!.TrangThai);
        Assert.False(ds[1].ChoPhepNhapLieu);
    }

    /// <summary>Review 6A M-03: hình thức SVC theo DenNgay từng kỳ (nạp một lần), lọc trạng thái, chi tiết một kỳ.</summary>
    [Fact]
    public async Task TC_KY_04_svc_theo_ky_loc_trang_thai_va_chi_tiet()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var k12 = await KyAsync(host, 2026, 12);
        var k11 = await KyAsync(host, 2026, 11, TrangThaiKyLuong.DaKhoa);
        await DbAsync(host, db =>
        {
            db.ThamSoHeThong.Add(new HotelHR.Domain.Entities.ThamSoHeThong
            {
                Ma = HotelHR.Domain.Common.MaThamSo.SvcHinhThucChiTra, GiaTri = ThamSoLuongDinhNghia.SvcChiRieng,
                NgayHieuLuc = new DateOnly(2026, 12, 1), MoTa = "test",
            });
            return db.SaveChangesAsync();
        });

        var ds = await GoiAsync<IKyLuongLuongService, IReadOnlyList<KyLuongLuongTomTatDto>>(host, s => s.DanhSachKyLuongAsync(2026));
        Assert.Equal([ThamSoLuongDinhNghia.SvcChiRieng, ThamSoLuongDinhNghia.SvcGopKyLuong], ds.Select(d => d.HinhThucChiSVC));

        var daKhoa = await GoiAsync<IKyLuongLuongService, IReadOnlyList<KyLuongLuongTomTatDto>>(host,
            s => s.DanhSachKyLuongAsync(null, TrangThaiKyLuong.DaKhoa));
        Assert.Equal(k11, Assert.Single(daKhoa).Id);

        var ct = await GoiAsync<IKyLuongLuongService, KyLuongLuongTomTatDto?>(host, s => s.KyLuongAsync(k12));
        Assert.Equal((k12, ThamSoLuongDinhNghia.SvcChiRieng), (ct!.Id, ct.HinhThucChiSVC));
        Assert.Null(await GoiAsync<IKyLuongLuongService, KyLuongLuongTomTatDto?>(host, s => s.KyLuongAsync(999_999)));
    }

    [Fact]
    public async Task TC_KY_02_cap_nhat_quy_svc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var ky = await KyAsync(host, 2026, 12);
        var bang = await BangLuongAsync(host, ky);
        var rv = (await GoiAsync<IKyLuongLuongService, IReadOnlyList<KyLuongLuongTomTatDto>>(host, s => s.DanhSachKyLuongAsync(null)))[0].RowVersion;

        var kq = await GoiAsync<IKyLuongLuongService, KyLuongLuongTomTatDto>(host, s => s.CapNhatQuySVCAsync(ky, 120_000_000m, rv));

        Assert.Equal(120_000_000m, kq.QuyServiceCharge);
        Assert.True(await CanTinhLaiAsync(host, bang));
        Assert.Equal(MaLoiLuong.QuySvcKhongHopLe, await LoiAsync(() =>
            GoiAsync<IKyLuongLuongService, KyLuongLuongTomTatDto>(host, s => s.CapNhatQuySVCAsync(ky, -1m, kq.RowVersion))));
        Assert.Equal(MaLoiLuong.QuySvcKhongHopLe, await LoiAsync(() =>
            GoiAsync<IKyLuongLuongService, KyLuongLuongTomTatDto>(host, s => s.CapNhatQuySVCAsync(ky, 100_000_000_001m, kq.RowVersion))));
        // Quỹ = 0 hợp lệ (khác E9014 của biến động).
        Assert.Equal(0m, (await GoiAsync<IKyLuongLuongService, KyLuongLuongTomTatDto>(host,
            s => s.CapNhatQuySVCAsync(ky, 0m, kq.RowVersion))).QuyServiceCharge);
        Assert.Equal(DongThoi.MaLoi, await LoiAsync(() =>
            GoiAsync<IKyLuongLuongService, KyLuongLuongTomTatDto>(host, s => s.CapNhatQuySVCAsync(ky, 1m, "khong-phai-base64!"))));
    }

    [Fact]
    public async Task TC_KY_03_he_so_hieu_qua_mac_dinh_va_cap_nhat()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var nv = await NhanVienCoHopDongAsync(host);
        var khongHd = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Không HĐ");
        var ky = await KyAsync(host, 2026, 12);

        var ds = await GoiAsync<IKyLuongLuongService, IReadOnlyList<HeSoHieuQuaNhanVienDto>>(host, s => s.HeSoHieuQuaAsync(ky, null));
        var d = Assert.Single(ds);
        Assert.Equal((nv.Id, 1_000_000m, 1m, true), (d.NhanVienId, d.LuongHieuQua, d.HeSo, d.LaMacDinh));

        var doi = await GoiAsync<IKyLuongLuongService, int>(host, s => s.CapNhatHeSoHieuQuaAsync(ky, [new(nv.Id, 1.25m, "Vượt KPI")]));
        Assert.Equal(1, doi);
        Assert.Equal(0, await GoiAsync<IKyLuongLuongService, int>(host, s => s.CapNhatHeSoHieuQuaAsync(ky, [new(nv.Id, 1.25m, "Vượt KPI")])));
        d = (await GoiAsync<IKyLuongLuongService, IReadOnlyList<HeSoHieuQuaNhanVienDto>>(host, s => s.HeSoHieuQuaAsync(ky, null)))[0];
        Assert.Equal((1.25m, false, "Vượt KPI"), (d.HeSo, d.LaMacDinh, d.GhiChu));

        foreach (var hs in new[] { -0.05m, 2.05m, 1.03m })
            Assert.Equal(MaLoiLuong.HeSoKhongHopLe, await LoiAsync(() =>
                GoiAsync<IKyLuongLuongService, int>(host, s => s.CapNhatHeSoHieuQuaAsync(ky, [new(nv.Id, hs, null)]))));
        Assert.Equal(MaLoiLuong.NhanVienKhongThuocKy, await LoiAsync(() =>
            GoiAsync<IKyLuongLuongService, int>(host, s => s.CapNhatHeSoHieuQuaAsync(ky, [new(khongHd.Id, 1m, null)]))));
    }

    [Theory]
    [InlineData("0", true)]
    [InlineData("2", true)]
    [InlineData("0.95", true)]
    [InlineData("1.1", true)]
    [InlineData("1.01", false)]
    [InlineData("2.05", false)]
    public void TC_KY_04_buoc_he_so(string heSo, bool hopLe) =>
        Assert.Equal(hopLe, KyLuongLuongService.HeSoHopLe(decimal.Parse(heSo, System.Globalization.CultureInfo.InvariantCulture)));
}
