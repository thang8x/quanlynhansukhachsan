using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelHR.Infrastructure.Data.Seed;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class CaConfiguration : IEntityTypeConfiguration<Ca>
{
    public void Configure(EntityTypeBuilder<Ca> b)
    {
        b.ToTable("Ca", t =>
        {
            t.HasCheckConstraint("CK_Ca_SoKhongAm",
                "[SoCongQuyDoi] >= 0 AND [PhutNghiGiuaCa] >= 0 AND [DungSaiDiMuonPhut] >= 0 AND [DungSaiVeSomPhut] >= 0");
            t.HasCheckConstraint("CK_Ca_HanhChinhKhongNghi", "NOT ([LaCaNghi] = 1 AND [LaCaHanhChinh] = 1)");
        });
        b.Property(x => x.Ma).HasMaxLength(10).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(100).IsRequired();
        b.Property(x => x.MauHienThi).HasMaxLength(7);
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(CaMacDinh.Ca());
    }
}

internal sealed class CaDoanGioConfiguration : IEntityTypeConfiguration<CaDoanGio>
{
    public void Configure(EntityTypeBuilder<CaDoanGio> b)
    {
        // GioKetThuc < GioBatDau là hợp lệ (đoạn qua nửa đêm); chỉ cấm đoạn rỗng.
        b.ToTable("CaDoanGio", t =>
        {
            t.HasCheckConstraint("CK_CaDoanGio_KhongRong", "[GioBatDau] <> [GioKetThuc]");
            t.HasCheckConstraint("CK_CaDoanGio_ThuTu", "[ThuTu] >= 1");
        });
        b.HasIndex(x => new { x.CaId, x.ThuTu }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.Ca).WithMany(x => x.DoanGio).HasForeignKey(x => x.CaId).OnDelete(DeleteBehavior.Cascade);
        b.HasData(CaMacDinh.DoanGio());
    }
}

internal sealed class MauXoayVongConfiguration : IEntityTypeConfiguration<MauXoayVong>
{
    public void Configure(EntityTypeBuilder<MauXoayVong> b)
    {
        b.ToTable("MauXoayVong", t => t.HasCheckConstraint("CK_MauXoayVong_SoNgayChuKy", "[SoNgayChuKy] >= 1"));
        b.Property(x => x.Ma).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.Property(x => x.MoTa).HasMaxLength(500);
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class MauXoayVongChiTietConfiguration : IEntityTypeConfiguration<MauXoayVongChiTiet>
{
    public void Configure(EntityTypeBuilder<MauXoayVongChiTiet> b)
    {
        b.ToTable("MauXoayVongChiTiet", t => t.HasCheckConstraint("CK_MauXoayVongChiTiet_NgayThu", "[NgayThu] >= 1"));
        b.HasIndex(x => new { x.MauXoayVongId, x.NgayThu }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.MauXoayVong).WithMany(x => x.ChiTiet).HasForeignKey(x => x.MauXoayVongId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Ca).WithMany().HasForeignKey(x => x.CaId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class KipConfiguration : IEntityTypeConfiguration<Kip>
{
    public void Configure(EntityTypeBuilder<Kip> b)
    {
        b.ToTable("Kip");
        b.Property(x => x.Ma).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(100).IsRequired();
        b.HasIndex(x => new { x.BoPhanId, x.Ma }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.MauXoayVong).WithMany().HasForeignKey(x => x.MauXoayVongId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class NgayLeConfiguration : IEntityTypeConfiguration<NgayLe>
{
    public void Configure(EntityTypeBuilder<NgayLe> b)
    {
        b.ToTable("NgayLe");
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.Property(x => x.Loai).HasDefaultValue(LoaiNgayLe.TheoLuat).HasSentinel(LoaiNgayLe.TheoLuat); // dữ liệu cũ = lễ theo luật
        b.HasIndex(x => x.Ngay).IsUnique().HasFilter(ChuaXoa);
    }
}

internal sealed class DinhBienConfiguration : IEntityTypeConfiguration<DinhBien>
{
    public void Configure(EntityTypeBuilder<DinhBien> b)
    {
        b.ToTable("DinhBien", t => t.HasCheckConstraint("CK_DinhBien_SoNguoi", "[SoNguoiToiThieu] >= 0"));
        // 5F (BR-MUA-02): thêm chiều mùa; MuaKinhDoanhId null = định biên mặc định (dữ liệu cũ giữ nguyên).
        b.HasIndex(x => new { x.BoPhanId, x.CaId, x.LoaiNgay, x.MuaKinhDoanhId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Ca).WithMany().HasForeignKey(x => x.CaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.MuaKinhDoanh).WithMany().HasForeignKey(x => x.MuaKinhDoanhId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LichLamViecConfiguration : IEntityTypeConfiguration<LichLamViec>
{
    public void Configure(EntityTypeBuilder<LichLamViec> b)
    {
        b.ToTable("LichLamViec");
        b.Property(x => x.GhiChu).HasMaxLength(500);
        // Một nhân viên chỉ có một ca mỗi ngày – chặn trùng ca ở mức DB (PRD §5.4).
        b.HasIndex(x => new { x.NhanVienId, x.Ngay }).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => new { x.Ngay, x.BoPhanLamViecId });
        b.HasIndex(x => new { x.KipId, x.Ngay });
        b.Property(x => x.Nguon).HasDefaultValue(NguonLich.PhanTay).HasSentinel(NguonLich.PhanTay); // dữ liệu cũ = phân tay

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Ca).WithMany().HasForeignKey(x => x.CaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Kip).WithMany().HasForeignKey(x => x.KipId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhanLamViec).WithMany().HasForeignKey(x => x.BoPhanLamViecId).OnDelete(DeleteBehavior.Restrict);
    }
}
