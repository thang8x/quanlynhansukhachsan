using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.PhanQuyen;

/// <summary>Một quyền người dùng đang có và phạm vi dữ liệu rộng nhất của quyền đó (PRD §2.4).</summary>
public sealed record QuyenCuaToi(string Ma, PhamViDuLieu PhamVi);

/// <summary>Kết quả gộp mọi vai trò của một người dùng: nhóm giao diện cao nhất + tập quyền (mỗi mã một dòng).</summary>
public sealed record QuyenNguoiDung(NhomGiaoDien NhomGiaoDien, IReadOnlyList<QuyenCuaToi> Quyen);

/// <summary>
/// Nguồn sự thật duy nhất về "người dùng có quyền gì, phạm vi nào, nhóm giao diện nào" – đọc từ bảng
/// VaiTro (NhomGiaoDien) và VaiTroQuyen nên vai trò tùy biến và thay đổi ma trận quyền có hiệu lực ngay.
/// </summary>
public interface IQuyenNguoiDungService
{
    /// <summary>Người dùng không có vai trò (hoặc không tồn tại) ⇒ nhóm Nhân viên, không có quyền.</summary>
    Task<QuyenNguoiDung> LayAsync(int nguoiDungId, CancellationToken ct = default);
}
