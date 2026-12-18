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

internal sealed class TinhThanhConfiguration : IEntityTypeConfiguration<TinhThanh>
{
    public void Configure(EntityTypeBuilder<TinhThanh> b)
    {
        b.ToTable("TinhThanh", t =>
        {
            t.HasCheckConstraint("CK_TinhThanh_SapNhap",
                "([ConHieuLuc] = 1 AND [SapNhapVaoId] IS NULL) OR ([ConHieuLuc] = 0 AND [SapNhapVaoId] IS NOT NULL)");
            t.HasCheckConstraint("CK_TinhThanh_KhongTuSapNhap", "[SapNhapVaoId] IS NULL OR [SapNhapVaoId] <> [Id]");
        });
        b.Property(x => x.Ma).HasMaxLength(5).IsUnicode(false).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(100).IsRequired();
        // Tên cũ giữ mã cũ – có mã trùng đơn vị mới (Yên Bái 15 = Lào Cai mới) ⇒ unique chỉ trong đơn vị còn hiệu lực.
        b.HasIndex(x => x.Ma).IsUnique().HasFilter("[ConHieuLuc] = 1 AND [DaXoa] = 0");
        b.HasIndex(x => new { x.ConHieuLuc, x.ThuTu });
        b.HasOne(x => x.SapNhapVao).WithMany(x => x.DonViSapNhap).HasForeignKey(x => x.SapNhapVaoId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasData(DuLieuTinhThanh.TatCa());
    }
}
