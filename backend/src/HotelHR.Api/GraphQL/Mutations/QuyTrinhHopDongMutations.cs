using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>
/// Trình – duyệt – trả lại – thu hồi – hủy HĐ (module-3/04 §3, FR-HD-06…09). <c>lyDo</c> khai báo nullable để thiếu lý do
/// luôn trả mã nghiệp vụ <c>THIEU_LY_DO</c> (V-DUYET-01).
/// </summary>
[MutationType]
public static class QuyTrinhHopDongMutations
{
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HopDongDto> TrinhDuyetHopDongAsync(
        int id, string rowVersion, string? yKien, IQuyTrinhHopDongService s, CancellationToken ct)
        => s.TrinhDuyetAsync(id, rowVersion, yKien, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HopDongDto> DuyetHopDongAsync(
        int id, string rowVersion, string? yKien, IQuyTrinhHopDongService s, CancellationToken ct)
        => s.DuyetAsync(id, rowVersion, yKien, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HopDongDto> TraLaiHopDongAsync(
        int id, string rowVersion, string? lyDo, IQuyTrinhHopDongService s, CancellationToken ct)
        => s.TraLaiAsync(id, rowVersion, lyDo, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HopDongDto> ThuHoiHopDongAsync(
        int id, string rowVersion, string? lyDo, IQuyTrinhHopDongService s, CancellationToken ct)
        => s.ThuHoiAsync(id, rowVersion, lyDo, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HopDongDto> HuyHopDongAsync(
        int id, string rowVersion, string? lyDo, IQuyTrinhHopDongService s, CancellationToken ct)
        => s.HuyAsync(id, rowVersion, lyDo, ct);

    /// <summary>Chấm dứt HĐ hiệu lực không qua QĐ (v0.9): chỉ chuyển chính thức / khác; lý do nghỉ việc ⇒ E6016.</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HopDongDto> ChamDutHopDongAsync(
        int id, string rowVersion, DateOnly ngayChamDut, HotelHR.Domain.Enums.LyDoChamDutHopDong lyDoLoai, string? lyDo,
        IChamDutHopDongService s, CancellationToken ct)
        => s.ChamDutAsync(id, rowVersion, ngayChamDut, lyDoLoai, lyDo, ct);
}
