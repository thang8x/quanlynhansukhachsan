using System.Security.Claims;
using HotelHR.Application.Common;
using HotelHR.Infrastructure.Identity;

namespace HotelHR.Api.Auth;

/// <summary>Đọc người dùng hiện tại từ claim của access token (singleton, dựa trên IHttpContextAccessor).</summary>
public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public int? Id => int.TryParse(User?.FindFirst(TenClaim.Id)?.Value, out var id) ? id : null;

    public string? TenDangNhap => User?.Identity?.IsAuthenticated == true ? User.Identity.Name : null;

    public IReadOnlyList<string> VaiTro =>
        User?.Identity?.IsAuthenticated == true ? [.. User.FindAll(TenClaim.VaiTro).Select(c => c.Value)] : [];

    public bool CoVaiTro(string vaiTro) => User?.IsInRole(vaiTro) ?? false;
}
