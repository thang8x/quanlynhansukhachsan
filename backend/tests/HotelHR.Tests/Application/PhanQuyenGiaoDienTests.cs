using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

public class PhanQuyenGiaoDienTests
{
    [Theory]
    [InlineData(NhomGiaoDien.QuanTri, PhamViDuLieu.ToanKhachSan, "Admin")]
    [InlineData(NhomGiaoDien.QuanTri, PhamViDuLieu.ToanKhachSan, "HR")]
    [InlineData(NhomGiaoDien.QuanLy, PhamViDuLieu.BoPhan, "TruongBoPhan")]
    [InlineData(NhomGiaoDien.QuanLy, PhamViDuLieu.ToanKhachSan, "GM")]
    [InlineData(NhomGiaoDien.QuanLy, PhamViDuLieu.ToanKhachSan, "KeToan")]
    [InlineData(NhomGiaoDien.NhanVien, PhamViDuLieu.CaNhan, "NhanVien")]
    // Nhiều vai trò => lấy mức cao nhất
    [InlineData(NhomGiaoDien.QuanLy, PhamViDuLieu.BoPhan, "NhanVien", "TruongBoPhan")]
    [InlineData(NhomGiaoDien.QuanLy, PhamViDuLieu.ToanKhachSan, "TruongBoPhan", "KeToan")]
    [InlineData(NhomGiaoDien.QuanTri, PhamViDuLieu.ToanKhachSan, "TruongBoPhan", "HR")]
    // Không có / không nhận diện được vai trò => mức thấp nhất
    [InlineData(NhomGiaoDien.NhanVien, PhamViDuLieu.CaNhan)]
    [InlineData(NhomGiaoDien.NhanVien, PhamViDuLieu.CaNhan, "VaiTroLa")]
    public void Anh_xa_vai_tro_sang_nhom_va_pham_vi(NhomGiaoDien nhom, PhamViDuLieu phamVi, params string[] vaiTro)
    {
        Assert.Equal(nhom, PhanQuyenGiaoDien.XacDinhNhom(vaiTro));
        Assert.Equal(phamVi, PhanQuyenGiaoDien.XacDinhPhamVi(vaiTro));
    }
}
