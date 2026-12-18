namespace HotelHR.Application.Common;

/// <summary>Kiểm tra dữ liệu nhập chung – lỗi trả mã <c>DU_LIEU_KHONG_HOP_LE</c> kèm tên trường hiển thị.</summary>
public static class KiemTra
{
    public const string MaLoi = "DU_LIEU_KHONG_HOP_LE";

    /// <summary>Trim và bắt buộc khác rỗng, không vượt độ dài tối đa.</summary>
    public static string BatBuoc(string? giaTri, string tenTruong, int doDaiToiDa)
    {
        var s = giaTri?.Trim();
        if (string.IsNullOrEmpty(s))
            throw new LoiNghiepVuException(MaLoi, $"Vui lòng nhập {tenTruong}.");
        return s.Length <= doDaiToiDa
            ? s
            : throw new LoiNghiepVuException(MaLoi, $"{VietHoa(tenTruong)} tối đa {doDaiToiDa} ký tự.");
    }

    /// <summary>Trim; rỗng ⇒ null; vượt độ dài ⇒ lỗi.</summary>
    public static string? TuyChon(string? giaTri, string tenTruong, int doDaiToiDa)
    {
        var s = giaTri?.Trim();
        if (string.IsNullOrEmpty(s)) return null;
        return s.Length <= doDaiToiDa
            ? s
            : throw new LoiNghiepVuException(MaLoi, $"{VietHoa(tenTruong)} tối đa {doDaiToiDa} ký tự.");
    }

    private static string VietHoa(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s[1..];
}
