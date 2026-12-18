using HotelHR.Application.Common;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2C.2 – vai trò & ma trận quyền (FR-TK-06/07, BR-18). TC-TK-06, 07.</summary>
public class VaiTroServiceTests
{
    private static async Task<T> GoiAsync<T>(SqliteTestHost host, Func<IVaiTroService, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<IVaiTroService>());
    }

    private static async Task<string> MaLoiAsync(SqliteTestHost host, Func<IVaiTroService, Task> f) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(() => GoiAsync(host, async s => { await f(s); return 0; }))).Ma;

    private static async Task<int> QuyenIdAsync(SqliteTestHost host, string ma)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Quyen.Where(q => q.Ma == ma).Select(q => q.Id).SingleAsync();
    }

    [Fact]
    public async Task Vai_tro_tuy_bien_luu_ma_tran_theo_lo_va_token_moi_mang_quyen_moi()
    {
        await using var host = await SqliteTestHost.CreateAsync(cauHinhThem: TaiKhoanDemo.CauHinh());
        host.CurrentUser.TenDangNhap = "admin";
        var vt = await GoiAsync(host, s => s.TaoAsync(new TaoVaiTroLenh("GiamSatBuong", "Giám sát buồng phòng", null, NhomGiaoDien.QuanLy)));
        Assert.False(vt.LaHeThong);
        Assert.Equal(MaLoiTaiKhoan.MaVaiTroDaTonTai, await MaLoiAsync(host,
            s => s.TaoAsync(new TaoVaiTroLenh("GIAMSATBUONG", "Trùng", null, NhomGiaoDien.QuanLy))));

        var nvXem = await QuyenIdAsync(host, DanhSachQuyen.NhanVienXem);
        var dashboard = await QuyenIdAsync(host, DanhSachQuyen.DashboardXem);
        var nvTao = await QuyenIdAsync(host, DanhSachQuyen.NhanVienTao);

        var maTran = await GoiAsync(host, s => s.CapNhatQuyenAsync(vt.Id,
            [new(nvXem, PhamViDuLieu.BoPhan), new(dashboard, PhamViDuLieu.BoPhan)]));
        Assert.Equal(PhamViDuLieu.BoPhan, maTran.Single(q => q.Quyen.Id == nvXem).PhamVi);
        Assert.Equal(2, maTran.Count(q => q.DuocCap));

        // Lần 2: gỡ dashboard, đổi phạm vi NV.XEM, thêm lại dashboard sau xóa mềm ở lần 3.
        await GoiAsync(host, s => s.CapNhatQuyenAsync(vt.Id, [new(nvXem, PhamViDuLieu.ToanKhachSan)]));
        maTran = await GoiAsync(host, s => s.CapNhatQuyenAsync(vt.Id, [new(nvXem, null), new(dashboard, PhamViDuLieu.BoPhan)]));
        Assert.Equal(2, maTran.Count(q => q.DuocCap));

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Equal(3, await db.AuditLog.CountAsync(a => a.TenBang == "VaiTro" && a.GiaTriMoi!.Contains("CapNhatQuyenVaiTro")));
            // Không đổi gì ⇒ không ghi audit.
        }
        await GoiAsync(host, s => s.CapNhatQuyenAsync(vt.Id, [new(nvXem, null), new(dashboard, PhamViDuLieu.BoPhan)]));

        Assert.Equal(MaLoiTaiKhoan.PhamViKhongHopLe, await MaLoiAsync(host,
            s => s.CapNhatQuyenAsync(vt.Id, [new(nvTao, PhamViDuLieu.BoPhan)])));

        // Gán cho tài khoản ⇒ đăng nhập nhận nhóm Quản lý + quyền mới.
        await using (var scope = host.CreateScope())
        {
            var tk = scope.ServiceProvider.GetRequiredService<ITaiKhoanService>();
            var gmId = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users
                .Where(u => u.UserName == "nv.demo").Select(u => u.Id).SingleAsync();
            await tk.GanVaiTroAsync(gmId, [vt.Id]);
            var dn = await scope.ServiceProvider.GetRequiredService<IAuthService>().DangNhapAsync("nv.demo", TaiKhoanDemo.MatKhau);
            Assert.Equal(NhomGiaoDien.QuanLy, dn.NguoiDung.NhomGiaoDien);
            Assert.Contains(dn.NguoiDung.Quyen, q => q.Ma == DanhSachQuyen.NhanVienXem && q.PhamVi == PhamViDuLieu.ToanKhachSan);
        }
        Assert.Equal(MaLoiTaiKhoan.VaiTroDangDuocGan, await MaLoiAsync(host, s => s.XoaAsync(vt.Id)));
    }

    [Fact]
    public async Task Bao_ve_Admin_va_vai_tro_he_thong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var vaiTro = await GoiAsync(host, s => s.DanhSachAsync());
        var admin = vaiTro.Single(v => v.Ma == VaiTroHeThong.Admin);
        Assert.Equal(1, admin.SoTaiKhoan);

        var maTran = await GoiAsync(host, s => s.MaTranAsync(admin.Id));
        Assert.Equal(DanhSachQuyen.KhongTheGoKhoiAdmin.Order(), maTran.Where(q => q.KhoaKhongGo).Select(q => q.Quyen.Ma).Order());

        var conLai = maTran.Where(q => q.DuocCap && q.Quyen.Ma != DanhSachQuyen.VaiTroQuanLy)
            .Select(q => new QuyenVaiTroLenh(q.Quyen.Id, q.PhamVi)).ToList();
        Assert.Equal(MaLoiTaiKhoan.KhongTheGoQuyenQuanTri, await MaLoiAsync(host, s => s.CapNhatQuyenAsync(admin.Id, conLai)));

        Assert.Equal(MaLoiTaiKhoan.VaiTroHeThongKhongXoaDuoc, await MaLoiAsync(host, s => s.XoaAsync(admin.Id)));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(host, s => s.CapNhatAsync(
            new CapNhatVaiTroLenh(admin.Id, "Quản trị", null, NhomGiaoDien.NhanVien, admin.RowVersion))));
        Assert.Equal(DongThoi.MaLoi, await MaLoiAsync(host, s => s.CapNhatAsync(
            new CapNhatVaiTroLenh(admin.Id, "Quản trị", null, NhomGiaoDien.QuanTri, "cu"))));

        var moi = await GoiAsync(host, s => s.TaoAsync(new TaoVaiTroLenh("TamThoi", "Tạm thời", null, NhomGiaoDien.NhanVien)));
        await GoiAsync(host, s => s.CapNhatQuyenAsync(moi.Id, [new(maTran[0].Quyen.Id, null)]));
        Assert.Equal(moi.Id, await GoiAsync(host, s => s.XoaAsync(moi.Id)));
        Assert.DoesNotContain(await GoiAsync(host, s => s.DanhSachAsync()), v => v.Id == moi.Id);
    }
}
