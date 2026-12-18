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

    /// <summary>Gọi sau khi commit để token cũ bị từ chối ngay trên instance hiện tại (NK-03).</summary>
    void XoaCachePhien(int nguoiDungId);
}
