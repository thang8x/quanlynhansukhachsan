using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class NhanVienConfiguration : IEntityTypeConfiguration<NhanVien>
{
    public void Configure(EntityTypeBuilder<NhanVien> b)
    {
        b.ToTable("NhanVien", t =>
        {
            t.HasCheckConstraint("CK_NhanVien_NgayNghiViec", "[NgayNghiViec] IS NULL OR [NgayNghiViec] >= [NgayVaoLam]");
            t.HasCheckConstraint("CK_NhanVien_SoNgayPhepNamRieng",
                "[SoNgayPhepNamRieng] IS NULL OR [SoNgayPhepNamRieng] BETWEEN 12 AND 16");
        });

        b.Property(x => x.MaNhanVien).HasMaxLength(10).IsRequired();
        b.Property(x => x.HoTen).HasMaxLength(200).IsRequired();
        b.Property(x => x.AnhDaiDien).HasMaxLength(500);
        b.Property(x => x.SoCCCD).HasMaxLength(12);
        b.Property(x => x.NoiCapCCCD).HasMaxLength(200);
        b.Property(x => x.MaSoThue).HasMaxLength(14);
        b.Property(x => x.MaSoBHXH).HasMaxLength(20);
        b.Property(x => x.NoiKCBMa).HasMaxLength(10);
        b.Property(x => x.NoiKCBTen).HasMaxLength(200);
        b.Property(x => x.SoDienThoai).HasMaxLength(15);
        b.Property(x => x.Email).HasMaxLength(256);
        b.Property(x => x.DiaChiThuongTru).HasMaxLength(500);
        b.Property(x => x.DiaChiTamTru).HasMaxLength(500);
        b.Property(x => x.LienHeKhanCapTen).HasMaxLength(200);
        b.Property(x => x.LienHeKhanCapSdt).HasMaxLength(15);
        b.Property(x => x.ChiNhanhNganHang).HasMaxLength(200);
        b.Property(x => x.SoTaiKhoan).HasMaxLength(30);
        b.Property(x => x.ChuTaiKhoan).HasMaxLength(200);
        b.Property(x => x.QueQuan).HasMaxLength(500);
        b.Property(x => x.TenKhongDau).HasMaxLength(200).IsRequired().HasDefaultValue(string.Empty);
        b.Property(x => x.NoiSinhChiTiet).HasMaxLength(200);
        b.Property(x => x.GhiChuNghiViec).HasMaxLength(500);

        // PRD §3.4: Mã NV, CCCD, MST là duy nhất.
        b.HasIndex(x => x.MaNhanVien).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => x.SoCCCD).IsUnique().HasFilter(KhacNullChuaXoa(nameof(NhanVien.SoCCCD)));
        b.HasIndex(x => x.MaSoThue).IsUnique().HasFilter(KhacNullChuaXoa(nameof(NhanVien.MaSoThue)));
        b.HasIndex(x => x.MaSoBHXH).IsUnique().HasFilter(KhacNullChuaXoa(nameof(NhanVien.MaSoBHXH)));
        b.HasIndex(x => new { x.BoPhanId, x.TrangThai });
        b.HasIndex(x => x.TenKhongDau);

        b.HasOne(x => x.BoPhan).WithMany(x => x.NhanVien).HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanh).WithMany().HasForeignKey(x => x.ChucDanhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CapBac).WithMany().HasForeignKey(x => x.CapBacId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuanLyTrucTiep).WithMany().HasForeignKey(x => x.QuanLyTrucTiepId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Kip).WithMany(x => x.NhanVien).HasForeignKey(x => x.KipId).OnDelete(DeleteBehavior.Restrict);

        // Danh mục dùng chung – service kiểm tra đúng loại danh mục.
        b.HasOne(x => x.DanToc).WithMany().HasForeignKey(x => x.DanTocId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TonGiao).WithMany().HasForeignKey(x => x.TonGiaoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuocTich).WithMany().HasForeignKey(x => x.QuocTichId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TrinhDoHocVan).WithMany().HasForeignKey(x => x.TrinhDoHocVanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NganHang).WithMany().HasForeignKey(x => x.NganHangId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NoiSinhTinhThanh).WithMany().HasForeignKey(x => x.NoiSinhTinhThanhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QueQuanTinhThanh).WithMany().HasForeignKey(x => x.QueQuanTinhThanhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LyDoNghiViec).WithMany().HasForeignKey(x => x.LyDoNghiViecId).OnDelete(DeleteBehavior.Restrict);
        // FK vòng với HoSoTuyenDung.NhanVienId (module-2/03 §2) – cả hai chiều Restrict, khai báo riêng để EF không ghép 1-1.
        b.HasOne(x => x.HoSoTuyenDung).WithMany().HasForeignKey(x => x.HoSoTuyenDungId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class NguoiPhuThuocConfiguration : IEntityTypeConfiguration<NguoiPhuThuoc>
{
    public void Configure(EntityTypeBuilder<NguoiPhuThuoc> b)
    {
        b.ToTable("NguoiPhuThuoc", t => t.HasCheckConstraint("CK_NguoiPhuThuoc_ThoiGianGiamTru",
            "[GiamTruDenNgay] IS NULL OR [GiamTruDenNgay] >= [GiamTruTuNgay]"));
        b.Property(x => x.HoTen).HasMaxLength(200).IsRequired();
        b.Property(x => x.MaSoThue).HasMaxLength(14);
        b.Property(x => x.SoCCCD).HasMaxLength(12);
        b.HasOne(x => x.NhanVien).WithMany(x => x.NguoiPhuThuoc).HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.QuanHe).WithMany().HasForeignKey(x => x.QuanHeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HoSoKeKhai).WithMany().HasForeignKey(x => x.HoSoKeKhaiId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ChungChiConfiguration : IEntityTypeConfiguration<ChungChi>
{
    public void Configure(EntityTypeBuilder<ChungChi> b)
    {
        b.ToTable("ChungChi", t => t.HasCheckConstraint("CK_ChungChi_NgayHetHan",
            "[NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayCap]"));
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.Property(x => x.SoHieu).HasMaxLength(50);
        b.Property(x => x.NoiCap).HasMaxLength(200);
        b.HasIndex(x => x.NgayHetHan);
        b.HasOne(x => x.NhanVien).WithMany(x => x.ChungChi).HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TaiLieuConfiguration : IEntityTypeConfiguration<TaiLieu>
{
    public void Configure(EntityTypeBuilder<TaiLieu> b)
    {
        b.ToTable("TaiLieu", t => t.HasCheckConstraint("CK_TaiLieu_KichThuoc", "[KichThuoc] >= 0"));
        b.Property(x => x.TenFile).HasMaxLength(255).IsRequired();
        b.Property(x => x.DuongDan).HasMaxLength(500).IsRequired();
        b.Property(x => x.KieuNoiDung).HasMaxLength(100);
        b.Property(x => x.MoTa).HasMaxLength(500);
        b.HasOne(x => x.NhanVien).WithMany(x => x.TaiLieu).HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class LichSuCongTacConfiguration : IEntityTypeConfiguration<LichSuCongTac>
{
    public void Configure(EntityTypeBuilder<LichSuCongTac> b)
    {
        b.ToTable("LichSuCongTac");
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => new { x.NhanVienId, x.NgayHieuLuc });

        b.HasOne(x => x.NhanVien).WithMany(x => x.LichSuCongTac).HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhanCu).WithMany().HasForeignKey(x => x.BoPhanCuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhanMoi).WithMany().HasForeignKey(x => x.BoPhanMoiId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanhCu).WithMany().HasForeignKey(x => x.ChucDanhCuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanhMoi).WithMany().HasForeignKey(x => x.ChucDanhMoiId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CapBacCu).WithMany().HasForeignKey(x => x.CapBacCuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CapBacMoi).WithMany().HasForeignKey(x => x.CapBacMoiId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuyetDinh).WithMany().HasForeignKey(x => x.QuyetDinhId).OnDelete(DeleteBehavior.Restrict);
    }
}
