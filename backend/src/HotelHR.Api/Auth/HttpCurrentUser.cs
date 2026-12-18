using System.Security.Claims;
using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Identity;

namespace HotelHR.Api.Auth;

/// <summary>
/// Đọc người dùng hiện tại từ claim của access token (singleton, dựa trên IHttpContextAccessor).
/// Danh sách quyền được parse một lần mỗi request và cache trong <c>HttpContext.Items</c>.
/// </summary>
public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private static readonly object KhoaCacheQuyen = new();

    private ClaimsPrincipal? User =>
        accessor.HttpContext?.User is { Identity.IsAuthenticated: true } user ? user : null;

    public int? Id => int.TryParse(User?.FindFirst(TenClaim.Id)?.Value, out var id) ? id : null;

    public string? TenDangNhap => User?.Identity?.Name;

    public int? NhanVienId => int.TryParse(User?.FindFirst(TenClaim.NhanVien)?.Value, out var id) ? id : null;

    public IReadOnlyList<string> VaiTro => User is { } u ? [.. u.FindAll(TenClaim.VaiTro).Select(c => c.Value)] : [];

    public bool CoVaiTro(string vaiTro) => User?.IsInRole(vaiTro) ?? false;

    public NhomGiaoDien NhomGiaoDien => MaHoaPhanQuyen.GiaiMaNhom(User?.FindFirst(TenClaim.Nhom)?.Value);

    public bool BatBuocDoiMatKhau => User?.FindFirst(TenClaim.BatBuocDoiMatKhau)?.Value == "1";

    public IReadOnlyList<QuyenCuaToi> Quyen
    {
        get
        {
            var context = accessor.HttpContext;
            if (User is not { } user || context is null) return [];

            if (context.Items.TryGetValue(KhoaCacheQuyen, out var daCo) && daCo is IReadOnlyList<QuyenCuaToi> cache)
                return cache;

            var quyen = PhanQuyenGiaoDien.GopQuyen(user.FindAll(TenClaim.Quyen)
                .Select(c => MaHoaPhanQuyen.ThuGiaiMaQuyen(c.Value, out var q) ? q : null)
                .OfType<QuyenCuaToi>()
                .Select(q => (q.Ma, q.PhamVi)));
            context.Items[KhoaCacheQuyen] = quyen;
            return quyen;
        }
    }
}
