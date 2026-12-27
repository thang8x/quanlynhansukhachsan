using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.ChotKy;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.DonNghiMau;
using static HotelHR.Tests.Common.PhieuOTMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4E.3 – TC-KY-01…05: chốt kỳ (E7021, W7004), khóa thao tác trong kỳ, mở khóa, tổng hợp tháng.</summary>
public class KyDonTuServiceTests
{
    private static readonly DateOnly HomNay = new(2027, 4, 2);
    private static readonly (string, PhamViDuLieu)[] QuyenHrChot =
        [.. QuyenHr, (DanhSachQuyen.BangCongChot, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.BangCongMoKhoa, PhamViDuLieu.ToanKhachSan)];

    private static async Task<(SqliteTestHost Host, Vai Nv, Vai Tbp, Vai Hr)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.DatHomNay(HomNay);
        var nv = await TaoVaiAsync(host, "Trần Bình", "HCNS", "HCNS-CV", 2027, QuyenNv);
        var tbp = await TaoVaiAsync(host, "Lê Cường", "HCNS", "HCNS-CV", 2027, QuyenTbp);
        var hr = await TaoVaiAsync(host, "Phạm Dung", "HCNS", "HCNS-CV", 2027, QuyenHrChot);
        return (host, nv, tbp, hr);
    }

    /// <summary>Từ 5D chốt kỳ đi qua chốt hợp nhất: xác nhận sẵn mọi bộ phận (điều kiện 4, module-5/02 §7.3).</summary>
    private static async Task<KetQuaChotKyDonTuDto> ChotAsync(SqliteTestHost host, int thang = 3)
    {
        if (thang is >= 1 and <= 12) await BangCongMau.XacNhanTatCaAsync(host, 2027, thang);
        return await host.GoiAsync<IKyDonTuService, KetQuaChotKyDonTuDto>(s => s.ChotAsync(2027, thang));
    }

    private static async Task<LoiNghiepVuException> LoiAsync(Func<Task> thaoTac) =>
        await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac);

    [Fact]
    public async Task TC_KY_01_con_don_cho_va_phieu_chua_xac_nhan_thi_E7021()
    {
        var (host, nv, tbp, hr) = await TaoAsync();
        await using var _h = host;
        host.DatHomNay(new DateOnly(2027, 3, 1));
        host.La(nv);
        await host.GuiAsync(PhepNam, new DateOnly(2027, 3, 30), new DateOnly(2027, 4, 1));
        var p = await host.TaoMotAsync(nv.NhanVienId, new DateOnly(2027, 3, 10), G(18), G(20));
        host.La(tbp);
        await host.DuyetAsync(p);
        host.DatHomNay(HomNay);

        host.La(hr);
        var tt = await host.GoiAsync<IKyDonTuService, TrangThaiKyDonTuDto>(s => s.TrangThaiAsync(2027, 3));
        Assert.Equal((TrangThaiKyLuong.Mo, 1, 1), (tt.TrangThai, tt.DonChoDuyet, tt.PhieuChuaXacNhan));
        var loi = await LoiAsync(() => ChotAsync(host));
        Assert.Equal((MaLoiNghiPhep.KyDonTuConViecDo, "1", "1"), (loi.Ma, loi.ChiTiet![0], loi.ChiTiet[1]));
        // 5D: KyLuong có thể đã được tạo (đặt hạn xác nhận) – yêu cầu là kỳ không bị chốt.
        Assert.False(await host.DocAsync(db => db.KyLuong.AnyAsync(k => k.Nam == 2027 && k.Thang == 3 && k.TrangThai != TrangThaiKyLuong.Mo)));
    }

    [Fact]
    public async Task TC_KY_02_chot_thanh_cong_canh_bao_thieu_giay_to_va_khoa_gui_don()
    {
        var (host, nv, _, hr) = await TaoAsync();
        await using var _h = host;
        host.DatHomNay(new DateOnly(2027, 3, 1));
        host.La(nv);
        var kh = (await host.GuiAsync(KetHon, new DateOnly(2027, 3, 15), new DateOnly(2027, 3, 16))).Don;
        host.La(hr);
        await host.GoiAsync<HotelHR.Application.Services.NghiPhep.Don.IDuyetDonService,
            HotelHR.Application.Services.NghiPhep.Don.KetQuaDonNghiDto>(s => s.DuyetAsync(kh.Id, Rv(kh), null));
        host.DatHomNay(HomNay);

        var kq = await ChotAsync(host);
        Assert.Equal((TrangThaiKyLuong.DaChotCong, 1), (kq.Ky.TrangThai, kq.Ky.DonThieuGiayTo));
        Assert.Equal([MaLoiNghiPhep.CanhBaoThieuGiayTo], kq.CanhBao);
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, (await LoiAsync(() => ChotAsync(host))).Ma);

        host.La(nv);
        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot, (await LoiAsync(() =>
            host.GuiAsync(PhepNam, new DateOnly(2027, 3, 31), new DateOnly(2027, 3, 31)))).Ma);
        Assert.True(await host.DocAsync(db => db.AuditLog.AnyAsync(a => a.TenBang == nameof(KyLuong))));
    }

    [Fact]
    public async Task TC_KY_03_mo_khoa_can_ly_do_chi_tu_da_chot()
    {
        var (host, _, _, hr) = await TaoAsync();
        await using var _h = host;
        host.La(hr);
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, (await LoiAsync(() =>
            host.GoiAsync<IKyDonTuService, TrangThaiKyDonTuDto>(s => s.MoKhoaAsync(2027, 3, "Sửa đơn")))).Ma);
        await ChotAsync(host);
        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, (await LoiAsync(() =>
            host.GoiAsync<IKyDonTuService, TrangThaiKyDonTuDto>(s => s.MoKhoaAsync(2027, 3, " ")))).Ma);
        var mo = await host.GoiAsync<IKyDonTuService, TrangThaiKyDonTuDto>(s => s.MoKhoaAsync(2027, 3, "Bổ sung đơn ốm"));
        Assert.Equal((TrangThaiKyLuong.Mo, (DateTime?)null), (mo.TrangThai, mo.ThoiDiemChot));

        await NghiPhepMau.ThemKyLuongAsync(host, 2027, 2, TrangThaiKyLuong.DaKhoa);
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, (await LoiAsync(() =>
            host.GoiAsync<IKyDonTuService, TrangThaiKyDonTuDto>(s => s.MoKhoaAsync(2027, 2, "Thử")))).Ma);
        Assert.Equal(MaLoiNghiPhep.DuLieuKhongHopLe, (await LoiAsync(() => ChotAsync(host, 13))).Ma);
    }

    [Fact]
    public async Task TC_KY_04_tong_hop_thang_tach_ngay_theo_thang_va_chi_phieu_da_xac_nhan()
    {
        var (host, nv, tbp, hr) = await TaoAsync();
        await using var _h = host;
        host.DatHomNay(new DateOnly(2027, 3, 1));
        host.La(nv);
        var don = (await host.GuiAsync(PhepNam, new DateOnly(2027, 3, 30), new DateOnly(2027, 4, 2))).Don; // 2 ngày T3 + 2 ngày T4
        var p1 = (await host.TaoAsync([nv.NhanVienId], new DateOnly(2027, 3, 10), G(18), G(21), HinhThucBuOT.NghiBu)).Phieu.Single();
        var p2 = await host.TaoMotAsync(nv.NhanVienId, new DateOnly(2027, 3, 11), G(18), G(20));
        host.La(tbp);
        await host.GoiAsync<HotelHR.Application.Services.NghiPhep.Don.IDuyetDonService,
            HotelHR.Application.Services.NghiPhep.Don.KetQuaDonNghiDto>(s => s.DuyetAsync(don.Id, Rv(don), null));
        var d1 = await host.DuyetAsync(p1);
        await host.DuyetAsync(p2);
        host.DatHomNay(new DateOnly(2027, 3, 12));
        await host.XacNhanAsync(d1, G(18), G(21));

        host.La(hr);
        var ds = await host.GoiAsync<ITongHopThangService, IReadOnlyList<DongTongHopThangDto>>(s => s.TongHopAsync(2027, 3, null));
        var dong = Assert.Single(ds);
        Assert.Equal(nv.NhanVienId, dong.NhanVienId);
        Assert.Equal(("PHEP_NAM", 2m), (Assert.Single(dong.NgayNghiTheoLoai).Ma, dong.NgayNghiTheoLoai[0].SoLuong));
        var ot = Assert.Single(dong.GioOT);
        Assert.Equal((LoaiOT.NgayThuong, false, 3m, 4.5m), (ot.LoaiNgay, ot.LaDem, ot.SoGio, ot.GioQuyDoi));
        Assert.Equal((3m, 1.5m), (dong.GioNghiBuQuyDoi, dong.GioPhanChenh));

        var t4 = Assert.Single(await host.GoiAsync<ITongHopThangService, IReadOnlyList<DongTongHopThangDto>>(s => s.TongHopAsync(2027, 4, null)));
        Assert.Equal(2m, t4.NgayNghiTheoLoai.Single().SoLuong);
        var tep = await host.GoiAsync<ITongHopThangService, HotelHR.Application.Common.Xuat.TepXuatDto>(s => s.XuatAsync(2027, 3, null));
        Assert.EndsWith(".xlsx", tep.TenFile);
    }

    [Fact]
    public async Task TC_KY_05_truy_van_ky_can_xem_toan_khach_san()
    {
        var (host, _, tbp, _) = await TaoAsync();
        await using var _h = host;
        host.La(tbp);
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, (await LoiAsync(() =>
            host.GoiAsync<IKyDonTuService, TrangThaiKyDonTuDto>(s => s.TrangThaiAsync(2027, 3)))).Ma);
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, (await LoiAsync(() =>
            host.GoiAsync<ITongHopThangService, IReadOnlyList<DongTongHopThangDto>>(s => s.TongHopAsync(2027, 3, null)))).Ma);
    }
}
