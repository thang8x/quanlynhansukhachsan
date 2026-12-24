using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

/// <summary>Mẫu văn bản, phiên bản và lịch sử in – đợt 3C (module-3/03 §3.5, analyze/mau-van-ban, in-trinh-ky).</summary>
internal sealed class MauVanBanConfiguration : IEntityTypeConfiguration<MauVanBan>
{
    public void Configure(EntityTypeBuilder<MauVanBan> b)
    {
        b.ToTable("MauVanBan", t =>
        {
            t.HasCheckConstraint("CK_MauVanBan_PhienBan", "[PhienBanHienTai] >= 1");
            // Mẫu phụ lục không gắn loại HĐ.
            t.HasCheckConstraint("CK_MauVanBan_LoaiHopDong",
                $"[LoaiVanBan] = {(int)LoaiVanBan.HopDong} OR [LoaiHopDong] IS NULL");
        });
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.Property(x => x.GhiChu).HasMaxLength(1000);
        b.Property(x => x.LoaiVanBan).HasDefaultValue(LoaiVanBan.HopDong).HasSentinel((LoaiVanBan)0);

        // Một mặc định / (loại văn bản, loại HĐ); nhóm "mọi loại HĐ" (null) là nhóm riêng – Q-MAU-04.
        b.HasIndex(x => new { x.LoaiVanBan, x.LoaiHopDong }).IsUnique()
            .HasFilter("[LaMacDinh] = 1 AND [LoaiHopDong] IS NOT NULL AND [DaXoa] = 0")
            .HasDatabaseName("UX_MauVanBan_MacDinh");
        b.HasIndex(x => x.LoaiVanBan).IsUnique()
            .HasFilter("[LaMacDinh] = 1 AND [LoaiHopDong] IS NULL AND [DaXoa] = 0")
            .HasDatabaseName("UX_MauVanBan_MacDinhMoiLoai");
    }
}

internal sealed class MauVanBanPhienBanConfiguration : IEntityTypeConfiguration<MauVanBanPhienBan>
{
    public void Configure(EntityTypeBuilder<MauVanBanPhienBan> b)
    {
        b.ToTable("MauVanBanPhienBan");
        b.Property(x => x.TenFile).HasMaxLength(255).IsRequired();
        b.Property(x => x.DuongDan).HasMaxLength(500).IsRequired();
        b.Property(x => x.BamSha256).HasMaxLength(64).IsUnicode(false).IsRequired();
        b.Property(x => x.DanhSachTruong).IsRequired();
        b.Property(x => x.GhiChuThayDoi).HasMaxLength(1000);
        b.HasIndex(x => new { x.MauVanBanId, x.PhienBan }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.MauVanBan).WithMany(x => x.PhienBan).HasForeignKey(x => x.MauVanBanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LichSuInVanBanConfiguration : IEntityTypeConfiguration<LichSuInVanBan>
{
    public void Configure(EntityTypeBuilder<LichSuInVanBan> b)
    {
        b.ToTable("LichSuInVanBan", t =>
        {
            t.HasCheckConstraint("CK_LichSuInVanBan_MotDoiTuong",
                "(CASE WHEN [HopDongId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [PhuLucHopDongId] IS NULL THEN 0 ELSE 1 END) = 1");
            t.HasCheckConstraint("CK_LichSuInVanBan_LanIn", "[LanIn] >= 1");
        });
        b.Property(x => x.MaTraCuu).HasMaxLength(8).IsFixedLength().IsUnicode(false).IsRequired();
        b.Property(x => x.TenFile).HasMaxLength(255).IsRequired();
        b.Property(x => x.DuongDan).HasMaxLength(500).IsRequired();
        b.Property(x => x.BamSha256).HasMaxLength(64).IsUnicode(false).IsRequired();
        b.Property(x => x.DuLieuTron).IsRequired();
        b.Property(x => x.DinhDang).HasDefaultValue(DinhDangIn.Docx).HasSentinel((DinhDangIn)0);

        b.HasIndex(x => x.MaTraCuu).IsUnique();
        b.HasIndex(x => new { x.HopDongId, x.LanIn }).IsUnique().HasFilter("[HopDongId] IS NOT NULL")
            .HasDatabaseName("UX_LichSuInVanBan_HopDong_LanIn");
        b.HasIndex(x => new { x.PhuLucHopDongId, x.LanIn }).IsUnique().HasFilter("[PhuLucHopDongId] IS NOT NULL")
            .HasDatabaseName("UX_LichSuInVanBan_PhuLuc_LanIn");

        b.HasOne(x => x.HopDong).WithMany().HasForeignKey(x => x.HopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PhuLucHopDong).WithMany().HasForeignKey(x => x.PhuLucHopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.MauVanBanPhienBan).WithMany().HasForeignKey(x => x.MauVanBanPhienBanId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NguoiKyDaiDien).WithMany().HasForeignKey(x => x.NguoiKyDaiDienId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
