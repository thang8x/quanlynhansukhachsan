using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Api.Hosting;

/// <summary>
/// Chạy <see cref="DbInitializer"/> khi ứng dụng khởi động nếu bật <c>Seed:ChayKhiKhoiDong</c>; dữ liệu mẫu
/// (<c>Seed:DuLieuMau</c>) không bao giờ chạy ở Production. <c>Seed:TuDongMigrate</c> (chỉ môi trường E2E) áp dụng
/// migration trước khi seed – DB E2E tạo mới mỗi lần chạy, không qua <c>dotnet ef</c>.
/// </summary>
public sealed class SeedHostedService(IServiceScopeFactory scopeFactory, IConfiguration configuration, IHostEnvironment env)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>("Seed:ChayKhiKhoiDong")) return;
        await using var scope = scopeFactory.CreateAsyncScope();
        if (configuration.GetValue<bool>("Seed:TuDongMigrate") && !env.IsProduction())
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync(choPhepDuLieuMau: !env.IsProduction());
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
