using HotelHR.Application.Common;
using HotelHR.Application.Services.Luong;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.ChamCongMau;
using static HotelHR.Tests.Common.LuongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B6A – biến động lương: nhập / sửa / xóa, cờ tính lại, chặn khi bảng đã trình, quy tắc khoản & kỳ gốc (module-6/07 TC-BD).</summary>
public class BienDongLuongServiceTests
{
    private static async Task<(SqliteTestHost Host, int KyId, int NvId, int Thuong)> DungAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var nv = await NhanVienCoHopDongAsync(host);
        var ky = await KyAsync(host, 2026, 12);
        return (host, ky, nv.Id, await KhoanIdAsync(host, "THUONG"));
    }

    private static Task<BienDongLuongDto> NhapAsync(SqliteTestHost host, NhapBienDongLenh l) =>
        GoiAsync<IBienDongLuongService, BienDongLuongDto>(host, s => s.NhapAsync(l));

    private static async Task<string> LoiAsync(Func<Task> f) => (await Assert.ThrowsAsync<LoiNghiepVuException>(f)).Ma;

    [Fact]
    public async Task TC_BD_01_them_sua_xoa_va_bat_co_tinh_lai()
    {
        var (host, ky, nv, thuong) = await DungAsync();
        await using var _ = host;
        var bang = await BangLuongAsync(host, ky);

        var x = await NhapAsync(host, new(null, ky, nv, thuong, 1_500_000m, null, " Thưởng Tết ", null));
        Assert.Equal(("THUONG", 1_500_000m, NguonBienDong.NhapTay, "Thưởng Tết"), (x.MaKhoan, x.SoTien, x.Nguon, x.GhiChu));
        Assert.True(await CanTinhLaiAsync(host, bang));

        var sua = await NhapAsync(host, new(x.Id, ky, nv, thuong, 2_000_000m, null, null, x.RowVersion));
        Assert.Equal(2_000_000m, sua.SoTien);
        Assert.Equal(MaLoiNghiepVuDongThoi, await LoiAsync(() => NhapAsync(host, new(x.Id, ky, nv, thuong, 1m, null, null, "khong-phai-base64!"))));
        // Sửa không kèm rowVersion bị từ chối.
        Assert.Equal(MaLoiNghiepVuDongThoi, await LoiAsync(() => NhapAsync(host, new(x.Id, ky, nv, thuong, 1m, null, null, null))));

        var tong = await GoiAsync<IBienDongLuongService, IReadOnlyList<TongBienDongTheoKhoanDto>>(host, s => s.TongTheoKhoanAsync(ky));
        Assert.Equal((1, 2_000_000m), (Assert.Single(tong).SoDong, tong[0].TongTien));

        await GoiAsync<IBienDongLuongService, int>(host, s => s.XoaAsync(x.Id, sua.RowVersion));
        Assert.Equal(0, await DbAsync(host, db => db.BienDongLuong.CountAsync()));
        Assert.Equal(1, await DbAsync(host, db => db.BienDongLuong.IgnoreQueryFilters().CountAsync(b => b.DaXoa)));
    }

    private const string MaLoiNghiepVuDongThoi = DongThoi.MaLoi;

    [Fact]
    public async Task TC_BD_02_chan_khi_bang_da_trinh_hoac_ky_khoa()
    {
        var (host, ky, nv, thuong) = await DungAsync();
        await using var _ = host;
        await BangLuongAsync(host, ky, TrangThaiBangLuong.ChoGMDuyet);
        Assert.Equal(MaLoiLuong.BangLuongDaTrinh, await LoiAsync(() => NhapAsync(host, new(null, ky, nv, thuong, 1m, null, null, null))));

        var kyKhoa = await KyAsync(host, 2026, 10, TrangThaiKyLuong.DaKhoa);
        Assert.Equal(MaLoiLuong.BangLuongDaTrinh, await LoiAsync(() => NhapAsync(host, new(null, kyKhoa, nv, thuong, 1m, null, null, null))));
    }

    [Fact]
    public async Task TC_BD_03_so_tien_va_khoan_khong_nhap_tay()
    {
        var (host, ky, nv, thuong) = await DungAsync();
        await using var _ = host;
        foreach (var st in new[] { 0m, -5m, 1.5m, 1_000_000_001m })
            Assert.Equal(MaLoiLuong.SoTienKhongHopLe, await LoiAsync(() => NhapAsync(host, new(null, ky, nv, thuong, st, null, null, null))));
        var luongTg = await KhoanIdAsync(host, "LUONG_TG");
        Assert.Equal(MaLoiLuong.KhoanKhongNhapTay, await LoiAsync(() => NhapAsync(host, new(null, ky, nv, luongTg, 1m, null, null, null))));
    }

    [Fact]
    public async Task TC_BD_04_truy_thu_can_ky_goc_da_khoa_truoc_ky_nhan()
    {
        var (host, ky, nv, thuong) = await DungAsync();
        await using var _ = host;
        var truyThu = await KhoanIdAsync(host, "TRUY_THU");
        var kyMo = await KyAsync(host, 2026, 11);
        var kyKhoa = await KyAsync(host, 2026, 10, TrangThaiKyLuong.DaKhoa);

        Assert.Equal(MaLoiLuong.ThieuKyGoc, await LoiAsync(() => NhapAsync(host, new(null, ky, nv, truyThu, 100_000m, null, null, null))));
        Assert.Equal(MaLoiLuong.ThieuKyGoc, await LoiAsync(() => NhapAsync(host, new(null, ky, nv, truyThu, 100_000m, kyMo, null, null))));
        Assert.Equal(MaLoiLuong.ThieuKyGoc, await LoiAsync(() => NhapAsync(host, new(null, ky, nv, thuong, 100_000m, kyKhoa, null, null))));

        var x = await NhapAsync(host, new(null, ky, nv, truyThu, 100_000m, kyKhoa, null, null));
        Assert.Equal((kyKhoa, "10/2026"), (x.KyGocId!.Value, x.KyGoc));
    }

    [Fact]
    public async Task TC_BD_05_nhan_vien_vao_sau_ky_va_loc_tim_kiem()
    {
        var (host, ky, nv, thuong) = await DungAsync();
        await using var _ = host;
        var moi = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Trần Mới", n => n.NgayVaoLam = new DateOnly(2027, 1, 5));
        Assert.Equal(MaLoiLuong.NhanVienKhongThuocKy, await LoiAsync(() => NhapAsync(host, new(null, ky, moi.Id, thuong, 1m, null, null, null))));

        await NhapAsync(host, new(null, ky, nv, thuong, 1m, null, null, null));
        var ds = await GoiAsync<IBienDongLuongService, IReadOnlyList<BienDongLuongDto>>(host,
            s => s.DanhSachAsync(ky, new LocBienDong(null, null, null, "nv LƯƠNG")));
        Assert.Single(ds);
        var rong = await GoiAsync<IBienDongLuongService, IReadOnlyList<BienDongLuongDto>>(host,
            s => s.DanhSachAsync(ky, new LocBienDong(null, null, NguonBienDong.ImportExcel, null)));
        Assert.Empty(rong);
    }
}
