using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoRongVongDoiHopDong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DiaDiemLamViec",
                table: "HopDong",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HoSoTuyenDungId",
                table: "HopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongChinhThucDuKien",
                table: "HopDong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongHieuQua",
                table: "HopDong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "LyDoChamDutLoai",
                table: "HopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoHuy",
                table: "HopDong",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoTraLai",
                table: "HopDong",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayDuyet",
                table: "HopDong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiDuyetId",
                table: "HopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguonTao",
                table: "HopDong",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "QuyetDinhChamDutId",
                table: "HopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThoiGioLamViec",
                table: "HopDong",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LichSuXuLyHopDong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HopDongId = table.Column<int>(type: "int", nullable: true),
                    PhuLucHopDongId = table.Column<int>(type: "int", nullable: true),
                    HanhDong = table.Column<int>(type: "int", nullable: false),
                    TuTrangThai = table.Column<int>(type: "int", nullable: true),
                    DenTrangThai = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_LichSuXuLyHopDong", x => x.Id);
                    table.CheckConstraint("CK_LichSuXuLyHopDong_MotDoiTuong", "(CASE WHEN [HopDongId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [PhuLucHopDongId] IS NULL THEN 0 ELSE 1 END) = 1");
                    table.ForeignKey(
                        name: "FK_LichSuXuLyHopDong_HopDong_HopDongId",
                        column: x => x.HopDongId,
                        principalTable: "HopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuXuLyHopDong_NguoiDung_NguoiThucHienId",
                        column: x => x.NguoiThucHienId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuXuLyHopDong_PhuLucHopDong_PhuLucHopDongId",
                        column: x => x.PhuLucHopDongId,
                        principalTable: "PhuLucHopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_HoSoTuyenDungId",
                table: "HopDong",
                column: "HoSoTuyenDungId");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_NguoiDuyetId",
                table: "HopDong",
                column: "NguoiDuyetId");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_NhanVien_NgayHieuLuc",
                table: "HopDong",
                columns: new[] { "NhanVienId", "NgayHieuLuc" });

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_QuyetDinhChamDutId",
                table: "HopDong",
                column: "QuyetDinhChamDutId");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_TrangThai_NgayHetHan",
                table: "HopDong",
                columns: new[] { "TrangThai", "NgayHetHan" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDong_LuongHieuQua",
                table: "HopDong",
                sql: "[LuongHieuQua] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDong_ThuViec",
                table: "HopDong",
                sql: "[Loai] <> 1 OR [LuongChinhThucDuKien] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuXuLyHopDong_HopDongId_ThoiDiem",
                table: "LichSuXuLyHopDong",
                columns: new[] { "HopDongId", "ThoiDiem" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuXuLyHopDong_NguoiThucHienId",
                table: "LichSuXuLyHopDong",
                column: "NguoiThucHienId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuXuLyHopDong_PhuLucHopDongId_ThoiDiem",
                table: "LichSuXuLyHopDong",
                columns: new[] { "PhuLucHopDongId", "ThoiDiem" });

            migrationBuilder.AddForeignKey(
                name: "FK_HopDong_HoSoTuyenDung_HoSoTuyenDungId",
                table: "HopDong",
                column: "HoSoTuyenDungId",
                principalTable: "HoSoTuyenDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HopDong_NguoiDung_NguoiDuyetId",
                table: "HopDong",
                column: "NguoiDuyetId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HopDong_QuyetDinhNhanSu_QuyetDinhChamDutId",
                table: "HopDong",
                column: "QuyetDinhChamDutId",
                principalTable: "QuyetDinhNhanSu",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HopDong_HoSoTuyenDung_HoSoTuyenDungId",
                table: "HopDong");

            migrationBuilder.DropForeignKey(
                name: "FK_HopDong_NguoiDung_NguoiDuyetId",
                table: "HopDong");

            migrationBuilder.DropForeignKey(
                name: "FK_HopDong_QuyetDinhNhanSu_QuyetDinhChamDutId",
                table: "HopDong");

            migrationBuilder.DropTable(
                name: "LichSuXuLyHopDong");

            migrationBuilder.DropIndex(
                name: "IX_HopDong_HoSoTuyenDungId",
                table: "HopDong");

            migrationBuilder.DropIndex(
                name: "IX_HopDong_NguoiDuyetId",
                table: "HopDong");

            migrationBuilder.DropIndex(
                name: "IX_HopDong_NhanVien_NgayHieuLuc",
                table: "HopDong");

            migrationBuilder.DropIndex(
                name: "IX_HopDong_QuyetDinhChamDutId",
                table: "HopDong");

            migrationBuilder.DropIndex(
                name: "IX_HopDong_TrangThai_NgayHetHan",
                table: "HopDong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDong_LuongHieuQua",
                table: "HopDong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDong_ThuViec",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "DiaDiemLamViec",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "HoSoTuyenDungId",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "LuongChinhThucDuKien",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "LuongHieuQua",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "LyDoChamDutLoai",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "LyDoHuy",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "LyDoTraLai",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NgayDuyet",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NguoiDuyetId",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NguonTao",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "QuyetDinhChamDutId",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "ThoiGioLamViec",
                table: "HopDong");
        }
    }
}
