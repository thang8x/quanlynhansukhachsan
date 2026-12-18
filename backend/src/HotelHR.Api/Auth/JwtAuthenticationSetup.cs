using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HotelHR.Api.Auth;

public static class JwtAuthenticationSetup
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Cấu hình trễ (đọc JwtOptions khi cần) để các lệnh không cần khóa ký (vd. xuất schema) vẫn chạy.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((o, jwt) =>
            {
                var opt = jwt.Value;
                o.MapInboundClaims = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = opt.Issuer,
                    ValidAudience = opt.Audience,
                    IssuerSigningKey = JwtTokenService.TaoKhoaKy(opt.SigningKey),
                    NameClaimType = TenClaim.TenDangNhap,
                    RoleClaimType = TenClaim.VaiTro,
                    ClockSkew = TimeSpan.FromSeconds(30),
                };
                // NK-03: chữ ký hợp lệ chưa đủ – tài khoản phải còn hoạt động và dấu bảo mật khớp DB
                // (khóa / đặt lại mật khẩu / đổi vai trò ⇒ access token cũ bị từ chối ngay, client làm mới phiên).
                o.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async ctx =>
                    {
                        var p = ctx.Principal;
                        if (!int.TryParse(p?.FindFirst(TenClaim.Id)?.Value, out var id)
                            || !await ctx.HttpContext.RequestServices.GetRequiredService<IKiemTraPhienService>()
                                .HopLeAsync(id, p.FindFirst(TenClaim.DauBaoMat)?.Value, ctx.HttpContext.RequestAborted))
                            ctx.Fail("Phiên đăng nhập không còn hiệu lực.");
                    },
                };
            });

        services.AddAuthorization();
        // Policy theo mã quyền (Module 0 – B3): tên policy = mã trong DanhSachQuyen.
        services.AddSingleton<IAuthorizationPolicyProvider, QuyenPolicyProvider>();
        return services;
    }
}
