using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Hồ sơ thuế TNCN theo năm của NV: ủy quyền quyết toán (08/UQ-QTT-TNCN), cam kết 08/CK-TNCN (PRD §7.6).</summary>
public class HoSoThueNam : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public int Nam { get; set; }
    public bool UyQuyenQuyetToan { get; set; }
    public DateOnly? NgayUyQuyen { get; set; }
    /// <summary>Cam kết thu nhập dưới ngưỡng – không khấu trừ 10% (HĐ &lt; 3 tháng).</summary>
    public bool CamKet08 { get; set; }
    public DateOnly? NgayCamKet { get; set; }
    public string? DuongDanTaiLieu { get; set; }
}
