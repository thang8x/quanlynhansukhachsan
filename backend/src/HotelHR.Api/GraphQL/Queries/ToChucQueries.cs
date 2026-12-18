using HotChocolate.Authorization;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

[QueryType]
public static class ToChucQueries
{
    /// <summary>Danh sách phẳng có boPhanChaId, sắp theo mã – FE dựng cây (FR-TC-01).</summary>
    [Authorize(Policy = DanhSachQuyen.ToChucXem)]
    public static Task<IReadOnlyList<BoPhanDto>> GetCayBoPhanAsync(
        IBoPhanService s, CancellationToken ct, bool chiDangHoatDong = true)
        => s.DanhSachAsync(chiDangHoatDong, ct);

    /// <summary>Mọi bộ phận kể cả đã ngừng – dùng cho bộ lọc / hiển thị dữ liệu cũ.</summary>
    [Authorize(Policy = DanhSachQuyen.ToChucXem)]
    public static Task<IReadOnlyList<BoPhanDto>> GetDanhSachBoPhanAsync(IBoPhanService s, CancellationToken ct)
        => s.DanhSachAsync(chiDangHoatDong: false, ct);

    /// <summary>boPhanId ⇒ gồm chức danh của bộ phận tổ tiên (BR-06).</summary>
    [Authorize(Policy = DanhSachQuyen.ToChucXem)]
    public static Task<IReadOnlyList<ChucDanhDto>> GetDanhSachChucDanhAsync(
        int? boPhanId, IChucDanhService s, CancellationToken ct, bool chiDangHoatDong = true)
        => s.DanhSachAsync(boPhanId, chiDangHoatDong, ct);

    /// <summary>Khung lương chỉ lộ cho TO_CHUC.QUAN_LY / BANG_LUONG.XEM (D4).</summary>
    [Authorize(Policy = DanhSachQuyen.ToChucXem)]
    public static Task<IReadOnlyList<CapBacDto>> GetDanhSachCapBacAsync(ICapBacService s, CancellationToken ct)
        => s.DanhSachAsync(ct);

    [Authorize(Policy = DanhSachQuyen.ToChucXem)]
    public static Task<IReadOnlyList<ChucVuDto>> GetDanhSachChucVuAsync(IChucVuService s, CancellationToken ct)
        => s.DanhSachAsync(ct);
}
