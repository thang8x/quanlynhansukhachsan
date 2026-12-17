using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class HoSoKeKhaiConfiguration : IEntityTypeConfiguration<HoSoKeKhai>
{
    public void Configure(EntityTypeBuilder<HoSoKeKhai> b)
    {
        b.ToTable("HoSoKeKhai", t =>
        {
            t.HasCheckConstraint("CK_HoSoKeKhai_Thang", "[Thang] IS NULL OR ([Thang] >= 1 AND [Thang] <= 12)");
            t.HasCheckConstraint("CK_HoSoKeKhai_Quy", "[Quy] IS NULL OR ([Quy] >= 1 AND [Quy] <= 4)");
            t.HasCheckConstraint("CK_HoSoKeKhai_ThangHoacQuy", "[Thang] IS NULL OR [Quy] IS NULL");
            t.HasCheckConstraint("CK_HoSoKeKhai_Ky", "[DenNgay] >= [TuNgay] AND [Nam] >= 2000");
            t.HasCheckConstraint("CK_HoSoKeKhai_LanBoSung", "[LanBoSung] >= 0");
        });
        b.Property(x => x.MaTiepNhan).HasMaxLength(100);
        b.Property(x => x.KetQua).HasMaxLength(2000);
        b.Property(x => x.DuongDanFileNop).HasMaxLength(500);
        b.Property(x => x.DuongDanFileKetQua).HasMaxLength(500);
        // SQL Server coi NULL bằng nhau trong unique index → kỳ năm (Thang, Quy NULL) cũng là duy nhất.
        b.HasIndex(x => new { x.Loai, x.Nam, x.Thang, x.Quy, x.LanBoSung }).IsUnique().HasFilter(ChuaXoa)
            .HasDatabaseName("UX_HoSoKeKhai_Ky");
    }
}

internal sealed class BienDongBaoHiemConfiguration : IEntityTypeConfiguration<BienDongBaoHiem>
{
    public void Configure(EntityTypeBuilder<BienDongBaoHiem> b)
    {
        b.ToTable("BienDongBaoHiem", t =>
        {
            t.HasCheckConstraint("CK_BienDongBaoHiem_DenThang", "[DenThang] IS NULL OR [DenThang] >= [TuThang]");
            t.HasCheckConstraint("CK_BienDongBaoHiem_Luong",
                "([LuongDongCu] IS NULL OR [LuongDongCu] >= 0) AND ([LuongDongMoi] IS NULL OR [LuongDongMoi] >= 0)");
        });
        b.Property(x => x.ChucDanhMoi).HasMaxLength(200);
        b.Property(x => x.GhiChu).HasMaxLength(1000);
        b.HasIndex(x => new { x.NhanVienId, x.TuThang });
        b.HasIndex(x => new { x.TrangThai, x.TuThang });

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuyetDinh).WithMany().HasForeignKey(x => x.QuyetDinhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HopDong).WithMany().HasForeignKey(x => x.HopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PhuLucHopDong).WithMany().HasForeignKey(x => x.PhuLucHopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DonTu).WithMany().HasForeignKey(x => x.DonTuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HoSoKeKhai).WithMany().HasForeignKey(x => x.HoSoKeKhaiId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class BangDongBaoHiemConfiguration : IEntityTypeConfiguration<BangDongBaoHiem>
{
    public void Configure(EntityTypeBuilder<BangDongBaoHiem> b)
    {
        b.ToTable("BangDongBaoHiem", t => t.HasCheckConstraint("CK_BangDongBaoHiem_Tong",
            "[TongNLD] >= 0 AND [TongDN] >= 0 AND [TongPhaiNop] >= 0 AND ([SoDaNop] IS NULL OR [SoDaNop] >= 0) AND ([SoTheoC12] IS NULL OR [SoTheoC12] >= 0)"));
        b.HasIndex(x => x.KyLuongId).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.KyLuong).WithMany().HasForeignKey(x => x.KyLuongId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class BangDongBaoHiemChiTietConfiguration : IEntityTypeConfiguration<BangDongBaoHiemChiTiet>
{
    public void Configure(EntityTypeBuilder<BangDongBaoHiemChiTiet> b)
    {
        b.ToTable("BangDongBaoHiemChiTiet", t => t.HasCheckConstraint("CK_BangDongBaoHiemChiTiet_SoTien",
            "[LuongDongBH] >= 0 AND [BhxhNLD] >= 0 AND [BhytNLD] >= 0 AND [BhtnNLD] >= 0 AND [DoanPhiNLD] >= 0"
            + " AND [HuuTriDN] >= 0 AND [OmDauThaiSanDN] >= 0 AND [TnldBnnDN] >= 0 AND [BhytDN] >= 0 AND [BhtnDN] >= 0 AND [KpcdDN] >= 0"));
        b.HasIndex(x => new { x.BangDongBaoHiemId, x.NhanVienId }).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.BangDongBaoHiem).WithMany(x => x.ChiTiet).HasForeignKey(x => x.BangDongBaoHiemId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class HoSoHuongCheDoConfiguration : IEntityTypeConfiguration<HoSoHuongCheDo>
{
    public void Configure(EntityTypeBuilder<HoSoHuongCheDo> b)
    {
        b.ToTable("HoSoHuongCheDo", t =>
        {
            t.HasCheckConstraint("CK_HoSoHuongCheDo_ThoiGian", "[DenNgay] >= [TuNgay] AND [SoNgay] >= 0");
            t.HasCheckConstraint("CK_HoSoHuongCheDo_SoTien",
                "([SoTienDeNghi] IS NULL OR [SoTienDeNghi] >= 0) AND ([SoTienDuocDuyet] IS NULL OR [SoTienDuocDuyet] >= 0)");
        });
        b.Property(x => x.SoSeriChungNhan).HasMaxLength(50);
        b.Property(x => x.GhiChu).HasMaxLength(1000);
        b.HasIndex(x => new { x.NhanVienId, x.TuNgay });

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DonTu).WithMany().HasForeignKey(x => x.DonTuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HoSoKeKhai).WithMany().HasForeignKey(x => x.HoSoKeKhaiId).OnDelete(DeleteBehavior.Restrict);
    }
}
