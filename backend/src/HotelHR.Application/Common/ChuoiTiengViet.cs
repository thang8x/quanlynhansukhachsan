using System.Globalization;
using System.Text;

namespace HotelHR.Application.Common;

/// <summary>Xử lý chuỗi tiếng Việt – phục vụ tìm kiếm không dấu (D8).</summary>
public static class ChuoiTiengViet
{
    /// <summary>Bỏ dấu, giữ nguyên hoa/thường: "Nguyễn Đức Ánh" → "Nguyen Duc Anh".</summary>
    public static string BoDau(string? chuoi)
    {
        if (string.IsNullOrEmpty(chuoi)) return string.Empty;

        var tach = chuoi.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(tach.Length);
        foreach (var c in tach)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(c switch { 'đ' => 'd', 'Đ' => 'D', _ => c });
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Khóa tìm kiếm: bỏ dấu, chữ thường, gộp khoảng trắng – "  Lê  Thị Hà " → "le thi ha".</summary>
    public static string TaoKhoaTimKiem(string? chuoi) =>
        string.Join(' ', BoDau(chuoi).ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
