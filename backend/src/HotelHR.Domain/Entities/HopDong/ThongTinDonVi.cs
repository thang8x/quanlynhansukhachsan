using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Thông tin pháp nhân dùng cho mẫu in (FR-DV-01). Bảng một dòng – <see cref="IdDuyNhat"/>.</summary>
public class ThongTinDonVi : BaseEntity
{
    public const int IdDuyNhat = 1;

    public string TenPhapNhan { get; set; } = "";
    public string? TenVietTat { get; set; }
    public string? MaSoThue { get; set; }
    public string? DiaChi { get; set; }
    public string? DienThoai { get; set; }
    public string? Email { get; set; }
    public string? SoTaiKhoan { get; set; }
    public string? NganHang { get; set; }
    /// <summary>Vùng lương tối thiểu của đơn vị (BR-36).</summary>
    public VungLuongToiThieu Vung { get; set; } = VungLuongToiThieu.I;
    public string? DiaDiemLamViecMacDinh { get; set; }
    /// <summary>Thời giờ làm việc mặc định trên HĐ nhóm hành chính (BO – 40h/tuần).</summary>
    public string? ThoiGioLamViecBo { get; set; }
    /// <summary>Thời giờ làm việc mặc định trên HĐ nhóm xoay ca (48h/tuần, ngày nghỉ xoay vòng).</summary>
    public string? ThoiGioLamViecXoayCa { get; set; }
}
