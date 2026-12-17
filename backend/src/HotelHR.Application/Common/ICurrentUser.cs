namespace HotelHR.Application.Common;

/// <summary>Người dùng của request hiện tại (null khi chưa đăng nhập hoặc chạy nền).</summary>
public interface ICurrentUser
{
    int? Id { get; }
    string? TenDangNhap { get; }
    IReadOnlyList<string> VaiTro { get; }
    bool CoVaiTro(string vaiTro);
}
