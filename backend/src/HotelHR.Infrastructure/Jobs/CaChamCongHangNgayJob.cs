using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.BangCongThang;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Domain.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Jobs;

/// <summary>Kết quả một lượt job ca &amp; chấm công: số dòng lịch hành chính đã sinh, số ngày công đã tính lại.</summary>
public sealed record KetQuaCaChamCongHangNgay(int SoDongLichHanhChinh, int SoNgayCong = 0);

/// <summary>
/// Job ca &amp; chấm công hằng ngày (module-5/02 §10). Đợt 5B: bước 1 – đến ngày <c>LICH_HC_NGAY_SINH</c> (hoặc sau đó trong
/// tháng, chạy bù) sinh lịch hành chính tháng sau cho NV nhóm BO; không ghi đè dòng đã có nên chạy lại an toàn.
/// Đợt 5C: bước 2 – tính lại ngày công [hôm qua − 7, hôm qua] (bỏ qua kỳ đã chốt; ghi đè kết quả nên chạy lại an toàn).
/// Đợt 5D: bước 3 – bảo đảm có <c>KyLuong</c> tháng trước kèm hạn xác nhận công để hàng chờ "Bảng công" nhắc TBP / HR.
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
                LogKetQua(logger, kq.SoDongLichHanhChinh, kq.SoNgayCong);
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

    /// <summary>Bước 2 tính lại 7 ngày trước hôm qua (02 §10).</summary>
    public const int SoNgayTinhLai = 7;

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
        var homQua = homNay.AddDays(-1);
        var tinh = await sp.GetRequiredService<INgayCongService>().TinhLaiAsync(null, homQua.AddDays(-SoNgayTinhLai), homQua, ct);
        var thangTruoc = new DateOnly(homNay.Year, homNay.Month, 1).AddMonths(-1);
        await sp.GetRequiredService<KyLuongBangCong>().LayHoacTaoAsync(thangTruoc.Year, thangTruoc.Month, ct);
        return new KetQuaCaChamCongHangNgay(soDong, tinh.SoNgayCong);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Job ca & chấm công hằng ngày: {SoDong} dòng lịch hành chính đã sinh, {SoNgayCong} ngày công đã tính")]
    private static partial void LogKetQua(ILogger logger, int soDong, int soNgayCong);

    [LoggerMessage(Level = LogLevel.Error, Message = "Job ca & chấm công hằng ngày lỗi")]
    private static partial void LogLoi(ILogger logger, Exception ex);
}
