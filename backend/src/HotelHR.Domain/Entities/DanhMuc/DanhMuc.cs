using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Một mục của danh mục dùng chung (vd. dân tộc "Kinh", ngân hàng "VCB").</summary>
public class DanhMuc : BaseEntity
{
    public int LoaiDanhMucId { get; set; }
    public LoaiDanhMuc LoaiDanhMuc { get; set; } = null!;

    public required string Ma { get; set; }
    public required string Ten { get; set; }
    public string? TenVietTat { get; set; }
    public int ThuTu { get; set; }
    public bool DangHoatDong { get; set; } = true;
    public string? MoTa { get; set; }
}
