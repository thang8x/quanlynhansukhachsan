using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>Quyền, phạm vi và nhóm giao diện đọc từ DB (VaiTro.NhomGiaoDien + VaiTroQuyen) – Module 0 B1.</summary>
public class QuyenNguoiDungServiceTests
{
    private const string MatKhau = "Demo@12345";

    [Fact]
    public async Task Nhieu_vai_tro_lay_nhom_cao_nhat_va_pham_vi_rong_nhat()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var id = await TaoNguoiDungAsync(host, "tbp.nv", VaiTroHeThong.TruongBoPhan, VaiTroHeThong.NhanVien);

        var kq = await LayAsync(host, id);

        Assert.Equal(NhomGiaoDien.QuanLy, kq.NhomGiaoDien);
        Assert.Equal(PhamViDuLieu.BoPhan, PhamVi(kq, DanhSachQuyen.DashboardXem));   // 3B ∪ 6C
        Assert.Equal(PhamViDuLieu.BoPhan, PhamVi(kq, DanhSachQuyen.DonTao));         // 3B ∪ 6C
        Assert.Equal(PhamViDuLieu.CaNhan, PhamVi(kq, DanhSachQuyen.PhieuLuongXem));  // chỉ từ vai trò NhanVien
        Assert.Equal(kq.Quyen.Count, kq.Quyen.Select(q => q.Ma).Distinct().Count()); // không trùng mã
    }

    [Fact]
    public async Task Vai_tro_tuy_bien_dung_nhom_giao_dien_da_chon()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using (var scope = host.CreateScope())
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<VaiTro>>();
            var vaiTro = new VaiTro { Name = "GiamSatBuongPhong", TenHienThi = "Giám sát buồng phòng", NhomGiaoDien = NhomGiaoDien.QuanLy };
            Assert.True((await roleManager.CreateAsync(vaiTro)).Succeeded);

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var lichXem = await db.Quyen.SingleAsync(q => q.Ma == DanhSachQuyen.LichXem);
            db.VaiTroQuyen.Add(new VaiTroQuyen { VaiTroId = vaiTro.Id, QuyenId = lichXem.Id, PhamVi = PhamViDuLieu.BoPhan });
            await db.SaveChangesAsync();
        }
        var id = await TaoNguoiDungAsync(host, "giam.sat", "GiamSatBuongPhong");

        var kq = await LayAsync(host, id);

        Assert.Equal(NhomGiaoDien.QuanLy, kq.NhomGiaoDien);
        Assert.Equal([new QuyenCuaToi(DanhSachQuyen.LichXem, PhamViDuLieu.BoPhan)], kq.Quyen);
    }

    [Fact]
    public async Task Khong_co_vai_tro_thi_nhom_nhan_vien_va_khong_co_quyen()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var id = await TaoNguoiDungAsync(host, "khong.vai.tro");

        var kq = await LayAsync(host, id);

        Assert.Equal(NhomGiaoDien.NhanVien, kq.NhomGiaoDien);
        Assert.Empty(kq.Quyen);
    }

    [Fact]
    public async Task Admin_khong_co_quyen_bang_luong_nhung_luon_giu_quyen_quan_tri()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var id = await TaoNguoiDungAsync(host, "admin.2", VaiTroHeThong.Admin);

        var kq = await LayAsync(host, id);

        Assert.Equal(NhomGiaoDien.QuanTri, kq.NhomGiaoDien);
        Assert.Null(PhamVi(kq, DanhSachQuyen.BangLuongXem));
        Assert.All(DanhSachQuyen.KhongTheGoKhoiAdmin, ma => Assert.Equal(PhamViDuLieu.ToanKhachSan, PhamVi(kq, ma)));
    }

    [Fact]
    public async Task Quyen_da_xoa_mem_khoi_ma_tran_khong_con_hieu_luc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var id = await TaoNguoiDungAsync(host, "nv.2", VaiTroHeThong.NhanVien);
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var dong = await db.VaiTroQuyen.SingleAsync(x =>
                x.VaiTroId == 6 && x.Quyen.Ma == DanhSachQuyen.PhieuLuongXem);
            dong.DaXoa = true;
            await db.SaveChangesAsync();
        }

        var kq = await LayAsync(host, id);

        Assert.Null(PhamVi(kq, DanhSachQuyen.PhieuLuongXem));
        Assert.NotNull(PhamVi(kq, DanhSachQuyen.DashboardXem));
    }

    private static PhamViDuLieu? PhamVi(QuyenNguoiDung kq, string ma) =>
        kq.Quyen.SingleOrDefault(q => q.Ma == ma)?.PhamVi;

    private static async Task<QuyenNguoiDung> LayAsync(SqliteTestHost host, int nguoiDungId)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IQuyenNguoiDungService>().LayAsync(nguoiDungId);
    }

    private static async Task<int> TaoNguoiDungAsync(SqliteTestHost host, string tenDangNhap, params string[] vaiTro)
    {
        await using var scope = host.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
        var user = new NguoiDung { UserName = tenDangNhap, HoTen = tenDangNhap };
        Assert.True((await userManager.CreateAsync(user, MatKhau)).Succeeded);
        if (vaiTro.Length > 0)
            Assert.True((await userManager.AddToRolesAsync(user, vaiTro)).Succeeded);
        return user.Id;
    }
}
