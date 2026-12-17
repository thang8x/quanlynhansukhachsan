using System.Reflection;

namespace HotelHR.Api.GraphQL.Queries;

public sealed record ThongTinHeThong(string TenUngDung, string PhienBan, string MoiTruong, DateTime ThoiGianMayChu);

[QueryType]
public static class HeThongQueries
{
    /// <summary>Thông tin phiên bản hệ thống – không yêu cầu đăng nhập, dùng kiểm tra kết nối.</summary>
    public static ThongTinHeThong GetPhienBanHeThong(IHostEnvironment env, TimeProvider time)
    {
        var phienBan = typeof(HeThongQueries).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0";
        return new ThongTinHeThong("Hotel HR", phienBan.Split('+')[0], env.EnvironmentName, time.GetUtcNow().UtcDateTime);
    }
}
