using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

/// <summary>Loại nghỉ cấu hình được (module-4/03 §3.1).</summary>
internal sealed class LoaiNghiPhepConfiguration : IEntityTypeConfiguration<LoaiNghiPhep>
{
    public void Configure(EntityTypeBuilder<LoaiNghiPhep> b)
    {
        b.ToTable("LoaiNghiPhep", t =>
        {
            // Chỉ nhóm PhepNam (1) / NghiBu (2) được trừ quỹ; đơn vị Giờ (3) chỉ với quỹ nghỉ bù (2).
            t.HasCheckConstraint("CK_LoaiNghiPhep_QuyTru", "[QuyTru] IS NULL OR [Nhom] IN (1, 2)");
            t.HasCheckConstraint("CK_LoaiNghiPhep_DonViGio", "[DonViToiThieu] <> 3 OR [QuyTru] = 2");
            t.HasCheckConstraint("CK_LoaiNghiPhep_SoNgay",
                "([GioiHanNgay] IS NULL OR [GioiHanNgay] > 0) AND ([NguongCap2Ngay] IS NULL OR [NguongCap2Ngay] > 0)");
        });
        b.Property(x => x.Ma).HasMaxLength(30).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(100).IsRequired();
        b.Property(x => x.GioiHanNgay).HasPrecision(5, 1);
        b.Property(x => x.NguongCap2Ngay).HasPrecision(5, 1);
        b.Property(x => x.DangSuDung).HasDefaultValue(true);
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
        b.HasData(NghiPhepMacDinh.LoaiNghiPhep());
    }
}

/// <summary>Khai báo ngày nghỉ tuần NV Xoay ca (module-4/03 §3.3).</summary>
internal sealed class NgayNghiTuanKhaiBaoConfiguration : IEntityTypeConfiguration<NgayNghiTuanKhaiBao>
{
    public void Configure(EntityTypeBuilder<NgayNghiTuanKhaiBao> b)
    {
        b.ToTable("NgayNghiTuanKhaiBao");
        b.Property(x => x.GhiChu).HasMaxLength(200);
        b.HasIndex(x => new { x.NhanVienId, x.Ngay }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}
