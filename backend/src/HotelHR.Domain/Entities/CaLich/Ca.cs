using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Định nghĩa ca (PRD §5.1). Giờ cụ thể nằm ở <see cref="CaDoanGio"/> (1 đoạn, hoặc 2 đoạn với ca gãy).</summary>
public class Ca : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }

    /// <summary>Null = ca dùng chung mọi bộ phận.</summary>
    public int? BoPhanId { get; set; }
    public BoPhan? BoPhan { get; set; }

    /// <summary>Ca OFF (ngày nghỉ trong mẫu xoay vòng) – không có đoạn giờ.</summary>
    public bool LaCaNghi { get; set; }
    /// <summary>Ca hành chính – ca cố định của khối BO, không dùng trong mẫu xoay vòng (D-M5-16).</summary>
    public bool LaCaHanhChinh { get; set; }
    /// <summary>Số công quy đổi: 1.00 (ca 8h), 0.50 (ca 4h).</summary>
    public decimal SoCongQuyDoi { get; set; } = 1m;
    public int PhutNghiGiuaCa { get; set; }
    public bool NghiGiuaCaTinhCong { get; set; }
    public int DungSaiDiMuonPhut { get; set; }
    public int DungSaiVeSomPhut { get; set; }
    /// <summary>Màu hex hiển thị trên calendar, vd. #0067C0.</summary>
    public string? MauHienThi { get; set; }
    public bool DangHoatDong { get; set; } = true;

    public ICollection<CaDoanGio> DoanGio { get; set; } = [];
}
