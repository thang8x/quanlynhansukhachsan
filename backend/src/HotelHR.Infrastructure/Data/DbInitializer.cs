using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Infrastructure.Data.Seed.DuLieuMau;
using HotelHR.Infrastructure.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

    /// <summary>
    /// B3F.1 – seed NV / HĐ / phụ lục / mẫu văn bản mẫu (mã DEMO..). CHỈ bật ở Development / E2E; Production luôn bỏ qua.
    /// </summary>
    public bool DuLieuMau { get; set; }
}

public sealed class TaiKhoanMau
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
    public List<string> VaiTro { get; set; } = [];
    /// <summary>Bật để demo/kiểm thử luồng bắt buộc đổi mật khẩu (PRD §2.2).</summary>
    public bool BatBuocDoiMatKhau { get; set; }
}

/// <summary>Seed dữ liệu tối thiểu, chạy lặp lại an toàn (idempotent).</summary>
public sealed class DbInitializer(
    RoleManager<VaiTro> roleManager,
    UserManager<NguoiDung> userManager,
    AppDbContext db,
    IOptions<SeedOptions> options,
    TimeProvider time,
    IServiceProvider services,
    ILogger<DbInitializer> logger)
{
    /// <param name="choPhepDuLieuMau">false ở Production – dữ liệu mẫu không bao giờ ghi vào môi trường thật.</param>
    public async Task SeedAsync(bool choPhepDuLieuMau = false)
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
            await TaoNeuChuaCoAsync(tk.TenDangNhap, tk.HoTen, tk.MatKhau, tk.VaiTro, tk.BatBuocDoiMatKhau);

        await BuTenKhongDauAsync();

        if (opt.DuLieuMau && !choPhepDuLieuMau)
            logger.LogWarning("Seed:DuLieuMau bị bỏ qua – không chạy dữ liệu mẫu ở môi trường này.");
        else if (opt.DuLieuMau)
            await services.GetRequiredService<DuLieuMauSeeder>().SeedAsync();
    }

    /// <summary>
    /// Migration ThemTinhThanh thêm cột TenKhongDau =  cho NV đã có (SQL không bỏ dấu được) ⇒ tính bù ở đây (module-2/03 §3.2).
    /// </summary>
    private async Task BuTenKhongDauAsync()
    {
        var dsThieu = await db.NhanVien.IgnoreQueryFilters().Where(nv => nv.TenKhongDau == "").ToListAsync();
        if (dsThieu.Count == 0) return;

        foreach (var nv in dsThieu) nv.TenKhongDau = ChuoiTiengViet.TaoKhoaTimKiem(nv.HoTen);
        await db.SaveChangesAsync();
        logger.LogInformation("Đã tính TenKhongDau cho {SoNhanVien} nhân viên.", dsThieu.Count);
    }

    private async Task TaoNeuChuaCoAsync(
        string tenDangNhap, string hoTen, string matKhau, IReadOnlyCollection<string> vaiTro, bool batBuocDoiMatKhau = false)
    {
        if (await userManager.FindByNameAsync(tenDangNhap) is not null) return;

        var khongHopLe = vaiTro.Except(VaiTroHeThong.TatCa).ToList();
        if (vaiTro.Count == 0 || khongHopLe.Count > 0)
            throw new InvalidOperationException(
                $"Seed tài khoản '{tenDangNhap}': vai trò không hợp lệ [{string.Join(", ", khongHopLe)}]; " +
                $"hợp lệ: {string.Join(", ", VaiTroHeThong.TatCa)}.");

        var user = new NguoiDung
        {
            UserName = tenDangNhap, HoTen = hoTen, NgayTao = time.GetUtcNow().UtcDateTime,
            BatBuocDoiMatKhau = batBuocDoiMatKhau,
        };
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
