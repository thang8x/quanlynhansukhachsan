using HotChocolate.Authorization;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Ghi hồ sơ NV (FR-NV-04…07, FR-CN-02). Phạm vi & quy tắc nghiệp vụ kiểm ở service.</summary>
[MutationType]
public static class NhanVienMutations
{
    /// <summary>Tạo trực tiếp – chỉ khởi tạo / import (D1); bắt buộc lý do (audit).</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienTao)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NhanVien> TaoNhanVienAsync(
        DinhDanhNhanVienLenh dinhDanh, NhanThanNhanVienLenh nhanThan, GiayToNhanVienLenh? giayTo,
        BaoHiemThueNhanVienLenh? baoHiemThue, LienHeNhanVienLenh lienHe, NganHangNhanVienLenh? nganHang,
        CongViecNhanVienLenh congViec, TrangThaiNhanVien trangThaiBanDau, string lyDoKhoiTao,
        INhanVienGhiService s, CancellationToken ct)
        => s.TaoAsync(new TaoNhanVienLenh(
            dinhDanh, nhanThan, giayTo, baoHiemThue, lienHe, nganHang, congViec, trangThaiBanDau, lyDoKhoiTao), ct);

    /// <summary>Cập nhật theo tab – tab null = không đổi; tab công việc theo BR-09.</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NhanVien> CapNhatNhanVienAsync(
        int id, string rowVersion, DinhDanhNhanVienLenh? dinhDanh, NhanThanNhanVienLenh? nhanThan,
        GiayToNhanVienLenh? giayTo, BaoHiemThueNhanVienLenh? baoHiemThue, LienHeNhanVienLenh? lienHe,
        NganHangNhanVienLenh? nganHang, CongViecNhanVienLenh? congViec, INhanVienGhiService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatNhanVienLenh(
            id, rowVersion, dinhDanh, nhanThan, giayTo, baoHiemThue, lienHe, nganHang, congViec), ct);

    /// <summary>NV tự sửa 5 trường BR-13 trên hồ sơ liên kết với tài khoản.</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NhanVien> CapNhatHoSoCuaToiAsync(
        string? soDienThoai, string? email, string? diaChiTamTru, string? lienHeKhanCapTen, string? lienHeKhanCapSdt,
        string rowVersion, INhanVienGhiService s, CancellationToken ct)
        => s.CapNhatHoSoCuaToiAsync(new CapNhatHoSoCuaToiLenh(
            soDienThoai, email, diaChiTamTru, lienHeKhanCapTen, lienHeKhanCapSdt, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<NhanVien> TaiLenAnhDaiDienAsync(
        int nhanVienId, IFile tep, IAnhDaiDienService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.TaiLenAsync(nhanVienId, tep.Name, tep.Length ?? noiDung.Length, noiDung, ct);
    }

    // ── Người phụ thuộc (FR-NV-06) ──
    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NguoiPhuThuocDto> ThemNguoiPhuThuocAsync(
        int nhanVienId, string hoTen, int quanHeId, DateOnly? ngaySinh, string? maSoThue, string? soCCCD,
        DateOnly giamTruTuNgay, DateOnly? giamTruDenNgay, INguoiPhuThuocService s, CancellationToken ct)
        => s.ThemAsync(new ThemNguoiPhuThuocLenh(
            nhanVienId, hoTen, quanHeId, ngaySinh, maSoThue, soCCCD, giamTruTuNgay, giamTruDenNgay), ct);

    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NguoiPhuThuocDto> CapNhatNguoiPhuThuocAsync(
        int id, string hoTen, int quanHeId, DateOnly? ngaySinh, string? maSoThue, string? soCCCD,
        DateOnly giamTruTuNgay, DateOnly? giamTruDenNgay, string rowVersion, INguoiPhuThuocService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatNguoiPhuThuocLenh(
            id, hoTen, quanHeId, ngaySinh, maSoThue, soCCCD, giamTruTuNgay, giamTruDenNgay, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NguoiPhuThuocDto> KetThucGiamTruNguoiPhuThuocAsync(
        int id, DateOnly giamTruDenNgay, string rowVersion, INguoiPhuThuocService s, CancellationToken ct)
        => s.KetThucGiamTruAsync(id, giamTruDenNgay, rowVersion, ct);

    /// <summary>Trả Id đã xóa (xóa mềm).</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> XoaNguoiPhuThuocAsync(int id, INguoiPhuThuocService s, CancellationToken ct)
        => s.XoaAsync(id, ct);
}
