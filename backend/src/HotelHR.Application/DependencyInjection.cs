using HotelHR.Application.Services.Dashboard;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Application;

public static class DependencyInjection
{
    /// <summary>Đăng ký service nghiệp vụ. Options (vd. <see cref="DashboardOptions"/>) được bind ở tầng Api.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
