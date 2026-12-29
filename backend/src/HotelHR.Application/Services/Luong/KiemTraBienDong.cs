using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.Luong;

public sealed record NhanVienBienDong(int Id, DateOnly NgayVaoLam, DateOnly? NgayNghiViec);

public sealed record KyGocBienDong(int Id, DateOnly DenNgay, TrangThaiKyLuong TrangThai);

/// <summary>
/// Quy tắc một dòng biến động (BR-BD – M6-AN-02 §3), dùng chung nhập tay và import. Thuần – không truy cập CSDL.
/// Trả mã lỗi (<see cref="MaLoiLuong"/>) hoặc null khi hợp lệ.
/// </summary>
public static class KiemTraBienDong
{
    public const decimal SoTienToiDa = 1_000_000_000m;

    /// <summary>Khoản bắt buộc kỳ gốc (truy thu / truy lĩnh).</summary>
    public static readonly IReadOnlySet<string> KhoanCanKyGoc = new HashSet<string> { "TRUY_THU", "TRUY_LINH" };

    public static string? SoTien(decimal soTien) =>
        soTien <= 0 || soTien > SoTienToiDa || soTien != decimal.Truncate(soTien) ? MaLoiLuong.SoTienKhongHopLe : null;

    public static string? Khoan(KhoanLuong? k) =>
        k is null || !k.DangHoatDong ? MaLoiLuong.DongKhoanKhongTonTai
        : k.CachTinh != CachTinhKhoanLuong.NhapTay ? MaLoiLuong.KhoanKhongNhapTay
        : null;

    /// <summary>Kỳ gốc: bắt buộc với truy thu / lĩnh, phải đã khóa và kết thúc trước kỳ nhận; khoản khác không được có.</summary>
    public static string? KyGoc(KhoanLuong k, KyGocBienDong? kyGoc, int? kyGocId, KyLuong kyNhan)
    {
        if (!KhoanCanKyGoc.Contains(k.Ma)) return kyGocId is null ? null : MaLoiLuong.ThieuKyGoc;
        return kyGoc is null || kyGoc.TrangThai != TrangThaiKyLuong.DaKhoa || kyGoc.DenNgay >= kyNhan.TuNgay
            ? MaLoiLuong.ThieuKyGoc : null;
    }

    /// <summary>NV đã vào làm trước cuối kỳ; NV nghỉ trước kỳ chỉ nhận truy thu / truy lĩnh.</summary>
    public static string? NhanVien(NhanVienBienDong? nv, KhoanLuong k, KyLuong ky)
    {
        if (nv is null) return MaLoiLuong.DongNhanVienKhongTonTai;
        if (nv.NgayVaoLam > ky.DenNgay) return MaLoiLuong.NhanVienKhongThuocKy;
        return nv.NgayNghiViec is { } nghi && nghi < ky.TuNgay && !KhoanCanKyGoc.Contains(k.Ma)
            ? MaLoiLuong.NhanVienKhongThuocKy : null;
    }
}
