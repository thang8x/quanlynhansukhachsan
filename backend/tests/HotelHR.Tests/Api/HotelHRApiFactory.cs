using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Data.Interceptors;
using HotelHR.Tests.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HotelHR.Tests.Api;

/// <summary>Chạy API thật (pipeline HTTP, JWT, GraphQL) trên SQLite in-memory.</summary>
public sealed class HotelHRApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public HotelHRApiFactory()
    {
        _connection.Open();
        using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
        db.Database.EnsureCreated();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:HotelHR", "not-used");
        builder.UseSetting("Jwt:SigningKey", SqliteTestHost.SigningKey);
        builder.UseSetting("Seed:ChayKhiKhoiDong", "true");
        builder.UseSetting("Seed:AdminMatKhau", SqliteTestHost.AdminMatKhau);
        foreach (var (key, value) in TaiKhoanDemo.CauHinh()) builder.UseSetting(key, value);

        builder.ConfigureTestServices(services =>
        {
            // Thay SQL Server bằng SQLite: bỏ cấu hình provider đã đăng ký rồi cấu hình lại.
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.ConfigureDbContext<AppDbContext>((sp, o) => o
                .UseSqlite(_connection)
                .AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>()));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}
