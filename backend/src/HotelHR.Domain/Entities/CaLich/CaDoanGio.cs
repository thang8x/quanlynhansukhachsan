using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Một đoạn giờ của ca. <see cref="GioKetThuc"/> &lt; <see cref="GioBatDau"/> ⇒ đoạn qua nửa đêm;
/// ca luôn thuộc ngày bắt đầu (PRD §5.1).
/// </summary>
public class CaDoanGio : BaseEntity
{
    public int CaId { get; set; }
    public Ca Ca { get; set; } = null!;

    public int ThuTu { get; set; }
    public TimeOnly GioBatDau { get; set; }
    public TimeOnly GioKetThuc { get; set; }
}
