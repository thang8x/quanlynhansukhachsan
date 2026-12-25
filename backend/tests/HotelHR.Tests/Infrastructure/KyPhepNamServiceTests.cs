using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.KyPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4B.5 – kỳ phép năm (TC-KP-01..13): chốt năm, chốt tồn quy đổi tiền, mở lại, sửa hạn tồn.</summary>
public class KyPhepNamServiceTests
{
    private const string Rv = "AAAAAAAAAAA=";
    private static readonly DateOnly Han2026 = new(2027, 3, 31);

    /// <summary>Kỳ 2026 mở; NV dùng 8/12 ngày 2026, dùng tiếp 1 ngày tồn tháng 02/2027; nghỉ bù quy đổi 6h năm 2026.</summary>
    private static async Task<(SqliteTestHost Host, int NvId)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhap(null, (DanhSachQuyen.PhepQuanLy, PhamViDuLieu.ToanKhachSan));
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV");
        await NghiPhepMau.ThemKyPhepAsync(host, 2026);
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.PhepNam, LoaiButToanNghi.CapPhep, 12, new(2026, 1, 1), 2026, Han2026);
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.PhepNam, LoaiButToanNghi.Tru, -8, new(2026, 9, 1), 2026);
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 6, new(2026, 11, 2),
            ngayHetHan: new(2027, 2, 2));
        return (host, nv.Id);
    }

    private static async Task<T> GoiAsync<T>(SqliteTestHost host, Func<IKyPhepNamService, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<IKyPhepNamService>());
    }

    private static async Task<string> LoiAsync<T>(SqliteTestHost host, Func<IKyPhepNamService, Task<T>> f) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(() => GoiAsync(host, f))).Ma;

    [Fact]
    public async Task TC_KP_01_02_chot_nam_kiem_ngay_va_ky_thang_12()
    {
        var (host, nvId) = await TaoAsync();
        await using var _ = host;
        host.DatHomNay(new DateOnly(2026, 12, 31));
        Assert.Equal(MaLoiNghiPhep.KyPhepSaiTrangThai, await LoiAsync(host, s => s.ChotNamAsync(2026, Rv)));

        host.DatHomNay(new DateOnly(2027, 1, 3));
        Assert.Equal(MaLoiNghiPhep.KyDonTuThang12ChuaChot, await LoiAsync(host, s => s.ChotNamAsync(2026, Rv)));

        await NghiPhepMau.ChotKyAsync(host, 2026, 12);
        var ky = await GoiAsync(host, s => s.ChotNamAsync(2026, Rv));
        Assert.Equal((TrangThaiKyPhep.DaChotNam, 1, 4m), (ky.TrangThai, ky.SoNhanVien, ky.TongTonChuyen));
        Assert.Equal(MaLoiNghiPhep.KyPhepSaiTrangThai, await LoiAsync(host, s => s.ChotNamAsync(2026, Rv)));

        await using var scope = host.CreateScope();
        var anh = await scope.ServiceProvider.GetRequiredService<AppDbContext>().KyPhepNamNhanVien.SingleAsync();
        Assert.Equal((nvId, 12m, 12m, 8m, 4m, 6m), (anh.NhanVienId, anh.DinhMuc, anh.DaCap, anh.DaDung, anh.TonChuyen, anh.GioBuQuyDoi));
    }

    private static async Task<(SqliteTestHost Host, int NvId, int KyLuongId)> DaChotNamAsync()
    {
        var (host, nvId) = await TaoAsync();
        await NghiPhepMau.ChotKyAsync(host, 2026, 12);
        host.DatHomNay(new DateOnly(2027, 1, 3));
        await GoiAsync(host, s => s.ChotNamAsync(2026, Rv));
        // Dùng 1 ngày tồn trong tháng 02/2027 (phân bổ ghi hạn tồn).
        await NghiPhepMau.ThemButToanAsync(host, nvId, LoaiQuyNghi.PhepNam, LoaiButToanNghi.Tru, -1, new(2027, 2, 10), 2026, Han2026);
        var kl = await NghiPhepMau.ThemKyLuongAsync(host, 2027, 4, TrangThaiKyLuong.Mo);
        return (host, nvId, kl.Id);
    }

    [Fact]
    public async Task TC_KP_04_05_chot_ton_quy_doi_phan_con_lai()
    {
        var (host, nvId, klId) = await DaChotNamAsync();
        await using var _ = host;
        host.DatHomNay(new DateOnly(2027, 3, 31));
        Assert.Equal(MaLoiNghiPhep.KyPhepSaiTrangThai, await LoiAsync(host, s => s.ChotTonAsync(2026, Rv, klId)));

        host.DatHomNay(new DateOnly(2027, 4, 1));
        var xt = await GoiAsync(host, s => s.XemTruocAsync(new BoLocChotKyPhep(2026, BuocChotKyPhep.ChotTon, null, null, null)));
        var dong = Assert.Single(xt.Dong);
        Assert.Equal((4m, 1m, 3m), (dong.TonChuyen, dong.TonDaDung!.Value, dong.TonQuyDoiTien!.Value));

        var khoa = await NghiPhepMau.ThemKyLuongAsync(host, 2027, 3, TrangThaiKyLuong.DaChotCong);
        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot, await LoiAsync(host, s => s.ChotTonAsync(2026, Rv, khoa.Id)));

        var ky = await GoiAsync(host, s => s.ChotTonAsync(2026, Rv, klId));
        Assert.Equal((TrangThaiKyPhep.DaChotTon, 3m, 4), (ky.TrangThai, ky.TongQuyDoiTien, ky.KyLuongQuyDoi!.Thang));

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var qdt = await db.SoDuNghi.SingleAsync(x => x.LoaiButToan == LoaiButToanNghi.QuyDoiTienPhepTon);
        Assert.Equal((nvId, -3m, "QDT:2026"), (qdt.NhanVienId, qdt.SoLuong, qdt.MaNguon));
        Assert.Equal(0m, await db.SoDuNghi.Where(x => x.NhanVienId == nvId && x.NamPhep == 2026).SumAsync(x => x.SoLuong));
    }

    [Fact]
    public async Task TC_KP_07_08_mo_lai_dao_but_toan_va_chot_lai()
    {
        var (host, nvId, klId) = await DaChotNamAsync();
        await using var _ = host;
        host.DatHomNay(new DateOnly(2027, 4, 2));
        await GoiAsync(host, s => s.ChotTonAsync(2026, Rv, klId));

        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, await LoiAsync(host, s => s.MoLaiAsync(2026, Rv, "  ")));
        var ky = await GoiAsync(host, s => s.MoLaiAsync(2026, Rv, "Sai kỳ lương"));
        Assert.Equal((TrangThaiKyPhep.DaChotNam, (KyLuongTomTatDto?)null), (ky.TrangThai, ky.KyLuongQuyDoi));

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Equal(3m, await db.SoDuNghi.Where(x => x.NhanVienId == nvId && x.NamPhep == 2026).SumAsync(x => x.SoLuong));
            Assert.Equal(1, await db.AuditLog.CountAsync(a => a.TenBang == "KyPhepNam" && a.GiaTriMoi!.Contains("MoLaiKyPhep")));
        }

        var lai = await GoiAsync(host, s => s.ChotTonAsync(2026, Rv, klId));
        Assert.Equal(3m, lai.TongQuyDoiTien);

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.KyLuong.Where(k => k.Id == klId).ExecuteUpdateAsync(u => u.SetProperty(k => k.TrangThai, TrangThaiKyLuong.DaKhoa));
        }
        Assert.Equal(MaLoiNghiPhep.KyLuongQuyDoiDaKhoa, await LoiAsync(host, s => s.MoLaiAsync(2026, Rv, "Muộn")));
    }

    [Fact]
    public async Task TC_KP_10_sua_han_ton_cap_nhat_but_toan_va_chan_khi_da_chot_ton()
    {
        var (host, nvId) = await TaoAsync();
        await using var _ = host;
        Assert.Equal(KiemTra.MaLoi, await LoiAsync(host, s => s.CapNhatHanTonAsync(2026, Rv, new DateOnly(2026, 12, 31))));

        var ky = await GoiAsync(host, s => s.CapNhatHanTonAsync(2026, Rv, new DateOnly(2027, 6, 30)));
        Assert.Equal(new DateOnly(2027, 6, 30), ky.HanTon);
        await using var scope = host.CreateScope();
        var cap = await scope.ServiceProvider.GetRequiredService<AppDbContext>().SoDuNghi
            .SingleAsync(x => x.NhanVienId == nvId && x.LoaiButToan == LoaiButToanNghi.CapPhep);
        Assert.Equal(new DateOnly(2027, 6, 30), cap.NgayHetHan);
    }

    [Fact]
    public async Task Danh_sach_va_xuat_xem_truoc()
    {
        var (host, _) = await TaoAsync();
        await using var _h = host;
        host.CurrentUser.Id = 5;
        var ds = await GoiAsync(host, s => s.DanhSachAsync());
        Assert.Equal(2026, Assert.Single(ds).Nam);

        await NghiPhepMau.ThemKyLuongAsync(host, 2027, 4, TrangThaiKyLuong.Mo);
        await NghiPhepMau.ThemKyLuongAsync(host, 2027, 3, TrangThaiKyLuong.DaChotCong);
        Assert.Equal([4], (await GoiAsync(host, s => s.DanhSachKyLuongMoAsync())).Select(k => k.Thang));

        var tep = await GoiAsync(host, s => s.XuatXemTruocAsync(2026, BuocChotKyPhep.ChotNam));
        Assert.Equal("ky-phep-2026-chot-nam.xlsx", tep.TenFile);
    }
}
