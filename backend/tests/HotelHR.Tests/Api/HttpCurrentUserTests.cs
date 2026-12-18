using System.Security.Claims;
using HotelHR.Api.Auth;
using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Identity;
using Microsoft.AspNetCore.Http;

namespace HotelHR.Tests.Api;

/// <summary>Đọc quyền / nhóm / cờ đổi mật khẩu từ claim của access token (Module 0 – B2).</summary>
public class HttpCurrentUserTests
{
    [Fact]
    public void Doc_quyen_nhom_va_pham_vi_tu_claim()
    {
        ICurrentUser user = TaoUser(
            (TenClaim.Id, "7"),
            (TenClaim.Nhom, "QUAN_LY"),
            (TenClaim.Quyen, "DASHBOARD.XEM:BO_PHAN"),
            (TenClaim.Quyen, "PHIEU_LUONG.XEM:CA_NHAN"),
            (TenClaim.Quyen, "RAC_KHONG_HOP_LE"));

        Assert.Equal(7, user.Id);
        Assert.Equal(NhomGiaoDien.QuanLy, user.NhomGiaoDien);
        Assert.False(user.BatBuocDoiMatKhau);
        Assert.Equal(
            [
                new QuyenCuaToi(DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan),
                new QuyenCuaToi(DanhSachQuyen.PhieuLuongXem, PhamViDuLieu.CaNhan),
            ],
            user.Quyen);

        Assert.Equal(PhamViDuLieu.BoPhan, user.PhamVi(DanhSachQuyen.DashboardXem));
        Assert.Null(user.PhamVi(DanhSachQuyen.BangLuongXem));
        Assert.True(user.CoQuyen(DanhSachQuyen.DashboardXem));
        Assert.True(user.CoQuyen(DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan));
        Assert.False(user.CoQuyen(DanhSachQuyen.DashboardXem, PhamViDuLieu.ToanKhachSan));
        Assert.False(user.CoQuyen(DanhSachQuyen.BangLuongXem));
    }

    [Fact]
    public void Co_doi_mat_khau_thi_bao_bat_buoc_va_khong_co_quyen()
    {
        ICurrentUser user = TaoUser((TenClaim.Id, "8"), (TenClaim.Nhom, "NHAN_VIEN"), (TenClaim.BatBuocDoiMatKhau, "1"));

        Assert.True(user.BatBuocDoiMatKhau);
        Assert.Empty(user.Quyen);
        Assert.False(user.CoQuyen(DanhSachQuyen.DashboardXem));
    }

    [Fact]
    public void Doc_nhan_vien_lien_ket_tu_claim()
    {
        Assert.Equal(42, ((ICurrentUser)TaoUser((TenClaim.Id, "7"), (TenClaim.NhanVien, "42"))).NhanVienId);
        Assert.Null(((ICurrentUser)TaoUser((TenClaim.Id, "7"))).NhanVienId);
    }

    [Fact]
    public void Chua_dang_nhap_thi_khong_co_quyen_va_nhom_thap_nhat()
    {
        var context = new DefaultHttpContext(); // User mặc định: chưa xác thực
        ICurrentUser user = new HttpCurrentUser(new HttpContextAccessor { HttpContext = context });

        Assert.Null(user.Id);
        Assert.Empty(user.Quyen);
        Assert.Equal(NhomGiaoDien.NhanVien, user.NhomGiaoDien);
        Assert.False(user.BatBuocDoiMatKhau);
    }

    private static HttpCurrentUser TaoUser(params (string Loai, string GiaTri)[] claims)
    {
        var identity = new ClaimsIdentity(
            claims.Select(c => new Claim(c.Loai, c.GiaTri)), authenticationType: "Test", TenClaim.TenDangNhap, TenClaim.VaiTro);
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
        return new HttpCurrentUser(new HttpContextAccessor { HttpContext = context });
    }
}
