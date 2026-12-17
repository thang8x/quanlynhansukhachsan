using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class HoSoThueNamConfiguration : IEntityTypeConfiguration<HoSoThueNam>
{
    public void Configure(EntityTypeBuilder<HoSoThueNam> b)
    {
        b.ToTable("HoSoThueNam", t => t.HasCheckConstraint("CK_HoSoThueNam_Nam", "[Nam] >= 2000"));
        b.Property(x => x.DuongDanTaiLieu).HasMaxLength(500);
        b.HasIndex(x => new { x.NhanVienId, x.Nam }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class QuyetToanThueChiTietConfiguration : IEntityTypeConfiguration<QuyetToanThueChiTiet>
{
    public void Configure(EntityTypeBuilder<QuyetToanThueChiTiet> b)
    {
        b.ToTable("QuyetToanThueChiTiet", t =>
        {
            t.HasCheckConstraint("CK_QuyetToanThueChiTiet_SoThang",
                "[SoThangGiamTruBanThan] >= 0 AND [SoThangGiamTruBanThan] <= 12 AND [SoNPT] >= 0");
            t.HasCheckConstraint("CK_QuyetToanThueChiTiet_SoTien",
                "[TongTNCT] >= 0 AND [TongMienThue] >= 0 AND [TongGiamTruGiaCanh] >= 0 AND [TongBaoHiem] >= 0"
                + " AND [ThuNhapTinhThue] >= 0 AND [ThuePhaiNop] >= 0 AND [ThueDaKhauTru] >= 0");
        });
        b.HasIndex(x => new { x.HoSoKeKhaiId, x.NhanVienId }).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.HoSoKeKhai).WithMany().HasForeignKey(x => x.HoSoKeKhaiId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.XuLyTaiKyLuong).WithMany().HasForeignKey(x => x.XuLyTaiKyLuongId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ChungTuKhauTruThueConfiguration : IEntityTypeConfiguration<ChungTuKhauTruThue>
{
    public void Configure(EntityTypeBuilder<ChungTuKhauTruThue> b)
    {
        b.ToTable("ChungTuKhauTruThue", t =>
        {
            t.HasCheckConstraint("CK_ChungTuKhauTruThue_Ky",
                "[TuThang] >= 1 AND [DenThang] <= 12 AND [DenThang] >= [TuThang] AND [Nam] >= 2000");
            t.HasCheckConstraint("CK_ChungTuKhauTruThue_SoTien", "[TongTNCT] >= 0 AND [SoThueDaKhauTru] >= 0");
        });
        b.Property(x => x.MauSo).HasMaxLength(30);
        b.Property(x => x.KyHieu).HasMaxLength(30);
        b.Property(x => x.SoChungTu).HasMaxLength(30);
        b.HasIndex(x => new { x.KyHieu, x.SoChungTu }).IsUnique()
            .HasFilter("[KyHieu] IS NOT NULL AND [SoChungTu] IS NOT NULL AND [DaXoa] = 0");
        b.HasIndex(x => new { x.NhanVienId, x.Nam });

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}
