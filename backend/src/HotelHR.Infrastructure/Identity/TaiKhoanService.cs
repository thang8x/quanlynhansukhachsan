using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using HotelHR.Application.Common;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Infrastructure.Identity;

/// <summary>Quản lý tài khoản (FR-TK-01…05, 08; BR-17/18) – 02 §6. Phần đọc + tạo/sửa; trạng thái ở file partial.</summary>
public sealed partial class TaiKhoanService(
    UserManager<NguoiDung> userManager,
    AppDbContext db,
    ICurrentUser user,
    IKiemTraPhienService phien,
    TimeProvider time) : ITaiKhoanService
{
    public const int DoDaiTenDangNhap = 50;
    public const int DoDaiHoTen = 150;
    public const int DoDaiEmail = 256;
    public const int DoDaiGhiChu = 500;

    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    [GeneratedRegex(@"^[a-zA-Z0-9._-]{3,50}$")] private static partial Regex MauTenDangNhap();
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")] private static partial Regex MauEmail();

    // ── Đọc ──
    public IQueryable<TaiKhoanDto> DanhSach(TieuChiTaiKhoan tieuChi)
    {
        var q = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(tieuChi.TimKiem))
        {
            var tk = tieuChi.TimKiem.Trim().ToLower();
            q = q.Where(u => u.UserName!.ToLower().Contains(tk) || u.HoTen.ToLower().Contains(tk)
                || (u.Email != null && u.Email.ToLower().Contains(tk)));
        }
        if (tieuChi.VaiTroId is int vaiTroId)
            q = q.Where(u => db.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == vaiTroId));
        if (tieuChi.DangHoatDong is bool hoatDong)
            q = q.Where(u => u.DangHoatDong == hoatDong);
        return ChieuDto(q.OrderBy(u => u.UserName).ThenBy(u => u.Id));
    }

    private static IQueryable<TaiKhoanDto> ChieuDto(IQueryable<NguoiDung> q) => q.Select(u => new TaiKhoanDto(
        u.Id, u.UserName!, u.HoTen, u.Email, u.NhanVienId, u.DangHoatDong, u.LockoutEnd, u.BatBuocDoiMatKhau,
        u.LanDangNhapCuoi, u.NgayTao, u.GhiChu, u.ConcurrencyStamp ?? string.Empty));

    public async Task<TaiKhoanDto> ChiTietAsync(int id, CancellationToken ct = default) =>
        await ChieuDto(db.Users.AsNoTracking().Where(u => u.Id == id)).FirstOrDefaultAsync(ct)
        ?? throw KhongTonTai();

    public async Task<ILookup<int, VaiTroTomTatDto>> VaiTroTheoTaiKhoanAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default)
    {
        var ds = await db.UserRoles.AsNoTracking()
            .Where(ur => dsId.Contains(ur.UserId))
            .Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Id, r.Name, r.TenHienThi, r.ThuTu })
            .OrderBy(x => x.ThuTu).ThenBy(x => x.Id)
            .ToListAsync(ct);
        return ds.ToLookup(x => x.UserId, x => new VaiTroTomTatDto(x.Id, x.Name!, x.TenHienThi));
    }

    public IQueryable<NhatKyDangNhapDto> NhatKyDangNhap(TieuChiNhatKy tieuChi)
    {
        var q = db.NhatKyDangNhap.AsNoTracking();
        if (tieuChi.NguoiDungId is int id) q = q.Where(x => x.NguoiDungId == id);
        if (tieuChi.TuNgay is DateOnly tu)
        {
            var tuLuc = tu.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(x => x.ThoiDiem >= tuLuc);
        }
        if (tieuChi.DenNgay is DateOnly den)
        {
            var truocLuc = den.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(x => x.ThoiDiem < truocLuc);
        }
        if (tieuChi.ThanhCong is bool tc) q = q.Where(x => x.ThanhCong == tc);
        return q.OrderByDescending(x => x.ThoiDiem).ThenByDescending(x => x.Id)
            .Select(x => new NhatKyDangNhapDto(
                x.Id, x.NguoiDungId, x.TenDangNhap, x.ThoiDiem, x.ThanhCong, x.LyDoThatBai, x.DiaChiIP, x.UserAgent));
    }

    // ── Tạo / sửa ──
    public async Task<KetQuaMatKhauTamDto> TaoAsync(TaoTaiKhoanLenh lenh, CancellationToken ct = default)
    {
        var ten = KiemTra.BatBuoc(lenh.TenDangNhap, "tên đăng nhập", DoDaiTenDangNhap);
        if (!MauTenDangNhap().IsMatch(ten))
            throw new LoiNghiepVuException(KiemTra.MaLoi,
                "Tên đăng nhập 3–50 ký tự, chỉ gồm chữ không dấu, số, dấu chấm, gạch dưới, gạch ngang.");
        if (await userManager.FindByNameAsync(ten) is not null)
            throw new LoiNghiepVuException(MaLoiTaiKhoan.TenDangNhapDaTonTai, "Tên đăng nhập đã tồn tại.");

        var tenNhanVien = await KiemTraLienKetNhanVienAsync(lenh.NhanVienId, null, ct);
        var hoTen = KiemTra.TuyChon(lenh.HoTen, "họ tên", DoDaiHoTen) ?? tenNhanVien
            ?? throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập họ tên.");
        var vaiTro = await DocVaiTroAsync(lenh.VaiTroIds, ct);

        var matKhau = MatKhauTam.Sinh(userManager.Options.Password);
        var nd = new NguoiDung
        {
            UserName = ten,
            HoTen = hoTen,
            Email = Email(lenh.Email),
            NhanVienId = lenh.NhanVienId,
            GhiChu = KiemTra.TuyChon(lenh.GhiChu, "ghi chú", DoDaiGhiChu),
            NgayTao = time.GetUtcNow().UtcDateTime,
            BatBuocDoiMatKhau = true,
            DangHoatDong = true,
        };

        // Không mở transaction thủ công: SQL Server bật EnableRetryOnFailure (không cho user transaction).
        // UserManager tự lưu từng bước ⇒ bước sau lỗi thì xóa tài khoản vừa tạo (bù trừ).
        DamBao(await userManager.CreateAsync(nd, matKhau));
        try
        {
            DamBao(await userManager.AddToRolesAsync(nd, vaiTro.Select(v => v.Name!)));
            GhiAudit(nd.Id, HanhDongAudit.Them, new
            {
                HanhDong = "TaoTaiKhoan", TenDangNhap = ten, nd.NhanVienId, VaiTro = vaiTro.Select(v => v.Name),
            });
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            await userManager.DeleteAsync(nd);
            throw;
        }
        return new KetQuaMatKhauTamDto(await ChiTietAsync(nd.Id, ct), matKhau);
    }

    public async Task<TaiKhoanDto> CapNhatAsync(CapNhatTaiKhoanLenh lenh, CancellationToken ct = default)
    {
        var nd = await TimAsync(lenh.Id);
        KiemTraPhienBan(nd, lenh.RowVersion);
        var tenNhanVien = await KiemTraLienKetNhanVienAsync(lenh.NhanVienId, nd.Id, ct);
        var cu = new { nd.HoTen, nd.Email, nd.NhanVienId };

        nd.HoTen = KiemTra.TuyChon(lenh.HoTen, "họ tên", DoDaiHoTen) ?? tenNhanVien
            ?? throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập họ tên.");
        nd.Email = Email(lenh.Email);
        nd.GhiChu = KiemTra.TuyChon(lenh.GhiChu, "ghi chú", DoDaiGhiChu);
        var doiLienKet = nd.NhanVienId != lenh.NhanVienId;
        nd.NhanVienId = lenh.NhanVienId;

        DamBao(await userManager.UpdateAsync(nd));
        // Đổi liên kết NV ⇒ claim nhan_vien (phạm vi dữ liệu) đổi: đổi dấu bảo mật để access token cũ bị từ chối,
        // client làm mới phiên và nhận claim mới.
        if (doiLienKet)
        {
            DamBao(await userManager.UpdateSecurityStampAsync(nd));
            phien.XoaCache(nd.Id);
        }
        GhiAudit(nd.Id, HanhDongAudit.Sua, new { HanhDong = "CapNhatTaiKhoan", Cu = cu, Moi = new { nd.HoTen, nd.Email, nd.NhanVienId } });
        await db.SaveChangesAsync(ct);
        return await ChiTietAsync(nd.Id, ct);
    }

    // ── Hỗ trợ ──
    /// <summary>BR-17: NV tồn tại, chưa nghỉ việc, chưa liên kết tài khoản khác. Trả họ tên NV (mặc định họ tên tài khoản).</summary>
    private async Task<string?> KiemTraLienKetNhanVienAsync(int? nhanVienId, int? boQuaTaiKhoanId, CancellationToken ct)
    {
        if (nhanVienId is not int id) return null;
        var nv = await db.NhanVien.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new { x.HoTen, x.TrangThai }).FirstOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(KiemTra.MaLoi, "Nhân viên liên kết không tồn tại.");
        if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw new LoiNghiepVuException(MaLoiTaiKhoan.NhanVienDaNghiViec, "Nhân viên đã nghỉ việc – không liên kết tài khoản.");
        if (await db.Users.AnyAsync(u => u.NhanVienId == id && u.Id != boQuaTaiKhoanId, ct))
            throw new LoiNghiepVuException(MaLoiTaiKhoan.NhanVienDaCoTaiKhoan, "Nhân viên đã có tài khoản.");
        return nv.HoTen;
    }

    private async Task<List<VaiTro>> DocVaiTroAsync(IReadOnlyList<int> ids, CancellationToken ct)
    {
        var dsId = ids.Distinct().ToList();
        if (dsId.Count == 0) throw new LoiNghiepVuException(KiemTra.MaLoi, "Chọn ít nhất một vai trò.");
        var ds = await db.Roles.Where(r => dsId.Contains(r.Id)).ToListAsync(ct);
        if (ds.Count != dsId.Count)
            throw new LoiNghiepVuException(MaLoiTaiKhoan.VaiTroKhongTonTai, "Vai trò không tồn tại.");
        return ds;
    }

    private static string? Email(string? email)
    {
        var e = KiemTra.TuyChon(email, "email", DoDaiEmail);
        if (e is not null && !MauEmail().IsMatch(e)) throw new LoiNghiepVuException(KiemTra.MaLoi, "Email không hợp lệ.");
        return e;
    }

    private async Task<NguoiDung> TimAsync(int id) =>
        await userManager.FindByIdAsync(id.ToString(System.Globalization.CultureInfo.InvariantCulture)) ?? throw KhongTonTai();

    private static LoiNghiepVuException KhongTonTai() =>
        new(MaLoiTaiKhoan.TaiKhoanKhongTonTai, "Tài khoản không tồn tại.");

    private static void KiemTraPhienBan(NguoiDung nd, string rowVersion)
    {
        if (!string.Equals(nd.ConcurrencyStamp, rowVersion, StringComparison.Ordinal))
            throw new LoiNghiepVuException(DongThoi.MaLoi, "Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại.");
    }

    private static void DamBao(IdentityResult kq)
    {
        if (kq.Succeeded) return;
        if (kq.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure)))
            throw new LoiNghiepVuException(DongThoi.MaLoi, "Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại.");
        throw new LoiNghiepVuException(KiemTra.MaLoi, string.Join(" ", kq.Errors.Select(e => e.Description)));
    }

    private void GhiAudit(int nguoiDungId, HanhDongAudit hanhDong, object giaTri) =>
        db.AuditLog.Add(new AuditLog
        {
            ThoiDiem = time.GetUtcNow().UtcDateTime,
            NguoiThucHien = user.TenDangNhap,
            TenBang = "NguoiDung",
            KhoaChinh = nguoiDungId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            HanhDong = hanhDong,
            GiaTriMoi = JsonSerializer.Serialize(giaTri, JsonOptions), // không bao giờ chứa mật khẩu
        });
}
