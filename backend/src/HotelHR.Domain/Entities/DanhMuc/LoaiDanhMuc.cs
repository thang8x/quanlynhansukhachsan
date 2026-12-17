using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Loại danh mục dùng chung (DAN_TOC, TON_GIAO…). Mã xem <see cref="MaLoaiDanhMuc"/>.</summary>
public class LoaiDanhMuc : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    /// <summary>Cho phép người dùng thêm/sửa mục trong loại này.</summary>
    public bool ChoPhepThem { get; set; } = true;

    public ICollection<DanhMuc> DanhMuc { get; set; } = [];
}
