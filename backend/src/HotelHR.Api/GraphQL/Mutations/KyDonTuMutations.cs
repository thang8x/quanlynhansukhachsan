using HotChocolate.Authorization;
using HotelHR.Application.Services.NghiPhep.ChotKy;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Nghỉ bù & chốt kỳ đơn từ – đợt 4E (module-4/04 §6).</summary>
[MutationType]
public static class KyDonTuMutations
{
    /// <summary>FR-NB-01: đổi phiếu OT trả tiền sang nghỉ bù khi chưa xác nhận giờ (NV của phiếu hoặc người duyệt).</summary>
    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaPhieuOTDto> QuyDoiOTSangNghiBuAsync(int id, string rowVersion,
        IDuyetPhieuOTService s, CancellationToken ct) => s.DoiSangNghiBuAsync(id, rowVersion, ct);

    [Authorize(Policy = DanhSachQuyen.BangCongChot)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaChotKyDonTuDto> ChotKyDonTuAsync(int nam, int thang, IKyDonTuService s, CancellationToken ct)
        => s.ChotAsync(nam, thang, ct);

    [Authorize(Policy = DanhSachQuyen.BangCongMoKhoa)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<TrangThaiKyDonTuDto> MoKhoaKyDonTuAsync(int nam, int thang, string? lyDo, IKyDonTuService s,
        CancellationToken ct) => s.MoKhoaAsync(nam, thang, lyDo, ct);
}
