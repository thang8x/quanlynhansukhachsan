using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data.Seed;
using HotelHR.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class ChucVuConfiguration : IEntityTypeConfiguration<ChucVu>
{
    public void Configure(EntityTypeBuilder<ChucVu> b)
    {
        b.ToTable("ChucVu", t =>
        {
            t.HasCheckConstraint("CK_ChucVu_CapQuanLy", "[CapQuanLy] >= 1");
            t.HasCheckConstraint("CK_ChucVu_MucPhuCap", "[MucPhuCapMacDinh] IS NULL OR [MucPhuCapMacDinh] >= 0");
        });
        b.Property(x => x.Ma).HasMaxLength(30).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.LoaiPhuCap).WithMany().HasForeignKey(x => x.LoaiPhuCapId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<VaiTro>().WithMany().HasForeignKey(x => x.VaiTroGoiYId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(ChucVuMacDinh.TatCa());
    }
}

internal sealed class QuyetDinhNhanSuConfiguration : IEntityTypeConfiguration<QuyetDinhNhanSu>
{
    public void Configure(EntityTypeBuilder<QuyetDinhNhanSu> b)
    {
        b.ToTable("QuyetDinhNhanSu", t =>
        {
            t.HasCheckConstraint("CK_QuyetDinhNhanSu_NgayHetHieuLuc", "[NgayHetHieuLuc] IS NULL OR [NgayHetHieuLuc] >= [NgayHieuLuc]");
            t.HasCheckConstraint("CK_QuyetDinhNhanSu_Luong",
                "([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0)");
            t.HasCheckConstraint("CK_QuyetDinhNhanSu_SoTien", "[SoTien] IS NULL OR [SoTien] >= 0");
            // Đã ký / đã áp dụng phải có số QĐ và ngày ký (BR-14).
            t.HasCheckConstraint("CK_QuyetDinhNhanSu_DaKyCoSo",
                "[TrangThai] NOT IN (2, 3) OR ([SoQuyetDinh] IS NOT NULL AND [NgayKy] IS NOT NULL)");
        });
        b.Property(x => x.SoQuyetDinh).HasMaxLength(50);
        b.Property(x => x.NguoiKy).HasMaxLength(200);
        b.Property(x => x.ChucVuNguoiKy).HasMaxLength(200);
        b.Property(x => x.NoiDung).HasMaxLength(4000);
        b.Property(x => x.DuongDanBanScan).HasMaxLength(500);
        b.Property(x => x.TenFileBanScan).HasMaxLength(255);
        b.Property(x => x.LyDoHuy).HasMaxLength(1000);
        b.Property(x => x.LoiApDung).HasMaxLength(1000);

        b.HasIndex(x => x.SoQuyetDinh).IsUnique().HasFilter("[SoQuyetDinh] IS NOT NULL AND " + ChuaXoa);
        b.HasIndex(x => new { x.NhanVienId, x.NgayHieuLuc });
        b.HasIndex(x => new { x.TrangThai, x.NgayHieuLuc });

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhanMoi).WithMany().HasForeignKey(x => x.BoPhanMoiId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanhMoi).WithMany().HasForeignKey(x => x.ChucDanhMoiId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CapBacMoi).WithMany().HasForeignKey(x => x.CapBacMoiId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucVu).WithMany().HasForeignKey(x => x.ChucVuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LyDoNghiViec).WithMany().HasForeignKey(x => x.LyDoNghiViecId).OnDelete(DeleteBehavior.Restrict);
        // Quan hệ vòng với PhuLucHopDong.QuyetDinhId – cả hai chiều Restrict, khai báo riêng để EF không ghép 1-1.
        b.HasOne(x => x.PhuLucHopDong).WithMany().HasForeignKey(x => x.PhuLucHopDongId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class QuyetDinhPhuCapConfiguration : IEntityTypeConfiguration<QuyetDinhPhuCap>
{
    public void Configure(EntityTypeBuilder<QuyetDinhPhuCap> b)
    {
        b.ToTable("QuyetDinhPhuCap", t =>
        {
            t.HasCheckConstraint("CK_QuyetDinhPhuCap_SoTien", "([SoTienMoi] IS NULL OR [SoTienMoi] >= 0) AND ([TyLeMoi] IS NULL OR [TyLeMoi] >= 0)");
            t.HasCheckConstraint("CK_QuyetDinhPhuCap_MotGiaTri",
                "([SoTienMoi] IS NULL AND [TyLeMoi] IS NOT NULL) OR ([SoTienMoi] IS NOT NULL AND [TyLeMoi] IS NULL)");
        });
        b.Property(x => x.TyLeMoi).HasPrecision(9, 4);
        b.HasIndex(x => new { x.QuyetDinhId, x.LoaiPhuCapId }).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.QuyetDinh).WithMany(x => x.PhuCap).HasForeignKey(x => x.QuyetDinhId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.LoaiPhuCap).WithMany().HasForeignKey(x => x.LoaiPhuCapId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class BoNhiemChucVuConfiguration : IEntityTypeConfiguration<BoNhiemChucVu>
{
    public void Configure(EntityTypeBuilder<BoNhiemChucVu> b)
    {
        b.ToTable("BoNhiemChucVu", t => t.HasCheckConstraint("CK_BoNhiemChucVu_NhiemKy", "[DenNgay] IS NULL OR [DenNgay] >= [TuNgay]"));
        b.HasIndex(x => new { x.BoPhanId, x.ChucVuId, x.TuNgay });
        // PRD §3.6: mỗi NV tối đa một chức vụ chính đang mở (chồng lấn có thời hạn do service kiểm tra).
        b.HasIndex(x => x.NhanVienId).IsUnique()
            .HasFilter("[DenNgay] IS NULL AND [LaKiemNhiem] = 0 AND [DaXoa] = 0")
            .HasDatabaseName("UX_BoNhiemChucVu_MotChucVuChinhDangMo");

        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucVu).WithMany().HasForeignKey(x => x.ChucVuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuyetDinhBoNhiem).WithMany().HasForeignKey(x => x.QuyetDinhBoNhiemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuyetDinhMienNhiem).WithMany().HasForeignKey(x => x.QuyetDinhMienNhiemId).OnDelete(DeleteBehavior.Restrict);
    }
}
