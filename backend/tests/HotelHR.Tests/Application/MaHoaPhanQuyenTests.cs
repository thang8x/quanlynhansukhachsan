using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>Quy ước mã hóa quyền/nhóm trong claim của access token (Module 0 – B2).</summary>
public class MaHoaPhanQuyenTests
{
    [Theory]
    [InlineData(PhamViDuLieu.CaNhan, "NHAN_VIEN.XEM:CA_NHAN")]
    [InlineData(PhamViDuLieu.BoPhan, "NHAN_VIEN.XEM:BO_PHAN")]
    [InlineData(PhamViDuLieu.ToanKhachSan, "NHAN_VIEN.XEM:TOAN_KHACH_SAN")]
    public void Ma_hoa_va_giai_ma_quyen_khu_hai_chieu(PhamViDuLieu phamVi, string mongDoi)
    {
        var quyen = new QuyenCuaToi(DanhSachQuyen.NhanVienXem, phamVi);

        var chuoi = MaHoaPhanQuyen.MaHoaQuyen(quyen);

        Assert.Equal(mongDoi, chuoi);
        Assert.True(MaHoaPhanQuyen.ThuGiaiMaQuyen(chuoi, out var giaiMa));
        Assert.Equal(quyen, giaiMa);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("NHAN_VIEN.XEM")]
    [InlineData(":BO_PHAN")]
    [InlineData("NHAN_VIEN.XEM:")]
    [InlineData("NHAN_VIEN.XEM:KHONG_RO")]
    [InlineData("NHAN_VIEN.XEM:2")]
    public void Chuoi_quyen_sai_dinh_dang_bi_tu_choi(string? chuoi)
    {
        Assert.False(MaHoaPhanQuyen.ThuGiaiMaQuyen(chuoi, out var quyen));
        Assert.Null(quyen);
    }

    [Theory]
    [InlineData(NhomGiaoDien.QuanTri, "QUAN_TRI")]
    [InlineData(NhomGiaoDien.QuanLy, "QUAN_LY")]
    [InlineData(NhomGiaoDien.NhanVien, "NHAN_VIEN")]
    public void Ma_hoa_va_giai_ma_nhom_giao_dien(NhomGiaoDien nhom, string mongDoi)
    {
        Assert.Equal(mongDoi, MaHoaPhanQuyen.MaHoaNhom(nhom));
        Assert.Equal(nhom, MaHoaPhanQuyen.GiaiMaNhom(mongDoi));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("SIEU_QUAN_TRI")]
    public void Nhom_khong_hop_le_ve_muc_thap_nhat(string? chuoi)
    {
        Assert.Equal(NhomGiaoDien.NhanVien, MaHoaPhanQuyen.GiaiMaNhom(chuoi));
    }
}
