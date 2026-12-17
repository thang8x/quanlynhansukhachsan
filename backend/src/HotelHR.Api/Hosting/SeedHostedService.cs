using HotelHR.Infrastructure.Data;

namespace HotelHR.Api.Hosting;

/// <summary>Chạy <see cref="DbInitializer"/> khi ứng dụng khởi động nếu bật <c>Seed:ChayKhiKhoiDong</c>.</summary>
public sealed class SeedHostedService(IServiceScopeFactory scopeFactory, IConfiguration configuration) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>("Seed:ChayKhiKhoiDong")) return;
        await using var scope = scopeFactory.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
