using HotelHR.Infrastructure.Data;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

public class AuthServiceTests
{
    private static async Task<T> TrongScope<T>(SqliteTestHost host, Func<IAuthService, Task<T>> action)
    {
        await using var scope = host.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<IAuthService>());
    }

    [Fact]
    public async Task Seed_tao_du_vai_tro_va_admin_va_chay_lai_an_toan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using (var scope = host.CreateScope())
            await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync(); // lần 2 không lỗi

        await using var s = host.CreateScope();
        var roles = s.ServiceProvider.GetRequiredService<RoleManager<VaiTro>>();
        Assert.Equal(VaiTroHeThong.TatCa.Count, roles.Roles.Count());
        var users = s.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
        var admin = await users.FindByNameAsync("admin");
        Assert.NotNull(admin);
        Assert.True(await users.IsInRoleAsync(admin, VaiTroHeThong.Admin));
    }

    [Fact]
    public async Task Dang_nhap_dung_tra_token_va_vai_tro()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var kq = await TrongScope(host, a => a.DangNhapAsync("admin", SqliteTestHost.AdminMatKhau));

        Assert.False(string.IsNullOrEmpty(kq.AccessToken));
        Assert.False(string.IsNullOrEmpty(kq.RefreshToken));
        Assert.Equal(["Admin"], kq.NguoiDung.VaiTro);
        Assert.Equal(host.Time.GetUtcNow().UtcDateTime.AddMinutes(15), kq.AccessTokenHetHanLuc);
    }

    [Fact]
    public async Task Dang_nhap_sai_mat_khau_bao_loi_nghiep_vu_va_khoa_sau_5_lan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        for (var i = 0; i < 5; i++)
        {
            var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host, a => a.DangNhapAsync("admin", "sai")));
            Assert.Equal(AuthService.MaDangNhapThatBai, ex.Ma);
        }

        var khoa = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => TrongScope(host, a => a.DangNhapAsync("admin", SqliteTestHost.AdminMatKhau)));
        Assert.Equal(AuthService.MaTaiKhoanBiKhoa, khoa.Ma);
    }

    [Fact]
    public async Task Lam_moi_token_xoay_vong_va_dung_lai_token_cu_thu_hoi_moi_phien()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var lan1 = await TrongScope(host, a => a.DangNhapAsync("admin", SqliteTestHost.AdminMatKhau));
        var lan2 = await TrongScope(host, a => a.LamMoiTokenAsync(lan1.RefreshToken));
        Assert.NotEqual(lan1.RefreshToken, lan2.RefreshToken);

        // Dùng lại token đã xoay => từ chối và thu hồi luôn token mới.
        await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host, a => a.LamMoiTokenAsync(lan1.RefreshToken)));
        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host, a => a.LamMoiTokenAsync(lan2.RefreshToken)));
        Assert.Equal(AuthService.MaRefreshTokenKhongHopLe, ex.Ma);
    }

    [Fact]
    public async Task Refresh_token_het_han_bi_tu_choi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var kq = await TrongScope(host, a => a.DangNhapAsync("admin", SqliteTestHost.AdminMatKhau));
        host.Time.Advance(TimeSpan.FromDays(7) + TimeSpan.FromSeconds(1));
        await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host, a => a.LamMoiTokenAsync(kq.RefreshToken)));
    }

    [Fact]
    public async Task Dang_xuat_thu_hoi_refresh_token()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var kq = await TrongScope(host, a => a.DangNhapAsync("admin", SqliteTestHost.AdminMatKhau));

        Assert.True(await TrongScope(host, a => a.DangXuatAsync(kq.RefreshToken)));
        Assert.False(await TrongScope(host, a => a.DangXuatAsync(kq.RefreshToken)));
        await Assert.ThrowsAsync<LoiNghiepVuException>(() => TrongScope(host, a => a.LamMoiTokenAsync(kq.RefreshToken)));
    }
}
