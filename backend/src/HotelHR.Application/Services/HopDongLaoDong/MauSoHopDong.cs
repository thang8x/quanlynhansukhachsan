using System.Text.RegularExpressions;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Tách mẫu số HĐ (tham số <c>HD_DINH_DANG_SO</c>, mặc định <c>HD-{yyyy}-{00000}</c>) thành tiền tố + số chữ số
/// cho <c>IMaTuSinhService</c>. <c>{yyyy}</c> = năm tạo nháp ⇒ bộ đếm tự đánh số lại mỗi năm (PRD §11.1 #22).
/// </summary>
public static partial class MauSoHopDong
{
    public static (string TienTo, int SoChuSo) Tach(string mau, int nam)
    {
        var m = PhanSo().Match(mau);
        if (!m.Success || m.Index + m.Length != mau.Length)
            throw new InvalidOperationException($"Mẫu số hợp đồng '{mau}' phải kết thúc bằng phần số dạng {{00000}}.");
        var tienTo = mau[..m.Index].Replace("{yyyy}", nam.ToString("D4", System.Globalization.CultureInfo.InvariantCulture));
        if (tienTo.Contains('{') || tienTo.Contains('}'))
            throw new InvalidOperationException($"Mẫu số hợp đồng '{mau}' có phần giữ chỗ không hỗ trợ.");
        return (tienTo, m.Length - 2);
    }

    [GeneratedRegex(@"\{0+\}")]
    private static partial Regex PhanSo();
}
