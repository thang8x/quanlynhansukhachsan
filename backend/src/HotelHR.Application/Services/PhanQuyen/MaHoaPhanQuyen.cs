using System.Diagnostics.CodeAnalysis;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.PhanQuyen;

/// <summary>
/// Quy ước chuỗi của quyền và nhóm giao diện trong claim access token – dùng chung cho bên ký (Infrastructure)
/// và bên đọc (Api). Giá trị viết giống enum GraphQL (<c>BO_PHAN</c>, <c>QUAN_LY</c>) để dễ đối chiếu với frontend.
/// </summary>
public static class MaHoaPhanQuyen
{
    private const char PhanCach = ':';

    private static readonly Dictionary<PhamViDuLieu, string> TenPhamVi = new()
    {
        [PhamViDuLieu.CaNhan] = "CA_NHAN",
        [PhamViDuLieu.BoPhan] = "BO_PHAN",
        [PhamViDuLieu.ToanKhachSan] = "TOAN_KHACH_SAN",
    };

    private static readonly Dictionary<NhomGiaoDien, string> TenNhom = new()
    {
        [NhomGiaoDien.NhanVien] = "NHAN_VIEN",
        [NhomGiaoDien.QuanLy] = "QUAN_LY",
        [NhomGiaoDien.QuanTri] = "QUAN_TRI",
    };

    private static readonly Dictionary<string, PhamViDuLieu> PhamViTheoTen =
        TenPhamVi.ToDictionary(x => x.Value, x => x.Key, StringComparer.Ordinal);

    private static readonly Dictionary<string, NhomGiaoDien> NhomTheoTen =
        TenNhom.ToDictionary(x => x.Value, x => x.Key, StringComparer.Ordinal);

    /// <summary>Ví dụ: <c>NHAN_VIEN.XEM:BO_PHAN</c>.</summary>
    public static string MaHoaQuyen(QuyenCuaToi quyen) => $"{quyen.Ma}{PhanCach}{TenPhamVi[quyen.PhamVi]}";

    /// <summary>Chuỗi sai định dạng hoặc phạm vi lạ ⇒ false (claim bị bỏ qua, không làm hỏng request).</summary>
    public static bool ThuGiaiMaQuyen(string? giaTri, [NotNullWhen(true)] out QuyenCuaToi? quyen)
    {
        quyen = null;
        if (string.IsNullOrEmpty(giaTri)) return false;

        var viTri = giaTri.LastIndexOf(PhanCach);
        if (viTri <= 0) return false;

        if (!PhamViTheoTen.TryGetValue(giaTri[(viTri + 1)..], out var phamVi)) return false;

        quyen = new QuyenCuaToi(giaTri[..viTri], phamVi);
        return true;
    }

    public static string MaHoaNhom(NhomGiaoDien nhom) => TenNhom[nhom];

    /// <summary>Thiếu hoặc không nhận diện được ⇒ nhóm thấp nhất (Nhân viên).</summary>
    public static NhomGiaoDien GiaiMaNhom(string? giaTri) =>
        giaTri is not null && NhomTheoTen.TryGetValue(giaTri, out var nhom) ? nhom : NhomGiaoDien.NhanVien;
}
