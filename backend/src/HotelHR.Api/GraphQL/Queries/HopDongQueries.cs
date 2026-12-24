using HotChocolate.Authorization;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Hợp đồng lao động – đợt 3B (module-3/04 §2). Phạm vi HOP_DONG.XEM và che lương áp trong service.</summary>
[QueryType]
public static class HopDongQueries
{
    /// <summary>Gợi ý khi mở form lập / tái ký HĐ (FR-HD-13, 14).</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    public static Task<GoiYHopDongDto> GetGoiYHopDongAsync(
        int nhanVienId, int? hopDongTruocId, IGoiYHopDongService s, CancellationToken ct)
        => s.LayAsync(nhanVienId, hopDongTruocId, ct);

    /// <summary>
    /// Ngày hiệu lực mới nhất trước. Tìm theo số HĐ / tên không dấu / mã NV; <paramref name="boPhanId"/> là bộ phận hiện tại
    /// của NV; <paramref name="sapHetHanTrongNgay"/> chỉ lấy HĐ hiệu lực hết hạn trong n ngày tới (FR-HD-16).
    /// </summary>
    [Authorize(Policy = DanhSachQuyen.HopDongXem)]
    [UsePaging(ConnectionName = "HopDong", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static Task<IQueryable<HopDongDto>> GetDanhSachHopDongAsync(
        string? timKiem, IReadOnlyList<TrangThaiHopDong>? trangThai, IReadOnlyList<LoaiHopDong>? loai, int? boPhanId,
        int? nhanVienId, int? sapHetHanTrongNgay, NhomLaoDong? nhomLaoDong, IHopDongTruyVanService s, CancellationToken ct)
        => s.DanhSachAsync(new BoLocHopDong(timKiem, trangThai, loai, boPhanId, nhanVienId, sapHetHanTrongNgay, nhomLaoDong), ct);

    /// <summary>Xuất Excel danh sách HĐ đang lọc (FR-CB-04, 3E) – không có cột lương; tải qua <c>GET /tep/xuat/{id}</c>.</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongXem)]
    public static Task<TepXuatDto> GetXuatDanhSachHopDongAsync(
        string? timKiem, IReadOnlyList<TrangThaiHopDong>? trangThai, IReadOnlyList<LoaiHopDong>? loai, int? boPhanId,
        int? nhanVienId, int? sapHetHanTrongNgay, NhomLaoDong? nhomLaoDong, IXuatHopDongService s, CancellationToken ct)
        => s.XuatAsync(new BoLocHopDong(timKiem, trangThai, loai, boPhanId, nhanVienId, sapHetHanTrongNgay, nhomLaoDong), ct);

    /// <summary>Đếm cho tab (cùng bộ lọc trừ trạng thái); <c>sapHetHan</c> mặc định theo HD_CANH_BAO_HET_HAN_NGAY.</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongXem)]
    public static Task<DemHopDongDto> GetDemHopDongTheoTrangThaiAsync(
        string? timKiem, IReadOnlyList<LoaiHopDong>? loai, int? boPhanId, int? nhanVienId, int? sapHetHanTrongNgay,
        NhomLaoDong? nhomLaoDong, IHopDongTruyVanService s, CancellationToken ct)
        => s.DemAsync(new BoLocHopDong(timKiem, null, loai, boPhanId, nhanVienId, sapHetHanTrongNgay, nhomLaoDong), ct);

    /// <summary>Chi tiết (dùng cả cho drawer tóm tắt – V-TC-08).</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongXem)]
    public static Task<HopDongDto> GetChiTietHopDongAsync(int id, IHopDongTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Tab "Hợp đồng" trong hồ sơ NV (không phân trang).</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongXem)]
    public static Task<IReadOnlyList<HopDongDto>> GetHopDongCuaNhanVienAsync(
        int nhanVienId, IHopDongTruyVanService s, CancellationToken ct)
        => s.CuaNhanVienAsync(nhanVienId, ct);

    /// <summary>HĐ của NV liên kết tài khoản (FR-CN-01, V-TC-09).</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongXem)]
    public static Task<IReadOnlyList<HopDongDto>> GetHopDongCuaToiAsync(IHopDongTruyVanService s, CancellationToken ct)
        => s.CuaToiAsync(ct);
}
