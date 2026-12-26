using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.DonNghiMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4C.2 / B4C.5 – gửi đơn (02 §4.2 từng mã lỗi), xem trước, đơn hộ, đổi thời gian đơn chưa duyệt.</summary>
public class DonNghiPhepServiceTests
{
    // 01/03/2027 là thứ Hai; NV khối BO nghỉ T7, CN.
    private static readonly DateOnly T2 = new(2027, 3, 8);

    private static async Task<(SqliteTestHost Host, Vai Nv, Vai Tbp, Vai Hr)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.DatHomNay(new DateOnly(2027, 3, 1));
        var nv = await TaoVaiAsync(host, "Trần Bình", "HCNS", "HCNS-CV", 2027, QuyenNv);
        var tbp = await TaoVaiAsync(host, "Lê Cường", "HCNS", "HCNS-CV", 2027, QuyenTbp);
        var hr = await TaoVaiAsync(host, "Phạm Dung", "HCNS", "HCNS-CV", 2027, QuyenHr);
        host.La(nv);
        return (host, nv, tbp, hr);
    }

    private static async Task<string> LoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    [Fact]
    public async Task TC_DN_01_gui_don_bo_qua_le_va_cuoi_tuan_tam_giu_so_du()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        await NghiPhepMau.ThemNgayLeAsync(host, T2.AddDays(2));

        var kq = await host.GuiAsync(PhepNam, T2, T2.AddDays(6));

        Assert.Equal((TrangThaiDon.ChoDuyet, 4m, false), (kq.Don.TrangThai, kq.Don.SoNgay, kq.Don.CanDuyetCap2));
        Assert.Equal(8m, await host.KhaDungAsync(nv.NhanVienId, 2027));
        var ngay = await host.DocAsync(db => db.DonNghiPhepNgay.Where(x => x.DonTuId == kq.Don.Id)
            .OrderBy(x => x.Ngay).Select(x => x.Ngay.Day).ToListAsync());
        Assert.Equal([8, 9, 11, 12], ngay);
        Assert.True(kq.Don.ThaoTac is { Huy: true, DoiThoiGian: true, Duyet: false });
        Assert.Equal(HanhDongDuyet.Gui,
            await host.DocAsync(db => db.LichSuDuyet.Where(x => x.DonTuId == kq.Don.Id).Select(x => x.HanhDong).SingleAsync()));
    }

    [Fact]
    public async Task Xem_truoc_tra_loi_trong_ket_qua_thay_vi_nem()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;

        var cuoiTuan = await host.GoiAsync<IDonNghiPhepService, XemTruocDonNghiDto>(s => s.XemTruocAsync(new TinhSoNgayNghiLenh(
            null, null, PhepNam, new ThoiGianDon(T2.AddDays(5), T2.AddDays(6), BuoiNghi.CaNgay, BuoiNghi.CaNgay, null))));
        Assert.Equal([MaLoiNghiPhep.KhongCoNgayNghi], cuoiTuan.Loi.Select(x => x.Ma));

        var hopLe = await host.GoiAsync<IDonNghiPhepService, XemTruocDonNghiDto>(s => s.XemTruocAsync(new TinhSoNgayNghiLenh(
            null, null, PhepNam, new ThoiGianDon(T2, T2.AddDays(1), BuoiNghi.Chieu, BuoiNghi.CaNgay, null))));
        Assert.Empty(hopLe.Loi);
        Assert.Equal((1.5m, 10.5m), (hopLe.TongNgay, hopLe.SoDuSauDon));
        Assert.Equal(12m, await host.KhaDungAsync(nv.NhanVienId, 2027)); // xem trước không ghi
    }

    [Fact]
    public async Task Kiem_tra_gui_don_tra_dung_ma_loi()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;

        Assert.Equal(MaLoiNghiPhep.DonViNghiKhongHopLe,
            await LoiAsync(() => host.GuiAsync(KetHon, T2, T2, BuoiNghi.Sang, BuoiNghi.Sang)));
        Assert.Equal(MaLoiNghiPhep.VuotGioiHanLoaiNghi, await LoiAsync(() => host.GuiAsync(KetHon, T2, T2.AddDays(3))));
        Assert.Equal(MaLoiNghiPhep.SoDuPhepKhongDu, await LoiAsync(() => host.GuiAsync(PhepNam, T2, T2.AddDays(18))));
        Assert.Equal(MaLoiNghiPhep.LoaiNghiNgungSuDung, await LoiAsync(() => host.GuiAsync(NghiLe, T2, T2)));
        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc,
            await LoiAsync(() => host.GuiAsync(PhepNam, new(2027, 2, 22), new(2027, 2, 22), lyDo: null)));
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen,
            await LoiAsync(() => host.GuiAsync(PhepNam, T2, T2, nhanVienId: nv.NhanVienId + 1)));

        var hoiTo = await host.GuiAsync(PhepNam, new(2027, 2, 22), new(2027, 2, 22));
        Assert.Contains(MaLoiNghiPhep.CanhBaoHoiTo, hoiTo.CanhBao);

        // Nửa ngày khác buổi không trùng; cùng buổi / cả ngày thì trùng.
        await host.GuiAsync(PhepNam, T2, T2, BuoiNghi.Sang, BuoiNghi.Sang);
        await host.GuiAsync(PhepNam, T2, T2, BuoiNghi.Chieu, BuoiNghi.Chieu);
        Assert.Equal(MaLoiNghiPhep.DonNghiTrungNgay, await LoiAsync(() => host.GuiAsync(PhepNam, T2, T2.AddDays(1))));

        await NghiPhepMau.ChotKyAsync(host, 2027, 4);
        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot,
            await LoiAsync(() => host.GuiAsync(PhepNam, new(2027, 4, 5), new(2027, 4, 5))));
    }

    [Fact]
    public async Task HR_gui_don_ho_ghi_nguoi_lap()
    {
        var (host, nv, _, hr) = await TaoAsync();
        await using var _h = host;
        host.La(hr);

        var kq = await host.GuiAsync(PhepNam, T2, T2, nhanVienId: nv.NhanVienId);

        Assert.Equal((nv.NhanVienId, (int?)hr.NhanVienId), (kq.Don.NhanVienId, kq.Don.NguoiLapId));
        Assert.True(kq.Don.ThaoTac.DoiThoiGian); // người lập được đổi thời gian
    }

    [Fact]
    public async Task TC_DN_20_doi_thoi_gian_tinh_lai_so_du_va_ve_cap_1()
    {
        var (host, nv, _, hr) = await TaoAsync();
        await using var _h = host;
        var phep = await host.GuiAsync(PhepNam, T2, T2.AddDays(4));
        Assert.Equal(7m, await host.KhaDungAsync(nv.NhanVienId, 2027));

        var doi = await host.GoiAsync<IDonNghiPhepService, KetQuaDonNghiDto>(s => s.DoiThoiGianAsync(phep.Don.Id, Rv(phep.Don),
            new ThoiGianDon(T2.AddDays(7), T2.AddDays(8), BuoiNghi.CaNgay, BuoiNghi.CaNgay, null)));
        Assert.Equal((2m, new DateOnly(2027, 3, 15)), (doi.Don.SoNgay, doi.Don.TuNgay));
        Assert.Equal(10m, await host.KhaDungAsync(nv.NhanVienId, 2027));

        // Đơn không lương 6 ngày cần cấp 2: HR duyệt cấp 1 ⇒ chờ GM; NV đổi thời gian ⇒ về chờ duyệt cấp 1 (W7009).
        var kl = await host.GuiAsync(KhongLuong, new(2027, 3, 22), new(2027, 3, 29));
        host.La(hr);
        var cap1 = await host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s => s.DuyetAsync(kl.Don.Id, Rv(kl.Don), null));
        Assert.Equal(TrangThaiDon.ChoGMDuyet, cap1.Don.TrangThai);
        host.La(nv);
        var ve = await host.GoiAsync<IDonNghiPhepService, KetQuaDonNghiDto>(s => s.DoiThoiGianAsync(kl.Don.Id, Rv(cap1.Don),
            new ThoiGianDon(new(2027, 3, 22), new(2027, 3, 23), BuoiNghi.CaNgay, BuoiNghi.CaNgay, null)));
        Assert.Equal((TrangThaiDon.ChoDuyet, false), (ve.Don.TrangThai, ve.Don.CanDuyetCap2));
        Assert.Contains(MaLoiNghiPhep.CanhBaoVeCap1, ve.CanhBao);

        // Người khác (TBP / HR không phải người lập) không đổi được; kéo vào kỳ chốt ⇒ E7005.
        host.La(hr);
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, await LoiAsync(() => host.GoiAsync<IDonNghiPhepService, KetQuaDonNghiDto>(
            s => s.DoiThoiGianAsync(kl.Don.Id, Rv(ve.Don), new ThoiGianDon(T2, T2, BuoiNghi.CaNgay, BuoiNghi.CaNgay, null)))));
        host.La(nv);
        await NghiPhepMau.ChotKyAsync(host, 2027, 4);
        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot, await LoiAsync(() => host.GoiAsync<IDonNghiPhepService, KetQuaDonNghiDto>(
            s => s.DoiThoiGianAsync(kl.Don.Id, Rv(ve.Don),
                new ThoiGianDon(new(2027, 4, 5), new(2027, 4, 5), BuoiNghi.CaNgay, BuoiNghi.CaNgay, null)))));
    }

    [Fact]
    public async Task Nghi_bu_rai_gio_theo_nguon_con_han()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        await NghiPhepMau.ThemButToanAsync(host, nv.NhanVienId, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 14,
            new(2027, 2, 1), ngayHetHan: new(2027, 5, 1));

        var kq = await host.GuiAsync(NghiBu, T2, T2.AddDays(1), soGio: 12);

        Assert.Equal((1.5m, 12m), (kq.Don.SoNgay, kq.Don.SoGio)); // 8 giờ + 4 giờ (giờ chuẩn 8)
        Assert.Equal(MaLoiNghiPhep.SoDuNghiBuKhongDu,
            (await Assert.ThrowsAsync<LoiNghiepVuException>(() => host.GuiAsync(NghiBu, T2.AddDays(2), T2.AddDays(2), soGio: 4))).Ma);
        Assert.Equal(MaLoiNghiPhep.DonViNghiKhongHopLe,
            (await Assert.ThrowsAsync<LoiNghiepVuException>(() => host.GuiAsync(NghiBu, T2.AddDays(3), T2.AddDays(3), soGio: 9))).Ma);
    }

    [Fact]
    public async Task M5_W8042_don_ca_ngay_cho_ngay_da_co_log_du()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        var ngay = new DateOnly(2027, 2, 23);
        var ca = await ChamCongMau.CaAsync(host, "S", 6, 14);
        await ChamCongMau.LichAsync(host, nv.NhanVienId, ngay, ca);
        await ChamCongMau.LogAsync(host, nv.NhanVienId, ngay, NguonChamCong.ImportExcel, (6, 0, 0), (14, 0, 0));
        await host.GoiAsync<HotelHR.Application.Services.ChamCong.INgayCongService, HotelHR.Application.Services.ChamCong.KetQuaTinhLaiDto>(
            s => s.TinhLaiAsync([nv.NhanVienId], ngay, ngay));

        var kq = await host.GuiAsync(PhepNam, ngay, ngay);

        Assert.Contains(HotelHR.Application.Services.ChamCong.MaCanhBaoNgayCong.NghiCoLogDu, kq.CanhBao);
        var khongLog = await host.GuiAsync(PhepNam, ngay.AddDays(1), ngay.AddDays(1));
        Assert.DoesNotContain(HotelHR.Application.Services.ChamCong.MaCanhBaoNgayCong.NghiCoLogDu, khongLog.CanhBao);
    }
}
