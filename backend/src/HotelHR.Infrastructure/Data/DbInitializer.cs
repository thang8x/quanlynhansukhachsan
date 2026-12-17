using HotelHR.Domain.Common;
using HotelHR.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HotelHR.Infrastructure.Data;

public sealed class SeedOptions
{
    public const string Section = "Seed";

    public string AdminTenDangNhap { get; set; } = "admin";
    public string AdminHoTen { get; set; } = "Quản trị hệ thống";

    /// <summary>Mật khẩu admin ban đầu. Để trống => không tạo admin (chỉ seed vai trò).</summary>
    public string? AdminMatKhau { get; set; }

    /// <summary>Tài khoản demo – CHỈ khai báo trong appsettings.Development.json, không dùng ở production.</summary>
    public List<TaiKhoanMau> TaiKhoanMau { get; set; } = [];
}

public sealed class TaiKhoanMau
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
    public List<string> VaiTro { get; set; } = [];
}

/// <summary>Seed dữ liệu tối thiểu, chạy lặp lại an toàn (idempotent).</summary>
public sealed class DbInitializer(
    RoleManager<VaiTro> roleManager,
    UserManager<NguoiDung> userManager,
    IOptions<SeedOptions> options,
    TimeProvider time,
    ILogger<DbInitializer> logger)
{
    public async Task SeedAsync()
    {
        // Vai trò hệ thống (Id cố định 1–6), ma trận quyền và danh mục được seed bằng migration (HasData).
        foreach (var vaiTro in VaiTroHeThong.TatCa)
        {
            if (!await roleManager.RoleExistsAsync(vaiTro))
                throw new InvalidOperationException(
                    $"Thiếu vai trò hệ thống '{vaiTro}' – chưa áp dụng đủ migration (dotnet ef database update).");
        }

        var opt = options.Value;
        if (string.IsNullOrWhiteSpace(opt.AdminMatKhau))
            logger.LogWarning("Chưa cấu hình Seed:AdminMatKhau – bỏ qua tạo tài khoản admin.");
        else
            await TaoNeuChuaCoAsync(opt.AdminTenDangNhap, opt.AdminHoTen, opt.AdminMatKhau, [VaiTroHeThong.Admin]);

        foreach (var tk in opt.TaiKhoanMau)
            await TaoNeuChuaCoAsync(tk.TenDangNhap, tk.HoTen, tk.MatKhau, tk.VaiTro);
    }

    private async Task TaoNeuChuaCoAsync(string tenDangNhap, string hoTen, string matKhau, IReadOnlyCollection<string> vaiTro)
    {
        if (await userManager.FindByNameAsync(tenDangNhap) is not null) return;

        var khongHopLe = vaiTro.Except(VaiTroHeThong.TatCa).ToList();
        if (vaiTro.Count == 0 || khongHopLe.Count > 0)
            throw new InvalidOperationException(
                $"Seed tài khoản '{tenDangNhap}': vai trò không hợp lệ [{string.Join(", ", khongHopLe)}]; " +
                $"hợp lệ: {string.Join(", ", VaiTroHeThong.TatCa)}.");

        var user = new NguoiDung { UserName = tenDangNhap, HoTen = hoTen, NgayTao = time.GetUtcNow().UtcDateTime };
        DamBao(await userManager.CreateAsync(user, matKhau), $"tạo tài khoản {tenDangNhap}");
        DamBao(await userManager.AddToRolesAsync(user, vaiTro), $"gán vai trò cho {tenDangNhap}");
        logger.LogInformation("Đã tạo tài khoản '{TenDangNhap}' ({VaiTro}).", tenDangNhap, string.Join(", ", vaiTro));
    }

    private static void DamBao(IdentityResult result, string thaoTac)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Seed thất bại khi {thaoTac}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
    }
}
