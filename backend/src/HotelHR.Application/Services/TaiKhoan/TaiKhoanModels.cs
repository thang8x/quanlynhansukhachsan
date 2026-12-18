using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.TaiKhoan;

/// <summary>
/// Tài khoản đăng nhập (FR-TK-01). <c>RowVersion</c> = ConcurrencyStamp của Identity.
/// <c>KhoaTamDen</c> = LockoutEnd thô (khóa tạm do sai mật khẩu) – GraphQL chỉ trả khi còn hiệu lực.
/// </summary>
public sealed record TaiKhoanDto(
    int Id,
    string TenDangNhap,
    string HoTen,
    string? Email,
    int? NhanVienId,
    bool DangHoatDong,
    DateTimeOffset? KhoaTamDen,
    bool BatBuocDoiMatKhau,
    DateTime? LanDangNhapCuoi,
    DateTime NgayTao,
    string? GhiChu,
    string RowVersion);

public sealed record VaiTroTomTatDto(int Id, string Ma, string TenHienThi);

/// <summary>Kết quả tạo tài khoản / đặt lại mật khẩu – mật khẩu tạm chỉ trả về MỘT lần, không lưu dạng rõ.</summary>
public sealed record KetQuaMatKhauTamDto(TaiKhoanDto TaiKhoan, string MatKhauTam);

public sealed record VaiTroChiTietDto(
    int Id, string Ma, string TenHienThi, string? MoTa, bool LaHeThong, NhomGiaoDien NhomGiaoDien, int SoTaiKhoan,
    string RowVersion);

public sealed record QuyenDto(int Id, string Ma, string Ten, string PhanHe, bool CoPhamVi);

/// <param name="KhoaKhongGo">Quyền bảo vệ của Admin (BR-18) – UI hiển thị khóa.</param>
public sealed record QuyenCuaVaiTroDto(QuyenDto Quyen, bool DuocCap, PhamViDuLieu? PhamVi, bool KhoaKhongGo);

public sealed record NhatKyDangNhapDto(
    long Id, int? NguoiDungId, string TenDangNhap, DateTime ThoiDiem, bool ThanhCong, string? LyDoThatBai,
    string? DiaChiIP, string? UserAgent);

// ── Lệnh ──
public sealed record TaoTaiKhoanLenh(
    string TenDangNhap, string? HoTen, string? Email, int? NhanVienId, IReadOnlyList<int> VaiTroIds, string? GhiChu);

public sealed record CapNhatTaiKhoanLenh(
    int Id, string HoTen, string? Email, int? NhanVienId, string? GhiChu, string RowVersion);

public sealed record TaoVaiTroLenh(string Ma, string TenHienThi, string? MoTa, NhomGiaoDien NhomGiaoDien);

public sealed record CapNhatVaiTroLenh(int Id, string TenHienThi, string? MoTa, NhomGiaoDien NhomGiaoDien, string RowVersion);

/// <param name="PhamVi">null ⇒ toàn khách sạn.</param>
public sealed record QuyenVaiTroLenh(int QuyenId, PhamViDuLieu? PhamVi);

public sealed record TieuChiTaiKhoan(string? TimKiem, int? VaiTroId, bool? DangHoatDong);

public sealed record TieuChiNhatKy(int? NguoiDungId, DateOnly? TuNgay, DateOnly? DenNgay, bool? ThanhCong);

/// <summary>Mã lỗi nghiệp vụ tài khoản & phân quyền (04 §10).</summary>
public static class MaLoiTaiKhoan
{
    public const string TenDangNhapDaTonTai = "TEN_DANG_NHAP_DA_TON_TAI";
    public const string NhanVienDaCoTaiKhoan = "NHAN_VIEN_DA_CO_TAI_KHOAN";
    public const string NhanVienDaNghiViec = "NHAN_VIEN_DA_NGHI_VIEC";
    public const string KhongTheTuKhoa = "KHONG_THE_TU_KHOA";
    public const string KhongTheGoQuyenQuanTri = "KHONG_THE_GO_QUYEN_QUAN_TRI";
    public const string VaiTroHeThongKhongXoaDuoc = "VAI_TRO_HE_THONG_KHONG_XOA_DUOC";
    public const string PhamViKhongHopLe = "PHAM_VI_KHONG_HOP_LE";
    public const string VaiTroDangDuocGan = "VAI_TRO_DANG_DUOC_GAN";
    public const string MaVaiTroDaTonTai = "MA_VAI_TRO_DA_TON_TAI";
    public const string TaiKhoanKhongTonTai = "TAI_KHOAN_KHONG_TON_TAI";
    public const string VaiTroKhongTonTai = "VAI_TRO_KHONG_TON_TAI";
}
