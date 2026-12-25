using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoRongDonNghiPhep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BuoiBatDau",
                table: "DonTu",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BuoiKetThuc",
                table: "DonTu",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoaiNghiPhepId",
                table: "DonTu",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiLapId",
                table: "DonTu",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaiLieuId",
                table: "DonTu",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DonNghiPhepNgay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonTuId = table.Column<int>(type: "int", nullable: false),
                    Ngay = table.Column<DateOnly>(type: "date", nullable: false),
                    Buoi = table.Column<int>(type: "int", nullable: false),
                    SoNgay = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: false),
                    SoGio = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonNghiPhepNgay", x => x.Id);
                    table.CheckConstraint("CK_DonNghiPhepNgay_SoLuong", "[SoNgay] > 0 AND [SoNgay] <= 1 AND ([SoGio] IS NULL OR [SoGio] >= 0)");
                    table.ForeignKey(
                        name: "FK_DonNghiPhepNgay_DonTu_DonTuId",
                        column: x => x.DonTuId,
                        principalTable: "DonTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_LoaiNghiPhepId",
                table: "DonTu",
                column: "LoaiNghiPhepId");

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_NguoiLapId",
                table: "DonTu",
                column: "NguoiLapId");

            migrationBuilder.CreateIndex(
                name: "IX_DonTu_TaiLieuId",
                table: "DonTu",
                column: "TaiLieuId");

            migrationBuilder.CreateIndex(
                name: "IX_DonNghiPhepNgay_DonTuId_Ngay",
                table: "DonNghiPhepNgay",
                columns: new[] { "DonTuId", "Ngay" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DonNghiPhepNgay_Ngay",
                table: "DonNghiPhepNgay",
                column: "Ngay");

            migrationBuilder.AddForeignKey(
                name: "FK_DonTu_LoaiNghiPhep_LoaiNghiPhepId",
                table: "DonTu",
                column: "LoaiNghiPhepId",
                principalTable: "LoaiNghiPhep",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DonTu_NhanVien_NguoiLapId",
                table: "DonTu",
                column: "NguoiLapId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DonTu_TaiLieu_TaiLieuId",
                table: "DonTu",
                column: "TaiLieuId",
                principalTable: "TaiLieu",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DonTu_LoaiNghiPhep_LoaiNghiPhepId",
                table: "DonTu");

            migrationBuilder.DropForeignKey(
                name: "FK_DonTu_NhanVien_NguoiLapId",
                table: "DonTu");

            migrationBuilder.DropForeignKey(
                name: "FK_DonTu_TaiLieu_TaiLieuId",
                table: "DonTu");

            migrationBuilder.DropTable(
                name: "DonNghiPhepNgay");

            migrationBuilder.DropIndex(
                name: "IX_DonTu_LoaiNghiPhepId",
                table: "DonTu");

            migrationBuilder.DropIndex(
                name: "IX_DonTu_NguoiLapId",
                table: "DonTu");

            migrationBuilder.DropIndex(
                name: "IX_DonTu_TaiLieuId",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "BuoiBatDau",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "BuoiKetThuc",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "LoaiNghiPhepId",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "NguoiLapId",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "TaiLieuId",
                table: "DonTu");
        }
    }
}
