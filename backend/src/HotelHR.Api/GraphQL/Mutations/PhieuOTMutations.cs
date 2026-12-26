using HotChocolate.Authorization;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>
/// Tăng ca – đợt 4D (module-4/04 §6). Duyệt / từ chối / hủy phiếu OT dùng mutation riêng (quyết định 2026-12-25);
/// duyệt hàng loạt vẫn qua <c>duyetNhieuDon</c>. Quyền theo cấp / phạm vi kiểm trong service.
/// </summary>
[MutationType]
public static class PhieuOTMutations
{
    [Authorize(Policy = DanhSachQuyen.DonTao)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaTaoPhieuOTDto> TaoPhieuOTAsync(
        IReadOnlyList<int> nhanVienIds, DateOnly ngayOT, TimeOnly gioBatDau, TimeOnly gioKetThuc, HinhThucBuOT hinhThucBu,
        bool laLamLeTrongCa, string? lyDo, IPhieuOTService s, CancellationToken ct)
        => s.TaoAsync(new TaoPhieuOTLenh(nhanVienIds, new KhoangOT(ngayOT, gioBatDau, gioKetThuc), hinhThucBu,
            laLamLeTrongCa, lyDo), ct);

    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaPhieuOTDto> DuyetPhieuOTAsync(int id, string rowVersion, string? yKien,
        IDuyetPhieuOTService s, CancellationToken ct) => s.DuyetAsync(id, rowVersion, yKien, ct);

    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaPhieuOTDto> TuChoiPhieuOTAsync(int id, string rowVersion, string? lyDo,
        IDuyetPhieuOTService s, CancellationToken ct) => s.TuChoiAsync(id, rowVersion, lyDo, ct);

    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaPhieuOTDto> HuyPhieuOTAsync(int id, string rowVersion, string? lyDo,
        IDuyetPhieuOTService s, CancellationToken ct) => s.HuyAsync(id, rowVersion, lyDo, ct);

    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaPhieuOTDto> XacNhanGioOTAsync(int id, string rowVersion, TimeOnly gioBatDauThucTe,
        TimeOnly gioKetThucThucTe, string? ghiChu, IDuyetPhieuOTService s, CancellationToken ct)
        => s.XacNhanGioAsync(id, rowVersion, gioBatDauThucTe, gioKetThucThucTe, ghiChu, ct);
}
