using HotChocolate.Authorization;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Đơn đổi / nhường ca – đợt 5B (module-5/04 §4). A gửi → B đồng ý → TBP duyệt.</summary>
[MutationType]
public static class DoiCaMutations
{
    /// <summary><c>lichLamViecDoiId = null</c> ⇒ nhường ca cho người nhận chưa có ca ngày đó.</summary>
    [Authorize(Policy = DanhSachQuyen.DonTao)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonDoiCaDto> DeNghiDoiCaAsync(
        int lichLamViecId, int nhanVienNhanId, int? lichLamViecDoiId, string? lyDo, IDoiCaService s, CancellationToken ct)
        => s.GuiAsync(new GuiDoiCaLenh(lichLamViecId, nhanVienNhanId, lichLamViecDoiId, lyDo), ct);

    /// <summary>Người nhận đồng ý (kiểm lại ràng buộc) – đơn chuyển vào hộp duyệt TBP.</summary>
    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonDoiCaDto> DongYDoiCaAsync(int id, string rowVersion, IDoiCaService s, CancellationToken ct)
        => s.DongYAsync(id, rowVersion, ct);

    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonDoiCaDto> TuChoiNhanCaAsync(int id, string rowVersion, string? lyDo, IDoiCaService s, CancellationToken ct)
        => s.TuChoiNhanAsync(id, rowVersion, lyDo, ct);

    /// <summary>TBP duyệt: kiểm lại ràng buộc rồi hoán đổi lịch (nguồn DOI_CA, đánh dấu sửa sau công bố).</summary>
    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonDoiCaDto> DuyetDoiCaAsync(int id, string rowVersion, string? yKien, IDoiCaService s, CancellationToken ct)
        => s.DuyetAsync(id, rowVersion, yKien, ct);

    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonDoiCaDto> TuChoiDoiCaAsync(int id, string rowVersion, string lyDo, IDoiCaService s, CancellationToken ct)
        => s.TuChoiAsync(id, rowVersion, lyDo, ct);

    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonDoiCaDto> HuyDoiCaAsync(int id, string rowVersion, IDoiCaService s, CancellationToken ct)
        => s.HuyAsync(id, rowVersion, ct);
}
