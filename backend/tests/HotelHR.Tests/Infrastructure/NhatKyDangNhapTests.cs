using HotelHR.Application.Common;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>Ghi nhật ký mọi lần đăng nhập bằng mật khẩu (PRD §2.4 – Module 0 B4).</summary>
public class NhatKyDangNhapTests
{
    [Fact]
    public async Task Dang_nhap_thanh_cong_ghi_nhat_ky_va_lan_dang_nhap_cuoi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await DangNhapAsync(host, "admin", SqliteTestHost.AdminMatKhau);

        var nk = Assert.Single(await DocNhatKyAsync(host));
        var admin = await TimNguoiDungAsync(host, "admin");
        Assert.True(nk.ThanhCong);
        Assert.Null(nk.LyDoThatBai);
        Assert.Equal(admin.Id, nk.NguoiDungId);
        Assert.Equal("admin", nk.TenDangNhap);
        Assert.Equal(FakeThongTinYeuCau.IP, nk.DiaChiIP);
        Assert.Equal(FakeThongTinYeuCau.TrinhDuyet, nk.UserAgent);
        Assert.Equal(host.Time.GetUtcNow().UtcDateTime, nk.ThoiDiem);
        Assert.Equal(host.Time.GetUtcNow().UtcDateTime, admin.LanDangNhapCuoi);
    }

    [Fact]
    public async Task Ten_dang_nhap_khong_ton_tai_ghi_that_bai_khong_co_nguoi_dung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => DangNhapAsync(host, "khong.co", "x"));
        Assert.Equal(AuthService.MaDangNhapThatBai, ex.Ma);

        var nk = Assert.Single(await DocNhatKyAsync(host));
        Assert.False(nk.ThanhCong);
        Assert.Null(nk.NguoiDungId);
        Assert.Equal("khong.co", nk.TenDangNhap);
        Assert.Equal(AuthService.MaDangNhapThatBai, nk.LyDoThatBai);
    }

    [Fact]
    public async Task Tai_khoan_vo_hieu_hoa_ghi_ly_do_noi_bo_nhung_tra_loi_chung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using (var scope = host.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
            var admin = (await users.FindByNameAsync("admin"))!;
            admin.DangHoatDong = false;
            await users.UpdateAsync(admin);
        }

        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => DangNhapAsync(host, "admin", SqliteTestHost.AdminMatKhau));
        Assert.Equal(AuthService.MaDangNhapThatBai, ex.Ma); // không lộ trạng thái tài khoản

        var nk = Assert.Single(await DocNhatKyAsync(host));
        Assert.Equal(AuthService.MaTaiKhoanVoHieuHoa, nk.LyDoThatBai);
        Assert.NotNull(nk.NguoiDungId);
    }

    [Fact]
    public async Task Sai_5_lan_roi_bi_khoa_ghi_du_6_dong_dung_ly_do()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        for (var i = 0; i < 5; i++)
            await Assert.ThrowsAsync<LoiNghiepVuException>(() => DangNhapAsync(host, "admin", "sai"));
        await Assert.ThrowsAsync<LoiNghiepVuException>(() => DangNhapAsync(host, "admin", SqliteTestHost.AdminMatKhau));

        var lyDo = (await DocNhatKyAsync(host)).Select(x => x.LyDoThatBai).ToList();
        Assert.Equal(
            [.. Enumerable.Repeat(AuthService.MaDangNhapThatBai, 5), AuthService.MaTaiKhoanBiKhoa],
            lyDo);
        Assert.Null((await TimNguoiDungAsync(host, "admin")).LanDangNhapCuoi);
    }

    [Fact]
    public async Task Lam_moi_token_khong_ghi_nhat_ky()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var kq = await DangNhapAsync(host, "admin", SqliteTestHost.AdminMatKhau);
        await using (var scope = host.CreateScope())
            await scope.ServiceProvider.GetRequiredService<IAuthService>().LamMoiTokenAsync(kq.RefreshToken);

        Assert.Single(await DocNhatKyAsync(host));
    }

    private static async Task<KetQuaDangNhap> DangNhapAsync(SqliteTestHost host, string ten, string matKhau)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IAuthService>().DangNhapAsync(ten, matKhau);
    }

    private static async Task<List<NhatKyDangNhap>> DocNhatKyAsync(SqliteTestHost host)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().NhatKyDangNhap.OrderBy(x => x.Id).ToListAsync();
    }

    private static async Task<NguoiDung> TimNguoiDungAsync(SqliteTestHost host, string ten)
    {
        await using var scope = host.CreateScope();
        return (await scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>().FindByNameAsync(ten))!;
    }
}
