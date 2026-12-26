using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class LichSuImportChamCongConfiguration : IEntityTypeConfiguration<LichSuImportChamCong>
{
    public void Configure(EntityTypeBuilder<LichSuImportChamCong> b)
    {
        b.ToTable("LichSuImportChamCong", t => t.HasCheckConstraint("CK_LichSuImportChamCong_SoDong",
            "[SoDongHopLe] >= 0 AND [SoDongLoi] >= 0"));
        b.Property(x => x.TenFile).HasMaxLength(255).IsRequired();
        b.HasIndex(x => x.NgayTao);
    }
}

internal sealed class LogChamCongConfiguration : IEntityTypeConfiguration<LogChamCong>
{
    public void Configure(EntityTypeBuilder<LogChamCong> b)
    {
        b.ToTable("LogChamCong");
        b.Property(x => x.MaThietBi).HasMaxLength(50);
        b.Property(x => x.LyDo).HasMaxLength(500);
        b.HasIndex(x => new { x.NhanVienId, x.ThoiDiem });
        b.HasIndex(x => new { x.NhanVienId, x.NgayGhiNhan, x.Nguon }).HasFilter(ChuaXoa);

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LichSuImport).WithMany().HasForeignKey(x => x.LichSuImportId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class NgayCongConfiguration : IEntityTypeConfiguration<NgayCong>
{
    public void Configure(EntityTypeBuilder<NgayCong> b)
    {
        b.ToTable("NgayCong", t =>
        {
            t.HasCheckConstraint("CK_NgayCong_SoKhongAm",
                "[PhutDiMuon] >= 0 AND [PhutVeSom] >= 0 AND [GioLamThucTe] >= 0 AND [GioDem] >= 0 AND [GioOTPhatSinh] >= 0 AND [SoCong] >= 0 " +
                "AND [SoCongNghi] >= 0 AND [GioOTCongNhan] >= 0");
            t.HasCheckConstraint("CK_NgayCong_GioRa", "[GioVaoThucTe] IS NULL OR [GioRaThucTe] IS NULL OR [GioRaThucTe] > [GioVaoThucTe]");
        });
        b.Property(x => x.LyDoDieuChinh).HasMaxLength(500);
        b.Property(x => x.MaCanhBao).HasMaxLength(100);

        b.HasIndex(x => x.LichLamViecId).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => new { x.NhanVienId, x.Ngay }).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.LichLamViec).WithOne(x => x.NgayCong).HasForeignKey<NgayCong>(x => x.LichLamViecId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}
