using HotelHR.Application.Services.BangCongThang;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu bảng công (5D): xác nhận sẵn mọi bộ phận có NV làm việc trong kỳ (điều kiện 4 của chốt hợp nhất).</summary>
public static class BangCongMau
{
    public static async Task XacNhanTatCaAsync(SqliteTestHost host, int nam, int thang)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var ky = await scope.ServiceProvider.GetRequiredService<KyLuongBangCong>().LayHoacTaoAsync(nam, thang, default);
        if (ky.TrangThai != TrangThaiKyLuong.Mo) return;
        var nguoi = await db.Users.Select(u => u.Id).FirstAsync();
        var daXn = await db.XacNhanBangCongBoPhan.Where(x => x.KyLuongId == ky.Id).Select(x => x.BoPhanId).ToListAsync();
        var bp = await db.NhanVien.Where(n => n.NgayVaoLam <= ky.DenNgay && (n.NgayNghiViec == null || n.NgayNghiViec >= ky.TuNgay))
            .Select(n => n.BoPhanId).Distinct().ToListAsync();
        foreach (var id in bp.Except(daXn))
            db.XacNhanBangCongBoPhan.Add(new XacNhanBangCongBoPhan
            {
                KyLuongId = ky.Id, BoPhanId = id, NguoiXacNhanId = nguoi, ThoiDiem = DateTime.UtcNow,
            });
        await db.SaveChangesAsync();
    }
}
