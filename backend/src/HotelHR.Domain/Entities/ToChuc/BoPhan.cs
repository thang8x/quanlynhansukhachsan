using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Bộ phận dạng cây (PRD §3.1).</summary>
public class BoPhan : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }

    public int? BoPhanChaId { get; set; }
    public BoPhan? BoPhanCha { get; set; }
    public ICollection<BoPhan> BoPhanCon { get; set; } = [];

    /// <summary>Trưởng bộ phận – nhân viên thuộc chính bộ phận này (kiểm tra ở service).</summary>
    public int? TruongBoPhanId { get; set; }
    public NhanVien? TruongBoPhan { get; set; }

    /// <summary>Vận hành 24/7 – bật ràng buộc định biên ca đêm.</summary>
    public bool VanHanh24x7 { get; set; }
    /// <summary>Gợi ý nhóm lao động khi tạo nhân viên.</summary>
    public NhomLaoDong NhomLaoDongMacDinh { get; set; } = NhomLaoDong.XoayCa;
    public bool HuongServiceCharge { get; set; }
    public bool DangHoatDong { get; set; } = true;

    public ICollection<ChucDanh> ChucDanh { get; set; } = [];
    public ICollection<NhanVien> NhanVien { get; set; } = [];
}
