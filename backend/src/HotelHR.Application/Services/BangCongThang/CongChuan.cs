using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>
/// Công chuẩn tháng (module-5/02 §7.1, PRD §7.2, Q-M5-17): BO = số ngày T2–T6; xoay ca = số ngày − số Chủ nhật.
/// Chỉ đếm ngày trong khoảng làm việc của NV (giao [vào làm, nghỉ việc] với kỳ).
/// </summary>
public static class CongChuan
{
    public static decimal Tinh(NhomLaoDong nhom, DateOnly tu, DateOnly den)
    {
        var dem = 0;
        for (var d = tu; d <= den; d = d.AddDays(1))
        {
            var thu = d.DayOfWeek;
            if (thu == DayOfWeek.Sunday) continue;
            if (nhom == NhomLaoDong.BO && thu == DayOfWeek.Saturday) continue;
            dem++;
        }
        return dem;
    }

    /// <summary>Khoảng làm việc của NV giao kỳ; null nếu không giao.</summary>
    public static (DateOnly Tu, DateOnly Den)? KhoangLamViec(DateOnly kyTu, DateOnly kyDen, DateOnly vaoLam, DateOnly? nghiViec)
    {
        var tu = vaoLam > kyTu ? vaoLam : kyTu;
        var den = nghiViec is DateOnly n && n < kyDen ? n : kyDen;
        return tu <= den ? (tu, den) : null;
    }

    /// <summary>Ngày làm việc "lẽ ra" của nhóm (dùng cho công nghỉ lễ – Q-M5-26): BO T2–T6, xoay ca trừ Chủ nhật.</summary>
    public static bool LaNgayLamViecQuyUoc(NhomLaoDong nhom, DateOnly ngay) => ngay.DayOfWeek switch
    {
        DayOfWeek.Sunday => false,
        DayOfWeek.Saturday => nhom != NhomLaoDong.BO,
        _ => true,
    };
}
