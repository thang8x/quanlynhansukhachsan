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
}
