using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

/// <summary>Bảng nền tảng hợp đồng – đợt 3A (module-3/03 §3.5).</summary>
internal sealed class ThongTinDonViConfiguration : IEntityTypeConfiguration<ThongTinDonVi>
{
    public void Configure(EntityTypeBuilder<ThongTinDonVi> b)
    {
        b.ToTable("ThongTinDonVi", t => t.HasCheckConstraint("CK_ThongTinDonVi_MotDong", $"[Id] = {ThongTinDonVi.IdDuyNhat}"));
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.TenPhapNhan).HasMaxLength(300).IsRequired();
        b.Property(x => x.TenVietTat).HasMaxLength(100);
        b.Property(x => x.MaSoThue).HasMaxLength(20);
        b.Property(x => x.DiaChi).HasMaxLength(500);
        b.Property(x => x.DienThoai).HasMaxLength(30);
        b.Property(x => x.Email).HasMaxLength(150);
        b.Property(x => x.SoTaiKhoan).HasMaxLength(30);
        b.Property(x => x.NganHang).HasMaxLength(200);
        b.Property(x => x.DiaDiemLamViecMacDinh).HasMaxLength(300);
        b.Property(x => x.ThoiGioLamViecBo).HasMaxLength(300);
        b.Property(x => x.ThoiGioLamViecXoayCa).HasMaxLength(300);
        b.HasData(CauHinhHopDongMacDinh.ThongTinDonVi());
    }
}

internal sealed class LuongToiThieuVungConfiguration : IEntityTypeConfiguration<LuongToiThieuVung>
{
    public void Configure(EntityTypeBuilder<LuongToiThieuVung> b)
    {
        b.ToTable("LuongToiThieuVung", t =>
        {
            t.HasCheckConstraint("CK_LuongToiThieuVung_Muc", "[MucThang] > 0 AND [MucGio] > 0");
            t.HasCheckConstraint("CK_LuongToiThieuVung_Vung", "[Vung] BETWEEN 1 AND 4");
        });
        b.Property(x => x.CanCu).HasMaxLength(200);
        b.HasIndex(x => new { x.Vung, x.NgayHieuLuc }).IsUnique().HasFilter(ChuaXoa);
        b.HasData(CauHinhHopDongMacDinh.LuongToiThieuVung());
    }
}

internal sealed class NguoiKyDaiDienConfiguration : IEntityTypeConfiguration<NguoiKyDaiDien>
{
    public void Configure(EntityTypeBuilder<NguoiKyDaiDien> b)
    {
        b.ToTable("NguoiKyDaiDien", t =>
        {
            t.HasCheckConstraint("CK_NguoiKyDaiDien_UyQuyen", "[LaDaiDienPhapLuat] = 1 OR [SoGiayUyQuyen] IS NOT NULL");
            t.HasCheckConstraint("CK_NguoiKyDaiDien_HieuLuc", "[HieuLucDen] IS NULL OR [HieuLucDen] >= [HieuLucTu]");
        });
        b.Property(x => x.HoTen).HasMaxLength(150).IsRequired();
        b.Property(x => x.ChucVu).HasMaxLength(150).IsRequired();
        b.Property(x => x.SoGiayUyQuyen).HasMaxLength(100);
        // FR-KY-01: đúng một người mặc định.
        b.HasIndex(x => x.LaMacDinh).IsUnique().HasFilter("[LaMacDinh] = 1 AND [DaXoa] = 0")
            .HasDatabaseName("UX_NguoiKyDaiDien_MacDinh");
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}
