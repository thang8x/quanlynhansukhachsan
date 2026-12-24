using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Mức lương tối thiểu vùng theo ngày hiệu lực (BR-36). Unique (Vung, NgayHieuLuc).</summary>
public class LuongToiThieuVung : BaseEntity
{
    public VungLuongToiThieu Vung { get; set; }
    public decimal MucThang { get; set; }
    public decimal MucGio { get; set; }
    public DateOnly NgayHieuLuc { get; set; }
    /// <summary>Văn bản căn cứ (số nghị định).</summary>
    public string? CanCu { get; set; }
}
