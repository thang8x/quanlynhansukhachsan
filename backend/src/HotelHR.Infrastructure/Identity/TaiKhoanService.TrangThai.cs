using HotelHR.Application.Common;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Infrastructure.Identity;

/// <summary>Khóa / mở khóa, đặt lại mật khẩu, gán vai trò (FR-TK-03…05) và chốt chặn BR-18.</summary>
public sealed partial class TaiKhoanService
{
    public async Task<TaiKhoanDto> KhoaAsync(int id, CancellationToken ct = default)
    {
        if (id == user.Id)
            throw new LoiNghiepVuException(MaLoiTaiKhoan.KhongTheTuKhoa, "Không thể tự khóa tài khoản của chính mình.");
        var nd = await TimAsync(id);
        if (!nd.DangHoatDong) return await ChiTietAsync(id, ct);
        if (await LaAdminAsync(id, ct) && await SoAdminHoatDongKhacAsync(id, ct) == 0)
            throw LoiAdminCuoi();

        nd.DangHoatDong = false;
        DamBao(await userManager.UpdateAsync(nd));
        await ThuHoiPhienAsync(nd, ct);
        GhiAudit(id, HanhDongAudit.Sua, new { HanhDong = "KhoaTaiKhoan" });
        await db.SaveChangesAsync(ct);
        return await ChiTietAsync(id, ct);
    }

    public async Task<TaiKhoanDto> MoKhoaAsync(int id, CancellationToken ct = default)
    {
        var nd = await TimAsync(id);
        if (nd.NhanVienId is int nvId && await db.NhanVien.AnyAsync(x => x.Id == nvId && x.TrangThai == TrangThaiNhanVien.DaNghiViec, ct))
            throw new LoiNghiepVuException(MaLoiTaiKhoan.NhanVienDaNghiViec,
                "Nhân viên liên kết đã nghỉ việc – gỡ liên kết trước khi mở khóa.");

        nd.DangHoatDong = true;
        DamBao(await userManager.UpdateAsync(nd));
        DamBao(await userManager.SetLockoutEndDateAsync(nd, null));
        DamBao(await userManager.ResetAccessFailedCountAsync(nd));
        phien.XoaCache(id);
        GhiAudit(id, HanhDongAudit.Sua, new { HanhDong = "MoKhoaTaiKhoan" });
        await db.SaveChangesAsync(ct);
        return await ChiTietAsync(id, ct);
    }

    public async Task<KetQuaMatKhauTamDto> DatLaiMatKhauAsync(int id, CancellationToken ct = default)
    {
        var nd = await TimAsync(id);
        var matKhau = MatKhauTam.Sinh(userManager.Options.Password);
        if (await userManager.HasPasswordAsync(nd)) DamBao(await userManager.RemovePasswordAsync(nd));
        DamBao(await userManager.AddPasswordAsync(nd, matKhau));

        nd.BatBuocDoiMatKhau = true;
        DamBao(await userManager.UpdateAsync(nd));
        DamBao(await userManager.SetLockoutEndDateAsync(nd, null));
        DamBao(await userManager.ResetAccessFailedCountAsync(nd));
        await ThuHoiPhienAsync(nd, ct);
        GhiAudit(id, HanhDongAudit.Sua, new { HanhDong = "DatLaiMatKhau" }); // không lưu mật khẩu
        await db.SaveChangesAsync(ct);
        return new KetQuaMatKhauTamDto(await ChiTietAsync(id, ct), matKhau);
    }

    public async Task<TaiKhoanDto> GanVaiTroAsync(int id, IReadOnlyList<int> vaiTroIds, CancellationToken ct = default)
    {
        var nd = await TimAsync(id);
        var moi = await DocVaiTroAsync(vaiTroIds, ct);
        var tenMoi = moi.Select(v => v.Name!).ToHashSet(StringComparer.Ordinal);
        var tenCu = (await userManager.GetRolesAsync(nd)).ToHashSet(StringComparer.Ordinal);

        var goAdmin = tenCu.Contains(VaiTroHeThong.Admin) && !tenMoi.Contains(VaiTroHeThong.Admin);
        if (goAdmin && nd.DangHoatDong && await SoAdminHoatDongKhacAsync(id, ct) == 0)
            throw LoiAdminCuoi();

        var go = tenCu.Except(tenMoi).ToList();
        var them = tenMoi.Except(tenCu).ToList();
        if (go.Count == 0 && them.Count == 0) return await ChiTietAsync(id, ct);
        if (go.Count > 0) DamBao(await userManager.RemoveFromRolesAsync(nd, go));
        if (them.Count > 0) DamBao(await userManager.AddToRolesAsync(nd, them));

        // Đổi dấu bảo mật (không thu hồi refresh token): access token cũ bị từ chối, client làm mới phiên
        // và nhận ngay vai trò/quyền mới mà không phải đăng nhập lại.
        DamBao(await userManager.UpdateSecurityStampAsync(nd));
        phien.XoaCache(id);
        GhiAudit(id, HanhDongAudit.Sua, new { HanhDong = "GanVaiTro", Go = go, Them = them });
        await db.SaveChangesAsync(ct);
        return await ChiTietAsync(id, ct);
    }

    /// <summary>Đổi SecurityStamp + thu hồi mọi refresh token ⇒ đăng xuất mọi thiết bị (access token cũ bị từ chối – NK-03).</summary>
    private async Task ThuHoiPhienAsync(NguoiDung nd, CancellationToken ct)
    {
        DamBao(await userManager.UpdateSecurityStampAsync(nd));
        var now = time.GetUtcNow().UtcDateTime;
        await db.RefreshToken
            .Where(x => x.NguoiDungId == nd.Id && x.ThuHoiLuc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ThuHoiLuc, now), ct);
        phien.XoaCache(nd.Id);
    }

    private Task<bool> LaAdminAsync(int id, CancellationToken ct) =>
        db.UserRoles.AnyAsync(ur => ur.UserId == id && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == VaiTroHeThong.Admin), ct);

    /// <summary>BR-18: số tài khoản Admin đang hoạt động, trừ <paramref name="boQuaId"/>.</summary>
    private Task<int> SoAdminHoatDongKhacAsync(int boQuaId, CancellationToken ct) =>
        db.Users.CountAsync(u => u.Id != boQuaId && u.DangHoatDong
            && db.UserRoles.Any(ur => ur.UserId == u.Id && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == VaiTroHeThong.Admin)), ct);

    private static LoiNghiepVuException LoiAdminCuoi() =>
        new(MaLoiTaiKhoan.KhongTheGoQuyenQuanTri, "Hệ thống phải còn ít nhất một tài khoản Quản trị đang hoạt động.");
}
