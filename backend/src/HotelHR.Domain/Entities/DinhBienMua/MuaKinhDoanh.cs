using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Mùa kinh doanh (BR-MUA-01, M5-AN-05 §6): khoảng ngày có mức hoạt động tương tự. <see cref="LapHangNam"/> ⇒ chỉ so ngày / tháng
/// (khoảng có thể vắt qua năm, VD 20/12 – 05/01); mùa chồng ngày ⇒ <see cref="UuTien"/> cao hơn thắng.
/// </summary>
public class MuaKinhDoanh : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    public int UuTien { get; set; }
    public bool LapHangNam { get; set; } = true;
    public bool DangHoatDong { get; set; } = true;
    /// <summary>Mã màu #RRGGBB hiển thị trên dải năm.</summary>
    public string? MauHienThi { get; set; }
}
