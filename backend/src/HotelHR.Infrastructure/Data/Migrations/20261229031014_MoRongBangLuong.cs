using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoRongBangLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CanhBao",
                table: "BangLuongChiTiet",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CoCanhBaoChan",
                table: "BangLuongChiTiet",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "CongChuan",
                table: "BangLuongChiTiet",
                type: "decimal(6,2)",
                precision: 6,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CongHuongLuong",
                table: "BangLuongChiTiet",
                type: "decimal(6,2)",
                precision: 6,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CongThucTe",
                table: "BangLuongChiTiet",
                type: "decimal(6,2)",
                precision: 6,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DoanPhi",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HeSoHieuQua",
                table: "BangLuongChiTiet",
                type: "decimal(4,2)",
                precision: 4,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongHieuQua",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ThuNhapMienThue",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ThucLinhLuong",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TienSVCChiRieng",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongKhauTruKhac",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongLuongThoiGian",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongOT",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongPhuCap",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongSVC",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongThuongKhac",
                table: "BangLuongChiTiet",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "HinhThucChiSVC",
                table: "BangLuong",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "LyDoTraLai",
                table: "BangLuong",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiKhoaId",
                table: "BangLuong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiTrinhId",
                table: "BangLuong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoNhanVien",
                table: "BangLuong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ThamSoSnapshot",
                table: "BangLuong",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiDiemTrinh",
                table: "BangLuong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TongBaoHiemNLD",
                table: "BangLuong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongSVCChiRieng",
                table: "BangLuong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongThuNhap",
                table: "BangLuong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TongThueTNCN",
                table: "BangLuong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "LichSuBangLuong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BangLuongId = table.Column<int>(type: "int", nullable: false),
                    HanhDong = table.Column<int>(type: "int", nullable: false),
                    TuTrangThai = table.Column<int>(type: "int", nullable: true),
                    DenTrangThai = table.Column<int>(type: "int", nullable: false),
                    NguoiThucHienId = table.Column<int>(type: "int", nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ThongTinThem = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuBangLuong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuBangLuong_BangLuong_BangLuongId",
                        column: x => x.BangLuongId,
                        principalTable: "BangLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongChiTiet_BangLuongId_BoPhanId",
                table: "BangLuongChiTiet",
                columns: new[] { "BangLuongId", "BoPhanId" })
                .Annotation("SqlServer:Include", new[] { "ThucLinh", "TongThuNhap" });

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_NguoiKhoaId",
                table: "BangLuong",
                column: "NguoiKhoaId");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuong_NguoiTrinhId",
                table: "BangLuong",
                column: "NguoiTrinhId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuBangLuong_BangLuongId_ThoiDiem",
                table: "LichSuBangLuong",
                columns: new[] { "BangLuongId", "ThoiDiem" });

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_NguoiDung_NguoiKhoaId",
                table: "BangLuong",
                column: "NguoiKhoaId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_NguoiDung_NguoiTrinhId",
                table: "BangLuong",
                column: "NguoiTrinhId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_NguoiDung_NguoiKhoaId",
                table: "BangLuong");

            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_NguoiDung_NguoiTrinhId",
                table: "BangLuong");

            migrationBuilder.DropTable(
                name: "LichSuBangLuong");

            migrationBuilder.DropIndex(
                name: "IX_BangLuongChiTiet_BangLuongId_BoPhanId",
                table: "BangLuongChiTiet");

            migrationBuilder.DropIndex(
                name: "IX_BangLuong_NguoiKhoaId",
                table: "BangLuong");

            migrationBuilder.DropIndex(
                name: "IX_BangLuong_NguoiTrinhId",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "CanhBao",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "CoCanhBaoChan",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "CongChuan",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "CongHuongLuong",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "CongThucTe",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "DoanPhi",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "HeSoHieuQua",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "LuongHieuQua",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "ThuNhapMienThue",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "ThucLinhLuong",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TienSVCChiRieng",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongKhauTruKhac",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongLuongThoiGian",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongOT",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongPhuCap",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongSVC",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "TongThuongKhac",
                table: "BangLuongChiTiet");

            migrationBuilder.DropColumn(
                name: "HinhThucChiSVC",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "LyDoTraLai",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "NguoiKhoaId",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "NguoiTrinhId",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "SoNhanVien",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "ThamSoSnapshot",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "ThoiDiemTrinh",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongBaoHiemNLD",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongSVCChiRieng",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongThuNhap",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "TongThueTNCN",
                table: "BangLuong");
        }
    }
}
