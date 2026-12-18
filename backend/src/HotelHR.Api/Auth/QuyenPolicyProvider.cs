using System.Collections.Concurrent;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace HotelHR.Api.Auth;

/// <summary>
/// Policy trùng tên mã quyền (PRD §2.4): <c>[Authorize(Policy = DanhSachQuyen.NhanVienXem)]</c> ⇒ yêu cầu đăng nhập
/// và access token có claim <c>quyen</c> với đúng mã đó (phạm vi bất kỳ). Lọc phạm vi dữ liệu là việc của service.
/// Tên policy không phải mã quyền ⇒ dùng <see cref="DefaultAuthorizationPolicyProvider"/>.
/// </summary>
public sealed class QuyenPolicyProvider(IOptions<AuthorizationOptions> options) : DefaultAuthorizationPolicyProvider(options)
{
    private static readonly HashSet<string> MaQuyenHopLe = [.. DanhSachQuyen.TatCa.Select(q => q.Ma)];
    private readonly ConcurrentDictionary<string, AuthorizationPolicy> _cache = new(StringComparer.Ordinal);

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!MaQuyenHopLe.Contains(policyName))
            return await base.GetPolicyAsync(policyName);

        return _cache.GetOrAdd(policyName, ma => new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireAssertion(ctx => ctx.User.FindAll(TenClaim.Quyen).Any(c =>
                MaHoaPhanQuyen.ThuGiaiMaQuyen(c.Value, out var quyen) && quyen.Ma == ma))
            .Build());
    }
}
