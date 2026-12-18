using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HotelHR.Application.Services.PhanQuyen;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace HotelHR.Infrastructure.Identity;

public interface IJwtTokenService
{
    /// <summary>
    /// Ký access token mang vai trò, nhóm giao diện và quyền (<c>MA:PHAM_VI</c>). Người dùng có
    /// <see cref="NguoiDung.BatBuocDoiMatKhau"/> nhận token KHÔNG có claim quyền nào + claim <c>doi_mk=1</c>
    /// ⇒ mọi policy theo mã quyền tự từ chối cho tới khi đổi mật khẩu (PRD §2.2).
    /// </summary>
    (string Token, DateTime HetHanLuc) TaoAccessToken(NguoiDung nguoiDung, IEnumerable<string> vaiTro, QuyenNguoiDung quyen);
    string TaoRefreshToken();
}

public sealed class JwtTokenService(IOptions<JwtOptions> options, TimeProvider time) : IJwtTokenService
{
    private readonly JwtOptions _opt = options.Value;
    private readonly JsonWebTokenHandler _handler = new();

    public (string Token, DateTime HetHanLuc) TaoAccessToken(NguoiDung nguoiDung, IEnumerable<string> vaiTro, QuyenNguoiDung quyen)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var hetHan = now.AddMinutes(_opt.AccessTokenPhut);

        var claims = new List<Claim>
        {
            new(TenClaim.Id, nguoiDung.Id.ToString()),
            new(TenClaim.TenDangNhap, nguoiDung.UserName ?? string.Empty),
            new(TenClaim.HoTen, nguoiDung.HoTen),
            new(TenClaim.Nhom, MaHoaPhanQuyen.MaHoaNhom(quyen.NhomGiaoDien)),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(TenClaim.DauBaoMat, DauBaoMat(nguoiDung.SecurityStamp)),
        };
        claims.AddRange(vaiTro.Select(v => new Claim(TenClaim.VaiTro, v)));
        if (nguoiDung.NhanVienId is int nhanVienId)
            claims.Add(new Claim(TenClaim.NhanVien, nhanVienId.ToString(System.Globalization.CultureInfo.InvariantCulture)));

        if (nguoiDung.BatBuocDoiMatKhau)
            claims.Add(new Claim(TenClaim.BatBuocDoiMatKhau, "1"));
        else
            claims.AddRange(quyen.Quyen.Select(q => new Claim(TenClaim.Quyen, MaHoaPhanQuyen.MaHoaQuyen(q))));

        var token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _opt.Issuer,
            Audience = _opt.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = now,
            IssuedAt = now,
            Expires = hetHan,
            SigningCredentials = new SigningCredentials(TaoKhoaKy(_opt.SigningKey), SecurityAlgorithms.HmacSha256),
        });
        return (token, hetHan);
    }

    public string TaoRefreshToken() => Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

    /// <summary>16 ký tự hex đầu của SHA-256(SecurityStamp) – không đưa stamp gốc vào token.</summary>
    public static string DauBaoMat(string? securityStamp) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(securityStamp ?? string.Empty)))[..16];

    public static string BamToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public static SymmetricSecurityKey TaoKhoaKy(string signingKey)
    {
        if (string.IsNullOrWhiteSpace(signingKey) || signingKey.Length < 32)
            throw new InvalidOperationException("Jwt:SigningKey chưa cấu hình hoặc ngắn hơn 32 ký tự.");
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
    }
}
