namespace HotelHR.Domain.Enums;

/// <summary>Nguồn tạo dòng lịch làm việc (module-5/03 §2).</summary>
public enum NguonLich
{
    /// <summary>Sinh theo mẫu xoay vòng của kíp.</summary>
    MauXoayVong = 1,
    /// <summary>Lịch hành chính tự sinh cho nhóm BO.</summary>
    HanhChinh = 2,
    /// <summary>TBP / HR phân tay trên lưới lịch.</summary>
    PhanTay = 3,
    /// <summary>Cập nhật do đơn đổi / nhường ca được duyệt.</summary>
    DoiCa = 4,
    /// <summary>Bản nháp do phân ca tự động lập (BR-TD-05).</summary>
    TuDong = 5,
}
