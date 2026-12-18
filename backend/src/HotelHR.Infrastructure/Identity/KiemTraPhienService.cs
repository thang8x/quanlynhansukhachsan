using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace HotelHR.Infrastructure.Identity;

/// <summary>
/// NK-03: access token chỉ hợp lệ khi tài khoản còn hoạt động và dấu bảo mật (băm SecurityStamp) khớp DB.
/// Cache theo người dùng <see cref="ThoiGianCache"/> để không truy vấn DB mỗi request; khóa / đặt lại mật khẩu
/// xóa cache ⇒ hiệu lực ngay trên instance này (instance khác chậm tối đa bằng thời gian cache).
/// </summary>
public sealed class KiemTraPhienService(IDbContextFactory<AppDbContext> dbFactory, IMemoryCache cache) : IKiemTraPhienService
{
    public static readonly TimeSpan ThoiGianCache = TimeSpan.FromSeconds(30);

    private sealed record TrangThaiPhien(bool DangHoatDong, string DauBaoMat);

    private static string Khoa(int id) => $"phien:{id}";

    public async Task<bool> HopLeAsync(int nguoiDungId, string? dauBaoMat, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(dauBaoMat)) return false;
        if (!cache.TryGetValue(Khoa(nguoiDungId), out TrangThaiPhien? tt) || tt is null)
        {
            await using var db = await dbFactory.CreateDbContextAsync(ct);
            var u = await db.Users.AsNoTracking()
                .Where(x => x.Id == nguoiDungId)
                .Select(x => new { x.DangHoatDong, x.SecurityStamp })
                .FirstOrDefaultAsync(ct);
            tt = u is null
                ? new TrangThaiPhien(false, string.Empty)
                : new TrangThaiPhien(u.DangHoatDong, JwtTokenService.DauBaoMat(u.SecurityStamp));
            cache.Set(Khoa(nguoiDungId), tt, ThoiGianCache);
        }
        return tt.DangHoatDong && string.Equals(tt.DauBaoMat, dauBaoMat, StringComparison.Ordinal);
    }

    public void XoaCache(int nguoiDungId) => cache.Remove(Khoa(nguoiDungId));
}
