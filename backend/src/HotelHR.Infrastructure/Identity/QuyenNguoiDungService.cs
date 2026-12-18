using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Infrastructure.Identity;

/// <summary>
/// Đọc nhóm giao diện (VaiTro.NhomGiaoDien) và ma trận quyền (VaiTroQuyen, đã lọc xóa mềm) của mọi vai trò
/// người dùng đang giữ, rồi gộp bằng <see cref="PhanQuyenGiaoDien"/>.
/// </summary>
public sealed class QuyenNguoiDungService(AppDbContext db) : IQuyenNguoiDungService
{
    public async Task<QuyenNguoiDung> LayAsync(int nguoiDungId, CancellationToken ct = default)
    {
        var vaiTroIds = db.UserRoles.Where(x => x.UserId == nguoiDungId).Select(x => x.RoleId);

        var nhom = await db.Roles
            .Where(r => vaiTroIds.Contains(r.Id))
            .Select(r => r.NhomGiaoDien)
            .ToListAsync(ct);

        var cap = await db.VaiTroQuyen
            .Where(x => vaiTroIds.Contains(x.VaiTroId))
            .Select(x => new { x.Quyen.Ma, x.PhamVi })
            .ToListAsync(ct);

        return new QuyenNguoiDung(
            PhanQuyenGiaoDien.XacDinhNhom(nhom),
            PhanQuyenGiaoDien.GopQuyen(cap.Select(x => (x.Ma, x.PhamVi))));
    }
}
