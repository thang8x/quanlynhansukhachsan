using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class LoaiDanhMucConfiguration : IEntityTypeConfiguration<LoaiDanhMuc>
{
    public void Configure(EntityTypeBuilder<LoaiDanhMuc> b)
    {
        b.ToTable("LoaiDanhMuc");
        b.Property(x => x.Ma).HasMaxLength(50).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
        b.HasData(DuLieuDanhMuc.LoaiDanhMuc());
    }
}

internal sealed class DanhMucConfiguration : IEntityTypeConfiguration<DanhMuc>
{
    public void Configure(EntityTypeBuilder<DanhMuc> b)
    {
        b.ToTable("DanhMuc");
        b.Property(x => x.Ma).HasMaxLength(50).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.Property(x => x.TenVietTat).HasMaxLength(50);
        b.Property(x => x.MoTa).HasMaxLength(500);
        b.HasIndex(x => new { x.LoaiDanhMucId, x.Ma }).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => new { x.LoaiDanhMucId, x.ThuTu });
        b.HasOne(x => x.LoaiDanhMuc).WithMany(x => x.DanhMuc).HasForeignKey(x => x.LoaiDanhMucId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(DuLieuDanhMuc.DanhMuc());
    }
}
