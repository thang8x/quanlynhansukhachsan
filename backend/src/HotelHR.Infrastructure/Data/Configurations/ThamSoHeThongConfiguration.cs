using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class ThamSoHeThongConfiguration : IEntityTypeConfiguration<ThamSoHeThong>
{
    public void Configure(EntityTypeBuilder<ThamSoHeThong> b)
    {
        b.ToTable("ThamSoHeThong");
        b.Property(x => x.Ma).HasMaxLength(100).IsRequired();
        b.Property(x => x.GiaTri).HasMaxLength(1000).IsRequired();
        b.Property(x => x.MoTa).HasMaxLength(500);
        b.HasIndex(x => new { x.Ma, x.NgayHieuLuc }).IsUnique().HasFilter("[DaXoa] = 0");
        b.HasData(ThamSoMacDinh.TatCa());
    }
}

internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("AuditLog");
        b.Property(x => x.NguoiThucHien).HasMaxLength(256);
        b.Property(x => x.TenBang).HasMaxLength(128).IsRequired();
        b.Property(x => x.KhoaChinh).HasMaxLength(64).IsRequired();
        b.HasIndex(x => x.ThoiDiem);
        b.HasIndex(x => new { x.TenBang, x.KhoaChinh });
    }
}
