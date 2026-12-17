namespace HotelHR.Domain.Common;

/// <summary>Entity được tự động ghi thông tin người/thời điểm tạo & cập nhật (UTC).</summary>
public interface IAuditable
{
    DateTime NgayTao { get; set; }
    string? NguoiTao { get; set; }
    DateTime? NgayCapNhat { get; set; }
    string? NguoiCapNhat { get; set; }
}
