using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.DonNghiMau;
using static HotelHR.Tests.Common.PhieuOTMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4D.3 – lập / xem trước phiếu OT: phạm vi, trần (TC-OT-11…16, 21), lập nhiều NV nguyên tử, tính lại phiếu đêm.</summary>
public class PhieuOTServiceTests
{
    /// <summary>Hôm nay T2 08/03/2027; T3 09/03, T4 10/03.</summary>
    private static readonly DateOnly HomNay = new(2027, 3, 8);
    private static readonly DateOnly T3 = HomNay.AddDays(1);

    private static async Task<(SqliteTestHost Host, Vai Nv, Vai Nv2, Vai Tbp)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.DatHomNay(HomNay);
        var nv = await TaoVaiAsync(host, "Trần Bình", "HCNS", "HCNS-CV", 2027, QuyenNv);
        var nv2 = await TaoVaiAsync(host, "Ngô Em", "HCNS", "HCNS-CV", 2027, QuyenNv);
        var tbp = await TaoVaiAsync(host, "Lê Cường", "HCNS", "HCNS-CV", 2027, QuyenTbp);
        host.La(tbp);
        return (host, nv, nv2, tbp);
    }

    private static async Task<string> LoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    [Fact]
    public async Task TBP_lap_cho_nhieu_NV_moi_NV_mot_phieu_kem_phan_doan()
    {
        var (host, nv, nv2, tbp) = await TaoAsync();
        await using var _h = host;
        var kq = await host.TaoAsync([nv.NhanVienId, nv2.NhanVienId], T3, G(18), G(21));

        Assert.Equal(2, kq.Phieu.Count);
        Assert.All(kq.Phieu, p =>
        {
            Assert.Equal((TrangThaiDon.ChoDuyet, 3m, LoaiOT.NgayThuong, tbp.NhanVienId), (p.TrangThai, p.SoGio, p.LoaiOT, p.NguoiLapId));
            Assert.False(p.CanDuyetCap2);
        });
        var doan = Assert.Single(await host.PhanDoanAsync(kq.Phieu[0].Id));
        Assert.Equal((3m, 1.5m, false), (doan.SoGio, doan.HeSo, doan.LaDem));
    }

    [Fact]
    public async Task NV_ca_nhan_chi_dang_ky_cho_minh()
    {
        var (host, nv, _, tbp) = await TaoAsync();
        await using var _h = host;
        host.La(nv);
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, await LoiAsync(() => host.TaoMotAsync(tbp.NhanVienId, T3, G(18), G(20))));
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        Assert.Null(p.NguoiLapId);
    }

    [Fact]
    public async Task TC_OT_11_va_12_tran_thang_chan_va_canh_bao_cap_2()
    {
        var (host, nv, nv2, _) = await TaoAsync();
        await using var _h = host;
        await ThemGioDaDuyetAsync(host, nv.NhanVienId, new DateOnly(2027, 3, 1), 38);
        await ThemGioDaDuyetAsync(host, nv2.NhanVienId, new DateOnly(2027, 3, 1), 30);

        Assert.Equal(MaLoiNghiPhep.OTVuotTranThang, await LoiAsync(() => host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(21))));
        var kq = await host.TaoAsync([nv2.NhanVienId], T3, G(18), G(21));
        Assert.True(kq.Phieu.Single().CanDuyetCap2);
        Assert.Contains(MaLoiNghiPhep.CanhBaoTranOT, kq.CanhBao);
    }

    [Fact]
    public async Task TC_OT_14_mot_NV_vuot_tran_khong_phieu_nao_duoc_luu()
    {
        var (host, nv, nv2, _) = await TaoAsync();
        await using var _h = host;
        await ThemGioDaDuyetAsync(host, nv.NhanVienId, new DateOnly(2027, 3, 1), 38);
        var truoc = await host.DocAsync(db => db.PhieuOT.CountAsync());

        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            host.TaoAsync([nv2.NhanVienId, nv.NhanVienId], T3, G(18), G(21)));

        Assert.Equal(MaLoiNghiPhep.OTVuotTranThang, ex.Ma);
        var ma = await host.DocAsync(db => db.NhanVien.Where(n => n.Id == nv.NhanVienId).Select(n => n.MaNhanVien).SingleAsync());
        Assert.Equal([ma], ex.ChiTiet);
        Assert.Equal(truoc, await host.DocAsync(db => db.PhieuOT.CountAsync()));
    }

    [Fact]
    public async Task TC_OT_13_15_16_va_E7012_cac_loi_chan()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        Assert.Equal(MaLoiNghiPhep.OTVuotTranNgay, await LoiAsync(() => host.TaoMotAsync(nv.NhanVienId, T3.AddDays(1), G(18), G(23))));
        Assert.Equal(MaLoiNghiPhep.OTVuotTranNgay, await LoiAsync(() => host.TaoMotAsync(nv.NhanVienId, new DateOnly(2027, 3, 13), G(8), G(21))));
        Assert.Equal(MaLoiNghiPhep.PhieuOTQuaHanLap, await LoiAsync(() => host.TaoMotAsync(nv.NhanVienId, HomNay.AddDays(-4), G(18), G(20))));
        Assert.Equal(MaLoiNghiPhep.KhoangOTKhongHopLe, await LoiAsync(() => host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(18, 20))));

        await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        Assert.Equal(MaLoiNghiPhep.PhieuOTTrungGio, await LoiAsync(() => host.TaoMotAsync(nv.NhanVienId, T3, G(19), G(21))));
        Assert.NotNull(await host.TaoMotAsync(nv.NhanVienId, T3, G(20), G(21))); // liền kề không trùng
    }

    [Fact]
    public async Task TC_OT_21_phieu_qua_dem_sang_ky_da_chot()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        host.DatHomNay(new DateOnly(2027, 2, 2));
        await NghiPhepMau.ChotKyAsync(host, 2027, 2);
        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot,
            await LoiAsync(() => host.TaoMotAsync(nv.NhanVienId, new DateOnly(2027, 1, 31), G(22), G(6))));
    }

    [Fact]
    public async Task Lam_le_trong_ca_chi_cho_NV_xoay_ca()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        await NghiPhepMau.ThemNgayLeAsync(host, T3);
        Assert.Equal(MaLoiNghiPhep.DuLieuKhongHopLe, await LoiAsync(() =>
            host.TaoAsync([nv.NhanVienId], T3, G(8), G(12), leTrongCa: true)));
    }

    [Fact]
    public async Task Xem_truoc_tra_loi_tung_NV_va_van_co_phan_doan_khi_vuot_tran()
    {
        var (host, nv, nv2, _) = await TaoAsync();
        await using var _h = host;
        await ThemGioDaDuyetAsync(host, nv.NhanVienId, new DateOnly(2027, 3, 1), 38);
        var ds = await host.XemTruocAsync([nv.NhanVienId, nv2.NhanVienId], T3, G(18), G(21));

        var loi = ds.Single(x => x.NhanVienId == nv.NhanVienId);
        Assert.Equal(MaLoiNghiPhep.OTVuotTranThang, Assert.Single(loi.Loi).Ma);
        Assert.Equal(41m, loi.Tran.GioThang);
        Assert.NotEmpty(loi.PhanDoan);
        Assert.Empty(ds.Single(x => x.NhanVienId == nv2.NhanVienId).Loi);
    }

    [Fact]
    public async Task TC_OT_10_lap_phieu_ban_ngay_tinh_lai_phieu_dem_cung_ngay()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        var dem = await host.TaoMotAsync(nv.NhanVienId, T3, G(22), G(0));
        Assert.Equal(2m, Assert.Single(await host.PhanDoanAsync(dem.Id)).HeSo);

        var ngay = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        Assert.Equal(2.1m, Assert.Single(await host.PhanDoanAsync(dem.Id)).HeSo);

        // Người lập hủy phiếu ban ngày ⇒ phiếu đêm chưa xác nhận về 200%.
        await host.HuyAsync(ngay);
        Assert.Equal(2m, Assert.Single(await host.PhanDoanAsync(dem.Id)).HeSo);
    }

    [Fact]
    public async Task W7003_OT_cua_BO_trung_gio_hanh_chinh()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        var kq = await host.TaoAsync([nv.NhanVienId], T3, G(16), G(18));
        Assert.Contains(MaLoiNghiPhep.CanhBaoOTTrungGioHanhChinh, kq.CanhBao);
    }

    [Fact]
    public async Task M5_W8056_hr_lap_phieu_qua_han_bat_buoc_ly_do_tbp_van_bi_chan()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        var hr = await TaoVaiAsync(host, "Phạm Dung", "HCNS", "HCNS-CV", 2027, QuyenHr);
        var quaHan = HomNay.AddDays(-4);
        Assert.Equal(MaLoiNghiPhep.PhieuOTQuaHanLap, await LoiAsync(() => host.TaoMotAsync(nv.NhanVienId, quaHan, G(18), G(20))));

        host.La(hr);
        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, await LoiAsync(() => host.TaoAsync([nv.NhanVienId], quaHan, G(18), G(20), lyDo: null)));
        var xemTruoc = Assert.Single(await host.XemTruocAsync([nv.NhanVienId], quaHan, G(18), G(20)));
        Assert.Contains(MaLoiNghiPhep.CanhBaoOTQuaHanHR, xemTruoc.CanhBao);
        var kq = await host.TaoAsync([nv.NhanVienId], quaHan, G(18), G(20), lyDo: "Bổ sung tiệc cưới");
        Assert.Contains(MaLoiNghiPhep.CanhBaoOTQuaHanHR, kq.CanhBao);
        Assert.Single(kq.Phieu);
    }
}
