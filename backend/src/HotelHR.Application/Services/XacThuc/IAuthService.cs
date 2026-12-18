using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.XacThuc;

public interface IAuthService
{
    /// <exception cref="Common.LoiNghiepVuException">Sai thông tin đăng nhập hoặc tài khoản bị khóa.</exception>
    Task<KetQuaDangNhap> DangNhapAsync(string tenDangNhap, string matKhau, CancellationToken ct = default);

    /// <summary>Đổi refresh token cũ lấy cặp token mới (refresh token cũ bị thu hồi – rotation).</summary>
    Task<KetQuaDangNhap> LamMoiTokenAsync(string refreshToken, CancellationToken ct = default);

    /// <summary>Thu hồi refresh token. Trả về false nếu token không tồn tại hoặc đã thu hồi.</summary>
    Task<bool> DangXuatAsync(string refreshToken, CancellationToken ct = default);

    /// <summary>
    /// Hồ sơ người dùng đọc từ DB; <paramref name="quyenHienTai"/> (nhóm + quyền) do caller cấp – với <c>toi</c> là
    /// quyền trong access token hiện tại, để FE hiển thị đúng thứ BE đang cho phép.
    /// </summary>
    Task<ThongTinNguoiDung?> LayNguoiDungAsync(int id, QuyenNguoiDung quyenHienTai, CancellationToken ct = default);

    /// <summary>
    /// Đổi mật khẩu của chính người dùng: tắt cờ bắt buộc đổi, thu hồi mọi refresh token, trả cặp token mới.
    /// </summary>
    /// <exception cref="Common.LoiNghiepVuException">MAT_KHAU_MOI_TRUNG_CU, MAT_KHAU_CU_KHONG_DUNG, MAT_KHAU_KHONG_DAT_YEU_CAU.</exception>
    Task<KetQuaDangNhap> DoiMatKhauAsync(int nguoiDungId, string matKhauCu, string matKhauMoi, CancellationToken ct = default);
}

public sealed record KetQuaDangNhap(
    string AccessToken,
    DateTime AccessTokenHetHanLuc,
    string RefreshToken,
    DateTime RefreshTokenHetHanLuc,
    ThongTinNguoiDung NguoiDung);

/// <param name="VaiTro">Mã vai trò (VaiTro.Name).</param>
/// <param name="VaiTroHienThi">Tên hiển thị của vai trò, cùng thứ tự <c>VaiTro.ThuTu</c>.</param>
/// <param name="NhomGiaoDien">Nhóm cao nhất trong các vai trò, đọc từ bảng VaiTro (PRD §2.1).</param>
/// <param name="NhanVienId">null = tài khoản không liên kết hồ sơ nhân viên.</param>
/// <param name="TenBoPhan">Bộ phận của hồ sơ nhân viên liên kết.</param>
/// <param name="Quyen">Rỗng khi <paramref name="BatBuocDoiMatKhau"/> (khớp token).</param>
public sealed record ThongTinNguoiDung(
    int Id,
    string TenDangNhap,
    string HoTen,
    IReadOnlyList<string> VaiTro,
    IReadOnlyList<string> VaiTroHienThi,
    NhomGiaoDien NhomGiaoDien,
    bool BatBuocDoiMatKhau,
    int? NhanVienId,
    string? TenBoPhan,
    IReadOnlyList<QuyenCuaToi> Quyen);
