namespace HotelHR.Application.Services.QuyetDinh;

/// <summary>
/// Gợi ý gán vai trò sau QĐ bổ nhiệm đã áp dụng (02 §7.2 – không tự động): chức vụ có vai trò gợi ý, NV có tài khoản
/// chưa mang vai trò đó và người xem có <c>TAI_KHOAN.QUAN_LY</c>. Cài ở Infrastructure (bảng Identity).
/// </summary>
public interface IGoiYVaiTroService
{
    Task<GoiYGanVaiTroDto?> GoiYAsync(QuyetDinhDto qd, CancellationToken ct = default);
}
