using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.PhanQuyen;

/// <summary>
/// Quy tắc gộp phân quyền khi người dùng có nhiều vai trò (PRD §2.1, §2.4): nhóm giao diện lấy mức cao nhất,
/// mỗi quyền lấy phạm vi rộng nhất. Hàm thuần – dữ liệu đầu vào do <see cref="IQuyenNguoiDungService"/> đọc từ DB.
/// </summary>
public static class PhanQuyenGiaoDien
{
    /// <summary>Nhóm giao diện cao nhất trong các vai trò; không có vai trò ⇒ Nhân viên.</summary>
    public static NhomGiaoDien XacDinhNhom(IEnumerable<NhomGiaoDien> nhomCuaCacVaiTro) =>
        nhomCuaCacVaiTro.DefaultIfEmpty(NhomGiaoDien.NhanVien).Max();

    /// <summary>Gộp các cặp (mã quyền, phạm vi) của nhiều vai trò: mỗi mã một dòng, phạm vi rộng nhất, sắp theo mã.</summary>
    public static IReadOnlyList<QuyenCuaToi> GopQuyen(IEnumerable<(string Ma, PhamViDuLieu PhamVi)> cap) =>
    [
        .. cap.GroupBy(x => x.Ma, StringComparer.Ordinal)
              .Select(g => new QuyenCuaToi(g.Key, g.Max(x => x.PhamVi)))
              .OrderBy(q => q.Ma, StringComparer.Ordinal),
    ];
}
