using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Một đoạn giờ OT sau khi cắt tại 00:00 / 22:00 / 06:00 (module-4/02 §5.2, 03 §3.6).
/// Hệ số là snapshot lúc tính – M5 nhân đơn giá, không tính lại.
/// </summary>
public class PhieuOTPhanDoan : BaseEntity
{
    public int DonTuId { get; set; }
    public PhieuOT PhieuOT { get; set; } = null!;
    /// <summary>Thời điểm (UTC).</summary>
    public DateTime TuLuc { get; set; }
    public DateTime DenLuc { get; set; }
    /// <summary>Ngày lịch địa phương chứa đoạn.</summary>
    public DateOnly NgayLich { get; set; }
    public LoaiOT LoaiNgay { get; set; }
    public bool LaDem { get; set; }
    public decimal SoGio { get; set; }
    public decimal HeSo { get; set; }
    /// <summary>false = theo khoảng duyệt; true = theo giờ xác nhận.</summary>
    public bool LaTheoGioCongNhan { get; set; }
}
