using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Ngày lễ Tết – liên kết với lịch làm việc/OT theo ngày (không FK).</summary>
public class NgayLe : BaseEntity
{
    public DateOnly Ngay { get; set; }
    public required string Ten { get; set; }
    /// <summary>Ngày lễ theo luật / nghỉ bù lễ (Nhà nước hoán đổi) / nghỉ riêng công ty (module-4/03 §3.2).</summary>
    public LoaiNgayLe Loai { get; set; } = LoaiNgayLe.TheoLuat;
}
