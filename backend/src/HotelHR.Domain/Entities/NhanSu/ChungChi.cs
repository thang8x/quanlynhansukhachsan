using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Chứng chỉ của nhân viên; cảnh báo khi sắp hết hạn (PRD §3.3, §3.4).</summary>
public class ChungChi : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public LoaiChungChi Loai { get; set; }
    public required string Ten { get; set; }
    public string? SoHieu { get; set; }
    public string? NoiCap { get; set; }
    public DateOnly NgayCap { get; set; }
    /// <summary>Null = không thời hạn.</summary>
    public DateOnly? NgayHetHan { get; set; }
}
