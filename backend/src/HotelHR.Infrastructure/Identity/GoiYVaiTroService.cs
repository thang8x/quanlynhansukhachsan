using HotelHR.Application.Common;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Infrastructure.Identity;

public sealed class GoiYVaiTroService(AppDbContext db, ICurrentUser user) : IGoiYVaiTroService
{
    public async Task<GoiYGanVaiTroDto?> GoiYAsync(QuyetDinhDto qd, CancellationToken ct = default)
    {
        if (qd.Loai != LoaiQuyetDinh.BoNhiem || qd.TrangThai != TrangThaiQuyetDinh.DaApDung) return null;
        if (!user.CoQuyen(DanhSachQuyen.TaiKhoanQuanLy) || qd.ChucVuId is not int chucVuId) return null;

        var vaiTroId = await db.ChucVu.AsNoTracking().Where(c => c.Id == chucVuId)
            .Select(c => c.VaiTroGoiYId).FirstOrDefaultAsync(ct);
        if (vaiTroId is not int vtId) return null;
        var tk = await db.Users.AsNoTracking().Where(u => u.NhanVienId == qd.NhanVienId && u.DangHoatDong)
            .Select(u => new { u.Id, u.UserName }).FirstOrDefaultAsync(ct);
        if (tk is null) return null;

        var hienTai = await db.UserRoles.AsNoTracking().Where(ur => ur.UserId == tk.Id).Select(ur => ur.RoleId).ToListAsync(ct);
        if (hienTai.Contains(vtId)) return null;
        var vaiTro = await db.Roles.AsNoTracking().Where(r => r.Id == vtId)
            .Select(r => new { r.Id, Ten = r.TenHienThi }).FirstOrDefaultAsync(ct);
        return vaiTro is null ? null : new GoiYGanVaiTroDto(tk.Id, tk.UserName!, vaiTro.Id, vaiTro.Ten, hienTai);
    }
}
