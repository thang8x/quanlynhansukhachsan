using HotelHR.Application;
using HotelHR.Application.Common;
using HotelHR.Infrastructure;
using HotelHR.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Service provider tầng Infrastructure trên SQLite in-memory (mỗi instance một DB riêng).</summary>
public sealed class SqliteTestHost : IAsyncDisposable
{
    public const string AdminMatKhau = "Admin@12345";
    public const string SigningKey = "test-signing-key-0123456789-abcdefghijklmnop";

    private readonly SqliteConnection _connection;

    /// <summary>Thư mục tệp tải lên riêng cho mỗi host – xóa khi dispose.</summary>
    public string ThuMucTep { get; } = Path.Combine(Path.GetTempPath(), "hotelhr-test-tep", Guid.NewGuid().ToString("N"));
    public ServiceProvider Services { get; }
    public FakeCurrentUser CurrentUser { get; } = new();
    public FakeTimeProvider Time { get; } = new(new DateTimeOffset(2026, 12, 17, 8, 0, 0, TimeSpan.Zero));

    private SqliteTestHost(IDictionary<string, string?>? cauHinhThem)
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:SigningKey"] = SigningKey,
            ["Seed:AdminMatKhau"] = AdminMatKhau,
            ["LuuTruTep:ThuMucGoc"] = ThuMucTep,
        }).AddInMemoryCollection(cauHinhThem ?? new Dictionary<string, string?>()).Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<TimeProvider>(Time);
        services.AddSingleton<ICurrentUser>(CurrentUser);
        services.AddSingleton<IThongTinYeuCau, FakeThongTinYeuCau>();
        services.AddApplication();
        services.AddInfrastructure(config, o => o.UseSqlite(_connection));
        Services = services.BuildServiceProvider(validateScopes: true);
    }

    public static async Task<SqliteTestHost> CreateAsync(bool seed = true, IDictionary<string, string?>? cauHinhThem = null)
    {
        var host = new SqliteTestHost(cauHinhThem);
        await using var scope = host.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
        if (seed) await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync();
        return host;
    }

    public AsyncServiceScope CreateScope() => Services.CreateAsyncScope();

    public async ValueTask DisposeAsync()
    {
        await Services.DisposeAsync();
        await _connection.DisposeAsync();
        if (Directory.Exists(ThuMucTep)) Directory.Delete(ThuMucTep, recursive: true);
    }
}
