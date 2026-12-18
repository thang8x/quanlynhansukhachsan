using HotChocolate.Authorization;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Bộ phận, chức danh, cấp bậc (FR-TC-02…06). Không có mutation gán trưởng bộ phận – qua QĐ (FR-TC-04).</summary>
[MutationType]
public static class ToChucMutations
{
    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<BoPhanDto> TaoBoPhanAsync(
        string ma, string ten, int? boPhanChaId, bool vanHanh24x7, NhomLaoDong nhomLaoDongMacDinh,
        bool huongServiceCharge, IBoPhanService s, CancellationToken ct)
        => s.TaoAsync(new TaoBoPhanLenh(ma, ten, boPhanChaId, vanHanh24x7, nhomLaoDongMacDinh, huongServiceCharge), ct);

    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<BoPhanDto> CapNhatBoPhanAsync(
        int id, string ma, string ten, int? boPhanChaId, bool vanHanh24x7, NhomLaoDong nhomLaoDongMacDinh,
        bool huongServiceCharge, string rowVersion, IBoPhanService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatBoPhanLenh(
            id, ma, ten, boPhanChaId, vanHanh24x7, nhomLaoDongMacDinh, huongServiceCharge, rowVersion), ct);

    /// <summary>ngung = true: ngừng (BR-05); false: kích hoạt lại.</summary>
    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<BoPhanDto> NgungBoPhanAsync(int id, bool ngung, IBoPhanService s, CancellationToken ct)
        => s.NgungAsync(id, ngung, ct);

    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ChucDanhDto> TaoChucDanhAsync(
        string ma, string ten, int boPhanId, TrinhDoYeuCau trinhDoYeuCau, IChucDanhService s, CancellationToken ct)
        => s.TaoAsync(new TaoChucDanhLenh(ma, ten, boPhanId, trinhDoYeuCau), ct);

    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ChucDanhDto> CapNhatChucDanhAsync(
        int id, string ma, string ten, int boPhanId, TrinhDoYeuCau trinhDoYeuCau, string rowVersion,
        IChucDanhService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatChucDanhLenh(id, ma, ten, boPhanId, trinhDoYeuCau, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ChucDanhDto> NgungChucDanhAsync(int id, bool ngung, IChucDanhService s, CancellationToken ct)
        => s.NgungAsync(id, ngung, ct);

    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<CapBacDto> TaoCapBacAsync(
        string ma, string ten, int bac, decimal luongToiThieu, decimal luongToiDa, decimal heSoDiemSVC,
        ICapBacService s, CancellationToken ct)
        => s.TaoAsync(new TaoCapBacLenh(ma, ten, bac, luongToiThieu, luongToiDa, heSoDiemSVC), ct);

    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<CapBacDto> CapNhatCapBacAsync(
        int id, string ma, string ten, int bac, decimal luongToiThieu, decimal luongToiDa, decimal heSoDiemSVC,
        string rowVersion, ICapBacService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatCapBacLenh(id, ma, ten, bac, luongToiThieu, luongToiDa, heSoDiemSVC, rowVersion), ct);

    // ── Chức vụ (FR-QD-09) ──
    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ChucVuDto> TaoChucVuAsync(
        string ma, string ten, int capQuanLy, decimal? mucPhuCapMacDinh, IChucVuService s, CancellationToken ct)
        => s.TaoAsync(new TaoChucVuLenh(ma, ten, capQuanLy, mucPhuCapMacDinh), ct);

    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ChucVuDto> CapNhatChucVuAsync(
        int id, string ma, string ten, int capQuanLy, decimal? mucPhuCapMacDinh, string rowVersion,
        IChucVuService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatChucVuLenh(id, ma, ten, capQuanLy, mucPhuCapMacDinh, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.ToChucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ChucVuDto> NgungChucVuAsync(int id, bool ngung, IChucVuService s, CancellationToken ct)
        => s.NgungAsync(id, ngung, ct);
}
