using HotChocolate.Authorization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.Dashboard;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

[QueryType]
public static class DashboardQueries
{
    /// <summary>Màn hình chính (PRD §2.3). Cần quyền DASHBOARD.XEM; phạm vi dữ liệu theo phạm vi của quyền đó.</summary>
    [Authorize(Policy = DanhSachQuyen.DashboardXem)]
    public static TongQuanDashboard GetTongQuanDashboard(ICurrentUser currentUser, IDashboardService dashboard)
        => dashboard.TaoTongQuan(currentUser);
}
