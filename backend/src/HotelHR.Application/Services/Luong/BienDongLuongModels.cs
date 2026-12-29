using HotelHR.Application.Services.ChamCong;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.Luong;

/// <summary>Tóm tắt bảng lương của kỳ (null khi chưa tính).</summary>
public sealed record BangLuongTomTatDto(int Id, TrangThaiBangLuong TrangThai, bool CanTinhLai, decimal TongThucLinh, int SoNhanVien);

/// <param name="ChoPhepNhapLieu">Kỳ chưa khóa và bảng lương (nếu có) còn Nháp – FE bật nhập biến động / SVC / hệ số.</param>
/// <param name="HinhThucChiSVC">Tham số <c>SVC_HINH_THUC_CHI_TRA</c> tại ngày cuối kỳ (CR-M6-01).</param>
public sealed record KyLuongLuongTomTatDto(
    int Id, int Nam, int Thang, DateOnly TuNgay, DateOnly DenNgay, TrangThaiKyLuong TrangThai, decimal QuyServiceCharge,
    string HinhThucChiSVC, bool ChoPhepNhapLieu, BangLuongTomTatDto? BangLuong, string RowVersion);

/// <summary>Một dòng biến động (dạng phẳng như dòng bảng công M5).</summary>
public sealed record BienDongLuongDto(
    int Id, int NhanVienId, string MaNhanVien, string HoTen, string? TenBoPhan,
    int KhoanLuongId, string MaKhoan, string TenKhoan, LoaiKhoanLuong LoaiKhoan, decimal SoTien,
    int? KyGocId, string? KyGoc, NguonBienDong Nguon, string? GhiChu, string? NguoiTao, DateTime ThoiDiemTao, string RowVersion);

public sealed record TongBienDongTheoKhoanDto(int KhoanLuongId, string MaKhoan, string TenKhoan, LoaiKhoanLuong LoaiKhoan,
    int SoDong, decimal TongTien);

/// <param name="Id">null = thêm mới.</param>
/// <param name="RowVersion">Bắt buộc khi sửa.</param>
public sealed record NhapBienDongLenh(int? Id, int KyLuongId, int NhanVienId, int KhoanLuongId, decimal SoTien, int? KyGocId,
    string? GhiChu, string? RowVersion);

/// <summary>Bộ lọc lưới biến động (FR-BD-01).</summary>
public sealed record LocBienDong(int? BoPhanId, int? KhoanLuongId, NguonBienDong? Nguon, string? TimKiem);

/// <param name="DaGhi">true khi không có lỗi và không phải chế độ kiểm tra trước.</param>
/// <param name="Loi">Lỗi theo dòng (chặn ghi – tất cả hoặc không).</param>
/// <param name="CanhBao">Cảnh báo không chặn (dòng trùng trong tệp / với dữ liệu đã có).</param>
public sealed record KetQuaImportBienDongDto(int SoDong, int SoDongHopLe, bool DaGhi,
    IReadOnlyList<LoiDongImportDto> Loi, IReadOnlyList<LoiDongImportDto> CanhBao);

/// <summary>Tệp tải lên cho import biến động.</summary>
public sealed record TepBienDong(string TenFile, long KichThuoc, Stream NoiDung);

/// <param name="LaMacDinh">Chưa nhập ⇒ hệ số 1,0.</param>
public sealed record HeSoHieuQuaNhanVienDto(
    int NhanVienId, string MaNhanVien, string HoTen, string? TenBoPhan, decimal LuongHieuQua, decimal HeSo, bool LaMacDinh,
    string? GhiChu);

public sealed record HeSoHieuQuaLenh(int NhanVienId, decimal HeSo, string? GhiChu);
