using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Jobs;

/// <summary>Kết quả một lượt job ca &amp; chấm công: số dòng lịch hành chính đã sinh.</summary>
public sealed record KetQuaCaChamCongHangNgay(int SoDongLichHanhChinh);

/// <summary>
/// Job ca &amp; chấm công hằng ngày (module-5/02 §10). Đợt 5B: bước 1 – đến ngày <c>LICH_HC_NGAY_SINH</c> (hoặc sau đó trong
/// tháng, chạy bù) sinh lịch hành chính tháng sau cho NV nhóm BO; không ghi đè dòng đã có nên chạy lại an toàn.
/// Bước 2 (tính lại ngày công) ở 5C, bước 3 (nhắc hạn xác nhận) ở 5D.
/// </summary>
public sealed partial class CaChamCongHangNgayJob(
    IServiceScopeFactory scopeFactory, IOptions<CaChamCongOptions> options, TimeProvider time,
    ILogger<CaChamCongHangNgayJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var o = options.Value;
        if (!o.BatJobTuDong) return;
        var tz = TimeZoneInfo.FindSystemTimeZoneById(o.MuiGio);
        var gio = TimeOnly.ParseExact(o.GioChayJob, "HH:mm", CultureInfo.InvariantCulture);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = time.GetUtcNow();
            try
            {
                await Task.Delay(ApDungQuyetDinhJob.ThoiDiemChayKe(now, tz, gio) - now, time, stoppingToken);
                var kq = await ChayAsync(scopeFactory, stoppingToken);
                LogKetQua(logger, kq.SoDongLichHanhChinh);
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

    /// <summary>Một lượt (tách ra để test gọi trực tiếp).</summary>
    public static async Task<KetQuaCaChamCongHangNgay> ChayAsync(IServiceScopeFactory scopeFactory, CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var homNay = sp.GetRequiredService<TimeProvider>().HomNay();
        var ngaySinh = await sp.GetRequiredService<IThamSoService>().LaySoNguyenAsync(MaThamSo.LichHcNgaySinh, ct: ct);

        var soDong = 0;
        if (homNay.Day >= ngaySinh)
        {
            var dauThangSau = new DateOnly(homNay.Year, homNay.Month, 1).AddMonths(1);
            soDong = await sp.GetRequiredService<ILichHanhChinhService>()
                .SinhChoJobAsync(dauThangSau, dauThangSau.AddMonths(1).AddDays(-1), ct);
        }
        return new KetQuaCaChamCongHangNgay(soDong);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Job ca & chấm công hằng ngày: {SoDong} dòng lịch hành chính đã sinh")]
    private static partial void LogKetQua(ILogger logger, int soDong);

    [LoggerMessage(Level = LogLevel.Error, Message = "Job ca & chấm công hằng ngày lỗi")]
    private static partial void LogLoi(ILogger logger, Exception ex);
}
