using System.Security.Claims;
using HotelHR.Api.Auth;
using HotelHR.Domain.Common;
using HotelHR.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>Policy trùng tên mã quyền (Module 0 – B3): <c>[Authorize(Policy = "NHAN_VIEN.XEM")]</c>.</summary>
public class QuyenPolicyProviderTests
{
    private static IAuthorizationService TaoAuthorizationService()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization();
        services.AddSingleton<IAuthorizationPolicyProvider, QuyenPolicyProvider>();
        return services.BuildServiceProvider().GetRequiredService<IAuthorizationService>();
    }

    private static ClaimsPrincipal NguoiDung(bool daXacThuc, params string[] quyen) =>
        new(new ClaimsIdentity(
            quyen.Select(q => new Claim(TenClaim.Quyen, q)),
            daXacThuc ? "Test" : null));

    [Theory]
    [InlineData("NHAN_VIEN.XEM:CA_NHAN")]
    [InlineData("DASHBOARD.XEM:BO_PHAN", "NHAN_VIEN.XEM:TOAN_KHACH_SAN")]
    public async Task Co_claim_quyen_bat_ky_pham_vi_thi_duoc_phep(params string[] quyen)
    {
        var kq = await TaoAuthorizationService().AuthorizeAsync(NguoiDung(true, quyen), DanhSachQuyen.NhanVienXem);
        Assert.True(kq.Succeeded);
    }

    [Theory]
    [InlineData("DASHBOARD.XEM:TOAN_KHACH_SAN")]   // quyền khác
    [InlineData("NHAN_VIEN.XEM.TAO:TOAN_KHACH_SAN")] // trùng tiền tố nhưng khác mã
    [InlineData("NHAN_VIEN.XEM")]                  // sai định dạng
    public async Task Khong_co_dung_ma_quyen_thi_bi_tu_choi(string quyen)
    {
        var kq = await TaoAuthorizationService().AuthorizeAsync(NguoiDung(true, quyen), DanhSachQuyen.NhanVienXem);
        Assert.False(kq.Succeeded);
    }

    [Fact]
    public async Task Chua_xac_thuc_thi_bi_tu_choi_du_co_claim()
    {
        var kq = await TaoAuthorizationService().AuthorizeAsync(
            NguoiDung(false, "NHAN_VIEN.XEM:TOAN_KHACH_SAN"), DanhSachQuyen.NhanVienXem);
        Assert.False(kq.Succeeded);
    }

    [Fact]
    public async Task Ten_policy_khong_phai_ma_quyen_thi_khong_tu_sinh()
    {
        var provider = new QuyenPolicyProvider(Microsoft.Extensions.Options.Options.Create(new AuthorizationOptions()));
        Assert.Null(await provider.GetPolicyAsync("KHONG.TON_TAI"));
        Assert.NotNull(await provider.GetPolicyAsync(DanhSachQuyen.DashboardXem));
    }
}
