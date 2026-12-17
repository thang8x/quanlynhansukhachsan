using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class LoaiPhuCapConfiguration : IEntityTypeConfiguration<LoaiPhuCap>
{
    public void Configure(EntityTypeBuilder<LoaiPhuCap> b)
    {
        b.ToTable("LoaiPhuCap", t => t.HasCheckConstraint("CK_LoaiPhuCap_MucMienThue", "[MucMienThue] IS NULL OR [MucMienThue] >= 0"));
        b.Property(x => x.Ma).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
    }
}

internal sealed class HopDongConfiguration : IEntityTypeConfiguration<HopDong>
{
    public void Configure(EntityTypeBuilder<HopDong> b)
    {
        b.ToTable("HopDong", t =>
        {
            t.HasCheckConstraint("CK_HopDong_NgayHetHan", "[NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayHieuLuc]");
            t.HasCheckConstraint("CK_HopDong_CoThoiHan",
                $"[Loai] = {(int)LoaiHopDong.KhongXacDinhThoiHan} OR [NgayHetHan] IS NOT NULL");
            t.HasCheckConstraint("CK_HopDong_Luong", "[LuongCoBan] >= 0 AND [LuongDongBaoHiem] >= 0");
        });
        b.Property(x => x.SoHopDong).HasMaxLength(50).IsRequired();
        b.Property(x => x.LyDoChamDut).HasMaxLength(500);
        b.Property(x => x.GhiChu).HasMaxLength(1000);

        b.HasIndex(x => x.SoHopDong).IsUnique().HasFilter(ChuaXoa);
        // PRD §4.4: mỗi nhân viên tại một thời điểm chỉ có một HĐ hiệu lực.
        b.HasIndex(x => x.NhanVienId).IsUnique()
            .HasFilter($"[TrangThai] = {(int)TrangThaiHopDong.HieuLuc} AND [DaXoa] = 0")
            .HasDatabaseName("UX_HopDong_MotHopDongHieuLuc");
        b.HasIndex(x => x.NgayHetHan);

        b.HasOne(x => x.NhanVien).WithMany(x => x.HopDong).HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanh).WithMany().HasForeignKey(x => x.ChucDanhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HopDongTruoc).WithMany().HasForeignKey(x => x.HopDongTruocId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PhuLucHopDongConfiguration : IEntityTypeConfiguration<PhuLucHopDong>
{
    public void Configure(EntityTypeBuilder<PhuLucHopDong> b)
    {
        b.ToTable("PhuLucHopDong", t => t.HasCheckConstraint("CK_PhuLucHopDong_Luong",
            "([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0)"));
        b.Property(x => x.SoPhuLuc).HasMaxLength(50).IsRequired();
        b.Property(x => x.NoiDung).HasMaxLength(2000);
        b.HasIndex(x => x.SoPhuLuc).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => new { x.HopDongId, x.NgayHieuLuc });

        b.HasOne(x => x.HopDong).WithMany(x => x.PhuLuc).HasForeignKey(x => x.HopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanhMoi).WithMany().HasForeignKey(x => x.ChucDanhMoiId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuyetDinh).WithMany().HasForeignKey(x => x.QuyetDinhId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class HopDongPhuCapConfiguration : IEntityTypeConfiguration<HopDongPhuCap>
{
    public void Configure(EntityTypeBuilder<HopDongPhuCap> b)
    {
        b.ToTable("HopDongPhuCap", t => t.HasCheckConstraint("CK_HopDongPhuCap_SoTien", "[SoTien] >= 0"));
        b.HasIndex(x => new { x.HopDongId, x.LoaiPhuCapId, x.NgayHieuLuc }).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.HopDong).WithMany(x => x.PhuCap).HasForeignKey(x => x.HopDongId).OnDelete(DeleteBehavior.Cascade);
        // Restrict: tránh 2 đường cascade HopDong → PhuLuc → HopDongPhuCap.
        b.HasOne(x => x.PhuLucHopDong).WithMany().HasForeignKey(x => x.PhuLucHopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LoaiPhuCap).WithMany().HasForeignKey(x => x.LoaiPhuCapId).OnDelete(DeleteBehavior.Restrict);
    }
}
