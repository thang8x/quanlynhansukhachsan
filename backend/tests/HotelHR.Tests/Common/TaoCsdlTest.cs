using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Tests.Common;

/// <summary>Tạo schema SQLite cho test: <c>EnsureCreated</c> không tạo view nên chạy thêm <see cref="DinhNghiaView"/>.</summary>
public static class TaoCsdlTest
{
    public static async Task TaoAsync(AppDbContext db)
    {
        if (!await db.Database.EnsureCreatedAsync()) return;
        foreach (var sql in DinhNghiaView.TaoTatCa) await db.Database.ExecuteSqlRawAsync(sql);
    }

    public static void Tao(AppDbContext db)
    {
        if (!db.Database.EnsureCreated()) return;
        foreach (var sql in DinhNghiaView.TaoTatCa) db.Database.ExecuteSqlRaw(sql);
    }
}
