using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Chứng chỉ ứng viên khai báo – chuyển thành <see cref="ChungChi"/> khi tiếp nhận.</summary>
public class HoSoTuyenDungChungChi : BaseEntity
{
    public int HoSoTuyenDungId { get; set; }
    public HoSoTuyenDung HoSoTuyenDung { get; set; } = null!;

    public LoaiChungChi Loai { get; set; }
    public required string Ten { get; set; }
    public string? SoHieu { get; set; }
    public string? NoiCap { get; set; }
    public DateOnly NgayCap { get; set; }
    public DateOnly? NgayHetHan { get; set; }
}
