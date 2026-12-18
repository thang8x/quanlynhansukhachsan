using HotelHR.Domain.Common;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

public class DbInitializerTests
{
    [Fact]
    public async Task Seed_tai_khoan_demo_tu_cau_hinh_dung_vai_tro_va_chay_lai_an_toan()
    {
        await using var host = await SqliteTestHost.CreateAsync(cauHinhThem: TaiKhoanDemo.CauHinh());
        await using (var scope = host.CreateScope())
            await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync(); // lần 2

        await using var s = host.CreateScope();
        var users = s.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
        Assert.Equal(1 + TaiKhoanDemo.DanhSach.Length, users.Users.Count()); // admin + demo
        foreach (var demo in TaiKhoanDemo.DanhSach)
        {
            var u = await users.FindByNameAsync(demo.TenDangNhap);
            Assert.NotNull(u);
            Assert.Equal([demo.VaiTro], await users.GetRolesAsync(u));
            Assert.True(await users.CheckPasswordAsync(u, TaiKhoanDemo.MatKhau));
            Assert.Equal(demo.BatBuocDoiMatKhau, u.BatBuocDoiMatKhau);
        }
    }

    [Fact]
    public async Task Khong_cau_hinh_tai_khoan_demo_thi_chi_co_admin()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var s = host.CreateScope();
        Assert.Single(s.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>().Users);
    }

    [Fact]
    public async Task Vai_tro_khong_hop_le_trong_cau_hinh_bao_loi_ro_rang()
    {
        var cfg = new Dictionary<string, string?>
        {
            ["Seed:TaiKhoanMau:0:TenDangNhap"] = "sai.demo",
            ["Seed:TaiKhoanMau:0:HoTen"] = "Sai",
            ["Seed:TaiKhoanMau:0:MatKhau"] = TaiKhoanDemo.MatKhau,
            ["Seed:TaiKhoanMau:0:VaiTro:0"] = "LeTan",
        };
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => SqliteTestHost.CreateAsync(cauHinhThem: cfg));
        Assert.Contains("LeTan", ex.Message);
        Assert.Contains(VaiTroHeThong.TruongBoPhan, ex.Message);
    }
}
