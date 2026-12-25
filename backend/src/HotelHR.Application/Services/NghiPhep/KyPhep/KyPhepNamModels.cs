using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.KyPhep;

/// <summary>Bước chốt kỳ phép năm (module-4/04 v0.13).</summary>
public enum BuocChotKyPhep
{
    ChotNam = 1,
    ChotTon = 2,
}

/// <summary>Kỳ lương nhận quy đổi phép tồn (tóm tắt – type <c>TrangThaiKyDonTu</c> đầy đủ thuộc đợt 4E).</summary>
public sealed record KyLuongTomTatDto(int Id, int Nam, int Thang, DateOnly TuNgay, DateOnly DenNgay,
    TrangThaiKyLuong TrangThai);

public sealed record KyPhepNamDto(
    int Id, int Nam, TrangThaiKyPhep TrangThai, DateOnly HanTon,
    DateTime? ThoiDiemChotNam, int? NguoiChotNamId, DateTime? ThoiDiemChotTon, int? NguoiChotTonId,
    KyLuongTomTatDto? KyLuongQuyDoi, string? GhiChu, int SoNhanVien, decimal TongTonChuyen, decimal TongQuyDoiTien,
    byte[] RowVersionGoc);

/// <summary>Một dòng xem trước / ảnh chụp chốt kỳ (module-4/04 <c>DongChotKyPhep</c>).</summary>
public sealed record DongChotKyPhepDto(
    int NhanVienId, decimal DinhMuc, decimal DaCap, decimal DaDung, decimal TonChuyen,
    decimal? TonDaDung, decimal? TonQuyDoiTien, decimal GioBuQuyDoi, decimal GioBuDaDung, decimal GioBuChuyenTien,
    bool GiaHanRieng, DateOnly? HanRieng);

/// <summary>Tổng cộng của bảng xem trước.</summary>
public sealed record TongChotKyPhepDto(
    int SoNhanVien, decimal DaCap, decimal DaDung, decimal TonChuyen, decimal TonDaDung, decimal TonQuyDoiTien,
    decimal GioBuQuyDoi, decimal GioBuDaDung, decimal GioBuChuyenTien, int SoGiaHanRieng);

/// <summary>Xem trước chốt: tổng cộng + các dòng (field <c>dong</c> phân trang ở tầng GraphQL).</summary>
public sealed record XemTruocChotKyPhepDto(int Nam, BuocChotKyPhep Buoc, TongChotKyPhepDto TongCong,
    IReadOnlyList<DongChotKyPhepDto> Dong);

public sealed record BoLocChotKyPhep(int Nam, BuocChotKyPhep Buoc, int? BoPhanId, string? TimKiem, bool? ChiGiaHanRieng);
