using HotChocolate.Authorization;
using HotelHR.Application.Services.Luong.TinhLuong;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Tính lương tháng – đợt 6B (module-6/04 §4 TL-01). Quyền <c>BANG_LUONG.TINH</c>.</summary>
[MutationType]
public static class TinhLuongMutations
{
    /// <summary>Tính / tính lại bảng Nháp của kỳ đã chốt công; <paramref name="rowVersion"/> = của bảng khi tính lại (tùy chọn).</summary>
    [Authorize(Policy = DanhSachQuyen.BangLuongTinh)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<TomTatTinhLuongDto> TinhLuongThangAsync(int kyLuongId, string? rowVersion, ITinhLuongService s,
        CancellationToken ct) => s.TinhLuongThangAsync(new TinhLuongThangLenh(kyLuongId, rowVersion), ct);
}
