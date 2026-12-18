using HotelHR.Application.Common;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2C.1 – tài khoản (FR-TK-02…05, 08; BR-17/18; NK-03). TC-TK-02…05, 08.</summary>
public class TaiKhoanServiceTests
{
    private static async Task<SqliteTestHost> TaoHostAsync()
    {
        var host = await SqliteTestHost.CreateAsync(cauHinhThem: TaiKhoanDemo.CauHinh());
        host.CurrentUser.Id = 9999; // người thao tác không trùng tài khoản nào trong test
        host.CurrentUser.TenDangNhap = "hr.test";
        return host;
    }

    private static async Task<T> GoiAsync<T>(SqliteTestHost host, Func<ITaiKhoanService, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<ITaiKhoanService>());
    }

    private static async Task<string> MaLoiAsync(SqliteTestHost host, Func<ITaiKhoanService, Task> f) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(() => GoiAsync(host, async s => { await f(s); return 0; }))).Ma;

    private static async Task<int> IdAsync(SqliteTestHost host, string tenDangNhap)
    {
        await using var scope = host.CreateScope();
        return (await scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>().FindByNameAsync(tenDangNhap))!.Id;
    }

    private static async Task<int> VaiTroIdAsync(SqliteTestHost host, string ma)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Roles.Where(r => r.Name == ma).Select(r => r.Id).SingleAsync();
    }

    private static async Task<KetQuaDangNhap> DangNhapAsync(SqliteTestHost host, string ten, string matKhau)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IAuthService>().DangNhapAsync(ten, matKhau);
    }

    [Fact]
    public async Task Tao_tai_khoan_lien_ket_NV_sinh_mat_khau_tam_va_bat_buoc_doi()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Lê Thị Hoa");
        var vaiTroNv = await VaiTroIdAsync(host, VaiTroHeThong.NhanVien);

        var kq = await GoiAsync(host, s => s.TaoAsync(new TaoTaiKhoanLenh("hoa.le", null, null, nv.Id, [vaiTroNv], null)));
        Assert.Equal("Lê Thị Hoa", kq.TaiKhoan.HoTen); // mặc định từ NV
        Assert.True(kq.TaiKhoan.BatBuocDoiMatKhau);
        Assert.True(kq.MatKhauTam.Length >= 12);

        var dn = await DangNhapAsync(host, "hoa.le", kq.MatKhauTam);
        Assert.True(dn.NguoiDung.BatBuocDoiMatKhau);
        Assert.Equal(nv.Id, dn.NguoiDung.NhanVienId);

        await using (var scope = host.CreateScope())
        {
            var audit = await scope.ServiceProvider.GetRequiredService<AppDbContext>().AuditLog
                .Where(a => a.TenBang == "NguoiDung" && a.GiaTriMoi!.Contains("TaoTaiKhoan")).SingleAsync();
            Assert.DoesNotContain(kq.MatKhauTam, audit.GiaTriMoi);
        }

        Assert.Equal(MaLoiTaiKhoan.TenDangNhapDaTonTai, await MaLoiAsync(host,
            s => s.TaoAsync(new TaoTaiKhoanLenh("HOA.LE", "X", null, null, [vaiTroNv], null))));
        Assert.Equal(MaLoiTaiKhoan.NhanVienDaCoTaiKhoan, await MaLoiAsync(host,
            s => s.TaoAsync(new TaoTaiKhoanLenh("hoa.le2", null, null, nv.Id, [vaiTroNv], null))));
        var nghi = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Đã Nghỉ", n => n.TrangThai = TrangThaiNhanVien.DaNghiViec);
        Assert.Equal(MaLoiTaiKhoan.NhanVienDaNghiViec, await MaLoiAsync(host,
            s => s.TaoAsync(new TaoTaiKhoanLenh("da.nghi", null, null, nghi.Id, [vaiTroNv], null))));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(host,
            s => s.TaoAsync(new TaoTaiKhoanLenh("co dau cách", "X", null, null, [vaiTroNv], null))));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(host,
            s => s.TaoAsync(new TaoTaiKhoanLenh("khong.vai.tro", "X", null, null, [], null))));
    }

    [Fact]
    public async Task Khoa_thu_hoi_phien_khong_tu_khoa_va_mo_khoa_dang_nhap_lai_duoc()
    {
        await using var host = await TaoHostAsync();
        var id = await IdAsync(host, "nv.demo");
        var dn = await DangNhapAsync(host, "nv.demo", TaiKhoanDemo.MatKhau);
        var dauCu = JwtTokenServiceDoc.DauBaoMat(dn.AccessToken);

        host.CurrentUser.Id = id;
        Assert.Equal(MaLoiTaiKhoan.KhongTheTuKhoa, await MaLoiAsync(host, s => s.KhoaAsync(id)));
        host.CurrentUser.Id = 9999;

        var khoa = await GoiAsync(host, s => s.KhoaAsync(id));
        Assert.False(khoa.DangHoatDong);
        await using (var scope = host.CreateScope())
        {
            Assert.False(await scope.ServiceProvider.GetRequiredService<IKiemTraPhienService>().HopLeAsync(id, dauCu));
            var lamMoi = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
                scope.ServiceProvider.GetRequiredService<IAuthService>().LamMoiTokenAsync(dn.RefreshToken));
            Assert.Equal(AuthService.MaRefreshTokenKhongHopLe, lamMoi.Ma);
        }

        await GoiAsync(host, s => s.MoKhoaAsync(id));
        Assert.True((await DangNhapAsync(host, "nv.demo", TaiKhoanDemo.MatKhau)).AccessToken.Length > 0);
    }

    [Fact]
    public async Task Dat_lai_mat_khau_bat_co_va_vo_hieu_mat_khau_cu()
    {
        await using var host = await TaoHostAsync();
        var id = await IdAsync(host, "kt.demo");
        var dn = await DangNhapAsync(host, "kt.demo", TaiKhoanDemo.MatKhau);

        var kq = await GoiAsync(host, s => s.DatLaiMatKhauAsync(id));
        Assert.True(kq.TaiKhoan.BatBuocDoiMatKhau);
        await Assert.ThrowsAsync<LoiNghiepVuException>(() => DangNhapAsync(host, "kt.demo", TaiKhoanDemo.MatKhau));
        Assert.True((await DangNhapAsync(host, "kt.demo", kq.MatKhauTam)).NguoiDung.BatBuocDoiMatKhau);

        await using var scope = host.CreateScope();
        Assert.False(await scope.ServiceProvider.GetRequiredService<IKiemTraPhienService>()
            .HopLeAsync(id, JwtTokenServiceDoc.DauBaoMat(dn.AccessToken)));
    }

    [Fact]
    public async Task Luon_con_mot_Admin_hoat_dong()
    {
        await using var host = await TaoHostAsync();
        var admin = await IdAsync(host, "admin");
        var vaiTroHr = await VaiTroIdAsync(host, VaiTroHeThong.HR);
        var vaiTroAdmin = await VaiTroIdAsync(host, VaiTroHeThong.Admin);

        Assert.Equal(MaLoiTaiKhoan.KhongTheGoQuyenQuanTri, await MaLoiAsync(host, s => s.GanVaiTroAsync(admin, [vaiTroHr])));
        Assert.Equal(MaLoiTaiKhoan.KhongTheGoQuyenQuanTri, await MaLoiAsync(host, s => s.KhoaAsync(admin)));

        // Có Admin thứ hai ⇒ gỡ được.
        var hr = await IdAsync(host, "hr.demo");
        var tk = await GoiAsync(host, s => s.GanVaiTroAsync(hr, [vaiTroHr, vaiTroAdmin]));
        Assert.Equal(2, (await GoiAsync(host, s => s.VaiTroTheoTaiKhoanAsync([hr])))[hr].Count());
        Assert.NotNull(tk);
        await GoiAsync(host, s => s.GanVaiTroAsync(admin, [vaiTroHr]));
    }

    [Fact]
    public async Task Danh_sach_loc_va_nhat_ky_dang_nhap()
    {
        await using var host = await TaoHostAsync();
        await DangNhapAsync(host, "gm.demo", TaiKhoanDemo.MatKhau);
        await Assert.ThrowsAsync<LoiNghiepVuException>(() => DangNhapAsync(host, "gm.demo", "sai-mat-khau"));
        var gm = await IdAsync(host, "gm.demo");
        var vaiTroGm = await VaiTroIdAsync(host, VaiTroHeThong.GM);

        await using var scope = host.CreateScope();
        var s = scope.ServiceProvider.GetRequiredService<ITaiKhoanService>();
        Assert.Equal(["gm.demo"], await s.DanhSach(new TieuChiTaiKhoan(null, vaiTroGm, null)).Select(x => x.TenDangNhap).ToListAsync());
        Assert.Equal(["hr.demo"], await s.DanhSach(new TieuChiTaiKhoan("HR.DE", null, true)).Select(x => x.TenDangNhap).ToListAsync());

        var homNay = DateOnly.FromDateTime(host.Time.GetUtcNow().UtcDateTime);
        var thatBai = await s.NhatKyDangNhap(new TieuChiNhatKy(gm, homNay, homNay, false)).ToListAsync();
        Assert.Single(thatBai);
        Assert.Equal(2, await s.NhatKyDangNhap(new TieuChiNhatKy(gm, null, null, null)).CountAsync());
        Assert.Empty(await s.NhatKyDangNhap(new TieuChiNhatKy(gm, homNay.AddDays(1), null, null)).ToListAsync());
    }
}

/// <summary>Đọc claim dấu bảo mật từ access token (test).</summary>
internal static class JwtTokenServiceDoc
{
    public static string DauBaoMat(string accessToken) =>
        new Microsoft.IdentityModel.JsonWebTokens.JsonWebToken(accessToken).GetClaim(TenClaim.DauBaoMat).Value;
}
