using HotelHR.Api.Auth;
using HotelHR.Api.GraphQL;
using HotelHR.Api.Hosting;
using HotelHR.Application;
using HotelHR.Application.Common;
using HotelHR.Application.Services.Dashboard;
using HotelHR.Infrastructure;
using HotelHR.Infrastructure.Data;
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
    builder.Services.AddApplication();
    builder.Services.Configure<DashboardOptions>(builder.Configuration.GetSection(DashboardOptions.Section));
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddJwtAuthentication();
    builder.Services.AddHostedService<SeedHostedService>();

    var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
    builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

    builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
    builder.Services.AddHotelHRGraphQL(builder.Environment.IsDevelopment());

    var app = builder.Build();

    app.UseSerilogRequestLogging();
    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapHealthChecks("/health");
    app.MapGraphQL();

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
