using HotelHR.Application.Common;

namespace HotelHR.Application.Services.Dashboard;

/// <summary>
/// Dữ liệu Dashboard. Mỗi khối lấy độc lập để lỗi một khối không ảnh hưởng khối khác.
/// M1: các khối trả trạng thái "chưa triển khai"; M2–M5 nối nguồn dữ liệu thật (ROADMAP).
/// </summary>
public interface IDashboardService
{
    /// <summary>Phạm vi = phạm vi của quyền DASHBOARD.XEM, nhóm = nhóm trong token (không suy từ tên vai trò).</summary>
    TongQuanDashboard TaoTongQuan(ICurrentUser user);

    /// <returns>null khi phạm vi là cá nhân (thay bằng <see cref="LayTheCaNhanAsync"/>).</returns>
    Task<KpiNhanSu?> LayKpiNhanSuAsync(TongQuanDashboard tongQuan, CancellationToken ct = default);

    /// <returns>null khi phạm vi không phải cá nhân.</returns>
    Task<TheCaNhan?> LayTheCaNhanAsync(TongQuanDashboard tongQuan, CancellationToken ct = default);

    Task<CanhBaoHopDong> LayCanhBaoHopDongAsync(TongQuanDashboard tongQuan, CancellationToken ct = default);

    /// <returns>null khi người xem không có quyền duyệt và không có quyền tạo đơn.</returns>
    Task<HangChoDuyet?> LayHangChoDuyetAsync(TongQuanDashboard tongQuan, CancellationToken ct = default);

    /// <summary>W7010 (v0.13): kỳ phép năm quá hạn tồn chưa chốt tồn – chỉ người có <c>PHEP.QUAN_LY</c>; null nếu không có quyền.</summary>
    Task<IReadOnlyList<CanhBaoKyPhep>?> LayCanhBaoKyPhepAsync(CancellationToken ct = default);
}
