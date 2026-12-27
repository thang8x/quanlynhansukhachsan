using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

/// <summary>Bảng đợt 5F – mùa kinh doanh, kế hoạch công suất, định mức năng suất, nhật ký áp dụng (M5-AN-05 §6).</summary>
internal sealed class MuaKinhDoanhConfiguration : IEntityTypeConfiguration<MuaKinhDoanh>
{
    public void Configure(EntityTypeBuilder<MuaKinhDoanh> b)
    {
        // Mùa lặp hằng năm được phép vắt qua năm (DenNgay < TuNgay theo ngày / tháng) – chỉ chặn mùa riêng năm đảo ngược.
        b.ToTable("MuaKinhDoanh", t => t.HasCheckConstraint("CK_MuaKinhDoanh_Khoang", "[LapHangNam] = 1 OR [TuNgay] <= [DenNgay]"));
        b.Property(x => x.Ma).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(100).IsRequired();
        b.Property(x => x.MauHienThi).HasMaxLength(7);
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
    }
}

internal sealed class KeHoachCongSuatConfiguration : IEntityTypeConfiguration<KeHoachCongSuat>
{
    public void Configure(EntityTypeBuilder<KeHoachCongSuat> b)
    {
        b.ToTable("KeHoachCongSuat", t => t.HasCheckConstraint("CK_KeHoachCongSuat_SoKhongAm",
            "[SoPhongBan] >= 0 AND ([SoPhongTra] IS NULL OR [SoPhongTra] >= 0) AND ([SoKhach] IS NULL OR [SoKhach] >= 0)"
            + " AND ([SoSuatAn] IS NULL OR [SoSuatAn] >= 0)"));
        b.Property(x => x.Nguon).HasDefaultValue(NguonKeHoachCongSuat.NhapTay).HasSentinel(NguonKeHoachCongSuat.NhapTay);
        b.HasIndex(x => new { x.Ngay, x.LaThucTe }).IsUnique().HasFilter(ChuaXoa);
    }
}

internal sealed class DinhMucNangSuatConfiguration : IEntityTypeConfiguration<DinhMucNangSuat>
{
    public void Configure(EntityTypeBuilder<DinhMucNangSuat> b)
    {
        b.ToTable("DinhMucNangSuat", t => t.HasCheckConstraint("CK_DinhMucNangSuat_NangSuat", "[NangSuatMoiNguoiCa] > 0"));
        b.Property(x => x.NangSuatMoiNguoiCa).HasPrecision(9, 2);
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => new { x.BoPhanId, x.HieuLucTu }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class DinhMucNangSuatCaConfiguration : IEntityTypeConfiguration<DinhMucNangSuatCa>
{
    public void Configure(EntityTypeBuilder<DinhMucNangSuatCa> b)
    {
        b.ToTable("DinhMucNangSuatCa", t => t.HasCheckConstraint("CK_DinhMucNangSuatCa_GiaTri",
            "[TyLePhanBo] >= 0 AND [TyLePhanBo] <= 100 AND [SanToiThieu] >= 0"));
        b.Property(x => x.TyLePhanBo).HasPrecision(5, 2);
        b.HasIndex(x => new { x.DinhMucNangSuatId, x.CaId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.DinhMucNangSuat).WithMany(x => x.Ca).HasForeignKey(x => x.DinhMucNangSuatId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Ca).WithMany().HasForeignKey(x => x.CaId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LichSuApDungDinhBienConfiguration : IEntityTypeConfiguration<LichSuApDungDinhBien>
{
    public void Configure(EntityTypeBuilder<LichSuApDungDinhBien> b)
    {
        b.ToTable("LichSuApDungDinhBien");
        b.Property(x => x.NguoiApDungId).HasMaxLength(450).IsRequired();
        b.HasIndex(x => new { x.BoPhanId, x.ThoiDiem });
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.MuaKinhDoanh).WithMany().HasForeignKey(x => x.MuaKinhDoanhId).OnDelete(DeleteBehavior.Restrict);
    }
}
