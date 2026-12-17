using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Ca của ngày thứ <see cref="NgayThu"/> (1..SoNgayChuKy) trong mẫu xoay vòng.</summary>
public class MauXoayVongChiTiet : BaseEntity
{
    public int MauXoayVongId { get; set; }
    public MauXoayVong MauXoayVong { get; set; } = null!;

    public int NgayThu { get; set; }

    public int CaId { get; set; }
    public Ca Ca { get; set; } = null!;
}
