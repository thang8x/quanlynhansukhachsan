namespace HotelHR.Infrastructure.Identity;

public sealed class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "HotelHR";
    public string Audience { get; set; } = "HotelHR.Web";

    /// <summary>Khóa ký HMAC-SHA256, tối thiểu 32 ký tự. Production: đặt qua biến môi trường <c>Jwt__SigningKey</c>.</summary>
    public string SigningKey { get; set; } = string.Empty;

    public int AccessTokenPhut { get; set; } = 15;
    public int RefreshTokenNgay { get; set; } = 7;
}

/// <summary>Tên claim dùng trong access token (không map sang ClaimTypes dài của .NET).</summary>
public static class TenClaim
{
    public const string Id = "sub";
    public const string TenDangNhap = "name";
    public const string HoTen = "ho_ten";
    public const string VaiTro = "role";

    /// <summary>Lặp lại, mỗi quyền một claim dạng <c>MA:PHAM_VI</c> (xem <c>MaHoaPhanQuyen</c>). Không có khi bắt buộc đổi mật khẩu.</summary>
    public const string Quyen = "quyen";

    /// <summary>Nhóm giao diện: <c>QUAN_TRI</c> | <c>QUAN_LY</c> | <c>NHAN_VIEN</c>.</summary>
    public const string Nhom = "nhom";

    /// <summary>Giá trị <c>1</c> khi tài khoản phải đổi mật khẩu trước khi làm việc khác.</summary>
    public const string BatBuocDoiMatKhau = "doi_mk";

    /// <summary>Id hồ sơ nhân viên liên kết với tài khoản (D12) – bỏ qua khi tài khoản chưa liên kết.</summary>
    public const string NhanVien = "nhan_vien";

    /// <summary>Băm ngắn của SecurityStamp (NK-03): đổi khi khóa / đặt lại / đổi mật khẩu ⇒ access token cũ bị từ chối.</summary>
    public const string DauBaoMat = "ss";
}
