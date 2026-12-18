using System.Globalization;
using HotelHR.Application.Services.QuyetDinh;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Jobs;

/// <summary>
/// Áp dụng tự động QĐ đã ký đến ngày hiệu lực (FR-QD-04, 02 §7.2) – chạy hằng ngày lúc
/// <see cref="QuyetDinhOptions.GioApDungTuDong"/> theo <see cref="QuyetDinhOptions.MuiGio"/>.
/// Lỗi từng QĐ do service ghi nhận và bỏ qua; lỗi cả lô chỉ log, lần sau chạy lại.
/// </summary>
public sealed partial class ApDungQuyetDinhJob(
    IServiceScopeFactory scopeFactory, IOptions<QuyetDinhOptions> options, TimeProvider time,
    ILogger<ApDungQuyetDinhJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var o = options.Value;
        if (!o.BatApDungTuDong) return;
        var tz = TimeZoneInfo.FindSystemTimeZoneById(o.MuiGio);
        var gio = TimeOnly.ParseExact(o.GioApDungTuDong, "HH:mm", CultureInfo.InvariantCulture);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = time.GetUtcNow();
            var cho = ThoiDiemChayKe(now, tz, gio) - now;
            try
            {
                await Task.Delay(cho, time, stoppingToken);
                await using var scope = scopeFactory.CreateAsyncScope();
                var kq = await scope.ServiceProvider.GetRequiredService<IApDungQuyetDinhService>()
                    .ApDungDenHanAsync(stoppingToken);
                LogKetQua(logger, kq.SoThanhCong, kq.SoLoi);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
#pragma warning disable CA1031 // job nền không được chết vì một lần lỗi (vd. mất kết nối DB) – thử lại ngày sau
            catch (Exception ex)
#pragma warning restore CA1031
            {
                LogLoi(logger, ex);
            }
        }
    }

    /// <summary>Lần chạy kế tiếp (UTC) sau <paramref name="now"/>: hôm nay nếu chưa tới giờ, ngược lại ngày mai.</summary>
    public static DateTimeOffset ThoiDiemChayKe(DateTimeOffset now, TimeZoneInfo tz, TimeOnly gio)
    {
        var diaPhuong = TimeZoneInfo.ConvertTime(now, tz);
        var ngay = DateOnly.FromDateTime(diaPhuong.DateTime);
        var ke = ngay.ToDateTime(gio);
        if (ke <= diaPhuong.DateTime) ke = ke.AddDays(1);
        return new DateTimeOffset(ke, tz.GetUtcOffset(ke));
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Job áp dụng quyết định: {ThanhCong} thành công, {Loi} lỗi")]
    private static partial void LogKetQua(ILogger logger, int thanhCong, int loi);

    [LoggerMessage(Level = LogLevel.Error, Message = "Job áp dụng quyết định lỗi")]
    private static partial void LogLoi(ILogger logger, Exception ex);
}
