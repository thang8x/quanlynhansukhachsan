using HotelHR.Api.Auth;
using HotelHR.Api.Endpoints;
using HotelHR.Api.GraphQL;
using HotelHR.Api.Hosting;
using HotelHR.Application;
using HotelHR.Application.Common;
using HotelHR.Application.Services.Dashboard;
using HotelHR.Infrastructure;
using HotelHR.Infrastructure.Data;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // preserveStaticLogger: logger DI tạo riêng, không "freeze" bootstrap logger tĩnh dùng chung
    // => dựng nhiều host trong cùng process (integration test) không lỗi "logger is already frozen".
    builder.Services.AddSerilog(
        (sp, cfg) => cfg
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(sp)
            .Enrich.FromLogContext()
            .WriteTo.Console(),
        preserveStaticLogger: true);

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddSingleton<ICurrentUser, HttpCurrentUser>();
    builder.Services.AddSingleton<IThongTinYeuCau, HttpThongTinYeuCau>();
    builder.Services.Configure<ForwardedHeadersOptions>(o =>
    {
        // Chỉ tin X-Forwarded-For từ proxy khai báo rõ (mặc định: chỉ loopback) – tránh giả mạo IP trong nhật ký.
        o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        foreach (var ip in builder.Configuration.GetSection("ReverseProxy:KnownProxies").Get<string[]>() ?? [])
            o.KnownProxies.Add(System.Net.IPAddress.Parse(ip));
    });
    builder.Services.AddApplication();
    builder.Services.Configure<DashboardOptions>(builder.Configuration.GetSection(DashboardOptions.Section));
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddJwtAuthentication();
    builder.Services.AddHostedService<SeedHostedService>();
    builder.Services.AddHostedService<HotelHR.Infrastructure.Jobs.ApDungQuyetDinhJob>();
    builder.Services.AddHostedService<HotelHR.Infrastructure.Jobs.AnDanhHoSoTuyenDungJob>();
    builder.Services.AddHostedService<HotelHR.Infrastructure.Jobs.HopDongHangNgayJob>();
    builder.Services.AddHostedService<HotelHR.Infrastructure.Jobs.NghiPhepHangNgayJob>();
    builder.Services.AddHostedService<HotelHR.Infrastructure.Jobs.CaChamCongHangNgayJob>();

    var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
    builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

    builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
    builder.Services.AddHotelHRGraphQL(builder.Environment.IsDevelopment());

    var app = builder.Build();

    app.UseForwardedHeaders();
    // SWA Linked Backend chỉ proxy /api/* (Phase 3 – Cách A): mọi endpoint dùng được cả có và không có tiền tố /api.
    // Với minimal hosting phải gọi UseRouting() ngay sau UsePathBase để route khớp theo đường dẫn đã bỏ tiền tố.
    app.UsePathBase("/api");
    app.UseRouting();
    app.UseSerilogRequestLogging();
    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapHealthChecks("/health"); // readiness: có kiểm tra kết nối SQL
    // liveness cho Health Check của App Service: không chạm DB, tránh vòng restart khi SQL chập chờn (R6)
    app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
    app.MapGraphQL();
    app.MapTepEndpoints();

    // Hỗ trợ lệnh: dotnet run -- schema export --output schema.graphql
    await app.RunWithGraphQLCommandsAsync(args);
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Ứng dụng dừng do lỗi khởi động");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

public partial class Program;
