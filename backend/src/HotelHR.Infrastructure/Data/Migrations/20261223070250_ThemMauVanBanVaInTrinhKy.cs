using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemMauVanBanVaInTrinhKy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LichSuInDaKyId",
                table: "HopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayXacNhanKy",
                table: "HopDong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiKyDaiDienId",
                table: "HopDong",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MauVanBan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LoaiVanBan = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    LoaiHopDong = table.Column<int>(type: "int", nullable: true),
                    LaMacDinh = table.Column<bool>(type: "bit", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    PhienBanHienTai = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MauVanBan", x => x.Id);
                    table.CheckConstraint("CK_MauVanBan_LoaiHopDong", "[LoaiVanBan] = 1 OR [LoaiHopDong] IS NULL");
                    table.CheckConstraint("CK_MauVanBan_PhienBan", "[PhienBanHienTai] >= 1");
                });

            migrationBuilder.CreateTable(
                name: "MauVanBanPhienBan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MauVanBanId = table.Column<int>(type: "int", nullable: false),
                    PhienBan = table.Column<int>(type: "int", nullable: false),
                    TenFile = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    KichThuoc = table.Column<long>(type: "bigint", nullable: false),
                    BamSha256 = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    DanhSachTruong = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GhiChuThayDoi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MauVanBanPhienBan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MauVanBanPhienBan_MauVanBan_MauVanBanId",
                        column: x => x.MauVanBanId,
                        principalTable: "MauVanBan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuInVanBan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HopDongId = table.Column<int>(type: "int", nullable: true),
                    PhuLucHopDongId = table.Column<int>(type: "int", nullable: true),
                    MauVanBanPhienBanId = table.Column<int>(type: "int", nullable: false),
                    NguoiKyDaiDienId = table.Column<int>(type: "int", nullable: false),
                    LanIn = table.Column<int>(type: "int", nullable: false),
                    MaTraCuu = table.Column<string>(type: "char(8)", unicode: false, fixedLength: true, maxLength: 8, nullable: false),
                    DinhDang = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    TenFile = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    KichThuoc = table.Column<long>(type: "bigint", nullable: false),
                    BamSha256 = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    DuLieuTron = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConHieuLuc = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuInVanBan", x => x.Id);
                    table.CheckConstraint("CK_LichSuInVanBan_LanIn", "[LanIn] >= 1");
                    table.CheckConstraint("CK_LichSuInVanBan_MotDoiTuong", "(CASE WHEN [HopDongId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [PhuLucHopDongId] IS NULL THEN 0 ELSE 1 END) = 1");
                    table.ForeignKey(
                        name: "FK_LichSuInVanBan_HopDong_HopDongId",
                        column: x => x.HopDongId,
                        principalTable: "HopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuInVanBan_MauVanBanPhienBan_MauVanBanPhienBanId",
                        column: x => x.MauVanBanPhienBanId,
                        principalTable: "MauVanBanPhienBan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuInVanBan_NguoiKyDaiDien_NguoiKyDaiDienId",
                        column: x => x.NguoiKyDaiDienId,
                        principalTable: "NguoiKyDaiDien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuInVanBan_PhuLucHopDong_PhuLucHopDongId",
                        column: x => x.PhuLucHopDongId,
                        principalTable: "PhuLucHopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_LichSuInDaKyId",
                table: "HopDong",
                column: "LichSuInDaKyId");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_NguoiKyDaiDienId",
                table: "HopDong",
                column: "NguoiKyDaiDienId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuInVanBan_MaTraCuu",
                table: "LichSuInVanBan",
                column: "MaTraCuu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LichSuInVanBan_MauVanBanPhienBanId",
                table: "LichSuInVanBan",
                column: "MauVanBanPhienBanId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuInVanBan_NguoiKyDaiDienId",
                table: "LichSuInVanBan",
                column: "NguoiKyDaiDienId");

            migrationBuilder.CreateIndex(
                name: "UX_LichSuInVanBan_HopDong_LanIn",
                table: "LichSuInVanBan",
                columns: new[] { "HopDongId", "LanIn" },
                unique: true,
                filter: "[HopDongId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_LichSuInVanBan_PhuLuc_LanIn",
                table: "LichSuInVanBan",
                columns: new[] { "PhuLucHopDongId", "LanIn" },
                unique: true,
                filter: "[PhuLucHopDongId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_MauVanBan_MacDinh",
                table: "MauVanBan",
                columns: new[] { "LoaiVanBan", "LoaiHopDong" },
                unique: true,
                filter: "[LaMacDinh] = 1 AND [LoaiHopDong] IS NOT NULL AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "UX_MauVanBan_MacDinhMoiLoai",
                table: "MauVanBan",
                column: "LoaiVanBan",
                unique: true,
                filter: "[LaMacDinh] = 1 AND [LoaiHopDong] IS NULL AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MauVanBanPhienBan_MauVanBanId_PhienBan",
                table: "MauVanBanPhienBan",
                columns: new[] { "MauVanBanId", "PhienBan" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_HopDong_LichSuInVanBan_LichSuInDaKyId",
                table: "HopDong",
                column: "LichSuInDaKyId",
                principalTable: "LichSuInVanBan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HopDong_NguoiKyDaiDien_NguoiKyDaiDienId",
                table: "HopDong",
                column: "NguoiKyDaiDienId",
                principalTable: "NguoiKyDaiDien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HopDong_LichSuInVanBan_LichSuInDaKyId",
                table: "HopDong");

            migrationBuilder.DropForeignKey(
                name: "FK_HopDong_NguoiKyDaiDien_NguoiKyDaiDienId",
                table: "HopDong");

            migrationBuilder.DropTable(
                name: "LichSuInVanBan");

            migrationBuilder.DropTable(
                name: "MauVanBanPhienBan");

            migrationBuilder.DropTable(
                name: "MauVanBan");

            migrationBuilder.DropIndex(
                name: "IX_HopDong_LichSuInDaKyId",
                table: "HopDong");

            migrationBuilder.DropIndex(
                name: "IX_HopDong_NguoiKyDaiDienId",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "LichSuInDaKyId",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NgayXacNhanKy",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NguoiKyDaiDienId",
                table: "HopDong");
        }
    }
}
