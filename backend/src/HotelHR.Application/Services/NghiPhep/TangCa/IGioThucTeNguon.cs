namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Giờ quét thực tế (giờ địa phương) của NV quanh một ngày.</summary>
public sealed record GioThucTe(DateTime Vao, DateTime Ra);

/// <summary>
/// Nguồn giờ quét cho đối chiếu OT (module-5/02 §6.2, 04 §7). Cài đặt ở M5 (<c>GioThucTeNguon</c>): ưu tiên ngày công,
/// không có thì log nhỏ nhất / lớn nhất của NV trong [ngày − 6h, ngày + 1 12:00]; không đủ log ⇒ null.
/// </summary>
public interface IGioThucTeNguon
{
    Task<GioThucTe?> LayGioThucTeAsync(int nhanVienId, DateOnly ngay, CancellationToken ct = default);
}

/// <summary>Gợi ý giờ xác nhận OT (04 §2.3): giao khoảng duyệt với giờ quét.</summary>
public sealed record GoiYGioOTDto(DateTime? VaoThucTe, DateTime? RaThucTe, TimeOnly? GioBatDauGoiY, TimeOnly? GioKetThucGoiY);

/// <summary>Đối chiếu giờ xác nhận với giờ quét (module-5/02 §6.2).</summary>
public static class DoiChieuGioOT
{
    /// <summary>Giờ xác nhận lệch giờ quét quá ngưỡng này ⇒ W8020.</summary>
    public const int NguongLechPhut = 5;
    public const string LechGioQuet = "W8020";
    public const string KhongCoGioQuet = "W8021";

    /// <summary>Giao [duyệt từ, duyệt đến] với [vào, ra]; rỗng ⇒ null.</summary>
    public static (DateTime Tu, DateTime Den)? GoiY(DateTime tuDuyet, DateTime denDuyet, GioThucTe? q)
    {
        if (q is null) return null;
        var tu = tuDuyet > q.Vao ? tuDuyet : q.Vao;
        var den = denDuyet < q.Ra ? denDuyet : q.Ra;
        return den > tu ? (tu, den) : null;
    }

    /// <summary>W8021 khi không có giờ quét; W8020 khi [từ, đến] vượt [vào, ra] quá ngưỡng; null nếu khớp.</summary>
    public static string? CanhBao(DateTime tu, DateTime den, GioThucTe? q) =>
        q is null ? KhongCoGioQuet
        : tu < q.Vao.AddMinutes(-NguongLechPhut) || den > q.Ra.AddMinutes(NguongLechPhut) ? LechGioQuet
        : null;
}
