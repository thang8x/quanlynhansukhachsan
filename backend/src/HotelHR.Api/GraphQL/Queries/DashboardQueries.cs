using HotChocolate.Authorization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.Dashboard;

namespace HotelHR.Api.GraphQL.Queries;

[QueryType]
public static class DashboardQueries
{
    /// <summary>Màn hình chính (PRD §2.3). Phạm vi dữ liệu tự xác định theo vai trò người đăng nhập.</summary>
    [Authorize]
    public static TongQuanDashboard GetTongQuanDashboard(ICurrentUser currentUser, IDashboardService dashboard)
        => dashboard.TaoTongQuan(currentUser.Id, currentUser.VaiTro);
}
