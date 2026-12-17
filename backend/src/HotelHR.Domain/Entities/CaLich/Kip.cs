using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Kíp: nhóm nhân viên chạy cùng một mẫu xoay vòng, lệch pha bằng ngày bắt đầu chu kỳ (PRD §5.2).</summary>
public class Kip : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }

    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;

    public int MauXoayVongId { get; set; }
    public MauXoayVong MauXoayVong { get; set; } = null!;

    /// <summary>Ngày ứng với NgayThu = 1 của mẫu (offset pha).</summary>
    public DateOnly NgayBatDauChuKy { get; set; }

    public ICollection<NhanVien> NhanVien { get; set; } = [];
}
