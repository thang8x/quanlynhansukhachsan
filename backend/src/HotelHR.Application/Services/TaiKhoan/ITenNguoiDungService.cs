namespace HotelHR.Application.Services.TaiKhoan;

/// <summary>Tên hiển thị người dùng theo Id (người đề xuất / người xử lý trong lịch sử). Cài ở Infrastructure.</summary>
public interface ITenNguoiDungService
{
    /// <summary>Họ tên (hoặc tên đăng nhập khi họ tên trống); Id không tồn tại bị bỏ qua.</summary>
    Task<IReadOnlyDictionary<int, string>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);

    /// <summary>Id tài khoản theo tên đăng nhập (người thực hiện khi thao tác chạy bởi job); không có ⇒ null.</summary>
    Task<int?> IdTheoTenDangNhapAsync(string? tenDangNhap, CancellationToken ct = default);
}
