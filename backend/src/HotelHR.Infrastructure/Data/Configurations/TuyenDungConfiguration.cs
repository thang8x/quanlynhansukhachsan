using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static HotelHR.Infrastructure.Data.Configurations.CauHinhChung;

namespace HotelHR.Infrastructure.Data.Configurations;

// Tuyển dụng (module-2/03 §3.3). CHECK theo giá trị enum phải khớp enum – có test đối chiếu.

internal sealed class PhieuNhuCauTuyenDungConfiguration : IEntityTypeConfiguration<PhieuNhuCauTuyenDung>
{
    public void Configure(EntityTypeBuilder<PhieuNhuCauTuyenDung> b)
    {
        b.ToTable("PhieuNhuCauTuyenDung", t =>
        {
            t.HasCheckConstraint("CK_PhieuNhuCauTuyenDung_SoLuong", "[SoLuong] BETWEEN 1 AND 50");
            t.HasCheckConstraint("CK_PhieuNhuCauTuyenDung_SoDaTiepNhan", "[SoDaTiepNhan] BETWEEN 0 AND [SoLuong]");
            t.HasCheckConstraint("CK_PhieuNhuCauTuyenDung_Luong",
                "[LuongDuKienTu] IS NULL OR [LuongDuKienDen] IS NULL OR [LuongDuKienTu] <= [LuongDuKienDen]");
            t.HasCheckConstraint("CK_PhieuNhuCauTuyenDung_ThoiVu",
                "[ThoiVuTuNgay] IS NULL OR [ThoiVuDenNgay] IS NULL OR [ThoiVuDenNgay] >= [ThoiVuTuNgay]");
            t.HasCheckConstraint("CK_PhieuNhuCauTuyenDung_NgayCanCo", "[NgayCanCo] >= [NgayLap]");
        });
        b.Property(x => x.SoPhieu).HasMaxLength(20).IsUnicode(false).IsRequired();
        b.Property(x => x.MoTaCongViec).HasMaxLength(4000).IsRequired();
        b.Property(x => x.YeuCauKinhNghiem).HasMaxLength(500);
        b.Property(x => x.YeuCauNgoaiNgu).HasMaxLength(500);
        b.Property(x => x.YeuCauChungChi).HasMaxLength(500);

        b.HasIndex(x => x.SoPhieu).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => new { x.TrangThai, x.BoPhanId });
        b.HasIndex(x => new { x.BoPhanId, x.NgayLap });

        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDeXuatId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDuyetId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanh).WithMany().HasForeignKey(x => x.ChucDanhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CapBac).WithMany().HasForeignKey(x => x.CapBacId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NhanVienThayThe).WithMany().HasForeignKey(x => x.NhanVienThayTheId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TrinhDoToiThieu).WithMany().HasForeignKey(x => x.TrinhDoToiThieuId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class HoSoTuyenDungConfiguration : IEntityTypeConfiguration<HoSoTuyenDung>
{
    public void Configure(EntityTypeBuilder<HoSoTuyenDung> b)
    {
        b.ToTable("HoSoTuyenDung", t =>
        {
            t.HasCheckConstraint("CK_HoSoTuyenDung_DongYXuLyDuLieu", "[DongYXuLyDuLieu] = 1");
            // Lý do chỉ khi KhongTuyen (7); đã tiếp nhận (6) phải có NV.
            t.HasCheckConstraint("CK_HoSoTuyenDung_LyDoKhongTuyen", "[TrangThai] = 7 OR [LyDoKhongTuyenId] IS NULL");
            t.HasCheckConstraint("CK_HoSoTuyenDung_DaTiepNhanCoNhanVien", "[TrangThai] <> 6 OR [NhanVienId] IS NOT NULL");
            t.HasCheckConstraint("CK_HoSoTuyenDung_LuongMongMuon", "[LuongMongMuon] IS NULL OR [LuongMongMuon] >= 0");
        });
        b.Property(x => x.MaHoSo).HasMaxLength(10).IsUnicode(false).IsRequired();
        b.Property(x => x.HoTen).HasMaxLength(200).IsRequired();
        b.Property(x => x.TenKhongDau).HasMaxLength(200).IsRequired().HasDefaultValue(string.Empty);
        b.Property(x => x.NoiSinhChiTiet).HasMaxLength(200);
        b.Property(x => x.QueQuanChiTiet).HasMaxLength(500);
        b.Property(x => x.SoDienThoai).HasMaxLength(15).IsUnicode(false);
        b.Property(x => x.Email).HasMaxLength(256);
        b.Property(x => x.DiaChiLienHe).HasMaxLength(500);
        b.Property(x => x.ChuyenNganh).HasMaxLength(200);
        b.Property(x => x.KinhNghiem).HasMaxLength(2000);
        b.Property(x => x.NgoaiNgu).HasMaxLength(500);
        b.Property(x => x.SoCCCD).HasMaxLength(12);
        b.Property(x => x.NoiCapCCCD).HasMaxLength(200);
        b.Property(x => x.DiaChiThuongTru).HasMaxLength(500);
        b.Property(x => x.DiaChiTamTru).HasMaxLength(500);
        b.Property(x => x.MaSoThue).HasMaxLength(14);
        b.Property(x => x.MaSoBHXH).HasMaxLength(20);
        b.Property(x => x.ChiNhanhNganHang).HasMaxLength(200);
        b.Property(x => x.SoTaiKhoan).HasMaxLength(30);
        b.Property(x => x.ChuTaiKhoan).HasMaxLength(200);
        b.Property(x => x.LienHeKhanCapTen).HasMaxLength(200);
        b.Property(x => x.LienHeKhanCapSdt).HasMaxLength(15);
        b.Property(x => x.AnhDaiDien).HasMaxLength(500);
        b.Property(x => x.GhiChuKetQua).HasMaxLength(1000);

        b.HasIndex(x => x.MaHoSo).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => new { x.PhieuNhuCauTuyenDungId, x.TrangThai });
        // Không unique – phục vụ kiểm tra trùng mức cảnh báo (BR-22).
        b.HasIndex(x => x.SoCCCD);
        b.HasIndex(x => x.SoDienThoai);
        b.HasIndex(x => x.Email);
        b.HasIndex(x => new { x.TrangThai, x.DaAnDanh, x.NgayKetThuc }); // job ẩn danh
        b.HasIndex(x => x.TenKhongDau);

        b.HasOne(x => x.PhieuNhuCauTuyenDung).WithMany(x => x.HoSo).HasForeignKey(x => x.PhieuNhuCauTuyenDungId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HoSoGoc).WithMany().HasForeignKey(x => x.HoSoGocId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NguoiGioiThieu).WithMany().HasForeignKey(x => x.NguoiGioiThieuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NhanVienCu).WithMany().HasForeignKey(x => x.NhanVienCuId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuyetDinhTiepNhan).WithMany().HasForeignKey(x => x.QuyetDinhTiepNhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NoiSinhTinhThanh).WithMany().HasForeignKey(x => x.NoiSinhTinhThanhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QueQuanTinhThanh).WithMany().HasForeignKey(x => x.QueQuanTinhThanhId).OnDelete(DeleteBehavior.Restrict);
        // Danh mục dùng chung – service kiểm tra đúng loại.
        b.HasOne(x => x.NguonUngTuyen).WithMany().HasForeignKey(x => x.NguonUngTuyenId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LyDoKhongTuyen).WithMany().HasForeignKey(x => x.LyDoKhongTuyenId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.QuocTich).WithMany().HasForeignKey(x => x.QuocTichId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TrinhDoHocVan).WithMany().HasForeignKey(x => x.TrinhDoHocVanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DanToc).WithMany().HasForeignKey(x => x.DanTocId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TonGiao).WithMany().HasForeignKey(x => x.TonGiaoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NganHang).WithMany().HasForeignKey(x => x.NganHangId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class HoSoTuyenDungChungChiConfiguration : IEntityTypeConfiguration<HoSoTuyenDungChungChi>
{
    public void Configure(EntityTypeBuilder<HoSoTuyenDungChungChi> b)
    {
        b.ToTable("HoSoTuyenDungChungChi", t => t.HasCheckConstraint("CK_HoSoTuyenDungChungChi_NgayHetHan",
            "[NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayCap]"));
        b.Property(x => x.Ten).HasMaxLength(200).IsRequired();
        b.Property(x => x.SoHieu).HasMaxLength(100);
        b.Property(x => x.NoiCap).HasMaxLength(200);
        b.HasOne(x => x.HoSoTuyenDung).WithMany(x => x.ChungChi).HasForeignKey(x => x.HoSoTuyenDungId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class HoSoTuyenDungTepConfiguration : IEntityTypeConfiguration<HoSoTuyenDungTep>
{
    public void Configure(EntityTypeBuilder<HoSoTuyenDungTep> b)
    {
        b.ToTable("HoSoTuyenDungTep", t => t.HasCheckConstraint("CK_HoSoTuyenDungTep_KichThuoc", "[KichThuoc] >= 0"));
        b.Property(x => x.TenFile).HasMaxLength(255).IsRequired();
        b.Property(x => x.DuongDan).HasMaxLength(500).IsRequired();
        b.Property(x => x.KieuNoiDung).HasMaxLength(100);
        b.HasIndex(x => x.DuongDan);
        b.HasOne(x => x.HoSoTuyenDung).WithMany(x => x.Tep).HasForeignKey(x => x.HoSoTuyenDungId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PhongVanUngVienConfiguration : IEntityTypeConfiguration<PhongVanUngVien>
{
    public void Configure(EntityTypeBuilder<PhongVanUngVien> b)
    {
        b.ToTable("PhongVanUngVien", t =>
        {
            t.HasCheckConstraint("CK_PhongVanUngVien_Vong", "[Vong] >= 1");
            t.HasCheckConstraint("CK_PhongVanUngVien_DiemTrungBinh", "[DiemTrungBinh] IS NULL OR [DiemTrungBinh] BETWEEN 1 AND 5");
        });
        b.Property(x => x.DiaDiem).HasMaxLength(300);
        b.Property(x => x.NhanXet).HasMaxLength(2000);
        b.Property(x => x.DiemTrungBinh).HasPrecision(5, 2);

        b.HasIndex(x => new { x.HoSoTuyenDungId, x.Vong, x.NguoiPhongVanId }).IsUnique().HasFilter(ChuaXoa);
        b.HasIndex(x => new { x.NguoiPhongVanId, x.ThoiGian });

        b.HasOne(x => x.HoSoTuyenDung).WithMany(x => x.PhongVan).HasForeignKey(x => x.HoSoTuyenDungId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NguoiPhongVan).WithMany().HasForeignKey(x => x.NguoiPhongVanId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PhongVanDanhGiaConfiguration : IEntityTypeConfiguration<PhongVanDanhGia>
{
    public void Configure(EntityTypeBuilder<PhongVanDanhGia> b)
    {
        b.ToTable("PhongVanDanhGia", t => t.HasCheckConstraint("CK_PhongVanDanhGia_Diem", "[Diem] BETWEEN 1 AND 5"));
        b.Property(x => x.GhiChu).HasMaxLength(500);
        b.HasIndex(x => new { x.PhongVanUngVienId, x.TieuChiId }).IsUnique().HasFilter(ChuaXoa);
        b.HasOne(x => x.PhongVanUngVien).WithMany(x => x.DanhGia).HasForeignKey(x => x.PhongVanUngVienId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.TieuChi).WithMany().HasForeignKey(x => x.TieuChiId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class DeNghiTuyenDungConfiguration : IEntityTypeConfiguration<DeNghiTuyenDung>
{
    public void Configure(EntityTypeBuilder<DeNghiTuyenDung> b)
    {
        b.ToTable("DeNghiTuyenDung", t =>
        {
            t.HasCheckConstraint("CK_DeNghiTuyenDung_Luong",
                "[LuongThuViec] >= 0 AND [LuongChinhThuc] >= 0 AND [LuongThuViec] <= [LuongChinhThuc]");
            t.HasCheckConstraint("CK_DeNghiTuyenDung_SoNgayThuViec", "[SoNgayThuViec] BETWEEN 0 AND 60");
            t.HasCheckConstraint("CK_DeNghiTuyenDung_LanDeNghi", "[LanDeNghi] >= 1");
        });
        b.Property(x => x.LyDoCanDuyet).HasMaxLength(500);
        b.Property(x => x.GhiChu).HasMaxLength(1000);

        b.HasIndex(x => new { x.HoSoTuyenDungId, x.LanDeNghi }).IsUnique().HasFilter(ChuaXoa);
        // Mỗi hồ sơ tối đa một đề nghị đang mở (Nhap, ChoDuyet, DaGui).
        b.HasIndex(x => x.HoSoTuyenDungId).IsUnique()
            .HasFilter("[TrangThai] IN (1, 2, 3) AND [DaXoa] = 0")
            .HasDatabaseName("UX_DeNghiTuyenDung_MotDeNghiDangMo");

        b.HasOne(x => x.HoSoTuyenDung).WithMany(x => x.DeNghi).HasForeignKey(x => x.HoSoTuyenDungId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BoPhan).WithMany().HasForeignKey(x => x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucDanh).WithMany().HasForeignKey(x => x.ChucDanhId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CapBac).WithMany().HasForeignKey(x => x.CapBacId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDuyetId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LichSuXuLyTuyenDungConfiguration : IEntityTypeConfiguration<LichSuXuLyTuyenDung>
{
    public void Configure(EntityTypeBuilder<LichSuXuLyTuyenDung> b)
    {
        b.ToTable("LichSuXuLyTuyenDung", t => t.HasCheckConstraint("CK_LichSuXuLyTuyenDung_MotDoiTuong",
            "(CASE WHEN [PhieuNhuCauTuyenDungId] IS NULL THEN 0 ELSE 1 END" +
            " + CASE WHEN [HoSoTuyenDungId] IS NULL THEN 0 ELSE 1 END" +
            " + CASE WHEN [DeNghiTuyenDungId] IS NULL THEN 0 ELSE 1 END) = 1"));
        b.Property(x => x.YKien).HasMaxLength(1000);
        b.HasIndex(x => new { x.PhieuNhuCauTuyenDungId, x.ThoiDiem });
        b.HasIndex(x => new { x.HoSoTuyenDungId, x.ThoiDiem });
        b.HasIndex(x => new { x.DeNghiTuyenDungId, x.ThoiDiem });

        // Restrict cả ba – tránh multiple cascade paths.
        b.HasOne(x => x.PhieuNhuCauTuyenDung).WithMany().HasForeignKey(x => x.PhieuNhuCauTuyenDungId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HoSoTuyenDung).WithMany().HasForeignKey(x => x.HoSoTuyenDungId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DeNghiTuyenDung).WithMany().HasForeignKey(x => x.DeNghiTuyenDungId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiThucHienId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TienDoTuyenDungViewConfiguration : IEntityTypeConfiguration<TienDoTuyenDungView>
{
    public void Configure(EntityTypeBuilder<TienDoTuyenDungView> b)
    {
        b.HasNoKey().ToView(DinhNghiaView.TienDoTuyenDung);
    }
}
