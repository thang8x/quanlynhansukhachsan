using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class BoPhanConfiguration : IEntityTypeConfiguration<BoPhan>
{
    public void Configure(EntityTypeBuilder<BoPhan> b)
    {
        b.ToTable("BoPhan", t => t.HasCheckConstraint("CK_BoPhan_KhongTuLamCha", "[BoPhanChaId] IS NULL OR [BoPhanChaId] <> [Id]"));
        b.Property(x => x.Ma).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.BoPhanCha).WithMany(x => x.BoPhanCon).HasForeignKey(x => x.BoPhanChaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TruongBoPhan).WithMany().HasForeignKey(x => x.TruongBoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(ToChucMacDinh.BoPhan());
    }
}

internal sealed class ChucDanhConfiguration : IEntityTypeConfiguration<ChucDanh>
{
    public void Configure(EntityTypeBuilder<ChucDanh> b)
    {
        b.ToTable("ChucDanh", t => t.HasCheckConstraint("CK_ChucDanh_SoNgayPhepNamCoBan", "[SoNgayPhepNamCoBan] BETWEEN 12 AND 16"));
        b.Property(x => x.SoNgayPhepNamCoBan).HasDefaultValue((byte)12);
        b.Property(x => x.Ma).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.BoPhan).WithMany(x => x.ChucDanh).HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(ToChucMacDinh.ChucDanh());
    }
}

internal sealed class CapBacConfiguration : IEntityTypeConfiguration<CapBac>
{
    public void Configure(EntityTypeBuilder<CapBac> b)
    {
        b.ToTable("CapBac", t =>
        {
            t.HasCheckConstraint("CK_CapBac_Bac", "[Bac] >= 1");
            t.HasCheckConstraint("CK_CapBac_KhungLuong", "[LuongToiThieu] >= 0 AND [LuongToiDa] >= [LuongToiThieu]");
            t.HasCheckConstraint("CK_CapBac_HeSoDiemSVC", "[HeSoDiemSVC] >= 0");
        });
        b.Property(x => x.Ma).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => x.Bac).IsUnique().HasFilter(ChuaXoa);
        b.HasData(ToChucMacDinh.CapBac());
    }
}
