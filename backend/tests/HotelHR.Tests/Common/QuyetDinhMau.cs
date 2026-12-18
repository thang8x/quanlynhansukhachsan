using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dựng QĐ trong test (2D): host SQLite, HR + GM quyền toàn KS, hôm nay = 2026-12-17.</summary>
public static class QuyetDinhMau
{
    public static readonly DateOnly HomNay = new(2026, 12, 17);

    public static async Task<SqliteTestHost> TaoHostAsync(bool coTaiKhoanDemo = false)
    {
        var host = await SqliteTestHost.CreateAsync(cauHinhThem: coTaiKhoanDemo ? TaiKhoanDemo.CauHinh() : null);
        host.CurrentUser.DangNhap(null,
            (DanhSachQuyen.QuyetDinhXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.QuyetDinhQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.QuyetDinhKy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan));
        return host;
    }

    public static async Task<T> DungAsync<T, TService>(SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    public static Task<T> QdAsync<T>(SqliteTestHost host, Func<IQuyetDinhService, Task<T>> thaoTac) =>
        DungAsync(host, thaoTac);

    public static Task<T> ApDungAsync<T>(SqliteTestHost host, Func<IApDungQuyetDinhService, Task<T>> thaoTac) =>
        DungAsync(host, thaoTac);

    public static async Task<string> MaLoiAsync(SqliteTestHost host, Func<IServiceProvider, Task> thaoTac)
    {
        await using var scope = host.CreateScope();
        var ex = await Assert.ThrowsAsync<HotelHR.Application.Common.LoiNghiepVuException>(
            () => thaoTac(scope.ServiceProvider));
        return ex.Ma;
    }

    public static async Task<int> IdAsync(SqliteTestHost host, string bang, string ma)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return bang switch
        {
            "BoPhan" => await db.BoPhan.Where(b => b.Ma == ma).Select(b => b.Id).SingleAsync(),
            "ChucDanh" => await db.ChucDanh.Where(c => c.Ma == ma).Select(c => c.Id).SingleAsync(),
            "ChucVu" => await db.ChucVu.Where(c => c.Ma == ma).Select(c => c.Id).SingleAsync(),
            "LyDoNghiViec" => await db.DanhMuc.Where(d => d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.LyDoNghiViec)
                .Select(d => d.Id).FirstAsync(),
            _ => throw new ArgumentOutOfRangeException(nameof(bang)),
        };
    }

    public static ThongTinQuyetDinhLenh ThongTin(
        DateOnly? ngayHieuLuc = null, string? so = null, string? noiDung = null, int? boPhanMoiId = null,
        int? chucDanhMoiId = null, int? chucVuId = null, int? boPhanChucVuId = null, bool laKiemNhiem = false,
        int? lyDoNghiViecId = null, decimal? soTien = null) =>
        new(ngayHieuLuc ?? HomNay, null, so, noiDung, boPhanMoiId, chucDanhMoiId, null, null, chucVuId, boPhanChucVuId,
            laKiemNhiem, lyDoNghiViecId, soTien);

    /// <summary>Lập + ký (số QĐ tự đặt duy nhất) – trả QĐ đã ký.</summary>
    public static async Task<QuyetDinhDto> LapVaKyAsync(
        SqliteTestHost host, LoaiQuyetDinh loai, int nhanVienId, ThongTinQuyetDinhLenh thongTin)
    {
        var qd = await QdAsync(host, s => s.TaoAsync(new TaoQuyetDinhLenh(loai, nhanVienId, thongTin)));
        return await KyAsync(host, qd);
    }

    private static int _so;

    public static Task<QuyetDinhDto> KyAsync(SqliteTestHost host, QuyetDinhDto qd) =>
        QdAsync(host, s => s.KyAsync(new KyQuyetDinhLenh(
            qd.Id, $"{Interlocked.Increment(ref _so)}/2026/QĐ-T", HomNay, "Nguyễn Tổng", "Tổng quản lý", RV(qd))));

    public static string RV(QuyetDinhDto qd) => Convert.ToBase64String(qd.RowVersionGoc);
}
