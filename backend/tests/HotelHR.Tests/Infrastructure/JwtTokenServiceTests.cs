using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace HotelHR.Tests.Infrastructure;

public class JwtTokenServiceTests
{
    [Fact]
    public async Task Access_token_hop_le_va_chua_dung_claim()
    {
        var now = DateTimeOffset.UtcNow;
        var opt = new JwtOptions { SigningKey = SqliteTestHost.SigningKey };
        var svc = new JwtTokenService(Options.Create(opt), new FakeTimeProvider(now));

        var (token, hetHan) = svc.TaoAccessToken(
            new NguoiDung { Id = 7, UserName = "tbp.fo", HoTen = "Nguyễn Văn A" }, ["TruongBoPhan", "NhanVien"]);

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = opt.Issuer,
            ValidAudience = opt.Audience,
            IssuerSigningKey = JwtTokenService.TaoKhoaKy(opt.SigningKey),
            NameClaimType = TenClaim.TenDangNhap,
            RoleClaimType = TenClaim.VaiTro,
        });

        Assert.True(result.IsValid, result.Exception?.Message);
        Assert.Equal("tbp.fo", result.ClaimsIdentity.Name);
        Assert.Equal("7", result.ClaimsIdentity.FindFirst(TenClaim.Id)?.Value);
        Assert.Equal("Nguyễn Văn A", result.ClaimsIdentity.FindFirst(TenClaim.HoTen)?.Value);
        Assert.True(result.ClaimsIdentity.HasClaim(TenClaim.VaiTro, "TruongBoPhan"));
        Assert.True(result.ClaimsIdentity.HasClaim(TenClaim.VaiTro, "NhanVien"));
        Assert.Equal(now.UtcDateTime.AddMinutes(15), hetHan);
    }

    [Theory]
    [InlineData("")]
    [InlineData("qua-ngan")]
    public void Khoa_ky_rong_hoac_ngan_bi_tu_choi(string key) =>
        Assert.Throws<InvalidOperationException>(() => JwtTokenService.TaoKhoaKy(key));
}
