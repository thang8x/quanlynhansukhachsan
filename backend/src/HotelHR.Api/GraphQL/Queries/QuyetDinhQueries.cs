using HotChocolate.Authorization;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Quyết định nhân sự & nhiệm kỳ chức vụ (FR-QD-01, 08). Phạm vi QUYET_DINH.XEM áp trong service (D3).</summary>
[QueryType]
public static class QuyetDinhQueries
{
    /// <summary>Ngày hiệu lực mới nhất trước. Lọc tường minh: tìm số QĐ / tên / mã NV, loại, trạng thái, NV, khoảng ngày hiệu lực.</summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhXem)]
    [UsePaging(ConnectionName = "QuyetDinh", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static Task<IQueryable<QuyetDinhDto>> GetDanhSachQuyetDinhAsync(
        string? timKiem, IReadOnlyList<LoaiQuyetDinh>? loai, IReadOnlyList<TrangThaiQuyetDinh>? trangThai,
        int? nhanVienId, DateOnly? tuNgay, DateOnly? denNgay, IQuyetDinhTruyVanService s, CancellationToken ct)
        => s.DanhSachAsync(new BoLocQuyetDinh(timKiem, loai, trangThai, nhanVienId, tuNgay, denNgay), ct);

    /// <summary>Đếm theo trạng thái cho tab danh sách (cùng bộ lọc, bỏ qua trạng thái).</summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhXem)]
    public static Task<IReadOnlyList<SoLuongQuyetDinhDto>> GetSoLuongQuyetDinhAsync(
        string? timKiem, IReadOnlyList<LoaiQuyetDinh>? loai, int? nhanVienId, DateOnly? tuNgay, DateOnly? denNgay,
        IQuyetDinhTruyVanService s, CancellationToken ct)
        => s.DemTheoTrangThaiAsync(new BoLocQuyetDinh(timKiem, loai, null, nhanVienId, tuNgay, denNgay), ct);

    [Authorize(Policy = DanhSachQuyen.QuyetDinhXem)]
    public static Task<QuyetDinhDto> GetChiTietQuyetDinhAsync(int id, IQuyetDinhTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    [Authorize(Policy = DanhSachQuyen.QuyetDinhXem)]
    public static Task<IReadOnlyList<QuyetDinhDto>> GetQuyetDinhCuaToiAsync(IQuyetDinhTruyVanService s, CancellationToken ct)
        => s.CuaToiAsync(ct);

    /// <summary>dangMo: true = chưa kết thúc tại hôm nay, false = đã kết thúc, null = tất cả.</summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhXem)]
    public static Task<IReadOnlyList<BoNhiemChucVuDto>> GetNhiemKyChucVuAsync(
        int? boPhanId, int? nhanVienId, bool? dangMo, IQuyetDinhTruyVanService s, CancellationToken ct)
        => s.NhiemKyAsync(boPhanId, nhanVienId, dangMo, ct);
}
