using HotelHR.Application.Services.XacThuc;
using HotelHR.Application.Common;
using HotelHR.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Identity;

public sealed class AuthService(
    UserManager<NguoiDung> userManager,
    AppDbContext db,
    IJwtTokenService jwt,
    IOptions<JwtOptions> options,
    TimeProvider time) : IAuthService
{
    public const string MaDangNhapThatBai = "DANG_NHAP_THAT_BAI";
    public const string MaTaiKhoanBiKhoa = "TAI_KHOAN_BI_KHOA";
    public const string MaRefreshTokenKhongHopLe = "REFRESH_TOKEN_KHONG_HOP_LE";

    public async Task<KetQuaDangNhap> DangNhapAsync(string tenDangNhap, string matKhau, CancellationToken ct = default)
    {
        var user = await userManager.FindByNameAsync(tenDangNhap.Trim());
        if (user is null || !user.DangHoatDong)
            throw new LoiNghiepVuException(MaDangNhapThatBai, "Tên đăng nhập hoặc mật khẩu không đúng.");

        if (await userManager.IsLockedOutAsync(user))
            throw new LoiNghiepVuException(MaTaiKhoanBiKhoa, "Tài khoản tạm khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau.");

        if (!await userManager.CheckPasswordAsync(user, matKhau))
        {
            await userManager.AccessFailedAsync(user);
            throw new LoiNghiepVuException(MaDangNhapThatBai, "Tên đăng nhập hoặc mật khẩu không đúng.");
        }

        await userManager.ResetAccessFailedCountAsync(user);
        return await PhatHanhTokenAsync(user, ct);
    }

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

        rt.ThuHoiLuc = now;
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

    public async Task<ThongTinNguoiDung?> LayNguoiDungAsync(int id, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null || !user.DangHoatDong) return null;
        return new ThongTinNguoiDung(user.Id, user.UserName!, user.HoTen, [.. await userManager.GetRolesAsync(user)]);
    }

    private async Task<KetQuaDangNhap> PhatHanhTokenAsync(NguoiDung user, CancellationToken ct)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var vaiTro = (await userManager.GetRolesAsync(user)).ToList();
        var (accessToken, accessHetHan) = jwt.TaoAccessToken(user, vaiTro);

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
            accessToken, accessHetHan, refreshToken, refreshHetHan,
            new ThongTinNguoiDung(user.Id, user.UserName!, user.HoTen, vaiTro));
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
