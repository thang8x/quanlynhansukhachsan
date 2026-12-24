using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoRongPhuLucHopDong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_QuyetDinhPhuCap_SoTien",
                table: "QuyetDinhPhuCap");

            migrationBuilder.DropIndex(
                name: "IX_PhuLucHopDong_HopDongId_NgayHieuLuc",
                table: "PhuLucHopDong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PhuLucHopDong_Luong",
                table: "PhuLucHopDong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDongPhuCap_TyLe",
                table: "HopDongPhuCap");

            migrationBuilder.AlterColumn<decimal>(
                name: "SoTienMoi",
                table: "QuyetDinhPhuCap",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AddColumn<decimal>(
                name: "TyLeMoi",
                table: "QuyetDinhPhuCap",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongHieuQuaMoi",
                table: "QuyetDinhNhanSu",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoiDung",
                table: "PhuLucHopDong",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LichSuInDaKyId",
                table: "PhuLucHopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongHieuQuaMoi",
                table: "PhuLucHopDong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoHuy",
                table: "PhuLucHopDong",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoTraLai",
                table: "PhuLucHopDong",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayDuyet",
                table: "PhuLucHopDong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayXacNhanKy",
                table: "PhuLucHopDong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiDuyetId",
                table: "PhuLucHopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiKyDaiDienId",
                table: "PhuLucHopDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguonTao",
                table: "PhuLucHopDong",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "SoThuTu",
                table: "PhuLucHopDong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TrangThai",
                table: "PhuLucHopDong",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "PhuLucPhuCapDeXuat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhuLucHopDongId = table.Column<int>(type: "int", nullable: false),
                    LoaiPhuCapId = table.Column<int>(type: "int", nullable: false),
                    SoTienMoi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    TyLeMoi = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuLucPhuCapDeXuat", x => x.Id);
                    table.CheckConstraint("CK_PhuLucPhuCapDeXuat_GiaTri", "([SoTienMoi] IS NULL OR [SoTienMoi] >= 0) AND ([TyLeMoi] IS NULL OR [TyLeMoi] >= 0)");
                    table.CheckConstraint("CK_PhuLucPhuCapDeXuat_MotGiaTri", "([SoTienMoi] IS NULL AND [TyLeMoi] IS NOT NULL) OR ([SoTienMoi] IS NOT NULL AND [TyLeMoi] IS NULL)");
                    table.ForeignKey(
                        name: "FK_PhuLucPhuCapDeXuat_LoaiPhuCap_LoaiPhuCapId",
                        column: x => x.LoaiPhuCapId,
                        principalTable: "LoaiPhuCap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhuLucPhuCapDeXuat_PhuLucHopDong_PhuLucHopDongId",
                        column: x => x.PhuLucHopDongId,
                        principalTable: "PhuLucHopDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuyetDinhPhuCap_MotGiaTri",
                table: "QuyetDinhPhuCap",
                sql: "([SoTienMoi] IS NULL AND [TyLeMoi] IS NOT NULL) OR ([SoTienMoi] IS NOT NULL AND [TyLeMoi] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuyetDinhPhuCap_SoTien",
                table: "QuyetDinhPhuCap",
                sql: "([SoTienMoi] IS NULL OR [SoTienMoi] >= 0) AND ([TyLeMoi] IS NULL OR [TyLeMoi] >= 0)");

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucHopDong_LichSuInDaKyId",
                table: "PhuLucHopDong",
                column: "LichSuInDaKyId");

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucHopDong_NguoiDuyetId",
                table: "PhuLucHopDong",
                column: "NguoiDuyetId");

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucHopDong_NguoiKyDaiDienId",
                table: "PhuLucHopDong",
                column: "NguoiKyDaiDienId");

            migrationBuilder.CreateIndex(
                name: "UX_PhuLuc_HopDong_NgayHieuLuc",
                table: "PhuLucHopDong",
                columns: new[] { "HopDongId", "NgayHieuLuc" },
                unique: true,
                filter: "[TrangThai] <> 8 AND [DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "UX_PhuLuc_HopDong_SoThuTu",
                table: "PhuLucHopDong",
                columns: new[] { "HopDongId", "SoThuTu" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_PhuLucHopDong_Luong",
                table: "PhuLucHopDong",
                sql: "([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0) AND ([LuongHieuQuaMoi] IS NULL OR [LuongHieuQuaMoi] >= 0)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDongPhuCap_TyLe",
                table: "HopDongPhuCap",
                sql: "[TyLe] IS NULL OR [TyLe] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucPhuCapDeXuat_LoaiPhuCapId",
                table: "PhuLucPhuCapDeXuat",
                column: "LoaiPhuCapId");

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucPhuCapDeXuat_PhuLucHopDongId_LoaiPhuCapId",
                table: "PhuLucPhuCapDeXuat",
                columns: new[] { "PhuLucHopDongId", "LoaiPhuCapId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_PhuLucHopDong_LichSuInVanBan_LichSuInDaKyId",
                table: "PhuLucHopDong",
                column: "LichSuInDaKyId",
                principalTable: "LichSuInVanBan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhuLucHopDong_NguoiDung_NguoiDuyetId",
                table: "PhuLucHopDong",
                column: "NguoiDuyetId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhuLucHopDong_NguoiKyDaiDien_NguoiKyDaiDienId",
                table: "PhuLucHopDong",
                column: "NguoiKyDaiDienId",
                principalTable: "NguoiKyDaiDien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(DinhNghiaView.BocExec(DinhNghiaView.TaoLuongApDung));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(DinhNghiaView.XoaLuongApDung);

            migrationBuilder.DropForeignKey(
                name: "FK_PhuLucHopDong_LichSuInVanBan_LichSuInDaKyId",
                table: "PhuLucHopDong");

            migrationBuilder.DropForeignKey(
                name: "FK_PhuLucHopDong_NguoiDung_NguoiDuyetId",
                table: "PhuLucHopDong");

            migrationBuilder.DropForeignKey(
                name: "FK_PhuLucHopDong_NguoiKyDaiDien_NguoiKyDaiDienId",
                table: "PhuLucHopDong");

            migrationBuilder.DropTable(
                name: "PhuLucPhuCapDeXuat");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuyetDinhPhuCap_MotGiaTri",
                table: "QuyetDinhPhuCap");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuyetDinhPhuCap_SoTien",
                table: "QuyetDinhPhuCap");

            migrationBuilder.DropIndex(
                name: "IX_PhuLucHopDong_LichSuInDaKyId",
                table: "PhuLucHopDong");

            migrationBuilder.DropIndex(
                name: "IX_PhuLucHopDong_NguoiDuyetId",
                table: "PhuLucHopDong");

            migrationBuilder.DropIndex(
                name: "IX_PhuLucHopDong_NguoiKyDaiDienId",
                table: "PhuLucHopDong");

            migrationBuilder.DropIndex(
                name: "UX_PhuLuc_HopDong_NgayHieuLuc",
                table: "PhuLucHopDong");

            migrationBuilder.DropIndex(
                name: "UX_PhuLuc_HopDong_SoThuTu",
                table: "PhuLucHopDong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PhuLucHopDong_Luong",
                table: "PhuLucHopDong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDongPhuCap_TyLe",
                table: "HopDongPhuCap");

            migrationBuilder.DropColumn(
                name: "TyLeMoi",
                table: "QuyetDinhPhuCap");

            migrationBuilder.DropColumn(
                name: "LuongHieuQuaMoi",
                table: "QuyetDinhNhanSu");

            migrationBuilder.DropColumn(
                name: "LichSuInDaKyId",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "LuongHieuQuaMoi",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "LyDoHuy",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "LyDoTraLai",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "NgayDuyet",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "NgayXacNhanKy",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "NguoiDuyetId",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "NguoiKyDaiDienId",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "NguonTao",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "SoThuTu",
                table: "PhuLucHopDong");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "PhuLucHopDong");

            migrationBuilder.AlterColumn<decimal>(
                name: "SoTienMoi",
                table: "QuyetDinhPhuCap",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoiDung",
                table: "PhuLucHopDong",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuyetDinhPhuCap_SoTien",
                table: "QuyetDinhPhuCap",
                sql: "[SoTienMoi] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_PhuLucHopDong_HopDongId_NgayHieuLuc",
                table: "PhuLucHopDong",
                columns: new[] { "HopDongId", "NgayHieuLuc" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_PhuLucHopDong_Luong",
                table: "PhuLucHopDong",
                sql: "([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDongPhuCap_TyLe",
                table: "HopDongPhuCap",
                sql: "[TyLe] IS NULL OR [TyLe] > 0");
        }
    }
}
