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
    {
        descriptor.Ignore(x => x.NguoiDungId); // nội bộ, dùng lọc dữ liệu cá nhân
        descriptor.Ignore(x => x.CheDoHangCho); // nội bộ, lộ qua hangChoDuyet.cheDo
    }

    public static Task<KpiNhanSu?> GetKpiNhanSuAsync(
        [Parent] TongQuanDashboard d, IDashboardService s, CancellationToken ct) => s.LayKpiNhanSuAsync(d, ct);

    public static Task<TheCaNhan?> GetTheCaNhanAsync(
        [Parent] TongQuanDashboard d, IDashboardService s, CancellationToken ct) => s.LayTheCaNhanAsync(d, ct);

    public static async Task<CanhBaoHopDong?> GetCanhBaoHopDongAsync(
        [Parent] TongQuanDashboard d, IDashboardService s, CancellationToken ct) => await s.LayCanhBaoHopDongAsync(d, ct);

    /// <summary>W7010 – kỳ phép năm quá hạn tồn chưa chốt (chỉ <c>PHEP.QUAN_LY</c>, null nếu không có quyền).</summary>
    public static Task<IReadOnlyList<CanhBaoKyPhep>?> GetCanhBaoKyPhepAsync(IDashboardService s, CancellationToken ct)
        => s.LayCanhBaoKyPhepAsync(ct);

    /// <summary>null khi người xem không có quyền duyệt lẫn tạo đơn (vd. Admin, Kế toán) ⇒ FE ẩn khối.</summary>
    public static async Task<HangChoDuyet?> GetHangChoDuyetAsync(
        [Parent] TongQuanDashboard d, IDashboardService s, CancellationToken ct) => await s.LayHangChoDuyetAsync(d, ct);
}
