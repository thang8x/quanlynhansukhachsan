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

    /// <summary>Thư mục tệp tải lên riêng cho mỗi factory – xóa khi dispose.</summary>
    public string ThuMucTep { get; } = Path.Combine(Path.GetTempPath(), "hotelhr-test-tep", Guid.NewGuid().ToString("N"));

    public HotelHRApiFactory()
    {
        _connection.Open();
        using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
        TaoCsdlTest.Tao(db);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:HotelHR", "not-used");
        builder.UseSetting("Jwt:SigningKey", SqliteTestHost.SigningKey);
        builder.UseSetting("Seed:ChayKhiKhoiDong", "true");
        builder.UseSetting("Seed:AdminMatKhau", SqliteTestHost.AdminMatKhau);
        builder.UseSetting("LuuTruTep:ThuMucGoc", ThuMucTep);
        builder.UseSetting("QuyetDinh:BatApDungTuDong", "false"); // test gọi thẳng service áp dụng đến hạn
        builder.UseSetting("HopDong:BatKichHoatTuDong", "false"); // test gọi thẳng service kích hoạt
        builder.UseSetting("CaChamCong:BatJobTuDong", "false"); // test gọi thẳng CaChamCongHangNgayJob.ChayAsync
        builder.UseSetting("TuyenDung:BatAnDanhTuDong", "false"); // test gọi thẳng service ẩn danh đến hạn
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
        if (!disposing) return;
        _connection.Dispose();
        if (Directory.Exists(ThuMucTep)) Directory.Delete(ThuMucTep, recursive: true);
    }
}
