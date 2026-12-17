namespace HotelHR.Application.Services.Dashboard;

/// <summary>
/// Dữ liệu Dashboard. Mỗi khối lấy độc lập để lỗi một khối không ảnh hưởng khối khác.
/// M1: các khối trả trạng thái "chưa triển khai"; M2–M5 nối nguồn dữ liệu thật (ROADMAP).
/// </summary>
public interface IDashboardService
{
    TongQuanDashboard TaoTongQuan(int? nguoiDungId, IReadOnlyList<string> vaiTro);

    /// <returns>null khi phạm vi là cá nhân (thay bằng <see cref="LayTheCaNhanAsync"/>).</returns>
    Task<KpiNhanSu?> LayKpiNhanSuAsync(TongQuanDashboard tongQuan, CancellationToken ct = default);

    /// <returns>null khi phạm vi không phải cá nhân.</returns>
    Task<TheCaNhan?> LayTheCaNhanAsync(TongQuanDashboard tongQuan, CancellationToken ct = default);

    Task<CanhBaoHopDong> LayCanhBaoHopDongAsync(TongQuanDashboard tongQuan, CancellationToken ct = default);

    Task<HangChoDuyet> LayHangChoDuyetAsync(TongQuanDashboard tongQuan, CancellationToken ct = default);
}
