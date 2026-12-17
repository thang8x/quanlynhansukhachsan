using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelHR.Infrastructure.Data.Configurations;

/// <summary>DonTu ánh xạ TPH: một bảng cho 4 loại đơn, cột phân biệt <c>Loai</c>.</summary>
internal sealed class DonTuConfiguration : IEntityTypeConfiguration<DonTu>
{
    public void Configure(EntityTypeBuilder<DonTu> b)
    {
        b.ToTable("DonTu", t =>
        {
            // Cột của lớp con nullable trong TPH ⇒ CHECK phải chấp nhận NULL.
            t.HasCheckConstraint("CK_DonTu_KhoangNgayNghi", "[DenNgay] IS NULL OR [DenNgay] >= [TuNgay]");
            t.HasCheckConstraint("CK_DonTu_ThoiGianOT", "[ThoiDiemKetThuc] IS NULL OR [ThoiDiemKetThuc] > [ThoiDiemBatDau]");
            t.HasCheckConstraint("CK_DonTu_SoLuong",
                "([SoNgay] IS NULL OR [SoNgay] >= 0) AND ([SoGio] IS NULL OR [SoGio] >= 0) AND ([SoGioDem] IS NULL OR [SoGioDem] >= 0)");
        });
        b.HasDiscriminator(x => x.Loai)
            .HasValue<DonNghiPhep>(LoaiDon.NghiPhep)
            .HasValue<PhieuOT>(LoaiDon.DangKyOT)
            .HasValue<DonDoiCa>(LoaiDon.DoiCa)
            .HasValue<DonGiaiTrinhChamCong>(LoaiDon.GiaiTrinhChamCong);

        b.Property(x => x.LyDo).HasMaxLength(1000);
        b.HasIndex(x => new { x.TrangThai, x.Loai });
        b.HasIndex(x => new { x.NhanVienId, x.NgayGui });

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class DonNghiPhepConfiguration : IEntityTypeConfiguration<DonNghiPhep>
{
    public void Configure(EntityTypeBuilder<DonNghiPhep> b)
    {
        b.Property(x => x.SoGio).HasColumnName("SoGio");
    }
}

internal sealed class PhieuOTConfiguration : IEntityTypeConfiguration<PhieuOT>
{
    public void Configure(EntityTypeBuilder<PhieuOT> b)
    {
        b.Property(x => x.SoGio).HasColumnName("SoGio");
        b.HasIndex(x => new { x.NhanVienId, x.NgayOT });
    }
}

internal sealed class DonDoiCaConfiguration : IEntityTypeConfiguration<DonDoiCa>
{
    public void Configure(EntityTypeBuilder<DonDoiCa> b)
    {
        b.HasOne(x => x.LichLamViec).WithMany().HasForeignKey(x => x.LichLamViecId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NhanVienNhan).WithMany().HasForeignKey(x => x.NhanVienNhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LichLamViecDoi).WithMany().HasForeignKey(x => x.LichLamViecDoiId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class DonGiaiTrinhChamCongConfiguration : IEntityTypeConfiguration<DonGiaiTrinhChamCong>
{
    public void Configure(EntityTypeBuilder<DonGiaiTrinhChamCong> b)
    {
        b.HasOne(x => x.NgayCong).WithMany().HasForeignKey(x => x.NgayCongId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LichSuDuyetConfiguration : IEntityTypeConfiguration<LichSuDuyet>
{
    public void Configure(EntityTypeBuilder<LichSuDuyet> b)
    {
        b.ToTable("LichSuDuyet");
        b.Property(x => x.GhiChu).HasMaxLength(1000);
        b.HasIndex(x => new { x.DonTuId, x.ThoiDiem });
        b.HasOne(x => x.DonTu).WithMany(x => x.LichSuDuyet).HasForeignKey(x => x.DonTuId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiThucHienId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SoDuNghiConfiguration : IEntityTypeConfiguration<SoDuNghi>
{
    public void Configure(EntityTypeBuilder<SoDuNghi> b)
    {
        b.ToTable("SoDuNghi", t => t.HasCheckConstraint("CK_SoDuNghi_NgayHetHan",
            "[NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayHieuLuc]"));
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => new { x.NhanVienId, x.LoaiQuy, x.NgayHieuLuc });

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DonTu).WithMany().HasForeignKey(x => x.DonTuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ButToanGoc).WithMany().HasForeignKey(x => x.ButToanGocId).OnDelete(DeleteBehavior.Restrict);
    }
}
