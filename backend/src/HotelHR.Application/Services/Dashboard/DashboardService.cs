using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.Extensions.Options;

namespace HotelHR.Application.Services.Dashboard;

public sealed class DashboardService(IOptions<DashboardOptions> options) : IDashboardService
{
    private readonly DashboardOptions _options = options.Value;

    /// <summary>Có một trong các quyền này ⇒ hàng chờ ở chế độ "Cần tôi duyệt" (PRD §2.3).</summary>
    private static readonly string[] QuyenDuyet =
    [
        DanhSachQuyen.DonDuyet, DanhSachQuyen.DonDuyetCap2, DanhSachQuyen.BangCongXacNhan,
        DanhSachQuyen.BangCongChot, DanhSachQuyen.BangLuongDuyet, DanhSachQuyen.QuyetDinhKy,
        DanhSachQuyen.TuyenDungQuanLy, DanhSachQuyen.TuyenDungDuyet, // thẩm định / duyệt phiếu, đề nghị (FR-DB-03)
    ];

    public TongQuanDashboard TaoTongQuan(ICurrentUser user) => new(
        user.Id,
        user.PhamVi(DanhSachQuyen.DashboardXem) ?? PhamViDuLieu.CaNhan,
        user.NhomGiaoDien,
        XacDinhCheDoHangCho(user));

    /// <returns>null khi không có quyền duyệt lẫn quyền tạo đơn (vd. Admin, Kế toán) ⇒ FE ẩn khối.</returns>
    public static CheDoHangCho? XacDinhCheDoHangCho(ICurrentUser user) =>
        QuyenDuyet.Any(ma => user.CoQuyen(ma)) ? CheDoHangCho.CanToiDuyet
        : user.CoQuyen(DanhSachQuyen.DonTao) ? CheDoHangCho.DonCuaToi
        : null;

    // TODO(M2): đếm từ NhanVien theo phạm vi (toàn KS / BoPhanId của TBP).
    public Task<KpiNhanSu?> LayKpiNhanSuAsync(TongQuanDashboard tongQuan, CancellationToken ct = default) =>
        Task.FromResult<KpiNhanSu?>(tongQuan.PhamVi == PhamViDuLieu.CaNhan
            ? null
            : new KpiNhanSu(false, 0, 0, 0, 0m, 0, [], []));

    // TODO(M2/M4): hồ sơ của chính người dùng + số dư phép/nghỉ bù.
    public Task<TheCaNhan?> LayTheCaNhanAsync(TongQuanDashboard tongQuan, CancellationToken ct = default) =>
        Task.FromResult<TheCaNhan?>(tongQuan.PhamVi == PhamViDuLieu.CaNhan
            ? new TheCaNhan(false, null, null, null, null, null)
            : null);

    // TODO(M2: chứng chỉ, M3: hợp đồng): lọc theo phạm vi, hạn ≤ SoNgayCanhBaoHetHan.
    public Task<CanhBaoHopDong> LayCanhBaoHopDongAsync(TongQuanDashboard tongQuan, CancellationToken ct = default) =>
        Task.FromResult(new CanhBaoHopDong(false, _options.SoNgayCanhBaoHetHan, []));

    // TODO(M4: đơn từ, bảng công · M5: bảng lương): chỉ mục người dùng có quyền duyệt.
    public Task<HangChoDuyet?> LayHangChoDuyetAsync(TongQuanDashboard tongQuan, CancellationToken ct = default) =>
        Task.FromResult(tongQuan.CheDoHangCho is { } cheDo ? new HangChoDuyet(false, cheDo, 0, [], []) : null);
}
