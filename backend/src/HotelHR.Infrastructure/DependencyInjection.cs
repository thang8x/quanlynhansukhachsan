using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Common.VanBan;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Infrastructure.VanBan;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Infrastructure.Identity;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Data.Interceptors;
using HotelHR.Infrastructure.LuuTru;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HotelHR.Infrastructure;

public static class DependencyInjection
{
    /// <param name="cauHinhDb">Ghi đè provider (dùng trong test); mặc định SQL Server với chuỗi kết nối "HotelHR".</param>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<DbContextOptionsBuilder>? cauHinhDb = null)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<AuditableEntityInterceptor>();

        // Factory (singleton) + DbContext scoped: resolver GraphQL chạy song song dùng factory, service nghiệp vụ dùng scoped.
        services.AddDbContextFactory<AppDbContext>((sp, options) =>
        {
            if (cauHinhDb is not null)
                cauHinhDb(options);
            else
                options.UseSqlServer(
                    configuration.GetConnectionString("HotelHR")
                        ?? throw new InvalidOperationException("Thiếu ConnectionStrings:HotelHR."),
                    sql => sql.EnableRetryOnFailure());

            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddIdentityCore<NguoiDung>(o =>
            {
                o.Password.RequiredLength = 8;
                o.Password.RequireNonAlphanumeric = false;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                o.User.RequireUniqueEmail = false;
            })
            .AddRoles<VaiTro>()
            .AddEntityFrameworkStores<AppDbContext>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.Section));
        services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.Section));
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IQuyenNguoiDungService, QuyenNguoiDungService>();
        // Tài khoản & phân quyền (đợt 2C)
        services.AddMemoryCache();
        services.AddSingleton<IKiemTraPhienService, KiemTraPhienService>();
        services.AddScoped<ITaiKhoanService, TaiKhoanService>();
        services.AddScoped<IVaiTroService, VaiTroService>();
        // Quyết định nhân sự (2D): thôi việc vô hiệu tài khoản, gợi ý vai trò, job áp dụng
        services.AddScoped<IThuHoiTaiKhoanNhanVien, ThuHoiTaiKhoanNhanVien>();
        services.AddScoped<IGoiYVaiTroService, GoiYVaiTroService>();
        // Tuyển dụng (2E): tên người đề xuất / xử lý
        services.AddScoped<ITenNguoiDungService, TenNguoiDungService>();
        services.Configure<QuyetDinhOptions>(configuration.GetSection(QuyetDinhOptions.Section));
        services.Configure<TuyenDungOptions>(configuration.GetSection(TuyenDungOptions.Section));
        services.AddScoped<DbInitializer>();
        services.AddScoped<Data.Seed.DuLieuMau.DuLieuMauSeeder>();
        services.AddScoped<Data.Seed.DuLieuMau.MauVanBanMauSeeder>();
        services.AddScoped<Data.Seed.DuLieuMau.NghiPhepMauSeeder>();
        services.AddScoped<Data.Seed.DuLieuMau.CaLichMauSeeder>();
        services.AddScoped<Data.Seed.DuLieuMau.LuongMauSeeder>();

        // Hạ tầng chung M2 (B2A.4): service nghiệp vụ tầng Application truy cập DB qua IAppDbContext.
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.Configure<LuuTruTepOptions>(configuration.GetSection(LuuTruTepOptions.Section));
        services.AddSingleton<ILuuTruTep, LuuTruTepCucBo>();

        // Mẫu văn bản & in trình ký (3C)
        services.Configure<InVanBanOptions>(configuration.GetSection(InVanBanOptions.Section));
        services.Configure<HopDongOptions>(configuration.GetSection(HopDongOptions.Section));
        services.Configure<HotelHR.Application.Services.CaLich.CaChamCongOptions>(
            configuration.GetSection(HotelHR.Application.Services.CaLich.CaChamCongOptions.Section));
        services.Configure<HotelHR.Application.Services.NghiPhep.NghiPhepOptions>(
            configuration.GetSection(HotelHR.Application.Services.NghiPhep.NghiPhepOptions.Section));
        services.AddSingleton<ITronVanBan, TronVanBanOpenXml>();
        services.AddSingleton<IBoChuyenPdf, BoChuyenPdfLibreOffice>();

        return services;
    }
}
