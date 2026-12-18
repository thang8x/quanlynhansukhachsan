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

/// <summary>Vai trò & ma trận quyền (FR-TK-06/07, BR-18) – 02 §6.</summary>
public sealed partial class VaiTroService(
    RoleManager<VaiTro> roleManager, AppDbContext db, ICurrentUser user, TimeProvider time) : IVaiTroService
{
    public const int DoDaiMa = 50;
    public const int DoDaiTen = 100;
    public const int DoDaiMoTa = 500;

    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9_]{1,49}$")] private static partial Regex MauMa();

    public async Task<IReadOnlyList<VaiTroChiTietDto>> DanhSachAsync(CancellationToken ct = default) =>
        await db.Roles.AsNoTracking()
            .OrderBy(r => r.ThuTu).ThenBy(r => r.Id)
            .Select(r => new VaiTroChiTietDto(
                r.Id, r.Name!, r.TenHienThi, r.MoTa, r.LaHeThong, r.NhomGiaoDien,
                db.UserRoles.Count(ur => ur.RoleId == r.Id), r.ConcurrencyStamp ?? string.Empty))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<QuyenDto>> DanhSachQuyenAsync(CancellationToken ct = default) =>
        await db.Quyen.AsNoTracking().OrderBy(q => q.Id)
            .Select(q => new QuyenDto(q.Id, q.Ma, q.Ten, q.PhanHe, q.CoPhamVi)).ToListAsync(ct);

    public async Task<IReadOnlyList<QuyenCuaVaiTroDto>> MaTranAsync(int vaiTroId, CancellationToken ct = default)
    {
        var vaiTro = await TimAsync(vaiTroId, ct);
        var laAdmin = vaiTro.Name == VaiTroHeThong.Admin;
        var tatCa = await DanhSachQuyenAsync(ct);
        var cap = await db.VaiTroQuyen.AsNoTracking().Where(x => x.VaiTroId == vaiTroId)
            .ToDictionaryAsync(x => x.QuyenId, x => x.PhamVi, ct);
        return [.. tatCa.Select(q => new QuyenCuaVaiTroDto(
            q,
            cap.ContainsKey(q.Id),
            cap.TryGetValue(q.Id, out var pv) ? pv : null,
            laAdmin && DanhSachQuyen.KhongTheGoKhoiAdmin.Contains(q.Ma)))];
    }

    public async Task<VaiTroChiTietDto> TaoAsync(TaoVaiTroLenh lenh, CancellationToken ct = default)
    {
        var ma = KiemTra.BatBuoc(lenh.Ma, "mã vai trò", DoDaiMa);
        if (!MauMa().IsMatch(ma))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mã vai trò bắt đầu bằng chữ, chỉ gồm chữ không dấu, số, gạch dưới.");
        if (await roleManager.RoleExistsAsync(ma))
            throw new LoiNghiepVuException(MaLoiTaiKhoan.MaVaiTroDaTonTai, "Mã vai trò đã tồn tại.");

        var thuTu = await db.Roles.MaxAsync(r => (int?)r.ThuTu, ct) ?? 0;
        var vaiTro = new VaiTro
        {
            Name = ma,
            TenHienThi = KiemTra.BatBuoc(lenh.TenHienThi, "tên vai trò", DoDaiTen),
            MoTa = KiemTra.TuyChon(lenh.MoTa, "mô tả", DoDaiMoTa),
            NhomGiaoDien = lenh.NhomGiaoDien,
            LaHeThong = false,
            ThuTu = thuTu + 1,
        };
        DamBao(await roleManager.CreateAsync(vaiTro));
        GhiAudit(vaiTro.Id, HanhDongAudit.Them, new { HanhDong = "TaoVaiTro", Ma = ma, vaiTro.NhomGiaoDien });
        await db.SaveChangesAsync(ct);
        return await ChiTietAsync(vaiTro.Id, ct);
    }

    /// <summary>Vai trò hệ thống: chỉ sửa tên hiển thị, mô tả (mã, nhóm giao diện cố định).</summary>
    public async Task<VaiTroChiTietDto> CapNhatAsync(CapNhatVaiTroLenh lenh, CancellationToken ct = default)
    {
        var vaiTro = await TimAsync(lenh.Id, ct);
        if (!string.Equals(vaiTro.ConcurrencyStamp, lenh.RowVersion, StringComparison.Ordinal))
            throw new LoiNghiepVuException(DongThoi.MaLoi, "Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại.");
        if (vaiTro.LaHeThong && vaiTro.NhomGiaoDien != lenh.NhomGiaoDien)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Không đổi nhóm giao diện của vai trò hệ thống.");

        var cu = new { vaiTro.TenHienThi, vaiTro.MoTa, vaiTro.NhomGiaoDien };
        vaiTro.TenHienThi = KiemTra.BatBuoc(lenh.TenHienThi, "tên vai trò", DoDaiTen);
        vaiTro.MoTa = KiemTra.TuyChon(lenh.MoTa, "mô tả", DoDaiMoTa);
        vaiTro.NhomGiaoDien = lenh.NhomGiaoDien;
        DamBao(await roleManager.UpdateAsync(vaiTro));
        GhiAudit(vaiTro.Id, HanhDongAudit.Sua, new { HanhDong = "CapNhatVaiTro", Cu = cu });
        await db.SaveChangesAsync(ct);
        return await ChiTietAsync(vaiTro.Id, ct);
    }

    public async Task<int> XoaAsync(int id, CancellationToken ct = default)
    {
        var vaiTro = await TimAsync(id, ct);
        if (vaiTro.LaHeThong)
            throw new LoiNghiepVuException(MaLoiTaiKhoan.VaiTroHeThongKhongXoaDuoc, "Không thể xóa vai trò hệ thống.");
        if (await db.UserRoles.AnyAsync(ur => ur.RoleId == id, ct))
            throw new LoiNghiepVuException(MaLoiTaiKhoan.VaiTroDangDuocGan, "Vai trò đang được gán cho tài khoản – gỡ trước khi xóa.");

        // Xóa hẳn dòng ma trận (kể cả đã xóa mềm) để không vướng FK; ExecuteDelete bỏ qua interceptor xóa mềm.
        await db.VaiTroQuyen.IgnoreQueryFilters().Where(x => x.VaiTroId == id).ExecuteDeleteAsync(ct);
        DamBao(await roleManager.DeleteAsync(vaiTro));
        GhiAudit(id, HanhDongAudit.Xoa, new { HanhDong = "XoaVaiTro", Ma = vaiTro.Name });
        await db.SaveChangesAsync(ct);
        return id;
    }

    public async Task<IReadOnlyList<QuyenCuaVaiTroDto>> CapNhatQuyenAsync(
        int vaiTroId, IReadOnlyList<QuyenVaiTroLenh> quyen, CancellationToken ct = default)
    {
        var vaiTro = await TimAsync(vaiTroId, ct);
        if (quyen.Select(q => q.QuyenId).Distinct().Count() != quyen.Count)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Danh sách quyền bị trùng.");

        var tatCa = await db.Quyen.AsNoTracking().ToDictionaryAsync(q => q.Id, ct);
        var moi = new Dictionary<int, PhamViDuLieu>();
        foreach (var q in quyen)
        {
            if (!tatCa.TryGetValue(q.QuyenId, out var dinhNghia))
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Quyền không tồn tại.");
            var phamVi = q.PhamVi ?? PhamViDuLieu.ToanKhachSan;
            if (!dinhNghia.CoPhamVi && phamVi != PhamViDuLieu.ToanKhachSan)
                throw new LoiNghiepVuException(MaLoiTaiKhoan.PhamViKhongHopLe,
                    $"Quyền “{dinhNghia.Ten}” chỉ áp dụng phạm vi toàn khách sạn.");
            moi[q.QuyenId] = phamVi;
        }

        // BR-18: Admin luôn giữ quyền quản trị tài khoản & vai trò, phạm vi toàn KS.
        if (vaiTro.Name == VaiTroHeThong.Admin)
            foreach (var ma in DanhSachQuyen.KhongTheGoKhoiAdmin)
            {
                var id = tatCa.Values.Single(q => q.Ma == ma).Id;
                if (!moi.TryGetValue(id, out var pv) || pv != PhamViDuLieu.ToanKhachSan)
                    throw new LoiNghiepVuException(MaLoiTaiKhoan.KhongTheGoQuyenQuanTri,
                        "Không thể gỡ quyền quản trị tài khoản / vai trò khỏi vai trò Quản trị.");
            }

        var hienTai = await db.VaiTroQuyen.Where(x => x.VaiTroId == vaiTroId).ToListAsync(ct);
        var go = hienTai.Where(x => !moi.ContainsKey(x.QuyenId)).ToList();
        var sua = hienTai.Where(x => moi.TryGetValue(x.QuyenId, out var pv) && pv != x.PhamVi).ToList();
        var them = moi.Keys.Except(hienTai.Select(x => x.QuyenId)).ToList();
        if (go.Count + sua.Count + them.Count == 0) return await MaTranAsync(vaiTroId, ct);

        var nhatKy = new
        {
            HanhDong = "CapNhatQuyenVaiTro",
            VaiTro = vaiTro.Name,
            Go = go.Select(x => tatCa[x.QuyenId].Ma),
            Sua = sua.Select(x => new { Ma = tatCa[x.QuyenId].Ma, Cu = x.PhamVi, Moi = moi[x.QuyenId] }),
            Them = them.Select(id => new { Ma = tatCa[id].Ma, PhamVi = moi[id] }),
        };
        db.VaiTroQuyen.RemoveRange(go); // interceptor ⇒ xóa mềm; index duy nhất lọc DaXoa nên thêm lại được
        foreach (var x in sua) x.PhamVi = moi[x.QuyenId];
        db.VaiTroQuyen.AddRange(them.Select(id => new VaiTroQuyen { VaiTroId = vaiTroId, QuyenId = id, PhamVi = moi[id] }));
        GhiAudit(vaiTroId, HanhDongAudit.Sua, nhatKy); // một bản ghi chứa toàn bộ diff (FR-TK-07)
        await db.SaveChangesAsync(ct);
        return await MaTranAsync(vaiTroId, ct);
    }

    private async Task<VaiTroChiTietDto> ChiTietAsync(int id, CancellationToken ct) =>
        (await DanhSachAsync(ct)).Single(v => v.Id == id);

    private async Task<VaiTro> TimAsync(int id, CancellationToken ct) =>
        await db.Roles.FirstOrDefaultAsync(r => r.Id == id, ct)
        ?? throw new LoiNghiepVuException(MaLoiTaiKhoan.VaiTroKhongTonTai, "Vai trò không tồn tại.");

    private static void DamBao(IdentityResult kq)
    {
        if (kq.Succeeded) return;
        if (kq.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure)))
            throw new LoiNghiepVuException(DongThoi.MaLoi, "Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại.");
        throw new LoiNghiepVuException(KiemTra.MaLoi, string.Join(" ", kq.Errors.Select(e => e.Description)));
    }

    private void GhiAudit(int vaiTroId, HanhDongAudit hanhDong, object giaTri) =>
        db.AuditLog.Add(new AuditLog
        {
            ThoiDiem = time.GetUtcNow().UtcDateTime,
            NguoiThucHien = user.TenDangNhap,
            TenBang = "VaiTro",
            KhoaChinh = vaiTroId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            HanhDong = hanhDong,
            GiaTriMoi = JsonSerializer.Serialize(giaTri, JsonOptions),
        });
}
