using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Danh sách đóng BH của kỳ (một bảng/kỳ) + đối chiếu với thông báo C12-TS của cơ quan BHXH (PRD §7.5).</summary>
public class BangDongBaoHiem : BaseEntity
{
    public int KyLuongId { get; set; }
    public KyLuong KyLuong { get; set; } = null!;

    public TrangThaiHoSoKeKhai TrangThai { get; set; } = TrangThaiHoSoKeKhai.Nhap;
    public decimal TongNLD { get; set; }
    public decimal TongDN { get; set; }
    public decimal TongPhaiNop { get; set; }
    public decimal? SoDaNop { get; set; }
    public DateOnly? NgayNop { get; set; }
    /// <summary>Số phải đóng theo thông báo C12-TS.</summary>
    public decimal? SoTheoC12 { get; set; }
    public decimal? ChenhLech { get; set; }

    public ICollection<BangDongBaoHiemChiTiet> ChiTiet { get; set; } = [];
}
