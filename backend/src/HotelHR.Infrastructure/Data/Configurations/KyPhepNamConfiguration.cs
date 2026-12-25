using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

/// <summary>Kỳ phép năm (module-4/03 §3.9, v0.13).</summary>
internal sealed class KyPhepNamConfiguration : IEntityTypeConfiguration<KyPhepNam>
{
    public void Configure(EntityTypeBuilder<KyPhepNam> b)
    {
        b.ToTable("KyPhepNam", t =>
        {
            t.HasCheckConstraint("CK_KyPhepNam_Nam", "[Nam] BETWEEN 2000 AND 2100");
            t.HasCheckConstraint("CK_KyPhepNam_KyLuong",
                $"[TrangThai] <> {(int)TrangThaiKyPhep.DaChotTon} OR [KyLuongQuyDoiId] IS NOT NULL");
        });
        b.Property(x => x.TrangThai).HasDefaultValue(TrangThaiKyPhep.Mo).HasSentinel(TrangThaiKyPhep.Mo);
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => x.Nam).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.KyLuongQuyDoi).WithMany().HasForeignKey(x => x.KyLuongQuyDoiId).OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>Ảnh chụp kỳ phép năm theo NV (module-4/03 §3.10).</summary>
internal sealed class KyPhepNamNhanVienConfiguration : IEntityTypeConfiguration<KyPhepNamNhanVien>
{
    public void Configure(EntityTypeBuilder<KyPhepNamNhanVien> b)
    {
        b.ToTable("KyPhepNamNhanVien");
        foreach (var p in new[] { nameof(KyPhepNamNhanVien.DinhMuc), nameof(KyPhepNamNhanVien.DaCap),
                     nameof(KyPhepNamNhanVien.DaDung), nameof(KyPhepNamNhanVien.TonChuyen),
                     nameof(KyPhepNamNhanVien.TonDaDung), nameof(KyPhepNamNhanVien.TonQuyDoiTien) })
            b.Property(p).HasPrecision(5, 1);
        foreach (var p in new[] { nameof(KyPhepNamNhanVien.GioBuQuyDoi), nameof(KyPhepNamNhanVien.GioBuDaDung),
                     nameof(KyPhepNamNhanVien.GioBuChuyenTien) })
            b.Property(p).HasPrecision(6, 2);
        b.HasIndex(x => new { x.KyPhepNamId, x.NhanVienId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.KyPhepNam).WithMany(k => k.NhanVien).HasForeignKey(x => x.KyPhepNamId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}
