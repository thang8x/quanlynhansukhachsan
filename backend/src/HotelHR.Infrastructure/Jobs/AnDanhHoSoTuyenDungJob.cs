using System.Globalization;
using HotelHR.Application.Services.TuyenDung;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Jobs;

/// <summary>Ẩn danh hóa hồ sơ không tuyển quá hạn lưu (FR-TD-15, BR-26) – hằng ngày lúc <see cref="TuyenDungOptions.GioAnDanh"/>.</summary>
public sealed partial class AnDanhHoSoTuyenDungJob(
    IServiceScopeFactory scopeFactory, IOptions<TuyenDungOptions> options, TimeProvider time,
    ILogger<AnDanhHoSoTuyenDungJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var o = options.Value;
        if (!o.BatAnDanhTuDong) return;
        var tz = TimeZoneInfo.FindSystemTimeZoneById(o.MuiGio);
        var gio = TimeOnly.ParseExact(o.GioAnDanh, "HH:mm", CultureInfo.InvariantCulture);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = time.GetUtcNow();
            try
            {
                await Task.Delay(ApDungQuyetDinhJob.ThoiDiemChayKe(now, tz, gio) - now, time, stoppingToken);
                await using var scope = scopeFactory.CreateAsyncScope();
                var so = await scope.ServiceProvider.GetRequiredService<IAnDanhHoSoTuyenDungService>()
                    .AnDanhDenHanAsync(stoppingToken);
                LogKetQua(logger, so);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
#pragma warning disable CA1031 // job nền không được chết vì một lần lỗi – thử lại ngày sau
            catch (Exception ex)
#pragma warning restore CA1031
            {
                LogLoi(logger, ex);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Job ẩn danh hồ sơ tuyển dụng: {SoHoSo} hồ sơ")]
    private static partial void LogKetQua(ILogger logger, int soHoSo);

    [LoggerMessage(Level = LogLevel.Error, Message = "Job ẩn danh hồ sơ tuyển dụng lỗi")]
    private static partial void LogLoi(ILogger logger, Exception ex);
}
