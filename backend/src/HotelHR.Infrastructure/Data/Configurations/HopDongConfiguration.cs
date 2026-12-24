using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class LoaiPhuCapConfiguration : IEntityTypeConfiguration<LoaiPhuCap>
{
    public void Configure(EntityTypeBuilder<LoaiPhuCap> b)
    {
        b.ToTable("LoaiPhuCap", t =>
        {
            t.HasCheckConstraint("CK_LoaiPhuCap_MucMienThue", "[MucMienThue] IS NULL OR [MucMienThue] >= 0");
            // Phụ cấp tỷ lệ phải có cơ sở tính; phụ cấp số tiền thì không.
            t.HasCheckConstraint("CK_LoaiPhuCap_CoSoTinh",
                $"([DonViTinh] = {(int)DonViTinhPhuCap.TyLe} AND [CoSoTinh] IS NOT NULL) OR ([DonViTinh] = {(int)DonViTinhPhuCap.SoTien} AND [CoSoTinh] IS NULL)");
        });
        b.Property(x => x.DonViTinh).HasDefaultValue(DonViTinhPhuCap.SoTien).HasSentinel((DonViTinhPhuCap)0);
        b.Property(x => x.Ma).HasMaxLength(20).IsRequired();
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.Ma).IsUnique().HasFilter(ChuaXoa);
        b.HasData(Seed.CauHinhHopDongMacDinh.LoaiPhuCap()); // FR-PC-03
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
            t.HasCheckConstraint("CK_HopDong_LuongHieuQua", "[LuongHieuQua] >= 0");
            // BR-32: HĐ thử việc phải có lương chính thức dự kiến và tỷ lệ lương thử việc.
            t.HasCheckConstraint("CK_HopDong_ThuViec",
                $"[Loai] <> {(int)LoaiHopDong.ThuViec} OR ([LuongChinhThucDuKien] IS NOT NULL AND [LuongCoBanChinhThuc] IS NOT NULL AND [TyLeLuongThuViec] IS NOT NULL)");
            t.HasCheckConstraint("CK_HopDong_TyLeLuongThuViec",
                "[TyLeLuongThuViec] IS NULL OR ([TyLeLuongThuViec] > 0 AND [TyLeLuongThuViec] <= 100)");
        });
        b.Property(x => x.SoHopDong).HasMaxLength(50).IsRequired();
        b.Property(x => x.LyDoChamDut).HasMaxLength(500);
        b.Property(x => x.GhiChu).HasMaxLength(1000);
        b.Property(x => x.LuongHieuQua).HasDefaultValue(0m);
        b.Property(x => x.TyLeLuongThuViec).HasPrecision(5, 2);
        b.Property(x => x.NhomLaoDong).HasDefaultValue(NhomLaoDong.BO).HasSentinel((NhomLaoDong)0);
        b.Property(x => x.NguonTao).HasDefaultValue(NguonTaoHopDong.ThuCong).HasSentinel((NguonTaoHopDong)0);
        b.Property(x => x.DiaDiemLamViec).HasMaxLength(300);
        b.Property(x => x.ThoiGioLamViec).HasMaxLength(300);
        b.Property(x => x.LyDoTraLai).HasMaxLength(1000);
        b.Property(x => x.LyDoHuy).HasMaxLength(1000);

        b.HasIndex(x => x.SoHopDong).IsUnique().HasFilter(ChuaXoa);
        // PRD §4.4: mỗi nhân viên tại một thời điểm chỉ có một HĐ hiệu lực.
        b.HasIndex(x => x.NhanVienId).IsUnique()
            .HasFilter($"[TrangThai] = {(int)TrangThaiHopDong.HieuLuc} AND [DaXoa] = 0")
            .HasDatabaseName("UX_HopDong_MotHopDongHieuLuc");
        b.HasIndex(x => x.NgayHetHan);
        b.HasIndex(x => new { x.TrangThai, x.NgayHetHan }).HasDatabaseName("IX_HopDong_TrangThai_NgayHetHan");
        b.HasIndex(x => new { x.NhanVienId, x.NgayHieuLuc }).HasDatabaseName("IX_HopDong_NhanVien_NgayHieuLuc");

        b.HasOne(x => x.NhanVien).WithMany(x => x.HopDong).HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanh).WithMany().HasForeignKey(x => x.ChucDanhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HopDongTruoc).WithMany().HasForeignKey(x => x.HopDongTruocId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HoSoTuyenDung).WithMany().HasForeignKey(x => x.HoSoTuyenDungId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuyetDinhChamDut).WithMany().HasForeignKey(x => x.QuyetDinhChamDutId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDuyetId).OnDelete(DeleteBehavior.Restrict);
        // 3C – người ký / lần in được xác nhận ký.
        b.HasOne(x => x.NguoiKyDaiDien).WithMany().HasForeignKey(x => x.NguoiKyDaiDienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LichSuInDaKy).WithMany().HasForeignKey(x => x.LichSuInDaKyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LichSuXuLyHopDongConfiguration : IEntityTypeConfiguration<LichSuXuLyHopDong>
{
    public void Configure(EntityTypeBuilder<LichSuXuLyHopDong> b)
    {
        b.ToTable("LichSuXuLyHopDong", t => t.HasCheckConstraint("CK_LichSuXuLyHopDong_MotDoiTuong",
            "(CASE WHEN [HopDongId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [PhuLucHopDongId] IS NULL THEN 0 ELSE 1 END) = 1"));
        b.Property(x => x.YKien).HasMaxLength(1000);
        b.HasIndex(x => new { x.HopDongId, x.ThoiDiem });
        b.HasIndex(x => new { x.PhuLucHopDongId, x.ThoiDiem });

        b.HasOne(x => x.HopDong).WithMany().HasForeignKey(x => x.HopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PhuLucHopDong).WithMany().HasForeignKey(x => x.PhuLucHopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiThucHienId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PhuLucHopDongConfiguration : IEntityTypeConfiguration<PhuLucHopDong>
{
    public void Configure(EntityTypeBuilder<PhuLucHopDong> b)
    {
        b.ToTable("PhuLucHopDong", t => t.HasCheckConstraint("CK_PhuLucHopDong_Luong",
            "([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0)"
            + " AND ([LuongHieuQuaMoi] IS NULL OR [LuongHieuQuaMoi] >= 0)"));
        b.Property(x => x.SoPhuLuc).HasMaxLength(50).IsRequired();
        b.Property(x => x.NoiDung).HasMaxLength(4000);
        b.Property(x => x.TrangThai).HasDefaultValue(TrangThaiHopDong.Nhap).HasSentinel((TrangThaiHopDong)0);
        b.Property(x => x.NguonTao).HasDefaultValue(NguonTaoHopDong.ThuCong).HasSentinel((NguonTaoHopDong)0);
        b.Property(x => x.LyDoTraLai).HasMaxLength(1000);
        b.Property(x => x.LyDoHuy).HasMaxLength(1000);
        b.HasIndex(x => x.SoPhuLuc).IsUnique().HasFilter(ChuaXoa);
        // FR-PL-06: một HĐ không có hai phụ lục (chưa hủy) cùng ngày hiệu lực.
        b.HasIndex(x => new { x.HopDongId, x.NgayHieuLuc }).IsUnique()
            .HasFilter($"[TrangThai] <> {(int)TrangThaiHopDong.DaHuy} AND [DaXoa] = 0")
            .HasDatabaseName("UX_PhuLuc_HopDong_NgayHieuLuc");
        // Số thứ tự không tái dùng (kể cả phụ lục hủy / xóa mềm) – chặn hai phụ lục lập đồng thời.
        b.HasIndex(x => new { x.HopDongId, x.SoThuTu }).IsUnique().HasDatabaseName("UX_PhuLuc_HopDong_SoThuTu");

        b.HasOne(x => x.HopDong).WithMany(x => x.PhuLuc).HasForeignKey(x => x.HopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanhMoi).WithMany().HasForeignKey(x => x.ChucDanhMoiId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuyetDinh).WithMany().HasForeignKey(x => x.QuyetDinhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDuyetId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NguoiKyDaiDien).WithMany().HasForeignKey(x => x.NguoiKyDaiDienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LichSuInDaKy).WithMany().HasForeignKey(x => x.LichSuInDaKyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class HopDongPhuCapConfiguration : IEntityTypeConfiguration<HopDongPhuCap>
{
    public void Configure(EntityTypeBuilder<HopDongPhuCap> b)
    {
        b.ToTable("HopDongPhuCap", t =>
        {
            t.HasCheckConstraint("CK_HopDongPhuCap_SoTien", "[SoTien] IS NULL OR [SoTien] >= 0");
            t.HasCheckConstraint("CK_HopDongPhuCap_TyLe", "[TyLe] IS NULL OR [TyLe] >= 0");
            // Đúng một trong hai: số tiền hoặc tỷ lệ (theo đơn vị tính của loại phụ cấp).
            t.HasCheckConstraint("CK_HopDongPhuCap_MotGiaTri",
                "([SoTien] IS NULL AND [TyLe] IS NOT NULL) OR ([SoTien] IS NOT NULL AND [TyLe] IS NULL)");
        });
        b.Property(x => x.TyLe).HasPrecision(9, 2);
        b.HasIndex(x => new { x.HopDongId, x.LoaiPhuCapId, x.NgayHieuLuc }).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.HopDong).WithMany(x => x.PhuCap).HasForeignKey(x => x.HopDongId).OnDelete(DeleteBehavior.Cascade);
        // Restrict: tránh 2 đường cascade HopDong → PhuLuc → HopDongPhuCap.
        b.HasOne(x => x.PhuLucHopDong).WithMany().HasForeignKey(x => x.PhuLucHopDongId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LoaiPhuCap).WithMany().HasForeignKey(x => x.LoaiPhuCapId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PhuLucPhuCapDeXuatConfiguration : IEntityTypeConfiguration<PhuLucPhuCapDeXuat>
{
    public void Configure(EntityTypeBuilder<PhuLucPhuCapDeXuat> b)
    {
        b.ToTable("PhuLucPhuCapDeXuat", t =>
        {
            t.HasCheckConstraint("CK_PhuLucPhuCapDeXuat_GiaTri",
                "([SoTienMoi] IS NULL OR [SoTienMoi] >= 0) AND ([TyLeMoi] IS NULL OR [TyLeMoi] >= 0)");
            t.HasCheckConstraint("CK_PhuLucPhuCapDeXuat_MotGiaTri",
                "([SoTienMoi] IS NULL AND [TyLeMoi] IS NOT NULL) OR ([SoTienMoi] IS NOT NULL AND [TyLeMoi] IS NULL)");
        });
        b.Property(x => x.TyLeMoi).HasPrecision(9, 4);
        b.HasIndex(x => new { x.PhuLucHopDongId, x.LoaiPhuCapId }).IsUnique().HasFilter(ChuaXoa);

        b.HasOne(x => x.PhuLucHopDong).WithMany(x => x.PhuCapDeXuat).HasForeignKey(x => x.PhuLucHopDongId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.LoaiPhuCap).WithMany().HasForeignKey(x => x.LoaiPhuCapId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LuongApDungViewConfiguration : IEntityTypeConfiguration<LuongApDungView>
{
    public void Configure(EntityTypeBuilder<LuongApDungView> b) => b.HasNoKey().ToView(DinhNghiaView.LuongApDung);
}
