using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class DinhBienTheoMua : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DinhBien_BoPhanId_CaId_LoaiNgay",
                table: "DinhBien");

            migrationBuilder.AddColumn<int>(
                name: "MuaKinhDoanhId",
                table: "DinhBien",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DinhMucNangSuat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    ChiSoDan = table.Column<int>(type: "int", nullable: false),
                    NangSuatMoiNguoiCa = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    HieuLucTu = table.Column<DateOnly>(type: "date", nullable: false),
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
                    table.PrimaryKey("PK_DinhMucNangSuat", x => x.Id);
                    table.CheckConstraint("CK_DinhMucNangSuat_NangSuat", "[NangSuatMoiNguoiCa] > 0");
                    table.ForeignKey(
                        name: "FK_DinhMucNangSuat_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KeHoachCongSuat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ngay = table.Column<DateOnly>(type: "date", nullable: false),
                    SoPhongBan = table.Column<int>(type: "int", nullable: false),
                    SoPhongTra = table.Column<int>(type: "int", nullable: true),
                    SoKhach = table.Column<int>(type: "int", nullable: true),
                    SoSuatAn = table.Column<int>(type: "int", nullable: true),
                    LaThucTe = table.Column<bool>(type: "bit", nullable: false),
                    Nguon = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeHoachCongSuat", x => x.Id);
                    table.CheckConstraint("CK_KeHoachCongSuat_SoKhongAm", "[SoPhongBan] >= 0 AND ([SoPhongTra] IS NULL OR [SoPhongTra] >= 0) AND ([SoKhach] IS NULL OR [SoKhach] >= 0) AND ([SoSuatAn] IS NULL OR [SoSuatAn] >= 0)");
                });

            migrationBuilder.CreateTable(
                name: "MuaKinhDoanh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TuNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    DenNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    UuTien = table.Column<int>(type: "int", nullable: false),
                    LapHangNam = table.Column<bool>(type: "bit", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    MauHienThi = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuaKinhDoanh", x => x.Id);
                    table.CheckConstraint("CK_MuaKinhDoanh_Khoang", "[LapHangNam] = 1 OR [TuNgay] <= [DenNgay]");
                });

            migrationBuilder.CreateTable(
                name: "DinhMucNangSuatCa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DinhMucNangSuatId = table.Column<int>(type: "int", nullable: false),
                    CaId = table.Column<int>(type: "int", nullable: false),
                    TyLePhanBo = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    SanToiThieu = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DinhMucNangSuatCa", x => x.Id);
                    table.CheckConstraint("CK_DinhMucNangSuatCa_GiaTri", "[TyLePhanBo] >= 0 AND [TyLePhanBo] <= 100 AND [SanToiThieu] >= 0");
                    table.ForeignKey(
                        name: "FK_DinhMucNangSuatCa_Ca_CaId",
                        column: x => x.CaId,
                        principalTable: "Ca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DinhMucNangSuatCa_DinhMucNangSuat_DinhMucNangSuatId",
                        column: x => x.DinhMucNangSuatId,
                        principalTable: "DinhMucNangSuat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuApDungDinhBien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    MuaKinhDoanhId = table.Column<int>(type: "int", nullable: true),
                    NguoiApDungId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoiDungJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuApDungDinhBien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuApDungDinhBien_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuApDungDinhBien_MuaKinhDoanh_MuaKinhDoanhId",
                        column: x => x.MuaKinhDoanhId,
                        principalTable: "MuaKinhDoanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ThamSoHeThong",
                columns: new[] { "Id", "DaXoa", "GiaTri", "Ma", "MoTa", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao" },
                values: new object[,]
                {
                    { 52, false, "80", "DINH_BIEN_PHAN_VI", "Phân vị dùng khi đề xuất định biên mùa (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 53, false, "10", "DINH_BIEN_NGUONG_THIEU_NS", "Tỉ lệ thiếu khả năng nhân sự để cảnh báo (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 54, false, "8", "HIEU_CHINH_SO_TUAN", "Số tuần gần nhất dùng hiệu chỉnh định mức năng suất", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 55, false, "5", "PHAN_CA_TU_DONG_GIOI_HAN_GIAY", "Giới hạn thời gian chạy phân ca tự động (giây)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DinhBien_BoPhanId_CaId_LoaiNgay_MuaKinhDoanhId",
                table: "DinhBien",
                columns: new[] { "BoPhanId", "CaId", "LoaiNgay", "MuaKinhDoanhId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DinhBien_MuaKinhDoanhId",
                table: "DinhBien",
                column: "MuaKinhDoanhId");

            migrationBuilder.CreateIndex(
                name: "IX_DinhMucNangSuat_BoPhanId_HieuLucTu",
                table: "DinhMucNangSuat",
                columns: new[] { "BoPhanId", "HieuLucTu" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DinhMucNangSuatCa_CaId",
                table: "DinhMucNangSuatCa",
                column: "CaId");

            migrationBuilder.CreateIndex(
                name: "IX_DinhMucNangSuatCa_DinhMucNangSuatId_CaId",
                table: "DinhMucNangSuatCa",
                columns: new[] { "DinhMucNangSuatId", "CaId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_KeHoachCongSuat_Ngay_LaThucTe",
                table: "KeHoachCongSuat",
                columns: new[] { "Ngay", "LaThucTe" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuApDungDinhBien_BoPhanId_ThoiDiem",
                table: "LichSuApDungDinhBien",
                columns: new[] { "BoPhanId", "ThoiDiem" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuApDungDinhBien_MuaKinhDoanhId",
                table: "LichSuApDungDinhBien",
                column: "MuaKinhDoanhId");

            migrationBuilder.CreateIndex(
                name: "IX_MuaKinhDoanh_Ma",
                table: "MuaKinhDoanh",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_DinhBien_MuaKinhDoanh_MuaKinhDoanhId",
                table: "DinhBien",
                column: "MuaKinhDoanhId",
                principalTable: "MuaKinhDoanh",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DinhBien_MuaKinhDoanh_MuaKinhDoanhId",
                table: "DinhBien");

            migrationBuilder.DropTable(
                name: "DinhMucNangSuatCa");

            migrationBuilder.DropTable(
                name: "KeHoachCongSuat");

            migrationBuilder.DropTable(
                name: "LichSuApDungDinhBien");

            migrationBuilder.DropTable(
                name: "DinhMucNangSuat");

            migrationBuilder.DropTable(
                name: "MuaKinhDoanh");

            migrationBuilder.DropIndex(
                name: "IX_DinhBien_BoPhanId_CaId_LoaiNgay_MuaKinhDoanhId",
                table: "DinhBien");

            migrationBuilder.DropIndex(
                name: "IX_DinhBien_MuaKinhDoanhId",
                table: "DinhBien");

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DropColumn(
                name: "MuaKinhDoanhId",
                table: "DinhBien");

            migrationBuilder.CreateIndex(
                name: "IX_DinhBien_BoPhanId_CaId_LoaiNgay",
                table: "DinhBien",
                columns: new[] { "BoPhanId", "CaId", "LoaiNgay" },
                unique: true,
                filter: "[DaXoa] = 0");
        }
    }
}
