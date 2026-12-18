using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Identity;

public sealed class AuthService(
    UserManager<NguoiDung> userManager,
    AppDbContext db,
    IJwtTokenService jwt,
    IQuyenNguoiDungService quyenNguoiDung,
    IThongTinYeuCau yeuCau,
    IOptions<JwtOptions> options,
    IKiemTraPhienService phien,
    TimeProvider time) : IAuthService
{
    public const string MaDangNhapThatBai = "DANG_NHAP_THAT_BAI";
    public const string MaTaiKhoanBiKhoa = "TAI_KHOAN_BI_KHOA";
    public const string MaRefreshTokenKhongHopLe = "REFRESH_TOKEN_KHONG_HOP_LE";
    /// <summary>Chỉ ghi nhật ký – người dùng nhận <see cref="MaDangNhapThatBai"/> để không lộ trạng thái tài khoản.</summary>
    public const string MaTaiKhoanVoHieuHoa = "TAI_KHOAN_VO_HIEU_HOA";
    public const string MaMatKhauMoiTrungCu = "MAT_KHAU_MOI_TRUNG_CU";
    public const string MaMatKhauCuKhongDung = "MAT_KHAU_CU_KHONG_DUNG";
    public const string MaMatKhauKhongDatYeuCau = "MAT_KHAU_KHONG_DAT_YEU_CAU";

    private const string ThongDiepSaiThongTin = "Tên đăng nhập hoặc mật khẩu không đúng.";

    public async Task<KetQuaDangNhap> DangNhapAsync(string tenDangNhap, string matKhau, CancellationToken ct = default)
    {
        tenDangNhap = tenDangNhap.Trim();
        var user = await userManager.FindByNameAsync(tenDangNhap);
        if (user is null)
            await TuChoiAsync(tenDangNhap, null, MaDangNhapThatBai, MaDangNhapThatBai, ThongDiepSaiThongTin, ct);

        if (!user!.DangHoatDong)
            await TuChoiAsync(tenDangNhap, user.Id, MaTaiKhoanVoHieuHoa, MaDangNhapThatBai, ThongDiepSaiThongTin, ct);

        if (await userManager.IsLockedOutAsync(user))
            await TuChoiAsync(tenDangNhap, user.Id, MaTaiKhoanBiKhoa, MaTaiKhoanBiKhoa,
                "Tài khoản tạm khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau.", ct);

        if (!await userManager.CheckPasswordAsync(user, matKhau))
        {
            await userManager.AccessFailedAsync(user);
            await TuChoiAsync(tenDangNhap, user.Id, MaDangNhapThatBai, MaDangNhapThatBai, ThongDiepSaiThongTin, ct);
        }

        await userManager.ResetAccessFailedCountAsync(user);
        var now = time.GetUtcNow().UtcDateTime;
        user.LanDangNhapCuoi = now;
        ThemNhatKy(tenDangNhap, user.Id, lyDoThatBai: null, now);
        return await PhatHanhTokenAsync(user, ct); // lưu nhật ký + LanDangNhapCuoi cùng refresh token
    }

    /// <summary>Ghi nhật ký thất bại (lưu ngay) rồi ném lỗi nghiệp vụ.</summary>
    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    private async Task TuChoiAsync(
        string tenDangNhap, int? nguoiDungId, string lyDoNhatKy, string maLoi, string thongDiep, CancellationToken ct)
    {
        ThemNhatKy(tenDangNhap, nguoiDungId, lyDoNhatKy, time.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);
        throw new LoiNghiepVuException(maLoi, thongDiep);
    }

    private void ThemNhatKy(string tenDangNhap, int? nguoiDungId, string? lyDoThatBai, DateTime thoiDiem) =>
        db.NhatKyDangNhap.Add(new NhatKyDangNhap
        {
            TenDangNhap = Cat(tenDangNhap, 256),
            NguoiDungId = nguoiDungId,
            ThoiDiem = thoiDiem,
            ThanhCong = lyDoThatBai is null,
            LyDoThatBai = lyDoThatBai,
            DiaChiIP = Cat(yeuCau.DiaChiIP, 45),
            UserAgent = Cat(yeuCau.UserAgent, 500),
        });

    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(giaTri))]
    private static string? Cat(string? giaTri, int toiDa) =>
        giaTri is { Length: var n } && n > toiDa ? giaTri[..toiDa] : giaTri;

    public async Task<KetQuaDangNhap> LamMoiTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var hash = JwtTokenService.BamToken(refreshToken);
        var rt = await db.RefreshToken.Include(x => x.NguoiDung).SingleOrDefaultAsync(x => x.TokenHash == hash, ct);

        if (rt is null)
            throw new LoiNghiepVuException(MaRefreshTokenKhongHopLe, "Phiên đăng nhập không hợp lệ.");

        if (rt.ThuHoiLuc is not null)
        {
            // Token đã thu hồi bị dùng lại => có thể bị đánh cắp: thu hồi toàn bộ phiên của người dùng.
            await ThuHoiTatCaAsync(rt.NguoiDungId, now, ct);
            throw new LoiNghiepVuException(MaRefreshTokenKhongHopLe, "Phiên đăng nhập không hợp lệ.");
        }

        if (rt.HetHanLuc <= now || !rt.NguoiDung.DangHoatDong)
            throw new LoiNghiepVuException(MaRefreshTokenKhongHopLe, "Phiên đăng nhập đã hết hạn.");

        // NK-02: thu hồi có điều kiện, nguyên tử – 2 request cùng refresh token thì chỉ một request thắng.
        var daThuHoi = await db.RefreshToken
            .Where(x => x.Id == rt.Id && x.ThuHoiLuc == null)
            .ExecuteUpdateAsync(u => u.SetProperty(x => x.ThuHoiLuc, now), ct);
        if (daThuHoi == 0)
            throw new LoiNghiepVuException(MaRefreshTokenKhongHopLe, "Phiên đăng nhập không hợp lệ.");
        rt.ThuHoiLuc = now; // đồng bộ entity đang theo dõi với DB
        db.Entry(rt).Property(x => x.ThuHoiLuc).IsModified = false;
        return await PhatHanhTokenAsync(rt.NguoiDung, ct);
    }

    public async Task<bool> DangXuatAsync(string refreshToken, CancellationToken ct = default)
    {
        var hash = JwtTokenService.BamToken(refreshToken);
        var rt = await db.RefreshToken.SingleOrDefaultAsync(x => x.TokenHash == hash && x.ThuHoiLuc == null, ct);
        if (rt is null) return false;
        rt.ThuHoiLuc = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<ThongTinNguoiDung?> LayNguoiDungAsync(int id, QuyenNguoiDung quyenHienTai, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null || !user.DangHoatDong) return null;
        return await TaoThongTinAsync(user, quyenHienTai, ct);
    }

    /// <summary>Hồ sơ hiển thị: vai trò (sắp theo ThuTu), bộ phận của hồ sơ NV liên kết, quyền khớp token.</summary>
    private async Task<ThongTinNguoiDung> TaoThongTinAsync(NguoiDung user, QuyenNguoiDung quyen, CancellationToken ct)
    {
        var vaiTro = await db.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Join(db.Roles, ur => ur.RoleId, r => r.Id, (_, r) => r)
            .OrderBy(r => r.ThuTu)
            .Select(r => new { Ma = r.Name!, r.TenHienThi })
            .ToListAsync(ct);

        var tenBoPhan = user.NhanVienId is int nhanVienId
            ? await db.NhanVien.Where(n => n.Id == nhanVienId).Select(n => n.BoPhan.Ten).FirstOrDefaultAsync(ct)
            : null;

        return new ThongTinNguoiDung(
            user.Id, user.UserName!, user.HoTen,
            [.. vaiTro.Select(v => v.Ma)], [.. vaiTro.Select(v => v.TenHienThi)],
            quyen.NhomGiaoDien, user.BatBuocDoiMatKhau, user.NhanVienId, tenBoPhan,
            user.BatBuocDoiMatKhau ? [] : quyen.Quyen);
    }

    public async Task<KetQuaDangNhap> DoiMatKhauAsync(
        int nguoiDungId, string matKhauCu, string matKhauMoi, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(nguoiDungId.ToString());
        if (user is null || !user.DangHoatDong)
            throw new LoiNghiepVuException(MaRefreshTokenKhongHopLe, "Phiên đăng nhập không hợp lệ.");

        if (matKhauMoi == matKhauCu)
            throw new LoiNghiepVuException(MaMatKhauMoiTrungCu, "Mật khẩu mới phải khác mật khẩu hiện tại.");

        if (await userManager.IsLockedOutAsync(user))
            throw new LoiNghiepVuException(MaTaiKhoanBiKhoa, "Tài khoản tạm khóa do nhập sai mật khẩu nhiều lần. Vui lòng thử lại sau.");

        var kq = await userManager.ChangePasswordAsync(user, matKhauCu, matKhauMoi); // tự đổi SecurityStamp
        if (!kq.Succeeded)
        {
            if (kq.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch)))
            {
                await userManager.AccessFailedAsync(user); // chống dò mật khẩu cũ bằng token bị lộ
                throw new LoiNghiepVuException(MaMatKhauCuKhongDung, "Mật khẩu hiện tại không đúng.");
            }
            throw new LoiNghiepVuException(MaMatKhauKhongDatYeuCau, ChinhSachMatKhau.MoTaLoi(kq.Errors, userManager.Options.Password));
        }
        phien.XoaCache(user.Id); // SecurityStamp mới ⇒ token cũ hết hiệu lực, token sắp phát hành mang dấu mới

        var now = time.GetUtcNow().UtcDateTime;
        user.BatBuocDoiMatKhau = false;
        await userManager.ResetAccessFailedCountAsync(user);
        db.AuditLog.Add(new AuditLog
        {
            ThoiDiem = now,
            NguoiThucHien = user.UserName,
            TenBang = "NguoiDung",
            KhoaChinh = user.Id.ToString(),
            HanhDong = HanhDongAudit.Sua,
            GiaTriMoi = """{"HanhDong":"DOI_MAT_KHAU"}""", // không bao giờ lưu giá trị mật khẩu
        });
        await ThuHoiTatCaAsync(user.Id, now, ct); // lưu luôn cờ + audit; phải trước khi phát hành token mới
        return await PhatHanhTokenAsync(user, ct);
    }

    private async Task<KetQuaDangNhap> PhatHanhTokenAsync(NguoiDung user, CancellationToken ct)
    {
        var now = time.GetUtcNow().UtcDateTime;
        // Đọc lại quyền mỗi lần phát hành ⇒ thay đổi ma trận có hiệu lực ở lần làm mới kế tiếp (PRD §2.4).
        var quyen = await quyenNguoiDung.LayAsync(user.Id, ct);
        var thongTin = await TaoThongTinAsync(user, quyen, ct); // nguoiDung trả về dựng từ cùng dữ liệu ký token
        var (accessToken, accessHetHan) = jwt.TaoAccessToken(user, thongTin.VaiTro, quyen);

        var refreshToken = jwt.TaoRefreshToken();
        var refreshHetHan = now.AddDays(options.Value.RefreshTokenNgay);
        db.RefreshToken.Add(new RefreshToken
        {
            NguoiDungId = user.Id,
            TokenHash = JwtTokenService.BamToken(refreshToken),
            TaoLuc = now,
            HetHanLuc = refreshHetHan,
        });
        await db.SaveChangesAsync(ct);

        return new KetQuaDangNhap(
            accessToken, accessHetHan, refreshToken, refreshHetHan, thongTin);
    }

    private async Task ThuHoiTatCaAsync(int nguoiDungId, DateTime now, CancellationToken ct)
    {
        var dangHieuLuc = await db.RefreshToken
            .Where(x => x.NguoiDungId == nguoiDungId && x.ThuHoiLuc == null)
            .ToListAsync(ct);
        foreach (var t in dangHieuLuc) t.ThuHoiLuc = now;
        await db.SaveChangesAsync(ct);
    }
}
