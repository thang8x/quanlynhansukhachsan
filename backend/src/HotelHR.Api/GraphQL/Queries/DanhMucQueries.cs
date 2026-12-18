using HotChocolate.Authorization;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

[QueryType]
public static class DanhMucQueries
{
    [Authorize(Policy = DanhSachQuyen.DanhMucXem)]
    public static Task<IReadOnlyList<LoaiDanhMucDto>> GetDanhSachLoaiDanhMucAsync(IDanhMucService s, CancellationToken ct)
        => s.DanhSachLoaiAsync(ct);

    /// <summary>Mục theo loại, sắp theo ThuTu. Ô chọn trong form dùng mặc định chỉ mục đang hoạt động (BR-08).</summary>
    [Authorize(Policy = DanhSachQuyen.DanhMucXem)]
    public static Task<IReadOnlyList<DanhMucDto>> GetDanhMucTheoLoaiAsync(
        string maLoai, IDanhMucService s, CancellationToken ct, bool chiDangHoatDong = true)
        => s.TheoLoaiAsync(maLoai, chiDangHoatDong, ct);

    /// <summary>Mọi người dùng đăng nhập (form hồ sơ, ứng viên). Mặc định 34 đơn vị hiện hành.</summary>
    [Authorize]
    public static Task<IReadOnlyList<TinhThanhDto>> GetDanhSachTinhThanhAsync(
        ITinhThanhService s, CancellationToken ct, bool baoGomDaSapNhap = false)
        => s.DanhSachAsync(baoGomDaSapNhap, ct);
}
