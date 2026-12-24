using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Jobs;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.HopDongMau;
using static HotelHR.Tests.Common.InVanBanMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>3C – in trình ký, xác nhận đã ký, kích hoạt (API-IN-*, API-KY-*).</summary>
public class InVanBanKyHopDongServiceTests
{
    private static readonly DateOnly HomNay = new(2026, 12, 17);

    private static Task<KetQuaXacNhanKyDto> KyAsync(SqliteTestHost host, HopDongDto hd, DateOnly ngay, int? lanIn = null) =>
        DungAsync<IKyHopDongService, KetQuaXacNhanKyDto>(host, s => s.XacNhanDaKyAsync(hd.Id, Rv(hd), ngay, lanIn));

    private static async Task<IReadOnlyList<LichSuInVanBanDto>> LichSuInAsync(SqliteTestHost host, int hdId) =>
        [.. (await DungAsync<IInVanBanService, ILookup<int, LichSuInVanBanDto>>(host,
            s => s.LichSuInTheoHopDongAsync([hdId])))[hdId]];

    [Fact]
    public async Task Thong_tin_in_bao_truong_thieu_va_in_bi_chan_kem_chi_tiet()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var kyId = await ChuanBiDonViAsync(host, dayDu: false);
        var mau = (await TaiMauAsync(host)).MauVanBan;
        var nv = await ThemNhanVienAsync(host, coCccd: false);
        var hd = await HopDongChoKyAsync(host, Lenh(nv), nv.Id);

