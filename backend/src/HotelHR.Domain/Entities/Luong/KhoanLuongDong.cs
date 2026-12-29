using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Từng khoản trong dòng lương (vd. OT 150%: SoLuong = giờ, DonGia = đơn giá giờ, HeSo = 150.00).</summary>
public class KhoanLuongDong : BaseEntity, IKhongGhiAuditDong
{
    public int BangLuongChiTietId { get; set; }
    public BangLuongChiTiet BangLuongChiTiet { get; set; } = null!;

    public int KhoanLuongId { get; set; }
    public KhoanLuong KhoanLuong { get; set; } = null!;

    public decimal? SoLuong { get; set; }
    public decimal? DonGia { get; set; }
    /// <summary>Hệ số dạng phần trăm (150.00 = 150%).</summary>
    public decimal? HeSo { get; set; }
    public decimal SoTien { get; set; }
    public string? GhiChu { get; set; }
}
