using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Cấu hình nền tảng hợp đồng – đợt 3A (module-3/04 §5).</summary>
[MutationType]
public static class CauHinhHopDongMutations
{
    // ── Loại phụ cấp (FR-PC-01…02) ──
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<LoaiPhuCapDto> TaoLoaiPhuCapAsync(
        string ma, string ten, bool chiuThue, bool tinhBaoHiem, CachTinhPhuCap cachTinh, decimal? mucMienThue,
        DonViTinhPhuCap? donViTinh, CoSoTinhPhuCap? coSoTinh, ILoaiPhuCapService s, CancellationToken ct)
        => s.TaoAsync(new ThongTinLoaiPhuCapLenh(ma, ten, chiuThue, tinhBaoHiem, cachTinh, mucMienThue, donViTinh ?? DonViTinhPhuCap.SoTien, coSoTinh), ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<LoaiPhuCapDto> CapNhatLoaiPhuCapAsync(
        int id, string rowVersion, string ma, string ten, bool chiuThue, bool tinhBaoHiem, CachTinhPhuCap cachTinh,
        decimal? mucMienThue, DonViTinhPhuCap? donViTinh, CoSoTinhPhuCap? coSoTinh, ILoaiPhuCapService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinLoaiPhuCapLenh(ma, ten, chiuThue, tinhBaoHiem, cachTinh, mucMienThue, donViTinh ?? DonViTinhPhuCap.SoTien, coSoTinh), ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<LoaiPhuCapDto> DoiTrangThaiLoaiPhuCapAsync(
        int id, string rowVersion, bool dangHoatDong, ILoaiPhuCapService s, CancellationToken ct)
        => s.DoiTrangThaiAsync(id, rowVersion, dangHoatDong, ct);

    // ── Người ký đại diện (FR-KY-01…02) ──
    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NguoiKyDaiDienDto> TaoNguoiKyDaiDienAsync(
        string hoTen, string chucVu, int? nhanVienId, bool laDaiDienPhapLuat, string? soGiayUyQuyen,
        DateOnly? ngayUyQuyen, DateOnly hieuLucTu, DateOnly? hieuLucDen, INguoiKyDaiDienService s, CancellationToken ct)
        => s.TaoAsync(new ThongTinNguoiKyLenh(
            hoTen, chucVu, nhanVienId, laDaiDienPhapLuat, soGiayUyQuyen, ngayUyQuyen, hieuLucTu, hieuLucDen), ct);

    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NguoiKyDaiDienDto> CapNhatNguoiKyDaiDienAsync(
        int id, string rowVersion, string hoTen, string chucVu, int? nhanVienId, bool laDaiDienPhapLuat,
        string? soGiayUyQuyen, DateOnly? ngayUyQuyen, DateOnly hieuLucTu, DateOnly? hieuLucDen,
        INguoiKyDaiDienService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinNguoiKyLenh(
            hoTen, chucVu, nhanVienId, laDaiDienPhapLuat, soGiayUyQuyen, ngayUyQuyen, hieuLucTu, hieuLucDen), ct);

    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NguoiKyDaiDienDto> DatNguoiKyMacDinhAsync(
        int id, string rowVersion, INguoiKyDaiDienService s, CancellationToken ct)
        => s.DatMacDinhAsync(id, rowVersion, ct);

    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NguoiKyDaiDienDto> DoiTrangThaiNguoiKyAsync(
        int id, string rowVersion, bool dangHoatDong, INguoiKyDaiDienService s, CancellationToken ct)
        => s.DoiTrangThaiAsync(id, rowVersion, dangHoatDong, ct);

    // ── Thông tin đơn vị (FR-DV-01) ──
    [Authorize(Policy = DanhSachQuyen.CauHinhSuaHeThong)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ThongTinDonViDto> CapNhatThongTinDonViAsync(
        string tenPhapNhan, string? tenVietTat, string? maSoThue, string? diaChi, string? dienThoai, string? email,
        string? soTaiKhoan, string? nganHang, VungLuongToiThieu vung, string? diaDiemLamViecMacDinh,
        string? thoiGioLamViecBo, string? thoiGioLamViecXoayCa, string rowVersion, IThongTinDonViService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatThongTinDonViLenh(tenPhapNhan, tenVietTat, maSoThue, diaChi, dienThoai, email,
            soTaiKhoan, nganHang, vung, diaDiemLamViecMacDinh, thoiGioLamViecBo, thoiGioLamViecXoayCa, rowVersion), ct);

    // ── Lương tối thiểu vùng (BR-36) ──
    [Authorize(Policy = DanhSachQuyen.CauHinhSuaLuong)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<LuongToiThieuVungDto> ThemLuongToiThieuVungAsync(
        VungLuongToiThieu vung, decimal mucThang, decimal mucGio, DateOnly ngayHieuLuc, string? canCu,
        ILuongToiThieuVungService s, CancellationToken ct)
        => s.ThemAsync(new ThongTinLuongToiThieuVungLenh(vung, mucThang, mucGio, ngayHieuLuc, canCu), ct);

    [Authorize(Policy = DanhSachQuyen.CauHinhSuaLuong)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<LuongToiThieuVungDto> CapNhatLuongToiThieuVungAsync(
        int id, string rowVersion, VungLuongToiThieu vung, decimal mucThang, decimal mucGio, DateOnly ngayHieuLuc,
        string? canCu, ILuongToiThieuVungService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinLuongToiThieuVungLenh(vung, mucThang, mucGio, ngayHieuLuc, canCu), ct);
}
