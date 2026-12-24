using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Lập / sửa / xóa HĐ nháp – đợt 3B (module-3/04 §3, FR-HD-01…05).</summary>
[MutationType]
public static class HopDongMutations
{
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaLuuHopDongDto> TaoHopDongLaoDongAsync(
        int nhanVienId, LoaiHopDong loai, int? hopDongTruocId, DateOnly ngayKy, DateOnly ngayHieuLuc,
        DateOnly? ngayHetHan, int chucDanhId, int boPhanId, HinhThucTraLuong hinhThucTraLuong, decimal luongCoBan,
        decimal? luongHieuQua, NhomLaoDong? nhomLaoDong, decimal? tyLeLuongThuViec, decimal? luongCoBanChinhThuc,
        decimal? luongHieuQuaChinhThuc, decimal luongDongBaoHiem, IReadOnlyList<PhuCapLenh> phuCap,
        string? diaDiemLamViec, string? thoiGioLamViec, string? ghiChu, IHopDongService s, CancellationToken ct)
        => s.TaoAsync(nhanVienId, new ThongTinHopDongLenh(loai, hopDongTruocId, ngayKy, ngayHieuLuc, ngayHetHan,
            chucDanhId, boPhanId, nhomLaoDong, hinhThucTraLuong, luongCoBan, luongHieuQua ?? 0, tyLeLuongThuViec,
            luongCoBanChinhThuc, luongHieuQuaChinhThuc, luongDongBaoHiem, phuCap, diaDiemLamViec, thoiGioLamViec, ghiChu), ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaLuuHopDongDto> CapNhatHopDongAsync(
        int id, string rowVersion, LoaiHopDong loai, int? hopDongTruocId, DateOnly ngayKy, DateOnly ngayHieuLuc,
        DateOnly? ngayHetHan, int chucDanhId, int boPhanId, HinhThucTraLuong hinhThucTraLuong, decimal luongCoBan,
        decimal? luongHieuQua, NhomLaoDong? nhomLaoDong, decimal? tyLeLuongThuViec, decimal? luongCoBanChinhThuc,
        decimal? luongHieuQuaChinhThuc, decimal luongDongBaoHiem, IReadOnlyList<PhuCapLenh> phuCap,
        string? diaDiemLamViec, string? thoiGioLamViec, string? ghiChu, IHopDongService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinHopDongLenh(loai, hopDongTruocId, ngayKy, ngayHieuLuc, ngayHetHan,
            chucDanhId, boPhanId, nhomLaoDong, hinhThucTraLuong, luongCoBan, luongHieuQua ?? 0, tyLeLuongThuViec,
            luongCoBanChinhThuc, luongHieuQuaChinhThuc, luongDongBaoHiem, phuCap, diaDiemLamViec, thoiGioLamViec, ghiChu), ct);

    /// <summary>Xóa mềm HĐ nháp (FR-HD-05); khác hủy HĐ có lý do (FR-HD-09).</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<bool> XoaHopDongAsync(int id, string rowVersion, IHopDongService s, CancellationToken ct)
        => s.XoaAsync(id, rowVersion, ct);
}
