using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemPhanDoanOT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DaXacNhanGio",
                table: "DonTu",
                type: "bit",
                nullable: true,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "GioCongNhan",
                table: "DonTu",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LaLamLeTrongCa",
                table: "DonTu",
                type: "bit",
                nullable: true,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "NguoiXacNhanId",
                table: "DonTu",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiDiemBatDauThucTe",
                table: "DonTu",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiDiemKetThucThucTe",
                table: "DonTu",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiDiemXacNhan",
                table: "DonTu",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PhieuOTPhanDoan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonTuId = table.Column<int>(type: "int", nullable: false),
                    TuLuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DenLuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayLich = table.Column<DateOnly>(type: "date", nullable: false),
                    LoaiNgay = table.Column<int>(type: "int", nullable: false),
                    LaDem = table.Column<bool>(type: "bit", nullable: false),
                    SoGio = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    HeSo = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    LaTheoGioCongNhan = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuOTPhanDoan", x => x.Id);
                    table.CheckConstraint("CK_PhieuOTPhanDoan_SoGio", "[SoGio] > 0");
                    table.CheckConstraint("CK_PhieuOTPhanDoan_ThoiGian", "[DenLuc] > [TuLuc]");
                    table.ForeignKey(
                        name: "FK_PhieuOTPhanDoan_DonTu_DonTuId",
                        column: x => x.DonTuId,
                        principalTable: "DonTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_DonTu_GioCongNhan",
                table: "DonTu",
                sql: "[GioCongNhan] IS NULL OR [GioCongNhan] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DonTu_ThoiGianOTThucTe",
                table: "DonTu",
                sql: "[ThoiDiemKetThucThucTe] IS NULL OR [ThoiDiemKetThucThucTe] > [ThoiDiemBatDauThucTe]");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuOTPhanDoan_DonTuId",
                table: "PhieuOTPhanDoan",
                column: "DonTuId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuOTPhanDoan_NgayLich_LoaiNgay",
                table: "PhieuOTPhanDoan",
                columns: new[] { "NgayLich", "LoaiNgay" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PhieuOTPhanDoan");

            migrationBuilder.DropCheckConstraint(
                name: "CK_DonTu_GioCongNhan",
                table: "DonTu");

            migrationBuilder.DropCheckConstraint(
                name: "CK_DonTu_ThoiGianOTThucTe",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "DaXacNhanGio",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "GioCongNhan",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "LaLamLeTrongCa",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "NguoiXacNhanId",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "ThoiDiemBatDauThucTe",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "ThoiDiemKetThucThucTe",
                table: "DonTu");

            migrationBuilder.DropColumn(
                name: "ThoiDiemXacNhan",
                table: "DonTu");
        }
    }
}
