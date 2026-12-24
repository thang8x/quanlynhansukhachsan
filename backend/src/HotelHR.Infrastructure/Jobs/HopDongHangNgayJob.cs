using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Jobs;

/// <summary>
/// Job HĐ hằng ngày (D2, JOB-KY-407, FR-CB-01): kích hoạt HĐ → kích hoạt phụ lục → chuyển hết hạn (3E). Mỗi HĐ một scope DI và một
/// transaction: HĐ lỗi được log và bỏ qua, lần chạy sau thử lại (idempotent – HĐ đã hiệu lực không còn trong danh sách).
/// </summary>
public sealed partial class HopDongHangNgayJob(
    IServiceScopeFactory scopeFactory, IOptions<HopDongOptions> options, TimeProvider time,
    ILogger<HopDongHangNgayJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var o = options.Value;
        if (!o.BatKichHoatTuDong) return;
        var tz = TimeZoneInfo.FindSystemTimeZoneById(o.MuiGio);
        var gio = TimeOnly.ParseExact(o.GioKichHoatTuDong, "HH:mm", CultureInfo.InvariantCulture);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = time.GetUtcNow();
            try
            {
                await Task.Delay(ApDungQuyetDinhJob.ThoiDiemChayKe(now, tz, gio) - now, time, stoppingToken);
                var kq = await ChayAsync(scopeFactory, stoppingToken);
                LogKetQua(logger, kq.SoThanhCong, kq.SoLoi);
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

    /// <summary>Một lượt kích hoạt (tách ra để test gọi trực tiếp).</summary>
    /// <remarks>HĐ trước, phụ lục sau (02 §9, 3D) – phụ lục của HĐ vừa hiệu lực cùng ngày được kích hoạt trong cùng lượt;
    /// cuối cùng chuyển hết hạn (3E) – HĐ có HĐ kế tiếp vừa kích hoạt đã được bước 1 kết thúc.</remarks>
    public static async Task<KetQuaKichHoatLoDto> ChayAsync(IServiceScopeFactory scopeFactory, CancellationToken ct)
    {
        var hd = await ChayLoAsync<IKyHopDongService>(scopeFactory,
            (s, c) => s.DsDenHanKichHoatAsync(c), (s, id, c) => s.KichHoatTuDongAsync(id, c), ct);
        var pl = await ChayLoAsync<IKyPhuLucService>(scopeFactory,
            (s, c) => s.DsDenHanKichHoatAsync(c), (s, id, c) => s.KichHoatTuDongAsync(id, c), ct);
        var het = await ChayLoAsync<IHetHanHopDongService>(scopeFactory,
            (s, c) => s.DsDenHanHetHanAsync(c), (s, id, c) => s.HetHanTuDongAsync(id, c), ct);
        return new KetQuaKichHoatLoDto(
            hd.SoThanhCong + pl.SoThanhCong + het.SoThanhCong, hd.SoLoi + pl.SoLoi + het.SoLoi);
    }

    private static async Task<KetQuaKichHoatLoDto> ChayLoAsync<TService>(
        IServiceScopeFactory scopeFactory, Func<TService, CancellationToken, Task<IReadOnlyList<int>>> layDs,
        Func<TService, int, CancellationToken, Task> kichHoat, CancellationToken ct) where TService : notnull
    {
        IReadOnlyList<int> ds;
        await using (var scope = scopeFactory.CreateAsyncScope())
            ds = await layDs(scope.ServiceProvider.GetRequiredService<TService>(), ct);

        int ok = 0, loi = 0;
        foreach (var id in ds)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            try
            {
                await kichHoat(scope.ServiceProvider.GetRequiredService<TService>(), id, ct);
                ok++;
            }
            catch (LoiNghiepVuException)
            {
                loi++;
            }
            catch (DbUpdateConcurrencyException)
            {
                loi++; // người dùng vừa sửa cùng bản ghi – chỉ bỏ qua bản ghi này, lượt sau thử lại
            }
        }
        return new KetQuaKichHoatLoDto(ok, loi);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Job hợp đồng hằng ngày: {ThanhCong} thành công, {Loi} lỗi")]
    private static partial void LogKetQua(ILogger logger, int thanhCong, int loi);

    [LoggerMessage(Level = LogLevel.Error, Message = "Job kích hoạt hợp đồng lỗi")]
    private static partial void LogLoi(ILogger logger, Exception ex);
}
