using HotelHR.Application.Common;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;

namespace HotelHR.Tests.Infrastructure;

public class DoiMatKhauTests
{
    private const string MatKhauMoi = "MatKhauMoi@2026";

    private static async Task<T> TrongScope<T>(SqliteTestHost host, Func<IAuthService, Task<T>> action)
    {
        await using var scope = host.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<IAuthService>());
    }

    private static async Task<int> AdminIdAsync(SqliteTestHost host, bool batBuocDoiMatKhau = false)
    {
        await using var scope = host.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
        var admin = (await users.FindByNameAsync("admin"))!;
        if (batBuocDoiMatKhau)
        {
            admin.BatBuocDoiMatKhau = true;
            await users.UpdateAsync(admin);
        }
        return admin.Id;
    }

    [Fact]
    public async Task Mat_khau_moi_trung_mat_khau_cu_bi_tu_choi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var id = await AdminIdAsync(host);

        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host,
            a => a.DoiMatKhauAsync(id, SqliteTestHost.AdminMatKhau, SqliteTestHost.AdminMatKhau)));
        Assert.Equal(AuthService.MaMatKhauMoiTrungCu, ex.Ma);
    }

    [Fact]
    public async Task Sai_mat_khau_cu_bi_tu_choi_va_tinh_mot_lan_sai()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var id = await AdminIdAsync(host);

        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host,
            a => a.DoiMatKhauAsync(id, "SaiMatKhau@1", MatKhauMoi)));
        Assert.Equal(AuthService.MaMatKhauCuKhongDung, ex.Ma);

        await using var scope = host.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
        Assert.Equal(1, await users.GetAccessFailedCountAsync((await users.FindByIdAsync(id.ToString()))!));
    }

    [Theory]
    [InlineData("ngan1A")]       // < 8 ký tự
    [InlineData("khongcohoa1")]  // thiếu chữ hoa
    [InlineData("KhongCoSo")]    // thiếu chữ số
    public async Task Mat_khau_moi_khong_dat_chinh_sach_bi_tu_choi_va_khong_doi_gi(string matKhauMoi)
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var id = await AdminIdAsync(host, batBuocDoiMatKhau: true);

        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host,
            a => a.DoiMatKhauAsync(id, SqliteTestHost.AdminMatKhau, matKhauMoi)));
        Assert.Equal(AuthService.MaMatKhauKhongDatYeuCau, ex.Ma);

        await using var scope = host.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
        var admin = (await users.FindByIdAsync(id.ToString()))!;
        Assert.True(admin.BatBuocDoiMatKhau);
        Assert.True(await users.CheckPasswordAsync(admin, SqliteTestHost.AdminMatKhau));
    }

    [Fact]
    public async Task Doi_thanh_cong_tat_co_thu_hoi_phien_cu_va_tra_token_co_quyen()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var id = await AdminIdAsync(host, batBuocDoiMatKhau: true);
        var phienCu = await TrongScope(host, a => a.DangNhapAsync("admin", SqliteTestHost.AdminMatKhau));

        var kq = await TrongScope(host, a => a.DoiMatKhauAsync(id, SqliteTestHost.AdminMatKhau, MatKhauMoi));

        // Token mới đã mang quyền, không còn cờ bắt buộc đổi.
        var claims = new JsonWebTokenHandler().ReadJsonWebToken(kq.AccessToken).Claims.ToList();
        Assert.Contains(claims, c => c.Type == TenClaim.Quyen);
        Assert.DoesNotContain(claims, c => c.Type == TenClaim.BatBuocDoiMatKhau);

        // Refresh token cũ đã bị thu hồi; refresh token mới dùng được.
        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host, a => a.LamMoiTokenAsync(phienCu.RefreshToken)));
        Assert.Equal(AuthService.MaRefreshTokenKhongHopLe, ex.Ma);

        // Đăng nhập lại: mật khẩu cũ hỏng, mật khẩu mới chạy.
        await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host, a => a.DangNhapAsync("admin", SqliteTestHost.AdminMatKhau)));
        await TrongScope(host, a => a.DangNhapAsync("admin", MatKhauMoi));

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False((await db.Users.SingleAsync(u => u.Id == id)).BatBuocDoiMatKhau);

        var audit = await db.AuditLog.SingleAsync(x => x.TenBang == "NguoiDung" && x.KhoaChinh == id.ToString());
        Assert.Equal(HanhDongAudit.Sua, audit.HanhDong);
        Assert.Equal("admin", audit.NguoiThucHien);
        Assert.DoesNotContain(MatKhauMoi, audit.GiaTriMoi ?? "");
    }

    [Fact]
    public async Task Tai_khoan_khong_ton_tai_bao_phien_khong_hop_le()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host,
            a => a.DoiMatKhauAsync(9999, SqliteTestHost.AdminMatKhau, MatKhauMoi)));
        Assert.Equal(AuthService.MaRefreshTokenKhongHopLe, ex.Ma);
    }
}
