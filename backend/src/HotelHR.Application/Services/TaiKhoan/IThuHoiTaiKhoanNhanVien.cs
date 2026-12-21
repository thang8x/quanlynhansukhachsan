namespace HotelHR.Application.Services.TaiKhoan;

/// <summary>
/// Áp dụng QĐ thôi việc (FR-QD-07, BR-16): vô hiệu tài khoản liên kết NV + thu hồi mọi phiên.
/// Cài ở Infrastructure (bảng Identity) – chạy trên cùng DbContext nên nằm trong transaction áp dụng QĐ.
/// </summary>
public interface IThuHoiTaiKhoanNhanVien
{
    /// <summary>Đánh dấu khóa + đổi dấu bảo mật (lưu cùng SaveChanges của QĐ) và thu hồi refresh token ngay.</summary>
    /// <returns>Id tài khoản bị vô hiệu; null khi NV chưa có tài khoản.</returns>
    Task<int?> VoHieuHoaAsync(int nhanVienId, CancellationToken ct = default);

    /// <summary>Tài khoản liên kết NV (tiếp nhận tái tuyển – gợi ý mở lại); null khi chưa có.</summary>
    Task<TaiKhoanNhanVienDto?> TaiKhoanCuaNhanVienAsync(int nhanVienId, CancellationToken ct = default);

    /// <summary>Hủy tiếp nhận NV mới (BR-25): vô hiệu như thôi việc rồi gỡ liên kết hồ sơ (NV bị xóa mềm).</summary>
    Task<int?> VoHieuVaGoLienKetAsync(int nhanVienId, CancellationToken ct = default);

    /// <summary>Gọi sau khi commit để token cũ bị từ chối ngay trên instance hiện tại (NK-03).</summary>
    void XoaCachePhien(int nguoiDungId);
}

public sealed record TaiKhoanNhanVienDto(int Id, string TenDangNhap, bool DangHoatDong);
