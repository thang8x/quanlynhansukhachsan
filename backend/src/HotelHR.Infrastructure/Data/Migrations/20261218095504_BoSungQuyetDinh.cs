using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class BoSungQuyetDinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_QuyetDinhNhanSu_SoQuyetDinh",
                table: "QuyetDinhNhanSu");

            migrationBuilder.AlterColumn<string>(
                name: "SoQuyetDinh",
                table: "QuyetDinhNhanSu",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "NgayKy",
                table: "QuyetDinhNhanSu",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<string>(
                name: "LoiApDung",
                table: "QuyetDinhNhanSu",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoHuy",
                table: "QuyetDinhNhanSu",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LyDoNghiViecId",
                table: "QuyetDinhNhanSu",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NhomLaoDongMoi",
                table: "QuyetDinhNhanSu",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SoTien",
                table: "QuyetDinhNhanSu",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenFileBanScan",
                table: "QuyetDinhNhanSu",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_LyDoNghiViecId",
                table: "QuyetDinhNhanSu",
                column: "LyDoNghiViecId");

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_SoQuyetDinh",
                table: "QuyetDinhNhanSu",
                column: "SoQuyetDinh",
                unique: true,
                filter: "[SoQuyetDinh] IS NOT NULL AND [DaXoa] = 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuyetDinhNhanSu_DaKyCoSo",
                table: "QuyetDinhNhanSu",
                sql: "[TrangThai] NOT IN (2, 3) OR ([SoQuyetDinh] IS NOT NULL AND [NgayKy] IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuyetDinhNhanSu_SoTien",
                table: "QuyetDinhNhanSu",
                sql: "[SoTien] IS NULL OR [SoTien] >= 0");

            migrationBuilder.AddForeignKey(
                name: "FK_QuyetDinhNhanSu_DanhMuc_LyDoNghiViecId",
                table: "QuyetDinhNhanSu",
                column: "LyDoNghiViecId",
                principalTable: "DanhMuc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuyetDinhNhanSu_DanhMuc_LyDoNghiViecId",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropIndex(
                name: "IX_QuyetDinhNhanSu_LyDoNghiViecId",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropIndex(
                name: "IX_QuyetDinhNhanSu_SoQuyetDinh",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuyetDinhNhanSu_DaKyCoSo",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuyetDinhNhanSu_SoTien",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropColumn(
                name: "LoiApDung",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropColumn(
                name: "LyDoHuy",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropColumn(
                name: "LyDoNghiViecId",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropColumn(
                name: "NhomLaoDongMoi",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropColumn(
                name: "SoTien",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropColumn(
                name: "TenFileBanScan",
                table: "QuyetDinhNhanSu");

            migrationBuilder.AlterColumn<string>(
                name: "SoQuyetDinh",
                table: "QuyetDinhNhanSu",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "NgayKy",
                table: "QuyetDinhNhanSu",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuyetDinhNhanSu_SoQuyetDinh",
                table: "QuyetDinhNhanSu",
                column: "SoQuyetDinh",
                unique: true,
                filter: "[DaXoa] = 0");
        }
    }
}
