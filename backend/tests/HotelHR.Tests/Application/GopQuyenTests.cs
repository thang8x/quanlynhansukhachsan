using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>Hàm thuần gộp nhóm giao diện và quyền khi người dùng có nhiều vai trò (Module 0 – B1).</summary>
public class GopQuyenTests
{
    [Theory]
    [InlineData(NhomGiaoDien.NhanVien)]
    [InlineData(NhomGiaoDien.QuanLy, NhomGiaoDien.QuanLy)]
    [InlineData(NhomGiaoDien.QuanLy, NhomGiaoDien.NhanVien, NhomGiaoDien.QuanLy)]
    [InlineData(NhomGiaoDien.QuanTri, NhomGiaoDien.QuanLy, NhomGiaoDien.QuanTri, NhomGiaoDien.NhanVien)]
    public void Nhom_giao_dien_lay_muc_cao_nhat_rong_thi_la_nhan_vien(NhomGiaoDien mongDoi, params NhomGiaoDien[] nhom)
    {
        Assert.Equal(mongDoi, PhanQuyenGiaoDien.XacDinhNhom(nhom));
    }

    [Fact]
    public void Gop_quyen_lay_pham_vi_rong_nhat_va_sap_theo_ma()
    {
        var ketQua = PhanQuyenGiaoDien.GopQuyen(
        [
            (DanhSachQuyen.NhanVienXem, PhamViDuLieu.CaNhan),
            (DanhSachQuyen.DashboardXem, PhamViDuLieu.CaNhan),
            (DanhSachQuyen.NhanVienXem, PhamViDuLieu.BoPhan),
            (DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan),
            (DanhSachQuyen.PhieuLuongXem, PhamViDuLieu.CaNhan),
        ]);

        Assert.Equal(
            [
                new QuyenCuaToi(DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan),
                new QuyenCuaToi(DanhSachQuyen.NhanVienXem, PhamViDuLieu.BoPhan),
                new QuyenCuaToi(DanhSachQuyen.PhieuLuongXem, PhamViDuLieu.CaNhan),
            ],
            ketQua);
    }

    [Fact]
    public void Gop_quyen_rong_tra_ve_danh_sach_rong()
    {
        Assert.Empty(PhanQuyenGiaoDien.GopQuyen([]));
    }
}
