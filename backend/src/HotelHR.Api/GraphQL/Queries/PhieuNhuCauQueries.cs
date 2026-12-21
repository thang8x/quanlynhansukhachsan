using HotChocolate.Authorization;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Phiếu nhu cầu tuyển dụng (FR-TD-01…04). Phạm vi TUYEN_DUNG.XEM theo bộ phận của phiếu.</summary>
[QueryType]
public static class PhieuNhuCauQueries
{
    /// <summary>Ngày lập mới nhất trước. canToiXuLy: HR – chờ thẩm định, GM – chờ duyệt, người đề xuất – bị trả lại.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungXem)]
    [UsePaging(ConnectionName = "PhieuNhuCauTuyenDung", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static Task<IQueryable<PhieuNhuCauDto>> GetDanhSachPhieuNhuCauTuyenDungAsync(
        string? timKiem, IReadOnlyList<TrangThaiPhieuNhuCau>? trangThai, int? boPhanId, bool? canToiXuLy,
        IPhieuNhuCauTruyVanService s, CancellationToken ct)
        => s.DanhSachAsync(new BoLocPhieuNhuCau(timKiem, trangThai, boPhanId, canToiXuLy ?? false), ct);

    /// <summary>Đếm cho tab: theo trạng thái + "cần tôi xử lý".</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungXem)]
    public static Task<SoLuongPhieuNhuCauDto> GetSoLuongPhieuNhuCauTuyenDungAsync(
        string? timKiem, int? boPhanId, IPhieuNhuCauTruyVanService s, CancellationToken ct)
        => s.DemAsync(timKiem, boPhanId, ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungXem)]
    public static Task<PhieuNhuCauDto> GetChiTietPhieuNhuCauTuyenDungAsync(
        int id, IPhieuNhuCauTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Phiếu đang tuyển trong phạm vi – ô chọn khi lập / sao chép hồ sơ.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungXem)]
    public static Task<IReadOnlyList<PhieuNhuCauDto>> GetPhieuNhuCauDangTuyenAsync(
        IPhieuNhuCauTruyVanService s, CancellationToken ct)
        => s.DangTuyenAsync(ct);
}
