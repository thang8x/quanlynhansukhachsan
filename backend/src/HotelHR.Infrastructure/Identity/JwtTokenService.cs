using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace HotelHR.Infrastructure.Identity;

public interface IJwtTokenService
{
    (string Token, DateTime HetHanLuc) TaoAccessToken(NguoiDung nguoiDung, IEnumerable<string> vaiTro);
    string TaoRefreshToken();
}

public sealed class JwtTokenService(IOptions<JwtOptions> options, TimeProvider time) : IJwtTokenService
{
    private readonly JwtOptions _opt = options.Value;
    private readonly JsonWebTokenHandler _handler = new();

    public (string Token, DateTime HetHanLuc) TaoAccessToken(NguoiDung nguoiDung, IEnumerable<string> vaiTro)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var hetHan = now.AddMinutes(_opt.AccessTokenPhut);

        var claims = new List<Claim>
        {
            new(TenClaim.Id, nguoiDung.Id.ToString()),
            new(TenClaim.TenDangNhap, nguoiDung.UserName ?? string.Empty),
            new(TenClaim.HoTen, nguoiDung.HoTen),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
        };
        claims.AddRange(vaiTro.Select(v => new Claim(TenClaim.VaiTro, v)));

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

    public static string BamToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public static SymmetricSecurityKey TaoKhoaKy(string signingKey)
    {
        if (string.IsNullOrWhiteSpace(signingKey) || signingKey.Length < 32)
            throw new InvalidOperationException("Jwt:SigningKey chưa cấu hình hoặc ngắn hơn 32 ký tự.");
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
    }
}
