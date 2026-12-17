using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Ngày lễ Tết – liên kết với lịch làm việc/OT theo ngày (không FK).</summary>
public class NgayLe : BaseEntity
{
    public DateOnly Ngay { get; set; }
    public required string Ten { get; set; }
}
