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

    Task<ThongTinNguoiDung?> LayNguoiDungAsync(int id, CancellationToken ct = default);
}

public sealed record KetQuaDangNhap(
    string AccessToken,
    DateTime AccessTokenHetHanLuc,
    string RefreshToken,
    DateTime RefreshTokenHetHanLuc,
    ThongTinNguoiDung NguoiDung);

public sealed record ThongTinNguoiDung(
    int Id,
    string TenDangNhap,
    string HoTen,
    IReadOnlyList<string> VaiTro)
{
    /// <summary>Nhóm giao diện suy ra từ vai trò (PRD §2.1).</summary>
    public NhomGiaoDien NhomGiaoDien { get; } = PhanQuyenGiaoDien.XacDinhNhom(VaiTro);
}
