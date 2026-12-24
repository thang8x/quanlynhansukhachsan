using System.Diagnostics;
using HotelHR.Application.Common.VanBan;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.VanBan;

/// <summary>Chuyển .docx → PDF bằng LibreOffice headless trong thư mục tạm riêng; lỗi / quá giờ ⇒ null (D5).</summary>
public sealed partial class BoChuyenPdfLibreOffice(IOptions<InVanBanOptions> options, ILogger<BoChuyenPdfLibreOffice> logger)
    : IBoChuyenPdf
{
    public bool CoCauHinh => !string.IsNullOrWhiteSpace(options.Value.BoChuyenPdf);

    public async Task<byte[]?> ChuyenAsync(byte[] docx, CancellationToken ct = default)
    {
        if (!CoCauHinh) return null;
        var thuMuc = Directory.CreateTempSubdirectory("hotelhr-pdf-");
        try
        {
            var vao = Path.Combine(thuMuc.FullName, "van-ban.docx");
            await File.WriteAllBytesAsync(vao, docx, ct);
            var psi = new ProcessStartInfo(options.Value.BoChuyenPdf!)
            {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true,
            };
            foreach (var a in new[] { "--headless", "--convert-to", "pdf", "--outdir", thuMuc.FullName, vao })
                psi.ArgumentList.Add(a);

            using var p = Process.Start(psi);
            if (p is null) return null;
            using var cho = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cho.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, options.Value.ThoiGianChoGiay)));
            try
            {
                await p.WaitForExitAsync(cho.Token);
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                p.Kill(entireProcessTree: true);
                LogQuaGio(logger);
                return null;
            }
            var ra = Path.ChangeExtension(vao, ".pdf");
            return p.ExitCode == 0 && File.Exists(ra) ? await File.ReadAllBytesAsync(ra, ct) : null;
        }
#pragma warning disable CA1031 // lỗi chuyển PDF không được làm hỏng lần in – trả .docx + cảnh báo
        catch (Exception ex) when (ex is not OperationCanceledException)
#pragma warning restore CA1031
        {
            LogLoi(logger, ex);
            return null;
        }
        finally
        {
            try { thuMuc.Delete(true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Chuyển PDF quá thời gian chờ")]
    private static partial void LogQuaGio(ILogger logger);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Chuyển PDF lỗi")]
    private static partial void LogLoi(ILogger logger, Exception ex);
}
