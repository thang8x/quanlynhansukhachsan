using System.Text.RegularExpressions;
using HotelHR.Application.Common.Tep;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.LuuTru;

public sealed class LuuTruTepOptions
{
    public const string Section = "LuuTruTep";

    /// <summary>Thư mục gốc lưu tệp (tuyệt đối, hoặc tương đối so với thư mục chạy ứng dụng).</summary>
    public string ThuMucGoc { get; set; } = "App_Data/tep";
}

/// <summary>Lưu tệp trên đĩa cục bộ. Tên lưu là GUID; mọi đường dẫn được kiểm tra nằm trong thư mục gốc.</summary>
public sealed partial class LuuTruTepCucBo(IOptions<LuuTruTepOptions> options, TimeProvider time) : ILuuTruTep
{
    private readonly string _goc = Path.GetFullPath(options.Value.ThuMucGoc);

    [GeneratedRegex("^[a-z0-9-]{1,50}$")]
    private static partial Regex ThuMucHopLe();

    [GeneratedRegex("^[a-z0-9]{1,10}$")]
    private static partial Regex DuoiHopLe();

    public async Task<string> LuuAsync(string thuMuc, string tenFileGoc, Stream noiDung, CancellationToken ct = default)
    {
        if (!ThuMucHopLe().IsMatch(thuMuc))
            throw new ArgumentException($"Tên thư mục lưu tệp không hợp lệ: '{thuMuc}'.", nameof(thuMuc));

        var duoi = Path.GetExtension(tenFileGoc).TrimStart('.').ToLowerInvariant();
        var bay = time.GetUtcNow();
        var tenLuu = DuoiHopLe().IsMatch(duoi) ? $"{Guid.NewGuid():N}.{duoi}" : Guid.NewGuid().ToString("N");
        var duongDan = $"{thuMuc}/{bay:yyyy}/{bay:MM}/{tenLuu}";

        var duongDanDayDu = DuongDanTrongGoc(duongDan);
        Directory.CreateDirectory(Path.GetDirectoryName(duongDanDayDu)!);
        await using var tep = new FileStream(duongDanDayDu, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await noiDung.CopyToAsync(tep, ct);
        return duongDan;
    }

    public Task<Stream?> MoDocAsync(string duongDan, CancellationToken ct = default)
    {
        var duongDanDayDu = DuongDanTrongGoc(duongDan);
        Stream? kq = File.Exists(duongDanDayDu)
            ? new FileStream(duongDanDayDu, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true)
            : null;
        return Task.FromResult(kq);
    }

    public Task XoaAsync(string duongDan, CancellationToken ct = default)
    {
        var duongDanDayDu = DuongDanTrongGoc(duongDan);
        if (File.Exists(duongDanDayDu)) File.Delete(duongDanDayDu);
        return Task.CompletedTask;
    }

    /// <summary>Chặn path traversal: đường dẫn sau chuẩn hóa phải nằm trong thư mục gốc.</summary>
    private string DuongDanTrongGoc(string duongDan)
    {
        var dayDu = Path.GetFullPath(Path.Combine(_goc, duongDan));
        var gocCoDauPhan = _goc.EndsWith(Path.DirectorySeparatorChar) ? _goc : _goc + Path.DirectorySeparatorChar;
        if (!dayDu.StartsWith(gocCoDauPhan, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Đường dẫn tệp nằm ngoài thư mục lưu trữ.");
        return dayDu;
    }
}
