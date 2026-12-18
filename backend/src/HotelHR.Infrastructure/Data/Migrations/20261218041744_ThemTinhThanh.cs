using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemTinhThanh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NoiSinhChiTiet",
                table: "NhanVien",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiSinhTinhThanhId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QueQuanTinhThanhId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenKhongDau",
                table: "NhanVien",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "TinhThanh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LoaiDonVi = table.Column<int>(type: "int", nullable: false),
                    ConHieuLuc = table.Column<bool>(type: "bit", nullable: false),
                    NgayHetHieuLuc = table.Column<DateOnly>(type: "date", nullable: true),
                    SapNhapVaoId = table.Column<int>(type: "int", nullable: true),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinhThanh", x => x.Id);
                    table.CheckConstraint("CK_TinhThanh_KhongTuSapNhap", "[SapNhapVaoId] IS NULL OR [SapNhapVaoId] <> [Id]");
                    table.CheckConstraint("CK_TinhThanh_SapNhap", "([ConHieuLuc] = 1 AND [SapNhapVaoId] IS NULL) OR ([ConHieuLuc] = 0 AND [SapNhapVaoId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_TinhThanh_TinhThanh_SapNhapVaoId",
                        column: x => x.SapNhapVaoId,
                        principalTable: "TinhThanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ThamSoHeThong",
                columns: new[] { "Id", "DaXoa", "GiaTri", "Ma", "MoTa", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao" },
                values: new object[,]
                {
                    { 1, false, "pdf,jpg,jpeg,png,docx,xlsx", "TEP_DUOI_CHO_PHEP", "Đuôi tệp đính kèm được phép (phân tách dấu phẩy)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 2, false, "10", "TEP_DUNG_LUONG_MB", "Dung lượng tối đa một tệp đính kèm (MB)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 3, false, "2", "ANH_DAI_DIEN_DUNG_LUONG_MB", "Dung lượng tối đa ảnh đại diện (MB)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 4, false, "30", "CHUNG_CHI_CANH_BAO_NGAY", "Số ngày trước hạn để cảnh báo chứng chỉ sắp hết hạn", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" }
                });

            migrationBuilder.InsertData(
                table: "TinhThanh",
                columns: new[] { "Id", "ConHieuLuc", "DaXoa", "LoaiDonVi", "Ma", "NgayCapNhat", "NgayHetHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao", "SapNhapVaoId", "Ten", "ThuTu" },
                values: new object[,]
                {
                    { 1, true, false, 2, "01", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Hà Nội", 1 },
                    { 2, true, false, 1, "04", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Cao Bằng", 2 },
                    { 3, true, false, 1, "08", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Tuyên Quang", 3 },
                    { 4, true, false, 1, "11", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Điện Biên", 4 },
                    { 5, true, false, 1, "12", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Lai Châu", 5 },
                    { 6, true, false, 1, "14", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Sơn La", 6 },
                    { 7, true, false, 1, "15", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Lào Cai", 7 },
                    { 8, true, false, 1, "19", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Thái Nguyên", 8 },
                    { 9, true, false, 1, "20", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Lạng Sơn", 9 },
                    { 10, true, false, 1, "22", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Quảng Ninh", 10 },
                    { 11, true, false, 1, "24", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Bắc Ninh", 11 },
                    { 12, true, false, 1, "25", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Phú Thọ", 12 },
                    { 13, true, false, 2, "31", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Hải Phòng", 13 },
                    { 14, true, false, 1, "33", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Hưng Yên", 14 },
                    { 15, true, false, 1, "37", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Ninh Bình", 15 },
                    { 16, true, false, 1, "38", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Thanh Hóa", 16 },
                    { 17, true, false, 1, "40", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Nghệ An", 17 },
                    { 18, true, false, 1, "42", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Hà Tĩnh", 18 },
                    { 19, true, false, 1, "44", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Quảng Trị", 19 },
                    { 20, true, false, 2, "46", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Huế", 20 },
                    { 21, true, false, 2, "48", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Đà Nẵng", 21 },
                    { 22, true, false, 1, "51", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Quảng Ngãi", 22 },
                    { 23, true, false, 1, "52", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Gia Lai", 23 },
                    { 24, true, false, 1, "56", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Khánh Hòa", 24 },
                    { 25, true, false, 1, "66", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Đắk Lắk", 25 },
                    { 26, true, false, 1, "68", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Lâm Đồng", 26 },
                    { 27, true, false, 1, "75", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Đồng Nai", 27 },
                    { 28, true, false, 2, "79", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "TP. Hồ Chí Minh", 28 },
                    { 29, true, false, 1, "80", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Tây Ninh", 29 },
                    { 30, true, false, 1, "82", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Đồng Tháp", 30 },
                    { 31, true, false, 1, "86", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Vĩnh Long", 31 },
                    { 32, true, false, 1, "91", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "An Giang", 32 },
                    { 33, true, false, 2, "92", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Cần Thơ", 33 },
                    { 34, true, false, 1, "96", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "Cà Mau", 34 },
                    { 35, false, false, 1, "02", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, "Hà Giang", 101 },
                    { 36, false, false, 1, "15", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 7, "Yên Bái", 102 },
                    { 37, false, false, 1, "06", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 8, "Bắc Kạn", 103 },
                    { 38, false, false, 1, "26", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 12, "Vĩnh Phúc", 104 },
                    { 39, false, false, 1, "17", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 12, "Hòa Bình", 105 },
                    { 40, false, false, 1, "24", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 11, "Bắc Giang", 106 },
                    { 41, false, false, 1, "34", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 14, "Thái Bình", 107 },
                    { 42, false, false, 1, "30", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 13, "Hải Dương", 108 },
                    { 43, false, false, 1, "35", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 15, "Hà Nam", 109 },
                    { 44, false, false, 1, "36", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 15, "Nam Định", 110 },
                    { 45, false, false, 1, "44", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 19, "Quảng Bình", 111 },
                    { 46, false, false, 1, "49", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 21, "Quảng Nam", 112 },
                    { 47, false, false, 1, "62", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 22, "Kon Tum", 113 },
                    { 48, false, false, 1, "52", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 23, "Bình Định", 114 },
                    { 49, false, false, 1, "58", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 24, "Ninh Thuận", 115 },
                    { 50, false, false, 1, "67", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 26, "Đắk Nông", 116 },
                    { 51, false, false, 1, "60", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 26, "Bình Thuận", 117 },
                    { 52, false, false, 1, "54", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 25, "Phú Yên", 118 },
                    { 53, false, false, 1, "74", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 28, "Bình Dương", 119 },
                    { 54, false, false, 1, "77", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 28, "Bà Rịa - Vũng Tàu", 120 },
                    { 55, false, false, 1, "70", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 27, "Bình Phước", 121 },
                    { 56, false, false, 1, "80", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 29, "Long An", 122 },
                    { 57, false, false, 1, "94", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 33, "Sóc Trăng", 123 },
                    { 58, false, false, 1, "93", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 33, "Hậu Giang", 124 },
                    { 59, false, false, 1, "83", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 31, "Bến Tre", 125 },
                    { 60, false, false, 1, "84", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 31, "Trà Vinh", 126 },
                    { 61, false, false, 1, "82", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 30, "Tiền Giang", 127 },
                    { 62, false, false, 1, "95", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 34, "Bạc Liêu", 128 },
                    { 63, false, false, 1, "91", null, new DateOnly(2025, 6, 30), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 32, "Kiên Giang", 129 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_NoiSinhTinhThanhId",
                table: "NhanVien",
                column: "NoiSinhTinhThanhId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_QueQuanTinhThanhId",
                table: "NhanVien",
                column: "QueQuanTinhThanhId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TenKhongDau",
                table: "NhanVien",
                column: "TenKhongDau");

            migrationBuilder.CreateIndex(
                name: "IX_TinhThanh_ConHieuLuc_ThuTu",
                table: "TinhThanh",
                columns: new[] { "ConHieuLuc", "ThuTu" });

            migrationBuilder.CreateIndex(
                name: "IX_TinhThanh_Ma",
                table: "TinhThanh",
                column: "Ma",
                unique: true,
                filter: "[ConHieuLuc] = 1 AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_TinhThanh_SapNhapVaoId",
                table: "TinhThanh",
                column: "SapNhapVaoId");

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_TinhThanh_NoiSinhTinhThanhId",
                table: "NhanVien",
                column: "NoiSinhTinhThanhId",
                principalTable: "TinhThanh",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_TinhThanh_QueQuanTinhThanhId",
                table: "NhanVien",
                column: "QueQuanTinhThanhId",
                principalTable: "TinhThanh",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_TinhThanh_NoiSinhTinhThanhId",
                table: "NhanVien");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_TinhThanh_QueQuanTinhThanhId",
                table: "NhanVien");

            migrationBuilder.DropTable(
                name: "TinhThanh");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_NoiSinhTinhThanhId",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_QueQuanTinhThanhId",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_TenKhongDau",
                table: "NhanVien");

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "NoiSinhChiTiet",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "NoiSinhTinhThanhId",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "QueQuanTinhThanhId",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "TenKhongDau",
                table: "NhanVien");
        }
    }
}
