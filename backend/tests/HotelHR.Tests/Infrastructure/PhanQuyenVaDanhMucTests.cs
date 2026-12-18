using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Identity;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>Seed vai trò (Id cố định), ma trận quyền mặc định (PRD §2) và danh mục dùng chung.</summary>
public class PhanQuyenVaDanhMucTests
{
    [Fact]
    public async Task Vai_tro_he_thong_co_Id_co_dinh_va_nhom_giao_dien()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var vaiTro = await DocAsync(host, db => db.Set<VaiTro>().OrderBy(x => x.Id).ToListAsync());

        Assert.Equal(VaiTroHeThong.TatCa, vaiTro.Select(x => x.Name));
        Assert.Equal([1, 2, 3, 4, 5, 6], vaiTro.Select(x => x.Id));
        Assert.All(vaiTro, x => Assert.True(x.LaHeThong));
        Assert.Equal(NhomGiaoDien.QuanTri, vaiTro.Single(x => x.Name == VaiTroHeThong.HR).NhomGiaoDien);
        Assert.Equal(NhomGiaoDien.QuanLy, vaiTro.Single(x => x.Name == VaiTroHeThong.TruongBoPhan).NhomGiaoDien);
        Assert.Equal(NhomGiaoDien.NhanVien, vaiTro.Single(x => x.Name == VaiTroHeThong.NhanVien).NhomGiaoDien);
    }

    [Fact]
    public async Task Ma_tran_quyen_mac_dinh_khop_PRD()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var maTran = await DocAsync(host, db => db.VaiTroQuyen
            .Select(x => new { x.VaiTroId, x.Quyen.Ma, x.PhamVi }).ToListAsync());
        PhamViDuLieu? PhamVi(int vaiTroId, string quyen) =>
            maTran.SingleOrDefault(x => x.VaiTroId == vaiTroId && x.Ma == quyen)?.PhamVi;

        Assert.Equal(DanhSachQuyen.TatCa.Count, await DocAsync(host, db => db.Quyen.CountAsync()));
        // TBP (3) xem hồ sơ trong bộ phận; Nhân viên (6) chỉ xem của mình.
        Assert.Equal(PhamViDuLieu.BoPhan, PhamVi(3, DanhSachQuyen.NhanVienXem));
        Assert.Equal(PhamViDuLieu.CaNhan, PhamVi(6, DanhSachQuyen.NhanVienXem));
        // Dữ liệu lương: Admin và Nhân viên không xem bảng lương; Kế toán tính, GM duyệt.
        Assert.Null(PhamVi(1, DanhSachQuyen.BangLuongXem));
        Assert.Null(PhamVi(6, DanhSachQuyen.BangLuongXem));
        Assert.NotNull(PhamVi(4, DanhSachQuyen.BangLuongTinh));
        Assert.NotNull(PhamVi(5, DanhSachQuyen.BangLuongDuyet));
        // Admin luôn giữ quyền quản trị tài khoản & vai trò.
        Assert.All(DanhSachQuyen.KhongTheGoKhoiAdmin, q => Assert.NotNull(PhamVi(1, q)));
    }

    [Fact]
    public async Task Danh_muc_dung_chung_duoc_seed_va_gan_cho_nhan_vien()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var danToc = await db.DanhMuc.Where(x => x.LoaiDanhMuc.Ma == MaLoaiDanhMuc.DanToc).ToListAsync();
        Assert.Equal(55, danToc.Count); // 54 dân tộc + người nước ngoài
        var kinh = danToc.Single(x => x.Ma == "01");
        var khongTonGiao = await db.DanhMuc.SingleAsync(x => x.LoaiDanhMuc.Ma == MaLoaiDanhMuc.TonGiao && x.Ma == "KHONG");
        var vietNam = await db.DanhMuc.SingleAsync(x => x.LoaiDanhMuc.Ma == MaLoaiDanhMuc.QuocTich && x.Ma == "VN");

        var boPhan = new BoPhan { Ma = "T-FO", Ten = "Tiền sảnh" };
        db.NhanVien.Add(new NhanVien
        {
            MaNhanVien = "NV000001", HoTen = "Nguyễn Văn A", NgaySinh = new DateOnly(1995, 5, 1), NgayVaoLam = new DateOnly(2026, 1, 5),
            BoPhan = boPhan, ChucDanh = new ChucDanh { Ma = "T-LT", Ten = "Lễ tân", BoPhan = boPhan }, NhomLaoDong = NhomLaoDong.XoayCa,
            DanTocId = kinh.Id, TonGiaoId = khongTonGiao.Id, QuocTichId = vietNam.Id,
            TinhTrangHonNhan = TinhTrangHonNhan.DocThan, QueQuan = "Huế",
        });
        await db.SaveChangesAsync();

        var nv = await db.NhanVien.Include(x => x.DanToc).Include(x => x.TonGiao).SingleAsync();
        Assert.Equal("Kinh", nv.DanToc!.Ten);
        Assert.Equal("Không", nv.TonGiao!.Ten);
    }

    [Fact]
    public async Task Trung_ma_trong_cung_loai_danh_muc_bi_chan()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var loaiDanToc = await db.LoaiDanhMuc.SingleAsync(x => x.Ma == MaLoaiDanhMuc.DanToc);

        db.DanhMuc.Add(new DanhMuc { LoaiDanhMucId = loaiDanToc.Id, Ma = "01", Ten = "Trùng mã" });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public void Bang_Identity_dung_ten_tieng_Viet()
    {
        using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite("DataSource=:memory:").Options);
        string? Ten<T>() => db.Model.FindEntityType(typeof(T))!.GetTableName();

        Assert.Equal("NguoiDung", Ten<NguoiDung>());
        Assert.Equal("VaiTro", Ten<VaiTro>());
        Assert.Equal("NguoiDungVaiTro", Ten<Microsoft.AspNetCore.Identity.IdentityUserRole<int>>());
    }

    private static async Task<T> DocAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}
