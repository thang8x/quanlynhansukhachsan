using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemNenTangHopDong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LuongToiThieuVung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vung = table.Column<int>(type: "int", nullable: false),
                    MucThang = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MucGio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayHieuLuc = table.Column<DateOnly>(type: "date", nullable: false),
                    CanCu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LuongToiThieuVung", x => x.Id);
                    table.CheckConstraint("CK_LuongToiThieuVung_Muc", "[MucThang] > 0 AND [MucGio] > 0");
                    table.CheckConstraint("CK_LuongToiThieuVung_Vung", "[Vung] BETWEEN 1 AND 4");
                });

            migrationBuilder.CreateTable(
                name: "NguoiKyDaiDien",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ChucVu = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: true),
                    LaDaiDienPhapLuat = table.Column<bool>(type: "bit", nullable: false),
                    SoGiayUyQuyen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NgayUyQuyen = table.Column<DateOnly>(type: "date", nullable: true),
                    HieuLucTu = table.Column<DateOnly>(type: "date", nullable: false),
                    HieuLucDen = table.Column<DateOnly>(type: "date", nullable: true),
                    LaMacDinh = table.Column<bool>(type: "bit", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiKyDaiDien", x => x.Id);
                    table.CheckConstraint("CK_NguoiKyDaiDien_HieuLuc", "[HieuLucDen] IS NULL OR [HieuLucDen] >= [HieuLucTu]");
                    table.CheckConstraint("CK_NguoiKyDaiDien_UyQuyen", "[LaDaiDienPhapLuat] = 1 OR [SoGiayUyQuyen] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_NguoiKyDaiDien_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThongTinDonVi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TenPhapNhan = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TenVietTat = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaSoThue = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DienThoai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    SoTaiKhoan = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NganHang = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Vung = table.Column<int>(type: "int", nullable: false),
                    DiaDiemLamViecMacDinh = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ThoiGioLamViecMacDinh = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongTinDonVi", x => x.Id);
                    table.CheckConstraint("CK_ThongTinDonVi_MotDong", "[Id] = 1");
                });

            migrationBuilder.InsertData(
                table: "LoaiPhuCap",
                columns: new[] { "Id", "CachTinh", "ChiuThue", "DaXoa", "DangHoatDong", "Ma", "MucMienThue", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten", "TinhBaoHiem" },
                values: new object[,]
                {
                    { 1, 2, true, false, true, "AN_CA", 730000m, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp ăn ca", false },
                    { 2, 1, true, false, true, "XANG_XE", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp xăng xe", false },
                    { 3, 1, true, false, true, "DIEN_THOAI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp điện thoại", false },
                    { 4, 1, true, false, true, "TRACH_NHIEM", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp trách nhiệm", true },
                    { 5, 1, true, false, true, "DOC_HAI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp độc hại", true },
                    { 6, 1, true, false, true, "NGOAI_NGU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp ngoại ngữ", false }
                });

            migrationBuilder.InsertData(
                table: "LuongToiThieuVung",
                columns: new[] { "Id", "CanCu", "DaXoa", "MucGio", "MucThang", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao", "Vung" },
                values: new object[,]
                {
                    { 1, "Nghị định 74/2024/NĐ-CP", false, 23800m, 4960000m, null, new DateOnly(2024, 7, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1 },
                    { 2, "Nghị định 74/2024/NĐ-CP", false, 21200m, 4410000m, null, new DateOnly(2024, 7, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2 },
                    { 3, "Nghị định 74/2024/NĐ-CP", false, 18600m, 3860000m, null, new DateOnly(2024, 7, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3 },
                    { 4, "Nghị định 74/2024/NĐ-CP", false, 16600m, 3450000m, null, new DateOnly(2024, 7, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 4 },
                    { 5, "Nghị định 293/2025/NĐ-CP", false, 25500m, 5310000m, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1 },
                    { 6, "Nghị định 293/2025/NĐ-CP", false, 22700m, 4730000m, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2 },
                    { 7, "Nghị định 293/2025/NĐ-CP", false, 20000m, 4140000m, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3 },
                    { 8, "Nghị định 293/2025/NĐ-CP", false, 17800m, 3700000m, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 4 }
                });

            migrationBuilder.InsertData(
                table: "Quyen",
                columns: new[] { "Id", "CoPhamVi", "Ma", "PhanHe", "Ten" },
                values: new object[,]
                {
                    { 49, false, "HOP_DONG.DUYET", "Hợp đồng", "Duyệt / trả lại hợp đồng, phụ lục" },
                    { 50, false, "MAU_VAN_BAN.QUAN_LY", "Hợp đồng", "Quản lý mẫu văn bản, người ký đại diện" },
                    { 51, true, "HOP_DONG.XEM_LUONG", "Hợp đồng", "Xem lương, phụ cấp trong hợp đồng" }
                });

            migrationBuilder.InsertData(
                table: "ThamSoHeThong",
                columns: new[] { "Id", "DaXoa", "GiaTri", "Ma", "MoTa", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao" },
                values: new object[,]
                {
                    { 6, false, "30", "HD_CANH_BAO_HET_HAN_NGAY", "Số ngày trước hạn để cảnh báo hợp đồng / thử việc sắp hết hạn", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 7, false, "2", "HD_XDTH_SO_LAN_TOI_DA", "Số hợp đồng xác định thời hạn liên tiếp tối đa", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 8, false, "36", "HD_XDTH_THOI_HAN_TOI_DA_THANG", "Thời hạn tối đa hợp đồng xác định thời hạn (tháng)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 9, false, "85", "HD_TY_LE_LUONG_THU_VIEC", "Lương thử việc tối thiểu (% lương chính thức)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 10, false, "false", "HD_THU_VIEC_DONG_BH", "Hợp đồng thử việc riêng có đóng BHXH (true/false)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 11, false, "HD-{yyyy}-{00000}", "HD_DINH_DANG_SO", "Mẫu số hợp đồng", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 12, false, "{SoHD}/PL-{00}", "HD_DINH_DANG_SO_PHU_LUC", "Mẫu số phụ lục hợp đồng", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" }
                });

            migrationBuilder.InsertData(
                table: "ThongTinDonVi",
                columns: new[] { "Id", "DaXoa", "DiaChi", "DiaDiemLamViecMacDinh", "DienThoai", "Email", "MaSoThue", "NganHang", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "SoTaiKhoan", "TenPhapNhan", "TenVietTat", "ThoiGioLamViecMacDinh", "Vung" },
                values: new object[] { 1, false, null, null, null, null, null, null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, "", null, null, 1 });

            migrationBuilder.InsertData(
                table: "VaiTroQuyen",
                columns: new[] { "Id", "DaXoa", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "PhamVi", "QuyenId", "VaiTroId" },
                values: new object[,]
                {
                    { 130, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 49, 5 },
                    { 131, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 50, 1 },
                    { 132, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 50, 2 },
                    { 133, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 51, 1 },
                    { 134, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 51, 2 },
                    { 135, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 51, 4 },
                    { 136, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 51, 5 },
                    { 137, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 51, 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_LuongToiThieuVung_Vung_NgayHieuLuc",
                table: "LuongToiThieuVung",
                columns: new[] { "Vung", "NgayHieuLuc" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiKyDaiDien_NhanVienId",
                table: "NguoiKyDaiDien",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "UX_NguoiKyDaiDien_MacDinh",
                table: "NguoiKyDaiDien",
                column: "LaMacDinh",
                unique: true,
                filter: "[LaMacDinh] = 1 AND [DaXoa] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LuongToiThieuVung");

            migrationBuilder.DropTable(
                name: "NguoiKyDaiDien");

            migrationBuilder.DropTable(
                name: "ThongTinDonVi");

            migrationBuilder.DeleteData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 51);
        }
    }
}
