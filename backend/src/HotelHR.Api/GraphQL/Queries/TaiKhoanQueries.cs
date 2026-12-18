using HotChocolate.Authorization;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Tài khoản, vai trò, ma trận quyền, nhật ký đăng nhập (FR-TK-01, 06…08).</summary>
[QueryType]
public static class TaiKhoanQueries
{
    /// <summary>Sắp theo tên đăng nhập. Lọc tường minh (tìm tên đăng nhập / họ tên / email, vai trò, trạng thái).</summary>
    [Authorize(Policy = DanhSachQuyen.TaiKhoanXem)]
    [UsePaging(ConnectionName = "TaiKhoan", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static IQueryable<TaiKhoanDto> GetDanhSachTaiKhoan(
        string? timKiem, int? vaiTroId, bool? dangHoatDong, ITaiKhoanService s)
        => s.DanhSach(new TieuChiTaiKhoan(timKiem, vaiTroId, dangHoatDong));

    [Authorize(Policy = DanhSachQuyen.TaiKhoanXem)]
    public static Task<TaiKhoanDto> GetChiTietTaiKhoanAsync(int id, ITaiKhoanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    [Authorize(Policy = DanhSachQuyen.TaiKhoanXem)]
    public static Task<IReadOnlyList<VaiTroChiTietDto>> GetDanhSachVaiTroAsync(IVaiTroService s, CancellationToken ct)
        => s.DanhSachAsync(ct);

    [Authorize(Policy = DanhSachQuyen.VaiTroQuanLy)]
    public static Task<IReadOnlyList<QuyenDto>> GetDanhSachQuyenAsync(IVaiTroService s, CancellationToken ct)
        => s.DanhSachQuyenAsync(ct);

    /// <summary>Đủ mọi quyền của hệ thống, đánh dấu quyền đã cấp + phạm vi + quyền bảo vệ của Admin.</summary>
    [Authorize(Policy = DanhSachQuyen.VaiTroQuanLy)]
    public static Task<IReadOnlyList<QuyenCuaVaiTroDto>> GetMaTranQuyenAsync(int vaiTroId, IVaiTroService s, CancellationToken ct)
        => s.MaTranAsync(vaiTroId, ct);

    /// <summary>Mới nhất trước; khoảng ngày tính theo UTC.</summary>
    [Authorize(Policy = DanhSachQuyen.TaiKhoanXem)]
    [UsePaging(ConnectionName = "NhatKyDangNhap", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static IQueryable<NhatKyDangNhapDto> GetNhatKyDangNhap(
        int? nguoiDungId, DateOnly? tuNgay, DateOnly? denNgay, bool? thanhCong, ITaiKhoanService s)
        => s.NhatKyDangNhap(new TieuChiNhatKy(nguoiDungId, tuNgay, denNgay, thanhCong));
}
