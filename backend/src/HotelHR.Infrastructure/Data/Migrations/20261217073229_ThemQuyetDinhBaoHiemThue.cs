using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemQuyetDinhBaoHiemThue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoQuyetDinh",
                table: "LichSuCongTac");

            migrationBuilder.RenameColumn(
                name: "SoSoBHXH",
                table: "NhanVien",
                newName: "MaSoBHXH");

            migrationBuilder.AddColumn<int>(
                name: "QuyetDinhId",
                table: "PhuLucHopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LaDoanVienCongDoan",
                table: "NhanVien",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateOnly>(
                name: "NgayThamGiaBHXH",
                table: "NhanVien",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiKCBMa",
                table: "NhanVien",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiKCBTen",
                table: "NhanVien",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TinhTrangCuTru",
                table: "NhanVien",
                type: "int",
                nullable: false,
                defaultValue: 1); // bản ghi cũ: giá trị enum hợp lệ đầu tiên

            migrationBuilder.AddColumn<int>(
                name: "TrangThaiBaoHiem",
                table: "NhanVien",
                type: "int",
                nullable: false,
                defaultValue: 1); // bản ghi cũ: giá trị enum hợp lệ đầu tiên

            migrationBuilder.AddColumn<int>(
                name: "HoSoKeKhaiId",
                table: "NguoiPhuThuoc",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "NgayDangKy",
                table: "NguoiPhuThuoc",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrangThaiDangKy",
                table: "NguoiPhuThuoc",
                type: "int",
                nullable: false,
                defaultValue: 1); // bản ghi cũ: giá trị enum hợp lệ đầu tiên

            migrationBuilder.AddColumn<int>(
                name: "QuyetDinhId",
                table: "LichSuCongTac",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BangDongBaoHiem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KyLuongId = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    TongNLD = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongDN = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongPhaiNop = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoDaNop = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    NgayNop = table.Column<DateOnly>(type: "date", nullable: true),
                    SoTheoC12 = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ChenhLech = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangDongBaoHiem", x => x.Id);
                    table.CheckConstraint("CK_BangDongBaoHiem_Tong", "[TongNLD] >= 0 AND [TongDN] >= 0 AND [TongPhaiNop] >= 0 AND ([SoDaNop] IS NULL OR [SoDaNop] >= 0) AND ([SoTheoC12] IS NULL OR [SoTheoC12] >= 0)");
                    table.ForeignKey(
                        name: "FK_BangDongBaoHiem_KyLuong_KyLuongId",
                        column: x => x.KyLuongId,
                        principalTable: "KyLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChucVu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CapQuanLy = table.Column<int>(type: "int", nullable: false),
                    LoaiPhuCapId = table.Column<int>(type: "int", nullable: true),
                    MucPhuCapMacDinh = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    VaiTroGoiYId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ChucVu", x => x.Id);
                    table.CheckConstraint("CK_ChucVu_CapQuanLy", "[CapQuanLy] >= 1");
                    table.CheckConstraint("CK_ChucVu_MucPhuCap", "[MucPhuCapMacDinh] IS NULL OR [MucPhuCapMacDinh] >= 0");
                    table.ForeignKey(
                        name: "FK_ChucVu_LoaiPhuCap_LoaiPhuCapId",
                        column: x => x.LoaiPhuCapId,
                        principalTable: "LoaiPhuCap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChucVu_VaiTro_VaiTroGoiYId",
                        column: x => x.VaiTroGoiYId,
                        principalTable: "VaiTro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChungTuKhauTruThue",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    TuThang = table.Column<int>(type: "int", nullable: false),
                    DenThang = table.Column<int>(type: "int", nullable: false),
                    MauSo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    KyHieu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    SoChungTu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NgayLap = table.Column<DateOnly>(type: "date", nullable: false),
                    TongTNCT = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoThueDaKhauTru = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChungTuKhauTruThue", x => x.Id);
                    table.CheckConstraint("CK_ChungTuKhauTruThue_Ky", "[TuThang] >= 1 AND [DenThang] <= 12 AND [DenThang] >= [TuThang] AND [Nam] >= 2000");
                    table.CheckConstraint("CK_ChungTuKhauTruThue_SoTien", "[TongTNCT] >= 0 AND [SoThueDaKhauTru] >= 0");
                    table.ForeignKey(
                        name: "FK_ChungTuKhauTruThue_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoSoKeKhai",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    Thang = table.Column<int>(type: "int", nullable: true),
                    Quy = table.Column<int>(type: "int", nullable: true),
                    TuNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    DenNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    LanBoSung = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    NgayNop = table.Column<DateOnly>(type: "date", nullable: true),
                    MaTiepNhan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KetQua = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DuongDanFileNop = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DuongDanFileKetQua = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SoLieuTongHop = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoSoKeKhai", x => x.Id);
                    table.CheckConstraint("CK_HoSoKeKhai_Ky", "[DenNgay] >= [TuNgay] AND [Nam] >= 2000");
                    table.CheckConstraint("CK_HoSoKeKhai_LanBoSung", "[LanBoSung] >= 0");
                    table.CheckConstraint("CK_HoSoKeKhai_Quy", "[Quy] IS NULL OR ([Quy] >= 1 AND [Quy] <= 4)");
                    table.CheckConstraint("CK_HoSoKeKhai_Thang", "[Thang] IS NULL OR ([Thang] >= 1 AND [Thang] <= 12)");
                    table.CheckConstraint("CK_HoSoKeKhai_ThangHoacQuy", "[Thang] IS NULL OR [Quy] IS NULL");
                });

            migrationBuilder.CreateTable(
                name: "HoSoThueNam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    UyQuyenQuyetToan = table.Column<bool>(type: "bit", nullable: false),
                    NgayUyQuyen = table.Column<DateOnly>(type: "date", nullable: true),
                    CamKet08 = table.Column<bool>(type: "bit", nullable: false),
                    NgayCamKet = table.Column<DateOnly>(type: "date", nullable: true),
                    DuongDanTaiLieu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoSoThueNam", x => x.Id);
                    table.CheckConstraint("CK_HoSoThueNam_Nam", "[Nam] >= 2000");
                    table.ForeignKey(
                        name: "FK_HoSoThueNam_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BangDongBaoHiemChiTiet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BangDongBaoHiemId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    LuongDongBH = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BhxhNLD = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BhytNLD = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BhtnNLD = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DoanPhiNLD = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HuuTriDN = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OmDauThaiSanDN = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TnldBnnDN = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BhytDN = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BhtnDN = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    KpcdDN = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DieuChinh = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TyLeSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangDongBaoHiemChiTiet", x => x.Id);
                    table.CheckConstraint("CK_BangDongBaoHiemChiTiet_SoTien", "[LuongDongBH] >= 0 AND [BhxhNLD] >= 0 AND [BhytNLD] >= 0 AND [BhtnNLD] >= 0 AND [DoanPhiNLD] >= 0 AND [HuuTriDN] >= 0 AND [OmDauThaiSanDN] >= 0 AND [TnldBnnDN] >= 0 AND [BhytDN] >= 0 AND [BhtnDN] >= 0 AND [KpcdDN] >= 0");
                    table.ForeignKey(
                        name: "FK_BangDongBaoHiemChiTiet_BangDongBaoHiem_BangDongBaoHiemId",
                        column: x => x.BangDongBaoHiemId,
                        principalTable: "BangDongBaoHiem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BangDongBaoHiemChiTiet_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuyetDinhNhanSu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoQuyetDinh = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Loai = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    NgayKy = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayHieuLuc = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayHetHieuLuc = table.Column<DateOnly>(type: "date", nullable: true),
                    NguoiKy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ChucVuNguoiKy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    BoPhanMoiId = table.Column<int>(type: "int", nullable: true),
                    ChucDanhMoiId = table.Column<int>(type: "int", nullable: true),
                    CapBacMoiId = table.Column<int>(type: "int", nullable: true),
                    ChucVuId = table.Column<int>(type: "int", nullable: true),
                    LaKiemNhiem = table.Column<bool>(type: "bit", nullable: false),
                    LuongCoBanMoi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    LuongDongBaoHiemMoi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    PhuLucHopDongId = table.Column<int>(type: "int", nullable: true),
                    ThoiDiemApDung = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DuongDanBanScan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuyetDinhNhanSu", x => x.Id);
                    table.CheckConstraint("CK_QuyetDinhNhanSu_Luong", "([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0)");
                    table.CheckConstraint("CK_QuyetDinhNhanSu_NgayHetHieuLuc", "[NgayHetHieuLuc] IS NULL OR [NgayHetHieuLuc] >= [NgayHieuLuc]");
                    table.ForeignKey(
                        name: "FK_QuyetDinhNhanSu_BoPhan_BoPhanMoiId",
                        column: x => x.BoPhanMoiId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuyetDinhNhanSu_CapBac_CapBacMoiId",
                        column: x => x.CapBacMoiId,
                        principalTable: "CapBac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuyetDinhNhanSu_ChucDanh_ChucDanhMoiId",
                        column: x => x.ChucDanhMoiId,
                        principalTable: "ChucDanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuyetDinhNhanSu_ChucVu_ChucVuId",
                        column: x => x.ChucVuId,
                        principalTable: "ChucVu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuyetDinhNhanSu_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuyetDinhNhanSu_PhuLucHopDong_PhuLucHopDongId",
                        column: x => x.PhuLucHopDongId,
                        principalTable: "PhuLucHopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoSoHuongCheDo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    LoaiCheDo = table.Column<int>(type: "int", nullable: false),
                    TuNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    DenNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    SoNgay = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DonTuId = table.Column<int>(type: "int", nullable: true),
                    SoSeriChungNhan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HoSoKeKhaiId = table.Column<int>(type: "int", nullable: true),
                    SoTienDeNghi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    SoTienDuocDuyet = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    NgayNhanTien = table.Column<DateOnly>(type: "date", nullable: true),
                    DaChiTraNLD = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_HoSoHuongCheDo", x => x.Id);
                    table.CheckConstraint("CK_HoSoHuongCheDo_SoTien", "([SoTienDeNghi] IS NULL OR [SoTienDeNghi] >= 0) AND ([SoTienDuocDuyet] IS NULL OR [SoTienDuocDuyet] >= 0)");
                    table.CheckConstraint("CK_HoSoHuongCheDo_ThoiGian", "[DenNgay] >= [TuNgay] AND [SoNgay] >= 0");
                    table.ForeignKey(
                        name: "FK_HoSoHuongCheDo_DonTu_DonTuId",
                        column: x => x.DonTuId,
                        principalTable: "DonTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoHuongCheDo_HoSoKeKhai_HoSoKeKhaiId",
                        column: x => x.HoSoKeKhaiId,
                        principalTable: "HoSoKeKhai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoHuongCheDo_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuyetToanThueChiTiet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoSoKeKhaiId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    BangKe = table.Column<int>(type: "int", nullable: false),
                    TongTNCT = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongMienThue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoThangGiamTruBanThan = table.Column<int>(type: "int", nullable: false),
                    SoNPT = table.Column<int>(type: "int", nullable: false),
                    TongGiamTruGiaCanh = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongBaoHiem = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThuNhapTinhThue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThuePhaiNop = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ThueDaKhauTru = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ChenhLech = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    XuLyTaiKyLuongId = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuyetToanThueChiTiet", x => x.Id);
                    table.CheckConstraint("CK_QuyetToanThueChiTiet_SoThang", "[SoThangGiamTruBanThan] >= 0 AND [SoThangGiamTruBanThan] <= 12 AND [SoNPT] >= 0");
                    table.CheckConstraint("CK_QuyetToanThueChiTiet_SoTien", "[TongTNCT] >= 0 AND [TongMienThue] >= 0 AND [TongGiamTruGiaCanh] >= 0 AND [TongBaoHiem] >= 0 AND [ThuNhapTinhThue] >= 0 AND [ThuePhaiNop] >= 0 AND [ThueDaKhauTru] >= 0");
                    table.ForeignKey(
                        name: "FK_QuyetToanThueChiTiet_HoSoKeKhai_HoSoKeKhaiId",
                        column: x => x.HoSoKeKhaiId,
                        principalTable: "HoSoKeKhai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuyetToanThueChiTiet_KyLuong_XuLyTaiKyLuongId",
                        column: x => x.XuLyTaiKyLuongId,
                        principalTable: "KyLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuyetToanThueChiTiet_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BienDongBaoHiem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    PhuongAn = table.Column<int>(type: "int", nullable: false),
                    TuThang = table.Column<DateOnly>(type: "date", nullable: false),
                    DenThang = table.Column<DateOnly>(type: "date", nullable: true),
                    LuongDongCu = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    LuongDongMoi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ChucDanhMoi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    QuyetDinhId = table.Column<int>(type: "int", nullable: true),
                    HopDongId = table.Column<int>(type: "int", nullable: true),
                    PhuLucHopDongId = table.Column<int>(type: "int", nullable: true),
                    DonTuId = table.Column<int>(type: "int", nullable: true),
                    HoSoKeKhaiId = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_BienDongBaoHiem", x => x.Id);
                    table.CheckConstraint("CK_BienDongBaoHiem_DenThang", "[DenThang] IS NULL OR [DenThang] >= [TuThang]");
                    table.CheckConstraint("CK_BienDongBaoHiem_Luong", "([LuongDongCu] IS NULL OR [LuongDongCu] >= 0) AND ([LuongDongMoi] IS NULL OR [LuongDongMoi] >= 0)");
                    table.ForeignKey(
                        name: "FK_BienDongBaoHiem_DonTu_DonTuId",
                        column: x => x.DonTuId,
                        principalTable: "DonTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BienDongBaoHiem_HoSoKeKhai_HoSoKeKhaiId",
                        column: x => x.HoSoKeKhaiId,
                        principalTable: "HoSoKeKhai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BienDongBaoHiem_HopDong_HopDongId",
                        column: x => x.HopDongId,
                        principalTable: "HopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BienDongBaoHiem_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BienDongBaoHiem_PhuLucHopDong_PhuLucHopDongId",
                        column: x => x.PhuLucHopDongId,
                        principalTable: "PhuLucHopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BienDongBaoHiem_QuyetDinhNhanSu_QuyetDinhId",
                        column: x => x.QuyetDinhId,
                        principalTable: "QuyetDinhNhanSu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BoNhiemChucVu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    ChucVuId = table.Column<int>(type: "int", nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    TuNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    DenNgay = table.Column<DateOnly>(type: "date", nullable: true),
                    LaKiemNhiem = table.Column<bool>(type: "bit", nullable: false),
                    QuyetDinhBoNhiemId = table.Column<int>(type: "int", nullable: false),
                    QuyetDinhMienNhiemId = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoNhiemChucVu", x => x.Id);
                    table.CheckConstraint("CK_BoNhiemChucVu_NhiemKy", "[DenNgay] IS NULL OR [DenNgay] >= [TuNgay]");
                    table.ForeignKey(
                        name: "FK_BoNhiemChucVu_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BoNhiemChucVu_ChucVu_ChucVuId",
                        column: x => x.ChucVuId,
                        principalTable: "ChucVu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BoNhiemChucVu_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BoNhiemChucVu_QuyetDinhNhanSu_QuyetDinhBoNhiemId",
                        column: x => x.QuyetDinhBoNhiemId,
                        principalTable: "QuyetDinhNhanSu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BoNhiemChucVu_QuyetDinhNhanSu_QuyetDinhMienNhiemId",
                        column: x => x.QuyetDinhMienNhiemId,
                        principalTable: "QuyetDinhNhanSu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuyetDinhPhuCap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuyetDinhId = table.Column<int>(type: "int", nullable: false),
                    LoaiPhuCapId = table.Column<int>(type: "int", nullable: false),
                    SoTienMoi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuyetDinhPhuCap", x => x.Id);
                    table.CheckConstraint("CK_QuyetDinhPhuCap_SoTien", "[SoTienMoi] >= 0");
                    table.ForeignKey(
                        name: "FK_QuyetDinhPhuCap_LoaiPhuCap_LoaiPhuCapId",
                        column: x => x.LoaiPhuCapId,
                        principalTable: "LoaiPhuCap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuyetDinhPhuCap_QuyetDinhNhanSu_QuyetDinhId",
                        column: x => x.QuyetDinhId,
                        principalTable: "QuyetDinhNhanSu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ChucVu",
                columns: new[] { "Id", "CapQuanLy", "DaXoa", "DangHoatDong", "LoaiPhuCapId", "Ma", "MucPhuCapMacDinh", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten", "VaiTroGoiYId" },
                values: new object[,]
                {
                    { 1, 1, false, true, null, "TONG_QUAN_LY", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tổng quản lý", 5 },
                    { 2, 2, false, true, null, "TRUONG_BO_PHAN", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trưởng bộ phận", 3 },
                    { 3, 3, false, true, null, "PHO_BO_PHAN", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phó bộ phận", null },
                    { 4, 4, false, true, null, "TRUONG_CA", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trưởng ca", null },
                    { 5, 4, false, true, null, "GIAM_SAT", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Giám sát", null }
                });

            migrationBuilder.InsertData(
                table: "Quyen",
                columns: new[] { "Id", "CoPhamVi", "Ma", "PhanHe", "Ten" },
                values: new object[,]
                {
                    { 38, true, "QUYET_DINH.XEM", "Quyết định", "Xem quyết định nhân sự, nhiệm kỳ chức vụ" },
                    { 39, false, "QUYET_DINH.QUAN_LY", "Quyết định", "Lập, áp dụng, hủy quyết định nhân sự" },
                    { 40, false, "QUYET_DINH.KY", "Quyết định", "Ký/duyệt quyết định nhân sự" },
                    { 41, true, "BAO_HIEM.XEM", "Bảo hiểm", "Xem biến động, danh sách đóng, hồ sơ BHXH" },
                    { 42, false, "BAO_HIEM.QUAN_LY", "Bảo hiểm", "Quản lý biến động, hồ sơ kê khai, chế độ BHXH" },
                    { 43, true, "THUE.XEM", "Thuế", "Xem tờ khai, quyết toán, chứng từ thuế TNCN" },
                    { 44, false, "THUE.QUAN_LY", "Thuế", "Lập tờ khai, quyết toán, phát hành chứng từ thuế" }
                });

            migrationBuilder.InsertData(
                table: "VaiTroQuyen",
                columns: new[] { "Id", "DaXoa", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "PhamVi", "QuyenId", "VaiTroId" },
                values: new object[,]
                {
                    { 106, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 38, 1 },
                    { 107, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 38, 2 },
                    { 108, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 38, 3 },
                    { 109, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 38, 5 },
                    { 110, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 38, 6 },
                    { 111, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 39, 2 },
                    { 112, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 40, 5 },
                    { 113, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 41, 2 },
                    { 114, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 41, 4 },
                    { 115, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 41, 5 },
                    { 116, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 41, 6 },
                    { 117, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 42, 2 },
                    { 118, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 43, 2 },
                    { 119, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 43, 4 },
                    { 120, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 43, 5 },
                    { 121, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 43, 6 },
                    { 122, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 44, 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucHopDong_QuyetDinhId",
                table: "PhuLucHopDong",
                column: "QuyetDinhId");

            // EXEC: cột vừa đổi tên trong cùng batch – tránh lỗi "Invalid column name" khi chạy script SQL.
            migrationBuilder.Sql("EXEC(N'CREATE UNIQUE INDEX [IX_NhanVien_MaSoBHXH] ON [NhanVien] ([MaSoBHXH]) WHERE [MaSoBHXH] IS NOT NULL AND [DaXoa] = 0');");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiPhuThuoc_HoSoKeKhaiId",
                table: "NguoiPhuThuoc",
                column: "HoSoKeKhaiId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuCongTac_QuyetDinhId",
                table: "LichSuCongTac",
                column: "QuyetDinhId");

            migrationBuilder.CreateIndex(
                name: "IX_BangDongBaoHiem_KyLuongId",
                table: "BangDongBaoHiem",
                column: "KyLuongId",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BangDongBaoHiemChiTiet_BangDongBaoHiemId_NhanVienId",
                table: "BangDongBaoHiemChiTiet",
                columns: new[] { "BangDongBaoHiemId", "NhanVienId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BangDongBaoHiemChiTiet_NhanVienId",
                table: "BangDongBaoHiemChiTiet",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_BienDongBaoHiem_DonTuId",
                table: "BienDongBaoHiem",
                column: "DonTuId");

            migrationBuilder.CreateIndex(
                name: "IX_BienDongBaoHiem_HopDongId",
                table: "BienDongBaoHiem",
                column: "HopDongId");

            migrationBuilder.CreateIndex(
                name: "IX_BienDongBaoHiem_HoSoKeKhaiId",
                table: "BienDongBaoHiem",
                column: "HoSoKeKhaiId");

            migrationBuilder.CreateIndex(
                name: "IX_BienDongBaoHiem_NhanVienId_TuThang",
                table: "BienDongBaoHiem",
                columns: new[] { "NhanVienId", "TuThang" });

            migrationBuilder.CreateIndex(
                name: "IX_BienDongBaoHiem_PhuLucHopDongId",
                table: "BienDongBaoHiem",
                column: "PhuLucHopDongId");

            migrationBuilder.CreateIndex(
                name: "IX_BienDongBaoHiem_QuyetDinhId",
                table: "BienDongBaoHiem",
                column: "QuyetDinhId");

            migrationBuilder.CreateIndex(
                name: "IX_BienDongBaoHiem_TrangThai_TuThang",
                table: "BienDongBaoHiem",
                columns: new[] { "TrangThai", "TuThang" });

            migrationBuilder.CreateIndex(
                name: "IX_BoNhiemChucVu_BoPhanId_ChucVuId_TuNgay",
                table: "BoNhiemChucVu",
                columns: new[] { "BoPhanId", "ChucVuId", "TuNgay" });

            migrationBuilder.CreateIndex(
                name: "IX_BoNhiemChucVu_ChucVuId",
                table: "BoNhiemChucVu",
                column: "ChucVuId");

            migrationBuilder.CreateIndex(
                name: "IX_BoNhiemChucVu_QuyetDinhBoNhiemId",
                table: "BoNhiemChucVu",
                column: "QuyetDinhBoNhiemId");

            migrationBuilder.CreateIndex(
                name: "IX_BoNhiemChucVu_QuyetDinhMienNhiemId",
                table: "BoNhiemChucVu",
                column: "QuyetDinhMienNhiemId");

            migrationBuilder.CreateIndex(
                name: "UX_BoNhiemChucVu_MotChucVuChinhDangMo",
                table: "BoNhiemChucVu",
                column: "NhanVienId",
                unique: true,
                filter: "[DenNgay] IS NULL AND [LaKiemNhiem] = 0 AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ChucVu_LoaiPhuCapId",
                table: "ChucVu",
                column: "LoaiPhuCapId");

            migrationBuilder.CreateIndex(
                name: "IX_ChucVu_Ma",
                table: "ChucVu",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ChucVu_VaiTroGoiYId",
                table: "ChucVu",
                column: "VaiTroGoiYId");

            migrationBuilder.CreateIndex(
                name: "IX_ChungTuKhauTruThue_KyHieu_SoChungTu",
                table: "ChungTuKhauTruThue",
                columns: new[] { "KyHieu", "SoChungTu" },
                unique: true,
                filter: "[KyHieu] IS NOT NULL AND [SoChungTu] IS NOT NULL AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ChungTuKhauTruThue_NhanVienId_Nam",
                table: "ChungTuKhauTruThue",
                columns: new[] { "NhanVienId", "Nam" });

            migrationBuilder.CreateIndex(
                name: "IX_HoSoHuongCheDo_DonTuId",
                table: "HoSoHuongCheDo",
                column: "DonTuId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoHuongCheDo_HoSoKeKhaiId",
                table: "HoSoHuongCheDo",
                column: "HoSoKeKhaiId");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoHuongCheDo_NhanVienId_TuNgay",
                table: "HoSoHuongCheDo",
                columns: new[] { "NhanVienId", "TuNgay" });

            migrationBuilder.CreateIndex(
                name: "UX_HoSoKeKhai_Ky",
                table: "HoSoKeKhai",
                columns: new[] { "Loai", "Nam", "Thang", "Quy", "LanBoSung" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoThueNam_NhanVienId_Nam",
                table: "HoSoThueNam",
                columns: new[] { "NhanVienId", "Nam" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_BoPhanMoiId",
                table: "QuyetDinhNhanSu",
                column: "BoPhanMoiId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_CapBacMoiId",
                table: "QuyetDinhNhanSu",
                column: "CapBacMoiId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_ChucDanhMoiId",
                table: "QuyetDinhNhanSu",
                column: "ChucDanhMoiId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_ChucVuId",
                table: "QuyetDinhNhanSu",
                column: "ChucVuId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_NhanVienId_NgayHieuLuc",
                table: "QuyetDinhNhanSu",
                columns: new[] { "NhanVienId", "NgayHieuLuc" });

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_PhuLucHopDongId",
                table: "QuyetDinhNhanSu",
                column: "PhuLucHopDongId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_SoQuyetDinh",
                table: "QuyetDinhNhanSu",
                column: "SoQuyetDinh",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_TrangThai_NgayHieuLuc",
                table: "QuyetDinhNhanSu",
                columns: new[] { "TrangThai", "NgayHieuLuc" });

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhPhuCap_LoaiPhuCapId",
                table: "QuyetDinhPhuCap",
                column: "LoaiPhuCapId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhPhuCap_QuyetDinhId_LoaiPhuCapId",
                table: "QuyetDinhPhuCap",
                columns: new[] { "QuyetDinhId", "LoaiPhuCapId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetToanThueChiTiet_HoSoKeKhaiId_NhanVienId",
                table: "QuyetToanThueChiTiet",
                columns: new[] { "HoSoKeKhaiId", "NhanVienId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetToanThueChiTiet_NhanVienId",
                table: "QuyetToanThueChiTiet",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetToanThueChiTiet_XuLyTaiKyLuongId",
                table: "QuyetToanThueChiTiet",
                column: "XuLyTaiKyLuongId");

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuCongTac_QuyetDinhNhanSu_QuyetDinhId",
                table: "LichSuCongTac",
                column: "QuyetDinhId",
                principalTable: "QuyetDinhNhanSu",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiPhuThuoc_HoSoKeKhai_HoSoKeKhaiId",
                table: "NguoiPhuThuoc",
                column: "HoSoKeKhaiId",
                principalTable: "HoSoKeKhai",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhuLucHopDong_QuyetDinhNhanSu_QuyetDinhId",
                table: "PhuLucHopDong",
                column: "QuyetDinhId",
                principalTable: "QuyetDinhNhanSu",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LichSuCongTac_QuyetDinhNhanSu_QuyetDinhId",
                table: "LichSuCongTac");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiPhuThuoc_HoSoKeKhai_HoSoKeKhaiId",
                table: "NguoiPhuThuoc");

            migrationBuilder.DropForeignKey(
                name: "FK_PhuLucHopDong_QuyetDinhNhanSu_QuyetDinhId",
                table: "PhuLucHopDong");

            migrationBuilder.DropTable(
                name: "BangDongBaoHiemChiTiet");

            migrationBuilder.DropTable(
                name: "BienDongBaoHiem");

            migrationBuilder.DropTable(
                name: "BoNhiemChucVu");

            migrationBuilder.DropTable(
                name: "ChungTuKhauTruThue");

            migrationBuilder.DropTable(
                name: "HoSoHuongCheDo");

            migrationBuilder.DropTable(
                name: "HoSoThueNam");

            migrationBuilder.DropTable(
                name: "QuyetDinhPhuCap");

            migrationBuilder.DropTable(
                name: "QuyetToanThueChiTiet");

            migrationBuilder.DropTable(
                name: "BangDongBaoHiem");

            migrationBuilder.DropTable(
                name: "QuyetDinhNhanSu");

            migrationBuilder.DropTable(
                name: "HoSoKeKhai");

            migrationBuilder.DropTable(
                name: "ChucVu");

            migrationBuilder.DropIndex(
                name: "IX_PhuLucHopDong_QuyetDinhId",
                table: "PhuLucHopDong");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_MaSoBHXH",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NguoiPhuThuoc_HoSoKeKhaiId",
                table: "NguoiPhuThuoc");

            migrationBuilder.DropIndex(
                name: "IX_LichSuCongTac_QuyetDinhId",
                table: "LichSuCongTac");

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DropColumn(
                name: "QuyetDinhId",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "LaDoanVienCongDoan",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "NgayThamGiaBHXH",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "NoiKCBMa",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "NoiKCBTen",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "TinhTrangCuTru",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "TrangThaiBaoHiem",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "HoSoKeKhaiId",
                table: "NguoiPhuThuoc");

            migrationBuilder.DropColumn(
                name: "NgayDangKy",
                table: "NguoiPhuThuoc");

            migrationBuilder.DropColumn(
                name: "TrangThaiDangKy",
                table: "NguoiPhuThuoc");

            migrationBuilder.DropColumn(
                name: "QuyetDinhId",
                table: "LichSuCongTac");

            migrationBuilder.RenameColumn(
                name: "MaSoBHXH",
                table: "NhanVien",
                newName: "SoSoBHXH");

            migrationBuilder.AddColumn<string>(
                name: "SoQuyetDinh",
                table: "LichSuCongTac",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
