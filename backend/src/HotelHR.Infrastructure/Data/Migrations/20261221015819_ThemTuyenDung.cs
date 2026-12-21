using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemTuyenDung : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HoSoTuyenDungId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PhieuNhuCauTuyenDung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoPhieu = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    NgayLap = table.Column<DateOnly>(type: "date", nullable: false),
                    NguoiDeXuatId = table.Column<int>(type: "int", nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    ChucDanhId = table.Column<int>(type: "int", nullable: false),
                    CapBacId = table.Column<int>(type: "int", nullable: true),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    SoDaTiepNhan = table.Column<int>(type: "int", nullable: false),
                    LoaiHinhLamViec = table.Column<int>(type: "int", nullable: false),
                    NhomLaoDong = table.Column<int>(type: "int", nullable: false),
                    LyDo = table.Column<int>(type: "int", nullable: false),
                    NhanVienThayTheId = table.Column<int>(type: "int", nullable: true),
                    ThoiVuTuNgay = table.Column<DateOnly>(type: "date", nullable: true),
                    ThoiVuDenNgay = table.Column<DateOnly>(type: "date", nullable: true),
                    MoTaCongViec = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    TrinhDoToiThieuId = table.Column<int>(type: "int", nullable: true),
                    YeuCauKinhNghiem = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    YeuCauNgoaiNgu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    YeuCauChungChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LuongDuKienTu = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    LuongDuKienDen = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    NgayCanCo = table.Column<DateOnly>(type: "date", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    NguoiDuyetId = table.Column<int>(type: "int", nullable: true),
                    NgayDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuNhuCauTuyenDung", x => x.Id);
                    table.CheckConstraint("CK_PhieuNhuCauTuyenDung_Luong", "[LuongDuKienTu] IS NULL OR [LuongDuKienDen] IS NULL OR [LuongDuKienTu] <= [LuongDuKienDen]");
                    table.CheckConstraint("CK_PhieuNhuCauTuyenDung_NgayCanCo", "[NgayCanCo] >= [NgayLap]");
                    table.CheckConstraint("CK_PhieuNhuCauTuyenDung_SoDaTiepNhan", "[SoDaTiepNhan] BETWEEN 0 AND [SoLuong]");
                    table.CheckConstraint("CK_PhieuNhuCauTuyenDung_SoLuong", "[SoLuong] BETWEEN 1 AND 50");
                    table.CheckConstraint("CK_PhieuNhuCauTuyenDung_ThoiVu", "[ThoiVuTuNgay] IS NULL OR [ThoiVuDenNgay] IS NULL OR [ThoiVuDenNgay] >= [ThoiVuTuNgay]");
                    table.ForeignKey(
                        name: "FK_PhieuNhuCauTuyenDung_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuNhuCauTuyenDung_CapBac_CapBacId",
                        column: x => x.CapBacId,
                        principalTable: "CapBac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuNhuCauTuyenDung_ChucDanh_ChucDanhId",
                        column: x => x.ChucDanhId,
                        principalTable: "ChucDanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuNhuCauTuyenDung_DanhMuc_TrinhDoToiThieuId",
                        column: x => x.TrinhDoToiThieuId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuNhuCauTuyenDung_NguoiDung_NguoiDeXuatId",
                        column: x => x.NguoiDeXuatId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuNhuCauTuyenDung_NguoiDung_NguoiDuyetId",
                        column: x => x.NguoiDuyetId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuNhuCauTuyenDung_NhanVien_NhanVienThayTheId",
                        column: x => x.NhanVienThayTheId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoSoTuyenDung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHoSo = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    PhieuNhuCauTuyenDungId = table.Column<int>(type: "int", nullable: false),
                    HoSoGocId = table.Column<int>(type: "int", nullable: true),
                    NgayNop = table.Column<DateOnly>(type: "date", nullable: false),
                    NguonUngTuyenId = table.Column<int>(type: "int", nullable: false),
                    NguoiGioiThieuId = table.Column<int>(type: "int", nullable: true),
                    LuongMongMuon = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    NgayCoTheDiLam = table.Column<DateOnly>(type: "date", nullable: true),
                    DongYXuLyDuLieu = table.Column<bool>(type: "bit", nullable: false),
                    NgayDongY = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TenKhongDau = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, defaultValue: ""),
                    GioiTinh = table.Column<int>(type: "int", nullable: true),
                    NgaySinh = table.Column<DateOnly>(type: "date", nullable: false),
                    NoiSinhTinhThanhId = table.Column<int>(type: "int", nullable: true),
                    NoiSinhChiTiet = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    QueQuanTinhThanhId = table.Column<int>(type: "int", nullable: true),
                    QueQuanChiTiet = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    QuocTichId = table.Column<int>(type: "int", nullable: true),
                    SoDienThoai = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DiaChiLienHe = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrinhDoHocVanId = table.Column<int>(type: "int", nullable: true),
                    ChuyenNganh = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KinhNghiem = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NgoaiNgu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SoCCCD = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    NgayCapCCCD = table.Column<DateOnly>(type: "date", nullable: true),
                    NoiCapCCCD = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DanTocId = table.Column<int>(type: "int", nullable: true),
                    TonGiaoId = table.Column<int>(type: "int", nullable: true),
                    TinhTrangHonNhan = table.Column<int>(type: "int", nullable: true),
                    DiaChiThuongTru = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DiaChiTamTru = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaSoThue = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                    MaSoBHXH = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NganHangId = table.Column<int>(type: "int", nullable: true),
                    ChiNhanhNganHang = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SoTaiKhoan = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ChuTaiKhoan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LienHeKhanCapTen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LienHeKhanCapSdt = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    LyDoKhongTuyenId = table.Column<int>(type: "int", nullable: true),
                    GhiChuKetQua = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NgayKetThuc = table.Column<DateOnly>(type: "date", nullable: true),
                    NhanVienId = table.Column<int>(type: "int", nullable: true),
                    NhanVienCuId = table.Column<int>(type: "int", nullable: true),
                    QuyetDinhTiepNhanId = table.Column<int>(type: "int", nullable: true),
                    DaAnDanh = table.Column<bool>(type: "bit", nullable: false),
                    NgayAnDanh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoSoTuyenDung", x => x.Id);
                    table.CheckConstraint("CK_HoSoTuyenDung_DaTiepNhanCoNhanVien", "[TrangThai] <> 6 OR [NhanVienId] IS NOT NULL");
                    table.CheckConstraint("CK_HoSoTuyenDung_DongYXuLyDuLieu", "[DongYXuLyDuLieu] = 1");
                    table.CheckConstraint("CK_HoSoTuyenDung_LuongMongMuon", "[LuongMongMuon] IS NULL OR [LuongMongMuon] >= 0");
                    table.CheckConstraint("CK_HoSoTuyenDung_LyDoKhongTuyen", "[TrangThai] = 7 OR [LyDoKhongTuyenId] IS NULL");
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_DanhMuc_DanTocId",
                        column: x => x.DanTocId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_DanhMuc_LyDoKhongTuyenId",
                        column: x => x.LyDoKhongTuyenId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_DanhMuc_NganHangId",
                        column: x => x.NganHangId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_DanhMuc_NguonUngTuyenId",
                        column: x => x.NguonUngTuyenId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_DanhMuc_QuocTichId",
                        column: x => x.QuocTichId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_DanhMuc_TonGiaoId",
                        column: x => x.TonGiaoId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_DanhMuc_TrinhDoHocVanId",
                        column: x => x.TrinhDoHocVanId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_HoSoTuyenDung_HoSoGocId",
                        column: x => x.HoSoGocId,
                        principalTable: "HoSoTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_NhanVien_NguoiGioiThieuId",
                        column: x => x.NguoiGioiThieuId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_NhanVien_NhanVienCuId",
                        column: x => x.NhanVienCuId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_PhieuNhuCauTuyenDung_PhieuNhuCauTuyenDungId",
                        column: x => x.PhieuNhuCauTuyenDungId,
                        principalTable: "PhieuNhuCauTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_QuyetDinhNhanSu_QuyetDinhTiepNhanId",
                        column: x => x.QuyetDinhTiepNhanId,
                        principalTable: "QuyetDinhNhanSu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_TinhThanh_NoiSinhTinhThanhId",
                        column: x => x.NoiSinhTinhThanhId,
                        principalTable: "TinhThanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDung_TinhThanh_QueQuanTinhThanhId",
                        column: x => x.QueQuanTinhThanhId,
                        principalTable: "TinhThanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DeNghiTuyenDung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoSoTuyenDungId = table.Column<int>(type: "int", nullable: false),
                    LanDeNghi = table.Column<int>(type: "int", nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    ChucDanhId = table.Column<int>(type: "int", nullable: false),
                    CapBacId = table.Column<int>(type: "int", nullable: true),
                    LoaiHinhLamViec = table.Column<int>(type: "int", nullable: false),
                    NhomLaoDong = table.Column<int>(type: "int", nullable: false),
                    LuongThuViec = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    LuongChinhThuc = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoNgayThuViec = table.Column<int>(type: "int", nullable: false),
                    NgayVaoLamDuKien = table.Column<DateOnly>(type: "date", nullable: false),
                    HanPhanHoi = table.Column<DateOnly>(type: "date", nullable: false),
                    CanDuyet = table.Column<bool>(type: "bit", nullable: false),
                    LyDoCanDuyet = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    NguoiDuyetId = table.Column<int>(type: "int", nullable: true),
                    NgayDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayPhanHoi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeNghiTuyenDung", x => x.Id);
                    table.CheckConstraint("CK_DeNghiTuyenDung_LanDeNghi", "[LanDeNghi] >= 1");
                    table.CheckConstraint("CK_DeNghiTuyenDung_Luong", "[LuongThuViec] >= 0 AND [LuongChinhThuc] >= 0 AND [LuongThuViec] <= [LuongChinhThuc]");
                    table.CheckConstraint("CK_DeNghiTuyenDung_SoNgayThuViec", "[SoNgayThuViec] BETWEEN 0 AND 60");
                    table.ForeignKey(
                        name: "FK_DeNghiTuyenDung_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeNghiTuyenDung_CapBac_CapBacId",
                        column: x => x.CapBacId,
                        principalTable: "CapBac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeNghiTuyenDung_ChucDanh_ChucDanhId",
                        column: x => x.ChucDanhId,
                        principalTable: "ChucDanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeNghiTuyenDung_HoSoTuyenDung_HoSoTuyenDungId",
                        column: x => x.HoSoTuyenDungId,
                        principalTable: "HoSoTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeNghiTuyenDung_NguoiDung_NguoiDuyetId",
                        column: x => x.NguoiDuyetId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoSoTuyenDungChungChi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoSoTuyenDungId = table.Column<int>(type: "int", nullable: false),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SoHieu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NoiCap = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NgayCap = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayHetHan = table.Column<DateOnly>(type: "date", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoSoTuyenDungChungChi", x => x.Id);
                    table.CheckConstraint("CK_HoSoTuyenDungChungChi_NgayHetHan", "[NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayCap]");
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDungChungChi_HoSoTuyenDung_HoSoTuyenDungId",
                        column: x => x.HoSoTuyenDungId,
                        principalTable: "HoSoTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HoSoTuyenDungTep",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoSoTuyenDungId = table.Column<int>(type: "int", nullable: false),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    TenFile = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    KieuNoiDung = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KichThuoc = table.Column<long>(type: "bigint", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoSoTuyenDungTep", x => x.Id);
                    table.CheckConstraint("CK_HoSoTuyenDungTep_KichThuoc", "[KichThuoc] >= 0");
                    table.ForeignKey(
                        name: "FK_HoSoTuyenDungTep_HoSoTuyenDung_HoSoTuyenDungId",
                        column: x => x.HoSoTuyenDungId,
                        principalTable: "HoSoTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhongVanUngVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoSoTuyenDungId = table.Column<int>(type: "int", nullable: false),
                    Vong = table.Column<int>(type: "int", nullable: false),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HinhThuc = table.Column<int>(type: "int", nullable: false),
                    DiaDiem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NguoiPhongVanId = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    KetQua = table.Column<int>(type: "int", nullable: true),
                    DiemTrungBinh = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    NhanXet = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhongVanUngVien", x => x.Id);
                    table.CheckConstraint("CK_PhongVanUngVien_DiemTrungBinh", "[DiemTrungBinh] IS NULL OR [DiemTrungBinh] BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_PhongVanUngVien_Vong", "[Vong] >= 1");
                    table.ForeignKey(
                        name: "FK_PhongVanUngVien_HoSoTuyenDung_HoSoTuyenDungId",
                        column: x => x.HoSoTuyenDungId,
                        principalTable: "HoSoTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhongVanUngVien_NhanVien_NguoiPhongVanId",
                        column: x => x.NguoiPhongVanId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuXuLyTuyenDung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhieuNhuCauTuyenDungId = table.Column<int>(type: "int", nullable: true),
                    HoSoTuyenDungId = table.Column<int>(type: "int", nullable: true),
                    DeNghiTuyenDungId = table.Column<int>(type: "int", nullable: true),
                    HanhDong = table.Column<int>(type: "int", nullable: false),
                    TrangThaiTruoc = table.Column<int>(type: "int", nullable: true),
                    TrangThaiSau = table.Column<int>(type: "int", nullable: false),
                    NguoiThucHienId = table.Column<int>(type: "int", nullable: true),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YKien = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuXuLyTuyenDung", x => x.Id);
                    table.CheckConstraint("CK_LichSuXuLyTuyenDung_MotDoiTuong", "(CASE WHEN [PhieuNhuCauTuyenDungId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [HoSoTuyenDungId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [DeNghiTuyenDungId] IS NULL THEN 0 ELSE 1 END) = 1");
                    table.ForeignKey(
                        name: "FK_LichSuXuLyTuyenDung_DeNghiTuyenDung_DeNghiTuyenDungId",
                        column: x => x.DeNghiTuyenDungId,
                        principalTable: "DeNghiTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuXuLyTuyenDung_HoSoTuyenDung_HoSoTuyenDungId",
                        column: x => x.HoSoTuyenDungId,
                        principalTable: "HoSoTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuXuLyTuyenDung_NguoiDung_NguoiThucHienId",
                        column: x => x.NguoiThucHienId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuXuLyTuyenDung_PhieuNhuCauTuyenDung_PhieuNhuCauTuyenDungId",
                        column: x => x.PhieuNhuCauTuyenDungId,
                        principalTable: "PhieuNhuCauTuyenDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhongVanDanhGia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhongVanUngVienId = table.Column<int>(type: "int", nullable: false),
                    TieuChiId = table.Column<int>(type: "int", nullable: false),
                    Diem = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhongVanDanhGia", x => x.Id);
                    table.CheckConstraint("CK_PhongVanDanhGia_Diem", "[Diem] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_PhongVanDanhGia_DanhMuc_TieuChiId",
                        column: x => x.TieuChiId,
                        principalTable: "DanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhongVanDanhGia_PhongVanUngVien_PhongVanUngVienId",
                        column: x => x.PhongVanUngVienId,
                        principalTable: "PhongVanUngVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "LoaiDanhMuc",
                columns: new[] { "Id", "ChoPhepThem", "DaXoa", "Ma", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten" },
                values: new object[,]
                {
                    { 8, true, false, "NGUON_TUYEN_DUNG", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nguồn tuyển dụng" },
                    { 9, true, false, "LY_DO_KHONG_TUYEN", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lý do không tuyển" },
                    { 10, true, false, "TIEU_CHI_PHONG_VAN", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tiêu chí phỏng vấn" }
                });

            migrationBuilder.InsertData(
                table: "Quyen",
                columns: new[] { "Id", "CoPhamVi", "Ma", "PhanHe", "Ten" },
                values: new object[,]
                {
                    { 45, true, "TUYEN_DUNG.XEM", "Tuyển dụng", "Xem phiếu nhu cầu, hồ sơ tuyển dụng" },
                    { 46, true, "TUYEN_DUNG.DE_XUAT", "Tuyển dụng", "Lập, gửi phiếu nhu cầu tuyển dụng" },
                    { 47, false, "TUYEN_DUNG.QUAN_LY", "Tuyển dụng", "Thẩm định phiếu; quản lý hồ sơ, phỏng vấn, đề nghị, tiếp nhận" },
                    { 48, false, "TUYEN_DUNG.DUYET", "Tuyển dụng", "Duyệt phiếu nhu cầu, đề nghị lương vượt khung" }
                });

            migrationBuilder.InsertData(
                table: "ThamSoHeThong",
                columns: new[] { "Id", "DaXoa", "GiaTri", "Ma", "MoTa", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao" },
                values: new object[] { 5, false, "12", "TUYEN_DUNG_THOI_HAN_LUU_THANG", "Số tháng lưu hồ sơ không trúng tuyển trước khi ẩn danh", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" });

            migrationBuilder.InsertData(
                table: "DanhMuc",
                columns: new[] { "Id", "DaXoa", "DangHoatDong", "LoaiDanhMucId", "Ma", "MoTa", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten", "TenVietTat", "ThuTu" },
                values: new object[,]
                {
                    { 8001, false, true, 8, "WEBSITE", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Website khách sạn", null, 1 },
                    { 8002, false, true, 8, "TRANG_TUYEN_DUNG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trang tuyển dụng trực tuyến", null, 2 },
                    { 8003, false, true, 8, "MANG_XA_HOI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Mạng xã hội", null, 3 },
                    { 8004, false, true, 8, "GIOI_THIEU_NOI_BO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Giới thiệu nội bộ", null, 4 },
                    { 8005, false, true, 8, "TRUONG_DAO_TAO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trường đào tạo / thực tập", null, 5 },
                    { 8006, false, true, 8, "TRUNG_TAM_VIEC_LAM", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trung tâm dịch vụ việc làm", null, 6 },
                    { 8007, false, true, 8, "CUNG_UNG_NHAN_SU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Công ty cung ứng nhân sự", null, 7 },
                    { 8008, false, true, 8, "TU_DEN", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ứng viên tự đến", null, 8 },
                    { 8009, false, true, 8, "KHAC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khác", null, 9 },
                    { 9001, false, true, 9, "KHONG_DAT_CHUYEN_MON", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Không đạt chuyên môn", null, 1 },
                    { 9002, false, true, 9, "KHONG_DAT_NGOAI_NGU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Không đạt ngoại ngữ", null, 2 },
                    { 9003, false, true, 9, "KHONG_PHU_HOP_THAI_DO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Không phù hợp thái độ / văn hóa", null, 3 },
                    { 9004, false, true, 9, "LUONG_KHONG_PHU_HOP", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lương không phù hợp", null, 4 },
                    { 9005, false, true, 9, "KHONG_DEN_PHONG_VAN", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Không đến phỏng vấn", null, 5 },
                    { 9006, false, true, 9, "TU_CHOI_DE_NGHI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Từ chối đề nghị", null, 6 },
                    { 9007, false, true, 9, "RUT_HO_SO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ứng viên rút hồ sơ", null, 7 },
                    { 9008, false, true, 9, "KHONG_DAT_SUC_KHOE", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Không đạt sức khỏe", null, 8 },
                    { 9009, false, true, 9, "DU_CHI_TIEU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Đã đủ chỉ tiêu", null, 9 },
                    { 9010, false, true, 9, "KHAC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khác", null, 10 },
                    { 9011, false, true, 9, "KHONG_DEN_NHAN_VIEC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Không đến nhận việc", null, 11 },
                    { 10001, false, true, 10, "CHUYEN_MON", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chuyên môn / tay nghề", null, 1 },
                    { 10002, false, true, 10, "GIAO_TIEP", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Giao tiếp & thái độ phục vụ", null, 2 },
                    { 10003, false, true, 10, "NGOAI_NGU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngoại ngữ", null, 3 },
                    { 10004, false, true, 10, "KINH_NGHIEM", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Kinh nghiệm", null, 4 },
                    { 10005, false, true, 10, "TAC_PHONG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tác phong & ngoại hình", null, 5 },
                    { 10006, false, true, 10, "VAN_HOA", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phù hợp văn hóa khách sạn", null, 6 }
                });

            migrationBuilder.InsertData(
                table: "VaiTroQuyen",
                columns: new[] { "Id", "DaXoa", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "PhamVi", "QuyenId", "VaiTroId" },
                values: new object[,]
                {
                    { 123, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 45, 2 },
                    { 124, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 45, 3 },
                    { 125, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 45, 5 },
                    { 126, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 46, 2 },
                    { 127, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 46, 3 },
                    { 128, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 47, 2 },
                    { 129, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 48, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_HoSoTuyenDungId",
                table: "NhanVien",
                column: "HoSoTuyenDungId");

            migrationBuilder.CreateIndex(
                name: "IX_DeNghiTuyenDung_BoPhanId",
                table: "DeNghiTuyenDung",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_DeNghiTuyenDung_CapBacId",
                table: "DeNghiTuyenDung",
                column: "CapBacId");

            migrationBuilder.CreateIndex(
                name: "IX_DeNghiTuyenDung_ChucDanhId",
                table: "DeNghiTuyenDung",
                column: "ChucDanhId");

            migrationBuilder.CreateIndex(
                name: "IX_DeNghiTuyenDung_HoSoTuyenDungId_LanDeNghi",
                table: "DeNghiTuyenDung",
                columns: new[] { "HoSoTuyenDungId", "LanDeNghi" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DeNghiTuyenDung_NguoiDuyetId",
                table: "DeNghiTuyenDung",
                column: "NguoiDuyetId");

            migrationBuilder.CreateIndex(
                name: "UX_DeNghiTuyenDung_MotDeNghiDangMo",
                table: "DeNghiTuyenDung",
                column: "HoSoTuyenDungId",
                unique: true,
                filter: "[TrangThai] IN (1, 2, 3) AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_DanTocId",
                table: "HoSoTuyenDung",
                column: "DanTocId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_Email",
                table: "HoSoTuyenDung",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_HoSoGocId",
                table: "HoSoTuyenDung",
                column: "HoSoGocId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_LyDoKhongTuyenId",
                table: "HoSoTuyenDung",
                column: "LyDoKhongTuyenId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_MaHoSo",
                table: "HoSoTuyenDung",
                column: "MaHoSo",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_NganHangId",
                table: "HoSoTuyenDung",
                column: "NganHangId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_NguoiGioiThieuId",
                table: "HoSoTuyenDung",
                column: "NguoiGioiThieuId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_NguonUngTuyenId",
                table: "HoSoTuyenDung",
                column: "NguonUngTuyenId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_NhanVienCuId",
                table: "HoSoTuyenDung",
                column: "NhanVienCuId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_NhanVienId",
                table: "HoSoTuyenDung",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_NoiSinhTinhThanhId",
                table: "HoSoTuyenDung",
                column: "NoiSinhTinhThanhId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_PhieuNhuCauTuyenDungId_TrangThai",
                table: "HoSoTuyenDung",
                columns: new[] { "PhieuNhuCauTuyenDungId", "TrangThai" });

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_QueQuanTinhThanhId",
                table: "HoSoTuyenDung",
                column: "QueQuanTinhThanhId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_QuocTichId",
                table: "HoSoTuyenDung",
                column: "QuocTichId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_QuyetDinhTiepNhanId",
                table: "HoSoTuyenDung",
                column: "QuyetDinhTiepNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_SoCCCD",
                table: "HoSoTuyenDung",
                column: "SoCCCD");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_SoDienThoai",
                table: "HoSoTuyenDung",
                column: "SoDienThoai");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_TenKhongDau",
                table: "HoSoTuyenDung",
                column: "TenKhongDau");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_TonGiaoId",
                table: "HoSoTuyenDung",
                column: "TonGiaoId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_TrangThai_DaAnDanh_NgayKetThuc",
                table: "HoSoTuyenDung",
                columns: new[] { "TrangThai", "DaAnDanh", "NgayKetThuc" });

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDung_TrinhDoHocVanId",
                table: "HoSoTuyenDung",
                column: "TrinhDoHocVanId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDungChungChi_HoSoTuyenDungId",
                table: "HoSoTuyenDungChungChi",
                column: "HoSoTuyenDungId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDungTep_DuongDan",
                table: "HoSoTuyenDungTep",
                column: "DuongDan");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTuyenDungTep_HoSoTuyenDungId",
                table: "HoSoTuyenDungTep",
                column: "HoSoTuyenDungId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuXuLyTuyenDung_DeNghiTuyenDungId_ThoiDiem",
                table: "LichSuXuLyTuyenDung",
                columns: new[] { "DeNghiTuyenDungId", "ThoiDiem" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuXuLyTuyenDung_HoSoTuyenDungId_ThoiDiem",
                table: "LichSuXuLyTuyenDung",
                columns: new[] { "HoSoTuyenDungId", "ThoiDiem" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuXuLyTuyenDung_NguoiThucHienId",
                table: "LichSuXuLyTuyenDung",
                column: "NguoiThucHienId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuXuLyTuyenDung_PhieuNhuCauTuyenDungId_ThoiDiem",
                table: "LichSuXuLyTuyenDung",
                columns: new[] { "PhieuNhuCauTuyenDungId", "ThoiDiem" });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_BoPhanId_NgayLap",
                table: "PhieuNhuCauTuyenDung",
                columns: new[] { "BoPhanId", "NgayLap" });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_CapBacId",
                table: "PhieuNhuCauTuyenDung",
                column: "CapBacId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_ChucDanhId",
                table: "PhieuNhuCauTuyenDung",
                column: "ChucDanhId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_NguoiDeXuatId",
                table: "PhieuNhuCauTuyenDung",
                column: "NguoiDeXuatId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_NguoiDuyetId",
                table: "PhieuNhuCauTuyenDung",
                column: "NguoiDuyetId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_NhanVienThayTheId",
                table: "PhieuNhuCauTuyenDung",
                column: "NhanVienThayTheId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_SoPhieu",
                table: "PhieuNhuCauTuyenDung",
                column: "SoPhieu",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_TrangThai_BoPhanId",
                table: "PhieuNhuCauTuyenDung",
                columns: new[] { "TrangThai", "BoPhanId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhuCauTuyenDung_TrinhDoToiThieuId",
                table: "PhieuNhuCauTuyenDung",
                column: "TrinhDoToiThieuId");

            migrationBuilder.CreateIndex(
                name: "IX_PhongVanDanhGia_PhongVanUngVienId_TieuChiId",
                table: "PhongVanDanhGia",
                columns: new[] { "PhongVanUngVienId", "TieuChiId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PhongVanDanhGia_TieuChiId",
                table: "PhongVanDanhGia",
                column: "TieuChiId");

            migrationBuilder.CreateIndex(
                name: "IX_PhongVanUngVien_HoSoTuyenDungId_Vong_NguoiPhongVanId",
                table: "PhongVanUngVien",
                columns: new[] { "HoSoTuyenDungId", "Vong", "NguoiPhongVanId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PhongVanUngVien_NguoiPhongVanId_ThoiGian",
                table: "PhongVanUngVien",
                columns: new[] { "NguoiPhongVanId", "ThoiGian" });

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_HoSoTuyenDung_HoSoTuyenDungId",
                table: "NhanVien",
                column: "HoSoTuyenDungId",
                principalTable: "HoSoTuyenDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // View báo cáo tuyển dụng (module-2/03 §5) – định nghĩa dùng chung với test SQLite.
            // Bọc EXEC: script idempotent đặt lệnh trong IF … BEGIN, mà CREATE VIEW phải đứng đầu batch.
            migrationBuilder.Sql(DinhNghiaView.BocExec(DinhNghiaView.TaoTienDoTuyenDung));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(DinhNghiaView.XoaTienDoTuyenDung);

            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_HoSoTuyenDung_HoSoTuyenDungId",
                table: "NhanVien");

            migrationBuilder.DropTable(
                name: "HoSoTuyenDungChungChi");

            migrationBuilder.DropTable(
                name: "HoSoTuyenDungTep");

            migrationBuilder.DropTable(
                name: "LichSuXuLyTuyenDung");

            migrationBuilder.DropTable(
                name: "PhongVanDanhGia");

            migrationBuilder.DropTable(
                name: "DeNghiTuyenDung");

            migrationBuilder.DropTable(
                name: "PhongVanUngVien");

            migrationBuilder.DropTable(
                name: "HoSoTuyenDung");

            migrationBuilder.DropTable(
                name: "PhieuNhuCauTuyenDung");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_HoSoTuyenDungId",
                table: "NhanVien");

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8001);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8002);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8003);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8004);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8005);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8006);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8007);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8008);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 8009);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9001);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9002);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9003);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9004);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9005);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9006);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9007);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9008);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9009);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9010);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 9011);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 10001);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 10002);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 10003);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 10004);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 10005);

            migrationBuilder.DeleteData(
                table: "DanhMuc",
                keyColumn: "Id",
                keyValue: 10006);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "LoaiDanhMuc",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "LoaiDanhMuc",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "LoaiDanhMuc",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DropColumn(
                name: "HoSoTuyenDungId",
                table: "NhanVien");
        }
    }
}
