using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Hệ số hiệu quả tháng của một NV trong kỳ lương (PRD §11.2 #20, module-6/03 §3.4). 0–2, bước 0,05.
/// Không có dòng ⇒ hệ số mặc định 1,0.
/// </summary>
public class HeSoHieuQuaThang : BaseEntity
{
    public int KyLuongId { get; set; }
    public KyLuong KyLuong { get; set; } = null!;

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public decimal HeSo { get; set; } = 1m;
    public string? GhiChu { get; set; }
}
