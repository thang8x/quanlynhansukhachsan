using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemMoHinhDuLieuCotLoi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NhanVienId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BieuThueTNCN",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayHieuLuc = table.Column<DateOnly>(type: "date", nullable: false),
                    Bac = table.Column<int>(type: "int", nullable: false),
                    ThuNhapTu = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThuNhapDen = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ThueSuat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BieuThueTNCN", x => x.Id);
                    table.CheckConstraint("CK_BieuThueTNCN_Bac", "[Bac] >= 1");
                    table.CheckConstraint("CK_BieuThueTNCN_KhoangThuNhap", "[ThuNhapTu] >= 0 AND ([ThuNhapDen] IS NULL OR [ThuNhapDen] > [ThuNhapTu])");
                    table.CheckConstraint("CK_BieuThueTNCN_ThueSuat", "[ThueSuat] BETWEEN 0 AND 100");
                });

            migrationBuilder.CreateTable(
                name: "CapBac",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Bac = table.Column<int>(type: "int", nullable: false),
                    LuongToiThieu = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    LuongToiDa = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HeSoDiemSVC = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CapBac", x => x.Id);
                    table.CheckConstraint("CK_CapBac_Bac", "[Bac] >= 1");
                    table.CheckConstraint("CK_CapBac_HeSoDiemSVC", "[HeSoDiemSVC] >= 0");
                    table.CheckConstraint("CK_CapBac_KhungLuong", "[LuongToiThieu] >= 0 AND [LuongToiDa] >= [LuongToiThieu]");
                });

            migrationBuilder.CreateTable(
                name: "KhoanLuong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    ChiuThue = table.Column<bool>(type: "bit", nullable: false),
                    TinhBaoHiem = table.Column<bool>(type: "bit", nullable: false),
                    CachTinh = table.Column<int>(type: "int", nullable: false),
                    CongThuc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false),
                    LaHeThong = table.Column<bool>(type: "bit", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoanLuong", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KyLuong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    Thang = table.Column<int>(type: "int", nullable: false),
                    TuNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    DenNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    HanXacNhanCong = table.Column<DateOnly>(type: "date", nullable: true),
                    ThoiDiemChotCong = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QuyServiceCharge = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyLuong", x => x.Id);
                    table.CheckConstraint("CK_KyLuong_KhoangNgay", "[DenNgay] >= [TuNgay]");
                    table.CheckConstraint("CK_KyLuong_QuySVC", "[QuyServiceCharge] >= 0");
                    table.CheckConstraint("CK_KyLuong_Thang", "[Thang] BETWEEN 1 AND 12");
                });

            migrationBuilder.CreateTable(
                name: "LichSuImportChamCong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenFile = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoDongHopLe = table.Column<int>(type: "int", nullable: false),
                    SoDongLoi = table.Column<int>(type: "int", nullable: false),
                    ChiTietLoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuImportChamCong", x => x.Id);
                    table.CheckConstraint("CK_LichSuImportChamCong_SoDong", "[SoDongHopLe] >= 0 AND [SoDongLoi] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "LoaiPhuCap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ChiuThue = table.Column<bool>(type: "bit", nullable: false),
                    TinhBaoHiem = table.Column<bool>(type: "bit", nullable: false),
                    CachTinh = table.Column<int>(type: "int", nullable: false),
                    MucMienThue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiPhuCap", x => x.Id);
                    table.CheckConstraint("CK_LoaiPhuCap_MucMienThue", "[MucMienThue] IS NULL OR [MucMienThue] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "NgayLe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ngay = table.Column<DateOnly>(type: "date", nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NgayLe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BangLuong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KyLuongId = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    ThoiDiemTinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiDuyetId = table.Column<int>(type: "int", nullable: true),
                    ThoiDiemDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiDiemKhoa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TongThucLinh = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangLuong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BangLuong_AspNetUsers_NguoiDuyetId",
                        column: x => x.NguoiDuyetId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BangLuong_KyLuong_KyLuongId",
                        column: x => x.KyLuongId,
                        principalTable: "KyLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BangCong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KyLuongId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    NhomLaoDong = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    CongChuan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CongThucTe = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CongPhepNam = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CongNghiBu = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CongNghiLe = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CongViecRiengCoLuong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CongKhongLuong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CongOmDauThaiSan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CongVangKhongPhep = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongPhutDiMuon = table.Column<int>(type: "int", nullable: false),
                    TongPhutVeSom = table.Column<int>(type: "int", nullable: false),
                    GioLamThucTe = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GioDem = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GioOT150 = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GioOT200 = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GioOT300 = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GioOTDem = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangCong", x => x.Id);
                    table.CheckConstraint("CK_BangCong_SoKhongAm", "[CongChuan] >= 0 AND [CongThucTe] >= 0 AND [TongPhutDiMuon] >= 0 AND [TongPhutVeSom] >= 0 AND [GioOT150] >= 0 AND [GioOT200] >= 0 AND [GioOT300] >= 0 AND [GioOTDem] >= 0");
                    table.ForeignKey(
                        name: "FK_BangCong_KyLuong_KyLuongId",
                        column: x => x.KyLuongId,
                        principalTable: "KyLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BangLuongChiTiet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BangLuongId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    HopDongId = table.Column<int>(type: "int", nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    ChucDanhId = table.Column<int>(type: "int", nullable: false),
                    NhomLaoDong = table.Column<int>(type: "int", nullable: false),
                    HinhThucTraLuong = table.Column<int>(type: "int", nullable: false),
                    LuongCoBan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    LuongDongBaoHiem = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayCongChuan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DonGiaNgay = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DonGiaGio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoNguoiPhuThuoc = table.Column<int>(type: "int", nullable: false),
                    NganHang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SoTaiKhoan = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TongThuNhap = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThuNhapChiuThue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThuNhapTinhThue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    KhauTruBaoHiem = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThueTNCN = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThucLinh = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThamSoSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangLuongChiTiet", x => x.Id);
                    table.CheckConstraint("CK_BangLuongChiTiet_SoKhongAm", "[LuongCoBan] >= 0 AND [LuongDongBaoHiem] >= 0 AND [KhauTruBaoHiem] >= 0 AND [ThueTNCN] >= 0 AND [SoNguoiPhuThuoc] >= 0");
                    table.ForeignKey(
                        name: "FK_BangLuongChiTiet_BangLuong_BangLuongId",
                        column: x => x.BangLuongId,
                        principalTable: "BangLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KhoanLuongDong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BangLuongChiTietId = table.Column<int>(type: "int", nullable: false),
                    KhoanLuongId = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    HeSo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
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
                    table.PrimaryKey("PK_KhoanLuongDong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KhoanLuongDong_BangLuongChiTiet_BangLuongChiTietId",
                        column: x => x.BangLuongChiTietId,
                        principalTable: "BangLuongChiTiet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KhoanLuongDong_KhoanLuong_KhoanLuongId",
                        column: x => x.KhoanLuongId,
                        principalTable: "KhoanLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BienDongLuong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KyLuongId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    KhoanLuongId = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Nguon = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_BienDongLuong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BienDongLuong_KhoanLuong_KhoanLuongId",
                        column: x => x.KhoanLuongId,
                        principalTable: "KhoanLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BienDongLuong_KyLuong_KyLuongId",
                        column: x => x.KyLuongId,
                        principalTable: "KyLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BoPhan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BoPhanChaId = table.Column<int>(type: "int", nullable: true),
                    TruongBoPhanId = table.Column<int>(type: "int", nullable: true),
                    VanHanh24x7 = table.Column<bool>(type: "bit", nullable: false),
                    NhomLaoDongMacDinh = table.Column<int>(type: "int", nullable: false),
                    HuongServiceCharge = table.Column<bool>(type: "bit", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoPhan", x => x.Id);
                    table.CheckConstraint("CK_BoPhan_KhongTuLamCha", "[BoPhanChaId] IS NULL OR [BoPhanChaId] <> [Id]");
                    table.ForeignKey(
                        name: "FK_BoPhan_BoPhan_BoPhanChaId",
                        column: x => x.BoPhanChaId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ca",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: true),
                    LaCaNghi = table.Column<bool>(type: "bit", nullable: false),
                    SoCongQuyDoi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PhutNghiGiuaCa = table.Column<int>(type: "int", nullable: false),
                    NghiGiuaCaTinhCong = table.Column<bool>(type: "bit", nullable: false),
                    DungSaiDiMuonPhut = table.Column<int>(type: "int", nullable: false),
                    DungSaiVeSomPhut = table.Column<int>(type: "int", nullable: false),
                    MauHienThi = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ca", x => x.Id);
                    table.CheckConstraint("CK_Ca_SoKhongAm", "[SoCongQuyDoi] >= 0 AND [PhutNghiGiuaCa] >= 0 AND [DungSaiDiMuonPhut] >= 0 AND [DungSaiVeSomPhut] >= 0");
                    table.ForeignKey(
                        name: "FK_Ca_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChucDanh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    TrinhDoYeuCau = table.Column<int>(type: "int", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChucDanh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChucDanh_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MauXoayVong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: true),
                    SoNgayChuKy = table.Column<int>(type: "int", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MauXoayVong", x => x.Id);
                    table.CheckConstraint("CK_MauXoayVong_SoNgayChuKy", "[SoNgayChuKy] >= 1");
                    table.ForeignKey(
                        name: "FK_MauXoayVong_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "XacNhanBangCongBoPhan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KyLuongId = table.Column<int>(type: "int", nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    NguoiXacNhanId = table.Column<int>(type: "int", nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XacNhanBangCongBoPhan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_XacNhanBangCongBoPhan_AspNetUsers_NguoiXacNhanId",
                        column: x => x.NguoiXacNhanId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_XacNhanBangCongBoPhan_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_XacNhanBangCongBoPhan_KyLuong_KyLuongId",
                        column: x => x.KyLuongId,
                        principalTable: "KyLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CaDoanGio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaId = table.Column<int>(type: "int", nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    GioBatDau = table.Column<TimeOnly>(type: "time", nullable: false),
                    GioKetThuc = table.Column<TimeOnly>(type: "time", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaDoanGio", x => x.Id);
                    table.CheckConstraint("CK_CaDoanGio_KhongRong", "[GioBatDau] <> [GioKetThuc]");
                    table.CheckConstraint("CK_CaDoanGio_ThuTu", "[ThuTu] >= 1");
                    table.ForeignKey(
                        name: "FK_CaDoanGio_Ca_CaId",
                        column: x => x.CaId,
                        principalTable: "Ca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DinhBien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    CaId = table.Column<int>(type: "int", nullable: false),
                    LoaiNgay = table.Column<int>(type: "int", nullable: false),
                    SoNguoiToiThieu = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DinhBien", x => x.Id);
                    table.CheckConstraint("CK_DinhBien_SoNguoi", "[SoNguoiToiThieu] >= 0");
                    table.ForeignKey(
                        name: "FK_DinhBien_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DinhBien_Ca_CaId",
                        column: x => x.CaId,
                        principalTable: "Ca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Kip",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    MauXoayVongId = table.Column<int>(type: "int", nullable: false),
                    NgayBatDauChuKy = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kip", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kip_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Kip_MauXoayVong_MauXoayVongId",
                        column: x => x.MauXoayVongId,
                        principalTable: "MauXoayVong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MauXoayVongChiTiet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MauXoayVongId = table.Column<int>(type: "int", nullable: false),
                    NgayThu = table.Column<int>(type: "int", nullable: false),
                    CaId = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MauXoayVongChiTiet", x => x.Id);
                    table.CheckConstraint("CK_MauXoayVongChiTiet_NgayThu", "[NgayThu] >= 1");
                    table.ForeignKey(
                        name: "FK_MauXoayVongChiTiet_Ca_CaId",
                        column: x => x.CaId,
                        principalTable: "Ca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MauXoayVongChiTiet_MauXoayVong_MauXoayVongId",
                        column: x => x.MauXoayVongId,
                        principalTable: "MauXoayVong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNhanVien = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GioiTinh = table.Column<int>(type: "int", nullable: false),
                    NgaySinh = table.Column<DateOnly>(type: "date", nullable: false),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SoCCCD = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    NgayCapCCCD = table.Column<DateOnly>(type: "date", nullable: true),
                    NoiCapCCCD = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MaSoThue = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                    SoSoBHXH = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DiaChiThuongTru = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DiaChiTamTru = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LienHeKhanCapTen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LienHeKhanCapSdt = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    NganHang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ChiNhanhNganHang = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SoTaiKhoan = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ChuTaiKhoan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    ChucDanhId = table.Column<int>(type: "int", nullable: false),
                    CapBacId = table.Column<int>(type: "int", nullable: true),
                    QuanLyTrucTiepId = table.Column<int>(type: "int", nullable: true),
                    KipId = table.Column<int>(type: "int", nullable: true),
                    NgayVaoLam = table.Column<DateOnly>(type: "date", nullable: false),
                    LoaiHinhLamViec = table.Column<int>(type: "int", nullable: false),
                    NhomLaoDong = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    NgayNghiViec = table.Column<DateOnly>(type: "date", nullable: true),
                    LyDoNghiViec = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.Id);
                    table.CheckConstraint("CK_NhanVien_NgayNghiViec", "[NgayNghiViec] IS NULL OR [NgayNghiViec] >= [NgayVaoLam]");
                    table.ForeignKey(
                        name: "FK_NhanVien_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_CapBac_CapBacId",
                        column: x => x.CapBacId,
                        principalTable: "CapBac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_ChucDanh_ChucDanhId",
                        column: x => x.ChucDanhId,
                        principalTable: "ChucDanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_Kip_KipId",
                        column: x => x.KipId,
                        principalTable: "Kip",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_NhanVien_QuanLyTrucTiepId",
                        column: x => x.QuanLyTrucTiepId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChungChi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SoHieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_ChungChi", x => x.Id);
                    table.CheckConstraint("CK_ChungChi_NgayHetHan", "[NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayCap]");
                    table.ForeignKey(
                        name: "FK_ChungChi_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HopDong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoHopDong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    NgayKy = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayHieuLuc = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayHetHan = table.Column<DateOnly>(type: "date", nullable: true),
                    ChucDanhId = table.Column<int>(type: "int", nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    HinhThucTraLuong = table.Column<int>(type: "int", nullable: false),
                    LuongCoBan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    LuongDongBaoHiem = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    HopDongTruocId = table.Column<int>(type: "int", nullable: true),
                    NgayChamDut = table.Column<DateOnly>(type: "date", nullable: true),
                    LyDoChamDut = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_HopDong", x => x.Id);
                    table.CheckConstraint("CK_HopDong_CoThoiHan", "[Loai] = 3 OR [NgayHetHan] IS NOT NULL");
                    table.CheckConstraint("CK_HopDong_Luong", "[LuongCoBan] >= 0 AND [LuongDongBaoHiem] >= 0");
                    table.CheckConstraint("CK_HopDong_NgayHetHan", "[NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayHieuLuc]");
                    table.ForeignKey(
                        name: "FK_HopDong_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HopDong_ChucDanh_ChucDanhId",
                        column: x => x.ChucDanhId,
                        principalTable: "ChucDanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HopDong_HopDong_HopDongTruocId",
                        column: x => x.HopDongTruocId,
                        principalTable: "HopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HopDong_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichLamViec",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    Ngay = table.Column<DateOnly>(type: "date", nullable: false),
                    CaId = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    KipId = table.Column<int>(type: "int", nullable: true),
                    BoPhanLamViecId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_LichLamViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichLamViec_BoPhan_BoPhanLamViecId",
                        column: x => x.BoPhanLamViecId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichLamViec_Ca_CaId",
                        column: x => x.CaId,
                        principalTable: "Ca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichLamViec_Kip_KipId",
                        column: x => x.KipId,
                        principalTable: "Kip",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichLamViec_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuCongTac",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    LoaiThayDoi = table.Column<int>(type: "int", nullable: false),
                    NgayHieuLuc = table.Column<DateOnly>(type: "date", nullable: false),
                    SoQuyetDinh = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BoPhanCuId = table.Column<int>(type: "int", nullable: true),
                    BoPhanMoiId = table.Column<int>(type: "int", nullable: true),
                    ChucDanhCuId = table.Column<int>(type: "int", nullable: true),
                    ChucDanhMoiId = table.Column<int>(type: "int", nullable: true),
                    CapBacCuId = table.Column<int>(type: "int", nullable: true),
                    CapBacMoiId = table.Column<int>(type: "int", nullable: true),
                    NhomLaoDongCu = table.Column<int>(type: "int", nullable: true),
                    NhomLaoDongMoi = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_LichSuCongTac", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuCongTac_BoPhan_BoPhanCuId",
                        column: x => x.BoPhanCuId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuCongTac_BoPhan_BoPhanMoiId",
                        column: x => x.BoPhanMoiId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuCongTac_CapBac_CapBacCuId",
                        column: x => x.CapBacCuId,
                        principalTable: "CapBac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuCongTac_CapBac_CapBacMoiId",
                        column: x => x.CapBacMoiId,
                        principalTable: "CapBac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuCongTac_ChucDanh_ChucDanhCuId",
                        column: x => x.ChucDanhCuId,
                        principalTable: "ChucDanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuCongTac_ChucDanh_ChucDanhMoiId",
                        column: x => x.ChucDanhMoiId,
                        principalTable: "ChucDanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuCongTac_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LogChamCong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Nguon = table.Column<int>(type: "int", nullable: false),
                    LichSuImportId = table.Column<int>(type: "int", nullable: true),
                    MaThietBi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LyDo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogChamCong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LogChamCong_LichSuImportChamCong_LichSuImportId",
                        column: x => x.LichSuImportId,
                        principalTable: "LichSuImportChamCong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LogChamCong_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NguoiPhuThuoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    QuanHe = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgaySinh = table.Column<DateOnly>(type: "date", nullable: true),
                    MaSoThue = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                    SoCCCD = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    GiamTruTuNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    GiamTruDenNgay = table.Column<DateOnly>(type: "date", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiPhuThuoc", x => x.Id);
                    table.CheckConstraint("CK_NguoiPhuThuoc_ThoiGianGiamTru", "[GiamTruDenNgay] IS NULL OR [GiamTruDenNgay] >= [GiamTruTuNgay]");
                    table.ForeignKey(
                        name: "FK_NguoiPhuThuoc_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiLieu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    TenFile = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    KieuNoiDung = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KichThuoc = table.Column<long>(type: "bigint", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiLieu", x => x.Id);
                    table.CheckConstraint("CK_TaiLieu_KichThuoc", "[KichThuoc] >= 0");
                    table.ForeignKey(
                        name: "FK_TaiLieu_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhuLucHopDong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HopDongId = table.Column<int>(type: "int", nullable: false),
                    SoPhuLuc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayKy = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayHieuLuc = table.Column<DateOnly>(type: "date", nullable: false),
                    LuongCoBanMoi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    LuongDongBaoHiemMoi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ChucDanhMoiId = table.Column<int>(type: "int", nullable: true),
                    NoiDung = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuLucHopDong", x => x.Id);
                    table.CheckConstraint("CK_PhuLucHopDong_Luong", "([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0)");
                    table.ForeignKey(
                        name: "FK_PhuLucHopDong_ChucDanh_ChucDanhMoiId",
                        column: x => x.ChucDanhMoiId,
                        principalTable: "ChucDanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhuLucHopDong_HopDong_HopDongId",
                        column: x => x.HopDongId,
                        principalTable: "HopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NgayCong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LichLamViecId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    Ngay = table.Column<DateOnly>(type: "date", nullable: false),
                    GioVaoThucTe = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioRaThucTe = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PhutDiMuon = table.Column<int>(type: "int", nullable: false),
                    PhutVeSom = table.Column<int>(type: "int", nullable: false),
                    GioLamThucTe = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GioDem = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GioOTPhatSinh = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoCong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    LaNhapTay = table.Column<bool>(type: "bit", nullable: false),
                    LyDoDieuChinh = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NgayCong", x => x.Id);
                    table.CheckConstraint("CK_NgayCong_GioRa", "[GioVaoThucTe] IS NULL OR [GioRaThucTe] IS NULL OR [GioRaThucTe] > [GioVaoThucTe]");
                    table.CheckConstraint("CK_NgayCong_SoKhongAm", "[PhutDiMuon] >= 0 AND [PhutVeSom] >= 0 AND [GioLamThucTe] >= 0 AND [GioDem] >= 0 AND [GioOTPhatSinh] >= 0 AND [SoCong] >= 0");
                    table.ForeignKey(
                        name: "FK_NgayCong_LichLamViec_LichLamViecId",
                        column: x => x.LichLamViecId,
                        principalTable: "LichLamViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NgayCong_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HopDongPhuCap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HopDongId = table.Column<int>(type: "int", nullable: false),
                    PhuLucHopDongId = table.Column<int>(type: "int", nullable: true),
                    LoaiPhuCapId = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayHieuLuc = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HopDongPhuCap", x => x.Id);
                    table.CheckConstraint("CK_HopDongPhuCap_SoTien", "[SoTien] >= 0");
                    table.ForeignKey(
                        name: "FK_HopDongPhuCap_HopDong_HopDongId",
                        column: x => x.HopDongId,
                        principalTable: "HopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HopDongPhuCap_LoaiPhuCap_LoaiPhuCapId",
                        column: x => x.LoaiPhuCapId,
                        principalTable: "LoaiPhuCap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HopDongPhuCap_PhuLucHopDong_PhuLucHopDongId",
                        column: x => x.PhuLucHopDongId,
                        principalTable: "PhuLucHopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DonTu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CanDuyetCap2 = table.Column<bool>(type: "bit", nullable: false),
                    LichLamViecId = table.Column<int>(type: "int", nullable: true),
                    NhanVienNhanId = table.Column<int>(type: "int", nullable: true),
                    LichLamViecDoiId = table.Column<int>(type: "int", nullable: true),
                    ThoiDiemNguoiNhanDongY = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayCongId = table.Column<int>(type: "int", nullable: true),
                    GioVaoDeNghi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioRaDeNghi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoaiNghi = table.Column<int>(type: "int", nullable: true),
                    TuNgay = table.Column<DateOnly>(type: "date", nullable: true),
                    DenNgay = table.Column<DateOnly>(type: "date", nullable: true),
                    SoNgay = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    SoGio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    NgayOT = table.Column<DateOnly>(type: "date", nullable: true),
                    ThoiDiemBatDau = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiDiemKetThuc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoGioDem = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    LoaiOT = table.Column<int>(type: "int", nullable: true),
                    HinhThucBu = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonTu", x => x.Id);
                    table.CheckConstraint("CK_DonTu_KhoangNgayNghi", "[DenNgay] IS NULL OR [DenNgay] >= [TuNgay]");
                    table.CheckConstraint("CK_DonTu_SoLuong", "([SoNgay] IS NULL OR [SoNgay] >= 0) AND ([SoGio] IS NULL OR [SoGio] >= 0) AND ([SoGioDem] IS NULL OR [SoGioDem] >= 0)");
                    table.CheckConstraint("CK_DonTu_ThoiGianOT", "[ThoiDiemKetThuc] IS NULL OR [ThoiDiemKetThuc] > [ThoiDiemBatDau]");
                    table.ForeignKey(
                        name: "FK_DonTu_LichLamViec_LichLamViecDoiId",
                        column: x => x.LichLamViecDoiId,
                        principalTable: "LichLamViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonTu_LichLamViec_LichLamViecId",
                        column: x => x.LichLamViecId,
                        principalTable: "LichLamViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonTu_NgayCong_NgayCongId",
                        column: x => x.NgayCongId,
                        principalTable: "NgayCong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonTu_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonTu_NhanVien_NhanVienNhanId",
                        column: x => x.NhanVienNhanId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuDuyet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonTuId = table.Column<int>(type: "int", nullable: false),
                    HanhDong = table.Column<int>(type: "int", nullable: false),
                    TrangThaiTruoc = table.Column<int>(type: "int", nullable: true),
                    TrangThaiSau = table.Column<int>(type: "int", nullable: false),
                    NguoiThucHienId = table.Column<int>(type: "int", nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_LichSuDuyet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuDuyet_AspNetUsers_NguoiThucHienId",
                        column: x => x.NguoiThucHienId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuDuyet_DonTu_DonTuId",
                        column: x => x.DonTuId,
                        principalTable: "DonTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SoDuNghi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    LoaiQuy = table.Column<int>(type: "int", nullable: false),
                    LoaiButToan = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NamPhep = table.Column<int>(type: "int", nullable: true),
                    NgayHieuLuc = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayHetHan = table.Column<DateOnly>(type: "date", nullable: true),
                    DonTuId = table.Column<int>(type: "int", nullable: true),
                    ButToanGocId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_SoDuNghi", x => x.Id);
                    table.CheckConstraint("CK_SoDuNghi_NgayHetHan", "[NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayHieuLuc]");
                    table.ForeignKey(
                        name: "FK_SoDuNghi_DonTu_DonTuId",
                        column: x => x.DonTuId,
                        principalTable: "DonTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SoDuNghi_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SoDuNghi_SoDuNghi_ButToanGocId",
                        column: x => x.ButToanGocId,
                        principalTable: "SoDuNghi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Viết tay thay cho CreateIndex: cột NhanVienId vừa được ADD trong cùng batch của script SQL,
            // SQL Server biên dịch filter "WHERE [NhanVienId] ..." trước khi cột tồn tại ⇒ lỗi "Invalid column name".
            // EXEC(...) hoãn biên dịch tới lúc chạy. Kết quả tương đương index trong model snapshot.
            migrationBuilder.Sql(
                "EXEC(N'CREATE UNIQUE INDEX [IX_AspNetUsers_NhanVienId] ON [AspNetUsers] ([NhanVienId]) WHERE [NhanVienId] IS NOT NULL');");

            migrationBuilder.CreateIndex(
                name: "IX_BangCong_KyLuongId_NhanVienId",
                table: "BangCong",
                columns: new[] { "KyLuongId", "NhanVienId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BangCong_NhanVienId",
                table: "BangCong",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_KyLuongId",
                table: "BangLuong",
                column: "KyLuongId",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_NguoiDuyetId",
                table: "BangLuong",
                column: "NguoiDuyetId");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_BangLuongId_NhanVienId",
                table: "BangLuongChiTiet",
                columns: new[] { "BangLuongId", "NhanVienId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_BoPhanId",
                table: "BangLuongChiTiet",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_ChucDanhId",
                table: "BangLuongChiTiet",
                column: "ChucDanhId");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_HopDongId",
                table: "BangLuongChiTiet",
                column: "HopDongId");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_NhanVienId",
                table: "BangLuongChiTiet",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_BienDongLuong_KhoanLuongId",
                table: "BienDongLuong",
                column: "KhoanLuongId");

            migrationBuilder.CreateIndex(
                name: "IX_BienDongLuong_KyLuongId_NhanVienId",
                table: "BienDongLuong",
                columns: new[] { "KyLuongId", "NhanVienId" });

            migrationBuilder.CreateIndex(
                name: "IX_BienDongLuong_NhanVienId",
                table: "BienDongLuong",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_BieuThueTNCN_NgayHieuLuc_Bac",
                table: "BieuThueTNCN",
                columns: new[] { "NgayHieuLuc", "Bac" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BoPhan_BoPhanChaId",
                table: "BoPhan",
                column: "BoPhanChaId");

            migrationBuilder.CreateIndex(
                name: "IX_BoPhan_Ma",
                table: "BoPhan",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BoPhan_TruongBoPhanId",
                table: "BoPhan",
                column: "TruongBoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_Ca_BoPhanId",
                table: "Ca",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_Ca_Ma",
                table: "Ca",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_CaDoanGio_CaId_ThuTu",
                table: "CaDoanGio",
                columns: new[] { "CaId", "ThuTu" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_CapBac_Bac",
                table: "CapBac",
                column: "Bac",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_CapBac_Ma",
                table: "CapBac",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ChucDanh_BoPhanId",
                table: "ChucDanh",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_ChucDanh_Ma",
                table: "ChucDanh",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ChungChi_NgayHetHan",
                table: "ChungChi",
                column: "NgayHetHan");

            migrationBuilder.CreateIndex(
                name: "IX_ChungChi_NhanVienId",
                table: "ChungChi",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_DinhBien_BoPhanId_CaId_LoaiNgay",
                table: "DinhBien",
                columns: new[] { "BoPhanId", "CaId", "LoaiNgay" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DinhBien_CaId",
                table: "DinhBien",
                column: "CaId");

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_LichLamViecDoiId",
                table: "DonTu",
                column: "LichLamViecDoiId");

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_LichLamViecId",
                table: "DonTu",
                column: "LichLamViecId");

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_NgayCongId",
                table: "DonTu",
                column: "NgayCongId");

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_NhanVienId_NgayGui",
                table: "DonTu",
                columns: new[] { "NhanVienId", "NgayGui" });

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_NhanVienId_NgayOT",
                table: "DonTu",
                columns: new[] { "NhanVienId", "NgayOT" });

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_NhanVienNhanId",
                table: "DonTu",
                column: "NhanVienNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_TrangThai_Loai",
                table: "DonTu",
                columns: new[] { "TrangThai", "Loai" });

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_BoPhanId",
                table: "HopDong",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_ChucDanhId",
                table: "HopDong",
                column: "ChucDanhId");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_HopDongTruocId",
                table: "HopDong",
                column: "HopDongTruocId");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_NgayHetHan",
                table: "HopDong",
                column: "NgayHetHan");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_SoHopDong",
                table: "HopDong",
                column: "SoHopDong",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "UX_HopDong_MotHopDongHieuLuc",
                table: "HopDong",
                column: "NhanVienId",
                unique: true,
                filter: "[TrangThai] = 2 AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_HopDongPhuCap_HopDongId_LoaiPhuCapId_NgayHieuLuc",
                table: "HopDongPhuCap",
                columns: new[] { "HopDongId", "LoaiPhuCapId", "NgayHieuLuc" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_HopDongPhuCap_LoaiPhuCapId",
                table: "HopDongPhuCap",
                column: "LoaiPhuCapId");

            migrationBuilder.CreateIndex(
                name: "IX_HopDongPhuCap_PhuLucHopDongId",
                table: "HopDongPhuCap",
                column: "PhuLucHopDongId");

            migrationBuilder.CreateIndex(
                name: "IX_KhoanLuong_Ma",
                table: "KhoanLuong",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_KhoanLuongDong_BangLuongChiTietId_KhoanLuongId",
                table: "KhoanLuongDong",
                columns: new[] { "BangLuongChiTietId", "KhoanLuongId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_KhoanLuongDong_KhoanLuongId",
                table: "KhoanLuongDong",
                column: "KhoanLuongId");

            migrationBuilder.CreateIndex(
                name: "IX_Kip_BoPhanId_Ma",
                table: "Kip",
                columns: new[] { "BoPhanId", "Ma" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Kip_MauXoayVongId",
                table: "Kip",
                column: "MauXoayVongId");

            migrationBuilder.CreateIndex(
                name: "IX_KyLuong_Nam_Thang",
                table: "KyLuong",
                columns: new[] { "Nam", "Thang" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_BoPhanLamViecId",
                table: "LichLamViec",
                column: "BoPhanLamViecId");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_CaId",
                table: "LichLamViec",
                column: "CaId");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_KipId",
                table: "LichLamViec",
                column: "KipId");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_Ngay_BoPhanLamViecId",
                table: "LichLamViec",
                columns: new[] { "Ngay", "BoPhanLamViecId" });

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_NhanVienId_Ngay",
                table: "LichLamViec",
                columns: new[] { "NhanVienId", "Ngay" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuCongTac_BoPhanCuId",
                table: "LichSuCongTac",
                column: "BoPhanCuId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuCongTac_BoPhanMoiId",
                table: "LichSuCongTac",
                column: "BoPhanMoiId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuCongTac_CapBacCuId",
                table: "LichSuCongTac",
                column: "CapBacCuId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuCongTac_CapBacMoiId",
                table: "LichSuCongTac",
                column: "CapBacMoiId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuCongTac_ChucDanhCuId",
                table: "LichSuCongTac",
                column: "ChucDanhCuId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuCongTac_ChucDanhMoiId",
                table: "LichSuCongTac",
                column: "ChucDanhMoiId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuCongTac_NhanVienId_NgayHieuLuc",
                table: "LichSuCongTac",
                columns: new[] { "NhanVienId", "NgayHieuLuc" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuDuyet_DonTuId_ThoiDiem",
                table: "LichSuDuyet",
                columns: new[] { "DonTuId", "ThoiDiem" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuDuyet_NguoiThucHienId",
                table: "LichSuDuyet",
                column: "NguoiThucHienId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuImportChamCong_NgayTao",
                table: "LichSuImportChamCong",
                column: "NgayTao");

            migrationBuilder.CreateIndex(
                name: "IX_LoaiPhuCap_Ma",
                table: "LoaiPhuCap",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_LogChamCong_LichSuImportId",
                table: "LogChamCong",
                column: "LichSuImportId");

            migrationBuilder.CreateIndex(
                name: "IX_LogChamCong_NhanVienId_ThoiDiem",
                table: "LogChamCong",
                columns: new[] { "NhanVienId", "ThoiDiem" });

            migrationBuilder.CreateIndex(
                name: "IX_MauXoayVong_BoPhanId",
                table: "MauXoayVong",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_MauXoayVong_Ma",
                table: "MauXoayVong",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MauXoayVongChiTiet_CaId",
                table: "MauXoayVongChiTiet",
                column: "CaId");

            migrationBuilder.CreateIndex(
                name: "IX_MauXoayVongChiTiet_MauXoayVongId_NgayThu",
                table: "MauXoayVongChiTiet",
                columns: new[] { "MauXoayVongId", "NgayThu" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NgayCong_LichLamViecId",
                table: "NgayCong",
                column: "LichLamViecId",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NgayCong_NhanVienId_Ngay",
                table: "NgayCong",
                columns: new[] { "NhanVienId", "Ngay" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NgayLe_Ngay",
                table: "NgayLe",
                column: "Ngay",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiPhuThuoc_NhanVienId",
                table: "NguoiPhuThuoc",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_BoPhanId_TrangThai",
                table: "NhanVien",
                columns: new[] { "BoPhanId", "TrangThai" });

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_CapBacId",
                table: "NhanVien",
                column: "CapBacId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_ChucDanhId",
                table: "NhanVien",
                column: "ChucDanhId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_KipId",
                table: "NhanVien",
                column: "KipId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_MaNhanVien",
                table: "NhanVien",
                column: "MaNhanVien",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_MaSoThue",
                table: "NhanVien",
                column: "MaSoThue",
                unique: true,
                filter: "[MaSoThue] IS NOT NULL AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_QuanLyTrucTiepId",
                table: "NhanVien",
                column: "QuanLyTrucTiepId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_SoCCCD",
                table: "NhanVien",
                column: "SoCCCD",
                unique: true,
                filter: "[SoCCCD] IS NOT NULL AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucHopDong_ChucDanhMoiId",
                table: "PhuLucHopDong",
                column: "ChucDanhMoiId");

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucHopDong_HopDongId_NgayHieuLuc",
                table: "PhuLucHopDong",
                columns: new[] { "HopDongId", "NgayHieuLuc" });

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucHopDong_SoPhuLuc",
                table: "PhuLucHopDong",
                column: "SoPhuLuc",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_SoDuNghi_ButToanGocId",
                table: "SoDuNghi",
                column: "ButToanGocId");

            migrationBuilder.CreateIndex(
                name: "IX_SoDuNghi_DonTuId",
                table: "SoDuNghi",
                column: "DonTuId");

            migrationBuilder.CreateIndex(
                name: "IX_SoDuNghi_NhanVienId_LoaiQuy_NgayHieuLuc",
                table: "SoDuNghi",
                columns: new[] { "NhanVienId", "LoaiQuy", "NgayHieuLuc" });

            migrationBuilder.CreateIndex(
                name: "IX_TaiLieu_NhanVienId",
                table: "TaiLieu",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_XacNhanBangCongBoPhan_BoPhanId",
                table: "XacNhanBangCongBoPhan",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_XacNhanBangCongBoPhan_KyLuongId_BoPhanId",
                table: "XacNhanBangCongBoPhan",
                columns: new[] { "KyLuongId", "BoPhanId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_XacNhanBangCongBoPhan_NguoiXacNhanId",
                table: "XacNhanBangCongBoPhan",
                column: "NguoiXacNhanId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_NhanVien_NhanVienId",
                table: "AspNetUsers",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BangCong_NhanVien_NhanVienId",
                table: "BangCong",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongChiTiet_BoPhan_BoPhanId",
                table: "BangLuongChiTiet",
                column: "BoPhanId",
                principalTable: "BoPhan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongChiTiet_ChucDanh_ChucDanhId",
                table: "BangLuongChiTiet",
                column: "ChucDanhId",
                principalTable: "ChucDanh",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongChiTiet_HopDong_HopDongId",
                table: "BangLuongChiTiet",
                column: "HopDongId",
                principalTable: "HopDong",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongChiTiet_NhanVien_NhanVienId",
                table: "BangLuongChiTiet",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BienDongLuong_NhanVien_NhanVienId",
                table: "BienDongLuong",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BoPhan_NhanVien_TruongBoPhanId",
                table: "BoPhan",
                column: "TruongBoPhanId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_NhanVien_NhanVienId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_BoPhan_NhanVien_TruongBoPhanId",
                table: "BoPhan");

            migrationBuilder.DropTable(
                name: "BangCong");

            migrationBuilder.DropTable(
                name: "BienDongLuong");

            migrationBuilder.DropTable(
                name: "BieuThueTNCN");

            migrationBuilder.DropTable(
                name: "CaDoanGio");

            migrationBuilder.DropTable(
                name: "ChungChi");

            migrationBuilder.DropTable(
                name: "DinhBien");

            migrationBuilder.DropTable(
                name: "HopDongPhuCap");

            migrationBuilder.DropTable(
                name: "KhoanLuongDong");

            migrationBuilder.DropTable(
                name: "LichSuCongTac");

            migrationBuilder.DropTable(
                name: "LichSuDuyet");

            migrationBuilder.DropTable(
                name: "LogChamCong");

            migrationBuilder.DropTable(
                name: "MauXoayVongChiTiet");

            migrationBuilder.DropTable(
                name: "NgayLe");

            migrationBuilder.DropTable(
                name: "NguoiPhuThuoc");

            migrationBuilder.DropTable(
                name: "SoDuNghi");

            migrationBuilder.DropTable(
                name: "TaiLieu");

            migrationBuilder.DropTable(
                name: "XacNhanBangCongBoPhan");

            migrationBuilder.DropTable(
                name: "LoaiPhuCap");

            migrationBuilder.DropTable(
                name: "PhuLucHopDong");

            migrationBuilder.DropTable(
                name: "BangLuongChiTiet");

            migrationBuilder.DropTable(
                name: "KhoanLuong");

            migrationBuilder.DropTable(
                name: "LichSuImportChamCong");

            migrationBuilder.DropTable(
                name: "DonTu");

            migrationBuilder.DropTable(
                name: "BangLuong");

            migrationBuilder.DropTable(
                name: "HopDong");

            migrationBuilder.DropTable(
                name: "NgayCong");

            migrationBuilder.DropTable(
                name: "KyLuong");

            migrationBuilder.DropTable(
                name: "LichLamViec");

            migrationBuilder.DropTable(
                name: "Ca");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "CapBac");

            migrationBuilder.DropTable(
                name: "ChucDanh");

            migrationBuilder.DropTable(
                name: "Kip");

            migrationBuilder.DropTable(
                name: "MauXoayVong");

            migrationBuilder.DropTable(
                name: "BoPhan");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_NhanVienId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NhanVienId",
                table: "AspNetUsers");
        }
    }
}
