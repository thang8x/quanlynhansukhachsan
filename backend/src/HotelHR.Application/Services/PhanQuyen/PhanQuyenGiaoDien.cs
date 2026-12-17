using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.PhanQuyen;

/// <summary>
/// Ánh xạ vai trò → nhóm giao diện và phạm vi dữ liệu (PRD §2.1). Người có nhiều vai trò lấy mức cao nhất.
/// Backend là nguồn sự thật duy nhất của quy tắc này; frontend chỉ đọc kết quả.
/// </summary>
public static class PhanQuyenGiaoDien
{
    private static readonly Dictionary<string, NhomGiaoDien> NhomTheoVaiTro = new(StringComparer.OrdinalIgnoreCase)
    {
        [VaiTroHeThong.Admin] = NhomGiaoDien.QuanTri,
        [VaiTroHeThong.HR] = NhomGiaoDien.QuanTri,
        [VaiTroHeThong.TruongBoPhan] = NhomGiaoDien.QuanLy,
        [VaiTroHeThong.GM] = NhomGiaoDien.QuanLy,
        [VaiTroHeThong.KeToan] = NhomGiaoDien.QuanLy,
        [VaiTroHeThong.NhanVien] = NhomGiaoDien.NhanVien,
    };

    private static readonly Dictionary<string, PhamViDuLieu> PhamViTheoVaiTro = new(StringComparer.OrdinalIgnoreCase)
    {
        [VaiTroHeThong.Admin] = PhamViDuLieu.ToanKhachSan,
        [VaiTroHeThong.HR] = PhamViDuLieu.ToanKhachSan,
        [VaiTroHeThong.GM] = PhamViDuLieu.ToanKhachSan,
        [VaiTroHeThong.KeToan] = PhamViDuLieu.ToanKhachSan,
        [VaiTroHeThong.TruongBoPhan] = PhamViDuLieu.BoPhan,
        [VaiTroHeThong.NhanVien] = PhamViDuLieu.CaNhan,
    };

    /// <summary>Không có vai trò nào được nhận diện ⇒ nhóm thấp nhất (Nhân viên).</summary>
    public static NhomGiaoDien XacDinhNhom(IEnumerable<string> vaiTro) =>
        vaiTro.Select(v => NhomTheoVaiTro.GetValueOrDefault(v, NhomGiaoDien.NhanVien))
              .DefaultIfEmpty(NhomGiaoDien.NhanVien)
              .Max();

    /// <summary>Không có vai trò nào được nhận diện ⇒ phạm vi hẹp nhất (cá nhân).</summary>
    public static PhamViDuLieu XacDinhPhamVi(IEnumerable<string> vaiTro) =>
        vaiTro.Select(v => PhamViTheoVaiTro.GetValueOrDefault(v, PhamViDuLieu.CaNhan))
              .DefaultIfEmpty(PhamViDuLieu.CaNhan)
              .Max();
}
