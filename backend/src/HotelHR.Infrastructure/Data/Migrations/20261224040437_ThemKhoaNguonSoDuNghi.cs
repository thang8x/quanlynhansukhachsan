using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemKhoaNguonSoDuNghi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaNguon",
                table: "SoDuNghi",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "KyPhepNam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    HanTon = table.Column<DateOnly>(type: "date", nullable: false),
                    ThoiDiemChotNam = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiChotNamId = table.Column<int>(type: "int", nullable: true),
                    ThoiDiemChotTon = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiChotTonId = table.Column<int>(type: "int", nullable: true),
                    KyLuongQuyDoiId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_KyPhepNam", x => x.Id);
                    table.CheckConstraint("CK_KyPhepNam_KyLuong", "[TrangThai] <> 3 OR [KyLuongQuyDoiId] IS NOT NULL");
                    table.CheckConstraint("CK_KyPhepNam_Nam", "[Nam] BETWEEN 2000 AND 2100");
                    table.ForeignKey(
                        name: "FK_KyPhepNam_KyLuong_KyLuongQuyDoiId",
                        column: x => x.KyLuongQuyDoiId,
                        principalTable: "KyLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KyPhepNamNhanVien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KyPhepNamId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    DinhMuc = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    DaCap = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    DaDung = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    TonChuyen = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    TonDaDung = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    TonQuyDoiTien = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    GioBuQuyDoi = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    GioBuDaDung = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    GioBuChuyenTien = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyPhepNamNhanVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KyPhepNamNhanVien_KyPhepNam_KyPhepNamId",
                        column: x => x.KyPhepNamId,
                        principalTable: "KyPhepNam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KyPhepNamNhanVien_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SoDuNghi_NhanVienId_MaNguon",
                table: "SoDuNghi",
                columns: new[] { "NhanVienId", "MaNguon" },
                unique: true,
                filter: "[MaNguon] IS NOT NULL AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_KyPhepNam_KyLuongQuyDoiId",
                table: "KyPhepNam",
                column: "KyLuongQuyDoiId");

            migrationBuilder.CreateIndex(
                name: "IX_KyPhepNam_Nam",
                table: "KyPhepNam",
                column: "Nam",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_KyPhepNamNhanVien_KyPhepNamId_NhanVienId",
                table: "KyPhepNamNhanVien",
                columns: new[] { "KyPhepNamId", "NhanVienId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_KyPhepNamNhanVien_NhanVienId",
                table: "KyPhepNamNhanVien",
                column: "NhanVienId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KyPhepNamNhanVien");

            migrationBuilder.DropTable(
                name: "KyPhepNam");

            migrationBuilder.DropIndex(
                name: "IX_SoDuNghi_NhanVienId_MaNguon",
                table: "SoDuNghi");

            migrationBuilder.DropColumn(
                name: "MaNguon",
                table: "SoDuNghi");
        }
    }
}
