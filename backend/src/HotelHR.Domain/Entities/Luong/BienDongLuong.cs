using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Biến động lương trong kỳ: thưởng, phạt, tạm ứng, truy thu/truy lĩnh… (PRD §7.1, §7.3).</summary>
public class BienDongLuong : BaseEntity
{
    public int KyLuongId { get; set; }
    public KyLuong KyLuong { get; set; } = null!;

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public int KhoanLuongId { get; set; }
    public KhoanLuong KhoanLuong { get; set; } = null!;

    public decimal SoTien { get; set; }
    public NguonBienDong Nguon { get; set; } = NguonBienDong.NhapTay;
    public string? GhiChu { get; set; }
}
