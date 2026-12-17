using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Enums;
using Microsoft.Extensions.Options;

namespace HotelHR.Application.Services.Dashboard;

public sealed class DashboardService(IOptions<DashboardOptions> options) : IDashboardService
{
    private readonly DashboardOptions _options = options.Value;

    public TongQuanDashboard TaoTongQuan(int? nguoiDungId, IReadOnlyList<string> vaiTro) =>
        new(nguoiDungId, PhanQuyenGiaoDien.XacDinhPhamVi(vaiTro), PhanQuyenGiaoDien.XacDinhNhom(vaiTro));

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
    public Task<HangChoDuyet> LayHangChoDuyetAsync(TongQuanDashboard tongQuan, CancellationToken ct = default) =>
        Task.FromResult(new HangChoDuyet(
            false,
            tongQuan.PhamVi == PhamViDuLieu.CaNhan ? CheDoHangCho.DonCuaToi : CheDoHangCho.CanToiDuyet,
            0, [], []));
}
