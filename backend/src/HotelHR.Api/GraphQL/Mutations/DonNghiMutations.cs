using HotChocolate.Authorization;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Đơn nghỉ & luồng duyệt – đợt 4C (module-4/04 §5). <c>duyetDon</c> / <c>tuChoiDon</c> / <c>huyDon</c> dùng chung phiếu OT (4D).</summary>
[MutationType]
public static class DonNghiMutations
{
    [Authorize(Policy = DanhSachQuyen.DonTao)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<KetQuaDonNghiDto> GuiDonNghiPhepAsync(
        int? nhanVienId, int loaiNghiPhepId, DateOnly tuNgay, DateOnly denNgay, BuoiNghi buoiBatDau, BuoiNghi buoiKetThuc,
        decimal? soGio, string? lyDo, IFile? taiLieu, IDonNghiPhepService s, CancellationToken ct)
    {
        var tg = new ThoiGianDon(tuNgay, denNgay, buoiBatDau, buoiKetThuc, soGio);
        if (taiLieu is null) return await s.GuiAsync(new GuiDonNghiLenh(nhanVienId, loaiNghiPhepId, tg, lyDo, null), ct);
        await using var noiDung = taiLieu.OpenReadStream();
        var tep = new TepTaiLen(taiLieu.Name, taiLieu.Length ?? 0, taiLieu.ContentType, noiDung);
        return await s.GuiAsync(new GuiDonNghiLenh(nhanVienId, loaiNghiPhepId, tg, lyDo, tep), ct);
    }

    /// <summary>Người gửi / người lập hoặc người có DON.DUYET trong phạm vi.</summary>
    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<DonNghiPhepDto> BoSungGiayToDonAsync(
        int donTuId, string rowVersion, IFile taiLieu, IDonNghiPhepService s, CancellationToken ct)
    {
        await using var noiDung = taiLieu.OpenReadStream();
        return await s.BoSungGiayToAsync(donTuId, rowVersion,
            new TepTaiLen(taiLieu.Name, taiLieu.Length ?? 0, taiLieu.ContentType, noiDung), ct);
    }

    /// <summary>Quyền theo cấp (DON.DUYET / DON.DUYET_CAP2) kiểm trong service.</summary>
    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaDonNghiDto> DuyetDonAsync(int id, string rowVersion, string? yKien, IDuyetDonService s,
        CancellationToken ct) => s.DuyetAsync(id, rowVersion, yKien, ct);

    /// <summary>Mỗi đơn một giao dịch; trả kết quả từng đơn.</summary>
    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<IReadOnlyList<KetQuaDuyetDonDto>> DuyetNhieuDonAsync(
        IReadOnlyList<DonCanDuyet> ds, string? yKien, IDuyetDonService s, CancellationToken ct)
        => s.DuyetNhieuAsync(ds, yKien, ct);

    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaDonNghiDto> TuChoiDonAsync(int id, string rowVersion, string? lyDo, IDuyetDonService s,
        CancellationToken ct) => s.TuChoiAsync(id, rowVersion, lyDo, ct);

    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaDonNghiDto> HuyDonAsync(int id, string rowVersion, string? lyDo, IDuyetDonService s,
        CancellationToken ct) => s.HuyAsync(id, rowVersion, lyDo, ct);

    [Authorize(Policy = DanhSachQuyen.DonTao)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaDonNghiDto> DoiThoiGianDonNghiAsync(
        int id, string rowVersion, DateOnly tuNgay, DateOnly denNgay, BuoiNghi buoiBatDau, BuoiNghi buoiKetThuc,
        decimal? soGio, IDonNghiPhepService s, CancellationToken ct)
        => s.DoiThoiGianAsync(id, rowVersion, new ThoiGianDon(tuNgay, denNgay, buoiBatDau, buoiKetThuc, soGio), ct);

    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaDonNghiDto> RutNganDonNghiAsync(
        int id, string rowVersion, DateOnly denNgayMoi, BuoiNghi buoiKetThucMoi, string? lyDo, IDuyetDonService s,
        CancellationToken ct) => s.RutNganAsync(id, rowVersion, denNgayMoi, buoiKetThucMoi, lyDo, ct);
}
