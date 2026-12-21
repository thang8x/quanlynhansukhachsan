using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Nội dung đề nghị (FR-TD-08) – dùng chung lập / sửa.</summary>
public sealed record ThongTinDeNghiLenh(
    int BoPhanId, int ChucDanhId, int? CapBacId, LoaiHinhLamViec LoaiHinhLamViec, NhomLaoDong NhomLaoDong,
    decimal LuongThuViec, decimal LuongChinhThuc, int SoNgayThuViec, DateOnly NgayVaoLamDuKien, DateOnly HanPhanHoi,
    string? GhiChu);

public sealed record TaoDeNghiTuyenDungLenh(int HoSoTuyenDungId, ThongTinDeNghiLenh ThongTin);

public sealed record CapNhatDeNghiTuyenDungLenh(int Id, string RowVersion, ThongTinDeNghiLenh ThongTin);

public sealed record XuLyDeNghiTuyenDungLenh(int Id, string? YKien, string RowVersion);

/// <summary>dongY = false ⇒ hồ sơ không tuyển, lý do <c>TU_CHOI_DE_NGHI</c> (FR-TD-10).</summary>
public sealed record GhiNhanPhanHoiDeNghiLenh(int Id, bool DongY, string? GhiChu, string RowVersion);

/// <summary>Mã lý do cần GM duyệt (BR-23) – FE dịch.</summary>
public static class LyDoCanDuyetDeNghi
{
    public const string NgoaiKhungCapBac = "NGOAI_KHUNG_CAP_BAC";
    public const string VuotLuongDuKien = "VUOT_LUONG_DU_KIEN";
}

public sealed record DeNghiTuyenDungDto(
    int Id, int HoSoTuyenDungId, int LanDeNghi, int BoPhanId, int ChucDanhId, int? CapBacId,
    LoaiHinhLamViec LoaiHinhLamViec, NhomLaoDong NhomLaoDong, decimal LuongThuViec, decimal LuongChinhThuc,
    int SoNgayThuViec, DateOnly NgayVaoLamDuKien, DateOnly HanPhanHoi, bool CanDuyet, IReadOnlyList<string> LyDoCanDuyet,
    TrangThaiDeNghi TrangThai, DateTime? NgayDuyet, DateTime? NgayPhanHoi, string? GhiChu, DateTime NgayTao,
    byte[] RowVersionGoc)
{
    public static DeNghiTuyenDungDto Tu(DeNghiTuyenDung d) => new(
        d.Id, d.HoSoTuyenDungId, d.LanDeNghi, d.BoPhanId, d.ChucDanhId, d.CapBacId, d.LoaiHinhLamViec, d.NhomLaoDong,
        d.LuongThuViec, d.LuongChinhThuc, d.SoNgayThuViec, d.NgayVaoLamDuKien, d.HanPhanHoi, d.CanDuyet,
        string.IsNullOrEmpty(d.LyDoCanDuyet) ? [] : d.LyDoCanDuyet.Split(','),
        d.TrangThai, d.NgayDuyet, d.NgayPhanHoi, d.GhiChu, d.NgayTao, d.RowVersion);
}
