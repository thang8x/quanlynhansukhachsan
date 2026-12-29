using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data.Seed;
using HotelHR.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class KyLuongConfiguration : IEntityTypeConfiguration<KyLuong>
{
    public void Configure(EntityTypeBuilder<KyLuong> b)
    {
        b.ToTable("KyLuong", t =>
        {
            t.HasCheckConstraint("CK_KyLuong_Thang", "[Thang] BETWEEN 1 AND 12");
            t.HasCheckConstraint("CK_KyLuong_KhoangNgay", "[DenNgay] >= [TuNgay]");
            t.HasCheckConstraint("CK_KyLuong_QuySVC", "[QuyServiceCharge] >= 0");
        });
        b.HasIndex(x => new { x.Nam, x.Thang }).IsUnique().HasFilter(ChuaXoa);
    }
}

internal sealed class XacNhanBangCongBoPhanConfiguration : IEntityTypeConfiguration<XacNhanBangCongBoPhan>
{
    public void Configure(EntityTypeBuilder<XacNhanBangCongBoPhan> b)
    {
        b.ToTable("XacNhanBangCongBoPhan");
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => new { x.KyLuongId, x.BoPhanId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.KyLuong).WithMany().HasForeignKey(x => x.KyLuongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiXacNhanId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class BangCongConfiguration : IEntityTypeConfiguration<BangCong>
{
    public void Configure(EntityTypeBuilder<BangCong> b)
    {
        b.ToTable("BangCong", t => t.HasCheckConstraint("CK_BangCong_SoKhongAm",
            "[CongChuan] >= 0 AND [CongThucTe] >= 0 AND [TongPhutDiMuon] >= 0 AND [TongPhutVeSom] >= 0 " +
            "AND [GioOT150] >= 0 AND [GioOT200] >= 0 AND [GioOT300] >= 0 AND [GioOTDem] >= 0 " +
            "AND [GioOTPhatSinhChuaPhieu] >= 0 AND [SoNgayThieuCham] >= 0"));
        b.HasIndex(x => new { x.KyLuongId, x.BoPhanId });
        b.HasIndex(x => new { x.KyLuongId, x.NhanVienId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.KyLuong).WithMany().HasForeignKey(x => x.KyLuongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class KhoanLuongConfiguration : IEntityTypeConfiguration<KhoanLuong>
{
    public void Configure(EntityTypeBuilder<KhoanLuong> b)
    {
        b.ToTable("KhoanLuong");
        b.Property(x => x.Ma).HasMaxLength(30).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.Property(x => x.CongThuc).HasMaxLength(1000);
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
        b.HasData(LuongMacDinh.KhoanLuong()); // module-6/03 §5
    }
}

internal sealed class BienDongLuongConfiguration : IEntityTypeConfiguration<BienDongLuong>
{
    public void Configure(EntityTypeBuilder<BienDongLuong> b)
    {
        b.ToTable("BienDongLuong", t => t.HasCheckConstraint("CK_BienDongLuong_SoTien", "[SoTien] > 0"));
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasOne(x => x.KyGoc).WithMany().HasForeignKey(x => x.KyGocId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.KyLuongId, x.NhanVienId });
        b.HasOne(x => x.KyLuong).WithMany().HasForeignKey(x => x.KyLuongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.KhoanLuong).WithMany().HasForeignKey(x => x.KhoanLuongId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class BangLuongConfiguration : IEntityTypeConfiguration<BangLuong>
{
    public void Configure(EntityTypeBuilder<BangLuong> b)
    {
        b.ToTable("BangLuong");
        b.HasIndex(x => x.KyLuongId).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.KyLuong).WithMany().HasForeignKey(x => x.KyLuongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDuyetId).OnDelete(DeleteBehavior.Restrict);
        // module-6/03 §3.1
        b.Property(x => x.LyDoTraLai).HasMaxLength(500);
        b.Property(x => x.HinhThucChiSVC).HasDefaultValue(Domain.Enums.HinhThucChiSVC.GopKyLuong)
            .HasSentinel((Domain.Enums.HinhThucChiSVC)0);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTrinhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiKhoaId).OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>Nhật ký bảng lương – không kế thừa BaseEntity (module-6/03 §3.5).</summary>
internal sealed class LichSuBangLuongConfiguration : IEntityTypeConfiguration<LichSuBangLuong>
{
    public void Configure(EntityTypeBuilder<LichSuBangLuong> b)
    {
        b.ToTable("LichSuBangLuong");
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => new { x.BangLuongId, x.ThoiDiem });
        b.HasOne<BangLuong>().WithMany().HasForeignKey(x => x.BangLuongId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BangLuongChiTietConfiguration : IEntityTypeConfiguration<BangLuongChiTiet>
{
    public void Configure(EntityTypeBuilder<BangLuongChiTiet> b)
    {
        b.ToTable("BangLuongChiTiet", t => t.HasCheckConstraint("CK_BangLuongChiTiet_SoKhongAm",
            "[LuongCoBan] >= 0 AND [LuongDongBaoHiem] >= 0 AND [KhauTruBaoHiem] >= 0 AND [ThueTNCN] >= 0 AND [SoNguoiPhuThuoc] >= 0"));
        b.Property(x => x.NganHang).HasMaxLength(100);
        b.Property(x => x.SoTaiKhoan).HasMaxLength(30);
        b.HasIndex(x => new { x.BangLuongId, x.NhanVienId }).IsUnique().HasFilter(ChuaXoa);
        // module-6/03 §3.2
        b.Property(x => x.CongChuan).HasPrecision(6, 2);
        b.Property(x => x.CongHuongLuong).HasPrecision(6, 2);
        b.Property(x => x.CongThucTe).HasPrecision(6, 2);
        b.Property(x => x.HeSoHieuQua).HasPrecision(4, 2);
        b.HasIndex(x => new { x.BangLuongId, x.BoPhanId })
            .HasDatabaseName("IX_BangLuongChiTiet_BangLuongId_BoPhanId")
            .IncludeProperties(x => new { x.ThucLinh, x.TongThuNhap }); // KT-07

        b.HasOne(x => x.BangLuong).WithMany(x => x.ChiTiet).HasForeignKey(x => x.BangLuongId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HopDong).WithMany().HasForeignKey(x => x.HopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanh).WithMany().HasForeignKey(x => x.ChucDanhId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class KhoanLuongDongConfiguration : IEntityTypeConfiguration<KhoanLuongDong>
{
    public void Configure(EntityTypeBuilder<KhoanLuongDong> b)
    {
        b.ToTable("KhoanLuongDong");
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => new { x.BangLuongChiTietId, x.KhoanLuongId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.BangLuongChiTiet).WithMany(x => x.KhoanLuongDong).HasForeignKey(x => x.BangLuongChiTietId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.KhoanLuong).WithMany().HasForeignKey(x => x.KhoanLuongId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class BieuThueTNCNConfiguration : IEntityTypeConfiguration<BieuThueTNCN>
{
    public void Configure(EntityTypeBuilder<BieuThueTNCN> b)
    {
        b.ToTable("BieuThueTNCN", t =>
        {
            t.HasCheckConstraint("CK_BieuThueTNCN_Bac", "[Bac] >= 1");
            t.HasCheckConstraint("CK_BieuThueTNCN_KhoangThuNhap", "[ThuNhapTu] >= 0 AND ([ThuNhapDen] IS NULL OR [ThuNhapDen] > [ThuNhapTu])");
            t.HasCheckConstraint("CK_BieuThueTNCN_ThueSuat", "[ThueSuat] BETWEEN 0 AND 100");
        });
        b.HasIndex(x => new { x.NgayHieuLuc, x.Bac }).IsUnique().HasFilter(ChuaXoa);
        b.HasData(LuongMacDinh.BieuThue()); // module-6/03 §6
    }
}

/// <summary>Hệ số hiệu quả tháng (module-6/03 §3.4).</summary>
internal sealed class HeSoHieuQuaThangConfiguration : IEntityTypeConfiguration<HeSoHieuQuaThang>
{
    public void Configure(EntityTypeBuilder<HeSoHieuQuaThang> b)
    {
        b.ToTable("HeSoHieuQuaThang", t => t.HasCheckConstraint("CK_HeSoHieuQuaThang_HeSo", "[HeSo] BETWEEN 0 AND 2"));
        b.Property(x => x.HeSo).HasPrecision(4, 2);
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => new { x.KyLuongId, x.NhanVienId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.KyLuong).WithMany().HasForeignKey(x => x.KyLuongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}
