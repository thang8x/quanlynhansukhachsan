using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Một ngày được tính của đơn nghỉ (module-4/03 §3.5) – dùng kiểm chồng đơn và tổng hợp tháng.</summary>
public class DonNghiPhepNgay : BaseEntity
{
    public int DonTuId { get; set; }
    public DonNghiPhep DonTu { get; set; } = null!;
    public DateOnly Ngay { get; set; }
    public BuoiNghi Buoi { get; set; } = BuoiNghi.CaNgay;
    /// <summary>1 hoặc 0,5.</summary>
    public decimal SoNgay { get; set; }
    /// <summary>Giờ nghỉ bù của ngày (đơn nghỉ bù).</summary>
    public decimal? SoGio { get; set; }
}
