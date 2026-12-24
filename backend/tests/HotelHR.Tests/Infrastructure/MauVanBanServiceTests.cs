using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using static HotelHR.Tests.Common.HopDongMau;
using static HotelHR.Tests.Common.InVanBanMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>3C – quản lý mẫu văn bản (API-MVB-*): tải lên, mặc định, xóa, quyền.</summary>
public class MauVanBanServiceTests
{
    private static Task<T> MvbAsync<T>(SqliteTestHost host, Func<IMauVanBanService, Task<T>> thaoTac) =>
        DungAsync(host, thaoTac);

    [Fact]
    public async Task Tai_mau_khoi_dau_khong_co_truong_la_va_doi_mac_dinh()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var a = await TaiMauAsync(host, "Mẫu A");
        Assert.Equal((1, true), (a.PhienBan, a.MauVanBan.LaMacDinh));
        Assert.Empty(a.TruongKhongNhanDien);
        Assert.Empty(a.CanhBao);

        var b = await TaiMauAsync(host, "Mẫu B");
        var ds = await MvbAsync(host, s => s.DanhSachAsync(null, null, null));
        Assert.False(ds.Single(m => m.Id == a.MauVanBan.Id).LaMacDinh);
        Assert.True(ds.Single(m => m.Id == b.MauVanBan.Id).LaMacDinh);

        var chiTiet = await MvbAsync(host, s => s.ChiTietAsync(a.MauVanBan.Id));
        Assert.Contains("HD.So", chiTiet.PhienBan.Single().TruongHopLe);
    }

    [Fact]
    public async Task Tep_sai_dinh_dang_bi_chan()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var lenh = new ThongTinMauVanBanLenh("Sai", LoaiVanBan.HopDong, null, false, null);
        byte[] rac = [1, 2, 3, 4];
        Assert.Equal(MaLoiHopDong.MauKhongPhaiDocx, await LoiAsync(() => MvbAsync(host,
            s => s.TaiLenAsync(lenh, new TepTaiLen("mau.pdf", rac.Length, new MemoryStream(rac))))));
        Assert.Equal(MaLoiHopDong.MauKhongDocDuoc, await LoiAsync(() => MvbAsync(host,
            s => s.TaiLenAsync(lenh, new TepTaiLen("mau.docx", rac.Length, new MemoryStream(rac))))));
    }

    [Fact]
    public async Task Xoa_mau_da_in_bi_chan_mau_chua_in_xoa_duoc()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var kyId = await ChuanBiDonViAsync(host);
        var daIn = (await TaiMauAsync(host, "Đã in")).MauVanBan;
        var chuaIn = (await TaiMauAsync(host, "Chưa in", macDinh: false)).MauVanBan;
        var nv = await ThemNhanVienAsync(host);
        var hd = await HopDongChoKyAsync(host, Lenh(nv), nv.Id);
        await InAsync(host, hd.Id, daIn.Id, kyId);

        Assert.Equal(MaLoiHopDong.MauDaDuocSuDung,
            await LoiAsync(() => MvbAsync(host, s => s.XoaAsync(daIn.Id, daIn.RowVersion))));
        await MvbAsync(host, s => s.XoaAsync(chuaIn.Id, chuaIn.RowVersion));
        Assert.DoesNotContain(await MvbAsync(host, s => s.DanhSachAsync(null, null, null)), m => m.Id == chuaIn.Id);
    }

    [Fact]
    public async Task Ngung_mau_mac_dinh_thi_bo_co_mac_dinh()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var m = (await TaiMauAsync(host)).MauVanBan;
        var sau = await MvbAsync(host, s => s.DoiTrangThaiAsync(m.Id, m.RowVersion, false));
        Assert.Equal((false, false), (sau.DangHoatDong, sau.LaMacDinh));
    }

    [Fact]
    public async Task Thieu_quyen_khong_xem_duoc_danh_sach()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        await DangNhapAsync(host, (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan));
        Assert.Equal(MaLoiHopDong.KhongDuQuyen, await LoiAsync(() => MvbAsync(host, s => s.DanhSachAsync(null, null, null))));
    }
}
