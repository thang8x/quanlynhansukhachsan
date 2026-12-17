using HotelHR.Application.Services.Dashboard;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>
/// Các khối Dashboard là field nullable có resolver riêng: một khối lỗi chỉ làm khối đó = null,
/// các khối còn lại vẫn trả dữ liệu.
/// </summary>
[ObjectType<TongQuanDashboard>]
public static partial class TongQuanDashboardType
{
    static partial void Configure(IObjectTypeDescriptor<TongQuanDashboard> descriptor)
        => descriptor.Ignore(x => x.NguoiDungId); // nội bộ, dùng lọc dữ liệu cá nhân

    public static Task<KpiNhanSu?> GetKpiNhanSuAsync(
        [Parent] TongQuanDashboard d, IDashboardService s, CancellationToken ct) => s.LayKpiNhanSuAsync(d, ct);

    public static Task<TheCaNhan?> GetTheCaNhanAsync(
        [Parent] TongQuanDashboard d, IDashboardService s, CancellationToken ct) => s.LayTheCaNhanAsync(d, ct);

    public static async Task<CanhBaoHopDong?> GetCanhBaoHopDongAsync(
        [Parent] TongQuanDashboard d, IDashboardService s, CancellationToken ct) => await s.LayCanhBaoHopDongAsync(d, ct);

    public static async Task<HangChoDuyet?> GetHangChoDuyetAsync(
        [Parent] TongQuanDashboard d, IDashboardService s, CancellationToken ct) => await s.LayHangChoDuyetAsync(d, ct);
}
