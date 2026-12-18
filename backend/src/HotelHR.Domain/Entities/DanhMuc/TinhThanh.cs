using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Đơn vị hành chính cấp tỉnh (PRD §3.5) – gồm 34 đơn vị hiện hành và tên cũ trước sắp xếp năm 2025
/// (<see cref="ConHieuLuc"/> = false, <see cref="SapNhapVaoId"/> trỏ đơn vị tiếp nhận) để chọn nơi sinh / quê quán.
/// </summary>
public class TinhThanh : BaseEntity
{
    /// <summary>Mã đơn vị hành chính cấp tỉnh (danh mục của cơ quan thống kê).</summary>
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    public LoaiDonViHanhChinh LoaiDonVi { get; set; } = LoaiDonViHanhChinh.Tinh;
    public bool ConHieuLuc { get; set; } = true;
    public DateOnly? NgayHetHieuLuc { get; set; }

    public int? SapNhapVaoId { get; set; }
    public TinhThanh? SapNhapVao { get; set; }
    public ICollection<TinhThanh> DonViSapNhap { get; set; } = [];

    public int ThuTu { get; set; }
}
