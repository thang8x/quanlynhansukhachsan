using HotelHR.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HotelHR.Infrastructure.Identity;

/// <summary>Tài khoản đăng nhập, liên kết tùy chọn tới hồ sơ nhân viên (dùng cho self-service và phạm vi bộ phận của TBP).</summary>
public class NguoiDung : IdentityUser<int>
{
    public string HoTen { get; set; } = string.Empty;
    public bool DangHoatDong { get; set; } = true;
    public DateTime NgayTao { get; set; }

    /// <summary>Null với tài khoản không phải nhân viên (vd. Admin hệ thống).</summary>
    public int? NhanVienId { get; set; }
    public NhanVien? NhanVien { get; set; }

    /// <summary>Bật khi HR tạo tài khoản/đặt lại mật khẩu tạm – buộc đổi mật khẩu ở lần đăng nhập kế tiếp.</summary>
    public bool BatBuocDoiMatKhau { get; set; }
    /// <summary>Lần đăng nhập thành công gần nhất (UTC).</summary>
    public DateTime? LanDangNhapCuoi { get; set; }
    public string? GhiChu { get; set; }
}
