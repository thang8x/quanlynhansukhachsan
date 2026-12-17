using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data.Seed;
using HotelHR.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class QuyenConfiguration : IEntityTypeConfiguration<Quyen>
{
    public void Configure(EntityTypeBuilder<Quyen> b)
    {
        b.ToTable("Quyen");
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Ma).HasMaxLength(50).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.Property(x => x.PhanHe).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Ma).IsUnique();
        b.HasData(VaiTroMacDinh.Quyen());
    }
}

internal sealed class VaiTroQuyenConfiguration : IEntityTypeConfiguration<VaiTroQuyen>
{
    public void Configure(EntityTypeBuilder<VaiTroQuyen> b)
    {
        b.ToTable("VaiTroQuyen", t => t.HasCheckConstraint("CK_VaiTroQuyen_PhamVi", "[PhamVi] BETWEEN 1 AND 3"));
        b.HasIndex(x => new { x.VaiTroId, x.QuyenId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne<VaiTro>().WithMany().HasForeignKey(x => x.VaiTroId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Quyen).WithMany().HasForeignKey(x => x.QuyenId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(VaiTroMacDinh.VaiTroQuyen());
    }
}

internal sealed class NhatKyDangNhapConfiguration : IEntityTypeConfiguration<NhatKyDangNhap>
{
    public void Configure(EntityTypeBuilder<NhatKyDangNhap> b)
    {
        b.ToTable("NhatKyDangNhap");
        b.Property(x => x.TenDangNhap).HasMaxLength(256).IsRequired();
        b.Property(x => x.LyDoThatBai).HasMaxLength(100);
        b.Property(x => x.DiaChiIP).HasMaxLength(45);
        b.Property(x => x.UserAgent).HasMaxLength(500);
        b.HasIndex(x => new { x.NguoiDungId, x.ThoiDiem });
        b.HasIndex(x => x.ThoiDiem);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId).OnDelete(DeleteBehavior.Restrict);
    }
}
