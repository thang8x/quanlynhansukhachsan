using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Mẫu xoay vòng: chuỗi ca lặp theo chu kỳ N ngày (PRD §5.2).</summary>
public class MauXoayVong : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }

    public int? BoPhanId { get; set; }
    public BoPhan? BoPhan { get; set; }

    public int SoNgayChuKy { get; set; }
    public string? MoTa { get; set; }

    public ICollection<MauXoayVongChiTiet> ChiTiet { get; set; } = [];
}
