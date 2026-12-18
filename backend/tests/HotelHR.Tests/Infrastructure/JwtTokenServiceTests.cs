using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace HotelHR.Tests.Infrastructure;

public class JwtTokenServiceTests
{
    private static readonly QuyenNguoiDung QuyenTbp = new(NhomGiaoDien.QuanLy,
    [
        new QuyenCuaToi(DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan),
        new QuyenCuaToi(DanhSachQuyen.PhieuLuongXem, PhamViDuLieu.CaNhan),
    ]);

    [Fact]
    public async Task Access_token_hop_le_va_chua_dung_claim()
    {
        var now = DateTimeOffset.UtcNow;
        var (token, hetHan, opt) = TaoToken(new NguoiDung { Id = 7, UserName = "tbp.fo", HoTen = "Nguyễn Văn A" }, now);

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

    [Fact]
    public void Access_token_mang_claim_quyen_va_nhom()
    {
        var (token, _, _) = TaoToken(new NguoiDung { Id = 7, UserName = "tbp.fo", HoTen = "A" }, DateTimeOffset.UtcNow);
        var claims = DocClaims(token);

        Assert.Equal(["DASHBOARD.XEM:BO_PHAN", "PHIEU_LUONG.XEM:CA_NHAN"], GiaTri(claims, TenClaim.Quyen));
        Assert.Equal(["QUAN_LY"], GiaTri(claims, TenClaim.Nhom));
        Assert.Empty(GiaTri(claims, TenClaim.BatBuocDoiMatKhau));
    }

    [Fact]
    public void Bat_buoc_doi_mat_khau_thi_token_khong_mang_quyen_nao()
    {
        var nguoiDung = new NguoiDung { Id = 8, UserName = "moi", HoTen = "B", BatBuocDoiMatKhau = true };
        var (token, _, _) = TaoToken(nguoiDung, DateTimeOffset.UtcNow);
        var claims = DocClaims(token);

        Assert.Empty(GiaTri(claims, TenClaim.Quyen));
        Assert.Equal(["1"], GiaTri(claims, TenClaim.BatBuocDoiMatKhau));
        Assert.Equal(["QUAN_LY"], GiaTri(claims, TenClaim.Nhom)); // vẫn biết nhóm để dựng màn hình đổi mật khẩu
    }

    [Fact]
    public void Token_mang_claim_nhan_vien_khi_da_lien_ket_ho_so()
    {
        var coLienKet = DocClaims(TaoToken(new NguoiDung { Id = 7, UserName = "a", NhanVienId = 42 }, DateTimeOffset.UtcNow).Token);
        var chuaLienKet = DocClaims(TaoToken(new NguoiDung { Id = 8, UserName = "b" }, DateTimeOffset.UtcNow).Token);

        Assert.Equal(["42"], GiaTri(coLienKet, TenClaim.NhanVien));
        Assert.Empty(GiaTri(chuaLienKet, TenClaim.NhanVien));
    }

    [Theory]
    [InlineData("")]
    [InlineData("qua-ngan")]
    public void Khoa_ky_rong_hoac_ngan_bi_tu_choi(string key) =>
        Assert.Throws<InvalidOperationException>(() => JwtTokenService.TaoKhoaKy(key));

    private static (string Token, DateTime HetHan, JwtOptions Opt) TaoToken(NguoiDung nguoiDung, DateTimeOffset now)
    {
        var opt = new JwtOptions { SigningKey = SqliteTestHost.SigningKey };
        var svc = new JwtTokenService(Options.Create(opt), new FakeTimeProvider(now));
        var (token, hetHan) = svc.TaoAccessToken(nguoiDung, ["TruongBoPhan", "NhanVien"], QuyenTbp);
        return (token, hetHan, opt);
    }

    private static IEnumerable<Claim> DocClaims(string token) => new JsonWebTokenHandler().ReadJsonWebToken(token).Claims;

    private static string[] GiaTri(IEnumerable<Claim> claims, string loai) =>
        [.. claims.Where(c => c.Type == loai).Select(c => c.Value).Order(StringComparer.Ordinal)];
}
