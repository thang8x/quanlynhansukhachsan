using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu Module 4: ngày lễ, kỳ đã chốt, khai báo ngày nghỉ tuần (ghi thẳng DB test).</summary>
public static class NghiPhepMau
{
    public static Task ThemNgayLeAsync(SqliteTestHost host, DateOnly ngay, LoaiNgayLe loai = LoaiNgayLe.TheoLuat,
        string ten = "Ngày lễ thử") =>
        GhiAsync(host, db => db.NgayLe.Add(new NgayLe { Ngay = ngay, Ten = ten, Loai = loai }));

    /// <summary>Kỳ tháng <paramref name="thang"/> ở trạng thái đã chốt công.</summary>
    public static Task ChotKyAsync(SqliteTestHost host, int nam, int thang) =>
        GhiAsync(host, db => db.KyLuong.Add(new KyLuong
        {
            Nam = nam, Thang = thang, TuNgay = new DateOnly(nam, thang, 1),
            DenNgay = new DateOnly(nam, thang, DateTime.DaysInMonth(nam, thang)), TrangThai = TrangThaiKyLuong.DaChotCong,
        }));

    public static Task KhaiBaoAsync(SqliteTestHost host, int nhanVienId, DateOnly ngay, bool laNgayNghi) =>
        GhiAsync(host, db => db.NgayNghiTuanKhaiBao.Add(new NgayNghiTuanKhaiBao
        {
            NhanVienId = nhanVienId, Ngay = ngay, LaNgayNghi = laNgayNghi,
        }));

    private static async Task GhiAsync(SqliteTestHost host, Action<AppDbContext> thaoTac)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        thaoTac(db);
        await db.SaveChangesAsync();
    }
}
