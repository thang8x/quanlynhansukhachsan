using HotChocolate.Authorization;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Cấu hình nghỉ phép – đợt 4A (module-4/04 §3).</summary>
[MutationType]
public static class CauHinhNghiPhepMutations
{
    // ── Loại nghỉ (FR-NP-01) ──
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<LoaiNghiPhepDto> TaoLoaiNghiAsync(
        string ma, string ten, LoaiNghi nhom, TraLuongNghi traLuong, LoaiQuyNghi? quyTru, DonViNghi donViToiThieu,
        decimal? gioiHanNgay, CachDemNgayNghi cachDemNgay, bool canGiayTo, decimal? nguongCap2Ngay, int thuTu,
        ILoaiNghiPhepService s, CancellationToken ct)
        => s.TaoAsync(ma, nhom, new ThongTinLoaiNghiLenh(
            ten, traLuong, quyTru, donViToiThieu, gioiHanNgay, cachDemNgay, canGiayTo, nguongCap2Ngay, thuTu), ct);

    /// <summary>Không đổi mã, nhóm (bất biến).</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<LoaiNghiPhepDto> CapNhatLoaiNghiAsync(
        int id, string rowVersion, string ten, TraLuongNghi traLuong, LoaiQuyNghi? quyTru, DonViNghi donViToiThieu,
        decimal? gioiHanNgay, CachDemNgayNghi cachDemNgay, bool canGiayTo, decimal? nguongCap2Ngay, int thuTu,
        ILoaiNghiPhepService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinLoaiNghiLenh(
            ten, traLuong, quyTru, donViToiThieu, gioiHanNgay, cachDemNgay, canGiayTo, nguongCap2Ngay, thuTu), ct);

    /// <summary>dangSuDung = false ⇒ ngừng (đơn đã gửi không đổi); true ⇒ dùng lại.</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<LoaiNghiPhepDto> NgungLoaiNghiAsync(
        int id, string rowVersion, bool dangSuDung, ILoaiNghiPhepService s, CancellationToken ct)
        => s.DoiTrangThaiAsync(id, rowVersion, dangSuDung, ct);

    // ── Ngày lễ (FR-CH-01) ──
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaNgayLeDto> TaoNgayLeAsync(
        DateOnly ngay, string ten, LoaiNgayLe loai, INgayLeService s, CancellationToken ct)
        => s.TaoAsync(ngay, ten, loai, ct);

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaNgayLeDto> CapNhatNgayLeAsync(
        int id, string rowVersion, string ten, LoaiNgayLe loai, INgayLeService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, ten, loai, ct);

    /// <summary>Trả id ngày lễ đã xóa (xóa mềm).</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> XoaNgayLeAsync(int id, string rowVersion, INgayLeService s, CancellationToken ct)
        => s.XoaAsync(id, rowVersion, ct);

    // ── Định mức phép (module-4/03 §3.8) ──
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DinhMucPhepDto> CapNhatDinhMucPhepAsync(
        int chucDanhId, int soNgayPhepNamCoBan, IDinhMucPhepService s, CancellationToken ct)
        => s.CapNhatChucDanhAsync(chucDanhId, soNgayPhepNamCoBan, ct);

    /// <summary>soNgayPhepNamRieng = null ⇒ theo chức danh.</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DinhMucPhepNhanVienDto> CapNhatDinhMucPhepNhanVienAsync(
        int nhanVienId, int? soNgayPhepNamRieng, IDinhMucPhepService s, CancellationToken ct)
        => s.CapNhatNhanVienAsync(nhanVienId, soNgayPhepNamRieng, ct);

    // ── Khai báo ngày nghỉ tuần NV Xoay ca (FR-CH-02) ──
    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NgayNghiTuanNhanVienDto> KhaiBaoNgayNghiTuanAsync(
        int nhanVienId, IReadOnlyList<KhaiBaoNgayNghiTuanMuc> dsNgay, INgayNghiTuanService s, CancellationToken ct)
        => s.KhaiBaoAsync(nhanVienId, dsNgay, ct);
}