        var tt = await DungAsync<IInVanBanService, ThongTinInDto>(host, s => s.ThongTinInAsync(hd.Id, null, null));
        Assert.Equal((mau.Id, kyId), (tt.MauMacDinhId, tt.NguoiKyMacDinhId));
        Assert.Equal(["DonVi.MaSoThue", "NLD.SoCCCD"], tt.TruongThieu.Order());
        Assert.False(tt.CoXuatPdf);

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => InAsync(host, hd.Id, mau.Id, kyId));
        Assert.Equal(MaLoiHopDong.ThieuDuLieuIn, loi.Ma);
        Assert.Contains("NLD.SoCCCD", loi.ChiTiet!);
    }

    [Fact]
    public async Task In_nhieu_lan_tang_lan_in_ma_khac_nhau_pdf_khong_cau_hinh_thi_canh_bao()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var kyId = await ChuanBiDonViAsync(host);
        var mau = (await TaiMauAsync(host)).MauVanBan;
        var nv = await ThemNhanVienAsync(host);
        var nhap = (await TaoAsync(host, nv.Id, Lenh(nv, hieuLuc: D.AddMonths(6)))).HopDong;
        Assert.Equal(MaLoiHopDong.HopDongChuaDuyet, await LoiAsync(() => InAsync(host, nhap.Id, mau.Id, kyId)));

        var hd = await HopDongChoKyAsync(host, Lenh(nv), nv.Id);
        var lan1 = await InAsync(host, hd.Id, mau.Id, kyId);
        var lan2 = await InAsync(host, hd.Id, mau.Id, kyId, DinhDangIn.Pdf);

        Assert.Equal((1, 2), (lan1.LichSuIn.LanIn, lan2.LichSuIn.LanIn));
        Assert.NotEqual(lan1.LichSuIn.MaTraCuu, lan2.LichSuIn.MaTraCuu);
        Assert.Equal(8, lan1.LichSuIn.MaTraCuu.Length);
        Assert.EndsWith("_lan1.docx", lan1.TenFile, StringComparison.Ordinal);
        Assert.StartsWith("/tep/xuat/", lan1.DuongDanTai, StringComparison.Ordinal);
        Assert.Equal([MaCanhBaoHopDong.KhongChuyenDuocPdf], lan2.CanhBao);
        Assert.Equal(DinhDangIn.Docx, lan2.LichSuIn.DinhDang);
    }

    [Fact]
    public async Task Thu_hoi_vo_hieu_ban_in_va_khong_xac_nhan_ky_duoc()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var kyId = await ChuanBiDonViAsync(host);
        var mau = (await TaiMauAsync(host)).MauVanBan;
        var nv = await ThemNhanVienAsync(host);
        var hd = await HopDongChoKyAsync(host, Lenh(nv), nv.Id);
        await InAsync(host, hd.Id, mau.Id, kyId);

        hd = await DungAsync<IQuyTrinhHopDongService, HopDongDto>(host, s => s.ThuHoiAsync(hd.Id, Rv(hd), "Đổi lương"));
        Assert.All(await LichSuInAsync(host, hd.Id), l => Assert.False(l.ConHieuLuc));
        Assert.Equal(MaLoiHopDong.HopDongChuaDuyet, await LoiAsync(() => KyAsync(host, hd, HomNay)));
    }

    [Fact]
    public async Task Xac_nhan_ky_hieu_luc_tuong_lai_thi_da_ky_roi_job_kich_hoat()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var kyId = await ChuanBiDonViAsync(host);
        var mau = (await TaiMauAsync(host)).MauVanBan;
        var nv = await ThemNhanVienAsync(host);
        var hd = await HopDongChoKyAsync(host, Lenh(nv), nv.Id);

        Assert.Equal(MaLoiHopDong.BanInKhongHopLe, await LoiAsync(() => KyAsync(host, hd, HomNay)));
        var lan = (await InAsync(host, hd.Id, mau.Id, kyId)).LichSuIn;
        Assert.Equal(MaLoiHopDong.NgayKyKhongHopLe, await LoiAsync(() => KyAsync(host, hd, HomNay.AddDays(1))));

        var kq = await KyAsync(host, hd, HomNay, lan.Id);
        Assert.Equal((TrangThaiHopDong.DaKy, false, HomNay), (kq.HopDong.TrangThai, kq.DaKichHoat, kq.HopDong.NgayKy));
        Assert.Equal(lan.Id, kq.HopDong.LichSuInDaKyId);
        Assert.NotNull(kq.HopDong.NgayXacNhanKy);
        Assert.True((await LichSuInAsync(host, hd.Id)).Single().DaXacNhanKy);

        Assert.Equal(MaLoiHopDong.ChuaDenNgayHieuLuc, await LoiAsync(() =>
            DungAsync<IKyHopDongService, HopDongDto>(host, s => s.KichHoatAsync(hd.Id, Rv(kq.HopDong)))));
        Assert.Equal(new KetQuaKichHoatLoDto(0, 0),
            await HopDongHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default));

        host.Time.Now = new DateTimeOffset(2027, 1, 1, 1, 0, 0, TimeSpan.Zero);
        Assert.Equal(new KetQuaKichHoatLoDto(1, 0),
            await HopDongHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default));
        Assert.Equal(TrangThaiHopDong.HieuLuc, (await ChiTietAsync(host, hd.Id)).TrangThai);
    }

    [Fact]
    public async Task Ky_dung_ngay_hieu_luc_kich_hoat_ngay_cham_dut_thu_viec_va_chuyen_chinh_thuc()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var kyId = await ChuanBiDonViAsync(host);
        var mau = (await TaiMauAsync(host)).MauVanBan;
        var nv = await ThemNhanVienAsync(host, TrangThaiNhanVien.ThuViec);
        var cu = await ThemHopDongAsync(host, nv, LoaiHopDong.ThuViec, new DateOnly(2026, 11, 20),
            new DateOnly(2026, 12, 19), TrangThaiHopDong.HieuLuc);
        var hd = await HopDongChoKyAsync(host, Lenh(nv, hieuLuc: HomNay, truoc: cu), nv.Id);
        var lan = (await InAsync(host, hd.Id, mau.Id, kyId)).LichSuIn;

        var kq = await KyAsync(host, hd, HomNay, lan.Id);
        Assert.Equal((TrangThaiHopDong.HieuLuc, true), (kq.HopDong.TrangThai, kq.DaKichHoat));
        Assert.Empty(kq.CanhBao);

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hdCu = await db.HopDong.AsNoTracking().SingleAsync(h => h.Id == cu);
        Assert.Equal((TrangThaiHopDong.ChamDut, (DateOnly?)HomNay.AddDays(-1)), (hdCu.TrangThai, hdCu.NgayChamDut));
        var nvSau = await db.NhanVien.AsNoTracking().SingleAsync(x => x.Id == nv.Id);
        Assert.Equal(TrangThaiNhanVien.ChinhThuc, nvSau.TrangThai);
        Assert.Equal(kyId, (await db.HopDong.AsNoTracking().SingleAsync(h => h.Id == hd.Id)).NguoiKyDaiDienId);
    }

    [Fact]
    public async Task Ky_tre_sau_ngay_hieu_luc_co_canh_bao_va_van_kich_hoat()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var kyId = await ChuanBiDonViAsync(host);
        var mau = (await TaiMauAsync(host)).MauVanBan;
        var nv = await ThemNhanVienAsync(host);
        var hd = await HopDongChoKyAsync(host, Lenh(nv, hieuLuc: HomNay), nv.Id);
        var lan = (await InAsync(host, hd.Id, mau.Id, kyId)).LichSuIn;

        host.Time.Now = new DateTimeOffset(2026, 12, 20, 3, 0, 0, TimeSpan.Zero);
        var kq = await KyAsync(host, hd, new DateOnly(2026, 12, 19), lan.Id);
        Assert.Equal([MaCanhBaoHopDong.KySauNgayHieuLuc], kq.CanhBao);
        Assert.Equal(TrangThaiHopDong.HieuLuc, kq.HopDong.TrangThai);
    }
}
