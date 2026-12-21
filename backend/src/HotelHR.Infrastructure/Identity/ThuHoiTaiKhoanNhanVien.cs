using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Infrastructure.Identity;

/// <summary>
/// Thôi việc (BR-16): khóa tài khoản liên kết + đổi SecurityStamp (access token cũ bị từ chối – NK-03) + thu hồi refresh
/// token. Không qua <c>UserManager</c> để không SaveChanges giữa chừng – mọi thay đổi nằm trong transaction áp dụng QĐ.
/// </summary>
public sealed class ThuHoiTaiKhoanNhanVien(AppDbContext db, IKiemTraPhienService phien, TimeProvider time)
    : IThuHoiTaiKhoanNhanVien
{
    public async Task<int?> VoHieuHoaAsync(int nhanVienId, CancellationToken ct = default)
    {
        var nd = await db.Users.FirstOrDefaultAsync(u => u.NhanVienId == nhanVienId, ct);
        if (nd is null) return null;

        nd.DangHoatDong = false;
        nd.SecurityStamp = Guid.NewGuid().ToString("N").ToUpperInvariant();
        nd.ConcurrencyStamp = Guid.NewGuid().ToString();
        var now = time.GetUtcNow().UtcDateTime;
        await db.RefreshToken
            .Where(x => x.NguoiDungId == nd.Id && x.ThuHoiLuc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ThuHoiLuc, now), ct);
        return nd.Id;
    }

    public async Task<TaiKhoanNhanVienDto?> TaiKhoanCuaNhanVienAsync(int nhanVienId, CancellationToken ct = default) =>
        await db.Users.AsNoTracking().Where(u => u.NhanVienId == nhanVienId)
            .Select(u => new TaiKhoanNhanVienDto(u.Id, u.UserName ?? "", u.DangHoatDong)).FirstOrDefaultAsync(ct);

    public async Task<int?> VoHieuVaGoLienKetAsync(int nhanVienId, CancellationToken ct = default)
    {
        var id = await VoHieuHoaAsync(nhanVienId, ct);
        if (id is not null)
            (await db.Users.FirstAsync(u => u.Id == id, ct)).NhanVienId = null;
        return id;
    }

    public void XoaCachePhien(int nguoiDungId) => phien.XoaCache(nguoiDungId);
}
