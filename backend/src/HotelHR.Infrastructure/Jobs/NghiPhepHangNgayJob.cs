using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Application.Services.NghiPhep.NghiBu;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Jobs;

/// <summary>Kết quả một lượt job nghỉ phép: số NV được cấp mới, số kỳ phép quá hạn tồn chưa chốt (W7010).</summary>
public sealed record KetQuaNghiPhepHangNgay(int SoNhanVienDuocCap, int SoKyTonQuaHan, int SoButToanLe = 0, int SoButToanHetHan = 0);

/// <summary>
/// Job nghỉ phép hằng ngày (module-4/02 §9, đợt 4B: bước 1–4). Bước 1–3 cấp phép năm trước (tích lũy tháng 12, làm tròn)
/// và năm nay – mỗi NV một giao dịch, khóa nguồn chống trùng nên chạy bù / chạy lại an toàn. Bước 4 (v0.13) không hủy tồn:
/// chỉ đếm kỳ quá hạn tồn chưa chốt để log; W7010 hiển thị trên Dashboard tính khi đọc (sai lệch S4B-01).
/// Bước 5–6 (đợt 4E): cộng nghỉ bù lễ theo luật trùng ngày nghỉ tuần NV Xoay ca; chuyển tiền nghỉ bù hết hạn.
/// </summary>
public sealed partial class NghiPhepHangNgayJob(
    IServiceScopeFactory scopeFactory, IOptions<NghiPhepOptions> options, TimeProvider time,
    ILogger<NghiPhepHangNgayJob> logger) : BackgroundService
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
                LogKetQua(logger, kq.SoNhanVienDuocCap, kq.SoKyTonQuaHan, kq.SoButToanLe, kq.SoButToanHetHan);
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
    public static async Task<KetQuaNghiPhepHangNgay> ChayAsync(IServiceScopeFactory scopeFactory, CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var homNay = sp.GetRequiredService<TimeProvider>().HomNay();
        var capPhep = sp.GetRequiredService<ICapPhepService>();

        // Bước 1–3: năm trước (TL tháng 12 + TRON chỉ đến hạn sau 31/12) rồi năm nay.
        var truoc = await capPhep.CapPhepAsync(homNay.Year - 1, ct: ct);
        var nay = await capPhep.CapPhepAsync(homNay.Year, ct: ct);

        // Bước 4: không hủy phép tồn – chỉ đếm kỳ quá hạn chưa chốt tồn.
        var db = sp.GetRequiredService<AppDbContext>();
        var quaHan = await db.KyPhepNam.AsNoTracking()
            .CountAsync(k => k.HanTon < homNay && k.TrangThai != TrangThaiKyPhep.DaChotTon, ct);

        // Bước 5–6: nghỉ bù (khóa LE:{ngày} / HH:{id} ⇒ chạy bù an toàn).
        var nghiBu = sp.GetRequiredService<INghiBuService>();
        var le = await nghiBu.CongLeTrungNghiTuanAsync(homNay, ct);
        var hetHan = await nghiBu.ChuyenTienHetHanAsync(homNay, ct);
        return new KetQuaNghiPhepHangNgay(truoc.SoNhanVienDuocCap + nay.SoNhanVienDuocCap, quaHan, le, hetHan);
    }

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Job nghỉ phép hằng ngày: {DuocCap} NV được cấp phép, {QuaHan} kỳ phép quá hạn tồn chưa chốt (W7010), {Le} bút toán nghỉ bù lễ, {HetHan} bút toán hết hạn")]
    private static partial void LogKetQua(ILogger logger, int duocCap, int quaHan, int le, int hetHan);

    [LoggerMessage(Level = LogLevel.Error, Message = "Job nghỉ phép hằng ngày lỗi")]
    private static partial void LogLoi(ILogger logger, Exception ex);
}
