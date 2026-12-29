using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemCauHinhVaBienDongLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KyGocId",
                table: "BienDongLuong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanTinhLai",
                table: "BangLuong",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "HeSoHieuQuaThang",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KyLuongId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    HeSo = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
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
                    table.PrimaryKey("PK_HeSoHieuQuaThang", x => x.Id);
                    table.CheckConstraint("CK_HeSoHieuQuaThang_HeSo", "[HeSo] BETWEEN 0 AND 2");
                    table.ForeignKey(
                        name: "FK_HeSoHieuQuaThang_KyLuong_KyLuongId",
                        column: x => x.KyLuongId,
                        principalTable: "KyLuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HeSoHieuQuaThang_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "BieuThueTNCN",
                columns: new[] { "Id", "Bac", "DaXoa", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao", "ThuNhapDen", "ThuNhapTu", "ThueSuat" },
                values: new object[,]
                {
                    { 1, 1, false, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 10000000m, 0m, 5m },
                    { 2, 2, false, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 30000000m, 10000000m, 10m },
                    { 3, 3, false, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 60000000m, 30000000m, 20m },
                    { 4, 4, false, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 100000000m, 60000000m, 30m },
                    { 5, 5, false, null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 100000000m, 35m }
                });

            migrationBuilder.InsertData(
                table: "KhoanLuong",
                columns: new[] { "Id", "CachTinh", "ChiuThue", "CongThuc", "DaXoa", "DangHoatDong", "LaHeThong", "Loai", "Ma", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten", "ThuTuHienThi", "TinhBaoHiem" },
                values: new object[,]
                {
                    { 1, 2, true, null, false, true, true, 1, "LUONG_TG", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lương thời gian", 10, false },
                    { 2, 2, true, null, false, true, true, 1, "LUONG_HQ", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lương hiệu quả", 20, false },
                    { 3, 2, true, null, false, true, true, 1, "OT_150", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Làm thêm ngày thường", 30, false },
                    { 4, 2, true, null, false, true, true, 1, "OT_200", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Làm thêm ngày nghỉ tuần", 31, false },
                    { 5, 2, true, null, false, true, true, 1, "OT_300", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Làm thêm ngày lễ, Tết", 32, false },
                    { 6, 2, true, null, false, true, true, 1, "OT_DEM", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Làm thêm ban đêm", 33, false },
                    { 7, 2, false, null, false, true, true, 1, "OT_CHENH_NGHI_BU", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chênh lệch làm thêm nghỉ bù", 34, false },
                    { 8, 2, true, null, false, true, true, 1, "PC_DEM", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp làm đêm", 40, false },
                    { 9, 2, true, null, false, true, true, 1, "PC_AN_CA", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp ăn ca", 50, false },
                    { 10, 2, true, null, false, true, true, 1, "PC_XANG_XE", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp xăng xe", 51, false },
                    { 11, 2, true, null, false, true, true, 1, "PC_DIEN_THOAI", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp điện thoại", 52, false },
                    { 12, 2, true, null, false, true, true, 1, "PC_TRACH_NHIEM", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp trách nhiệm", 53, true },
                    { 13, 2, true, null, false, true, true, 1, "PC_DOC_HAI", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp độc hại", 54, true },
                    { 14, 2, true, null, false, true, true, 1, "PC_NGOAI_NGU", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phụ cấp ngoại ngữ", 55, false },
                    { 15, 2, true, null, false, true, true, 1, "SVC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Service charge", 70, false },
                    { 16, 2, true, null, false, true, true, 1, "THANH_TOAN_PHEP", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Thanh toán phép năm chưa nghỉ", 80, false },
                    { 17, 2, true, null, false, true, true, 1, "THANH_TOAN_NGHI_BU", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Thanh toán giờ nghỉ bù", 81, false },
                    { 18, 2, true, null, false, true, true, 1, "QUY_DOI_PHEP_TON", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Quy đổi tiền phép tồn", 82, false },
                    { 19, 3, true, null, false, true, true, 1, "THUONG", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Thưởng", 90, false },
                    { 20, 3, true, null, false, true, true, 1, "TRUY_LINH", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Truy lĩnh", 91, false },
                    { 21, 1, false, null, false, true, true, 1, "HOAN_THUE", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hoàn thuế TNCN", 92, false },
                    { 22, 1, false, null, false, true, true, 2, "BH_NLD", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "BHXH, BHYT, BHTN người lao động", 100, false },
                    { 23, 1, false, null, false, true, true, 2, "THUE_TNCN", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Thuế TNCN", 110, false },
                    { 24, 1, false, null, false, true, true, 2, "DOAN_PHI", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Đoàn phí công đoàn", 120, false },
                    { 25, 3, false, null, false, true, true, 2, "TAM_UNG", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tạm ứng", 130, false },
                    { 26, 3, false, null, false, true, true, 2, "TRUY_THU", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Truy thu", 131, false },
                    { 27, 1, false, null, false, true, true, 2, "TRUY_THU_THUE", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Truy thu thuế TNCN", 132, false },
                    { 28, 3, false, null, false, true, true, 2, "KHAU_TRU_KHAC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khấu trừ khác", 133, false }
                });

            migrationBuilder.InsertData(
                table: "ThamSoHeThong",
                columns: new[] { "Id", "DaXoa", "GiaTri", "Ma", "MoTa", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao" },
                values: new object[,]
                {
                    { 56, false, "2340000", "LUONG_CO_SO", "Mức lương cơ sở (trần BHXH, BHYT; trần đoàn phí)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 57, false, "20", "BH_TRAN_HE_SO", "Trần lương đóng BH = hệ số × lương cơ sở / lương tối thiểu vùng", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 58, false, "8", "BH_TY_LE_BHXH_NLD", "Tỷ lệ BHXH người lao động (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 59, false, "1.5", "BH_TY_LE_BHYT_NLD", "Tỷ lệ BHYT người lao động (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 60, false, "1", "BH_TY_LE_BHTN_NLD", "Tỷ lệ BHTN người lao động (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 61, false, "17.5", "BH_TY_LE_BHXH_DN", "Tỷ lệ BHXH doanh nghiệp (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 62, false, "3", "BH_TY_LE_BHYT_DN", "Tỷ lệ BHYT doanh nghiệp (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 63, false, "1", "BH_TY_LE_BHTN_DN", "Tỷ lệ BHTN doanh nghiệp (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 64, false, "15500000", "THUE_GIAM_TRU_BAN_THAN", "Giảm trừ gia cảnh bản thân (đồng / tháng)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 65, false, "6200000", "THUE_GIAM_TRU_NPT", "Giảm trừ mỗi người phụ thuộc (đồng / tháng)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 66, false, "20", "THUE_TY_LE_KHONG_CU_TRU", "Thuế suất cá nhân không cư trú (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 67, false, "10", "THUE_TY_LE_KHAU_TRU_10", "Tỷ lệ khấu trừ HĐ dưới 3 tháng / thời vụ (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 68, false, "2000000", "THUE_NGUONG_KHAU_TRU_10", "Ngưỡng thu nhập áp khấu trừ 10% (đồng / lần chi)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 69, false, "true", "DOAN_PHI_BAT", "Khấu trừ đoàn phí công đoàn (true/false)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 70, false, "1", "DOAN_PHI_TY_LE", "Tỷ lệ đoàn phí trên lương đóng BH (%)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 71, false, "234000", "DOAN_PHI_TRAN", "Mức đoàn phí tối đa (đồng / tháng)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 72, false, "false", "LUONG_TRU_DI_MUON", "Trừ lương theo phút đi muộn / về sớm (true/false)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 73, false, "5000", "LUONG_IMPORT_TOI_DA_DONG", "Số dòng tối đa một tệp import biến động lương", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 74, false, "12", "LUONG_BAO_CAO_TOI_DA_KY", "Số kỳ tối đa một báo cáo quỹ lương", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 75, false, "GOP_KY_LUONG", "SVC_HINH_THUC_CHI_TRA", "Hình thức chi service charge: GOP_KY_LUONG / CHI_RIENG", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 76, false, "2530000", "LUONG_CO_SO", "Mức lương cơ sở (trần BHXH, BHYT; trần đoàn phí)", null, new DateOnly(2026, 7, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 77, false, "253000", "DOAN_PHI_TRAN", "Mức đoàn phí tối đa (đồng / tháng)", null, new DateOnly(2026, 7, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" }
                });

            migrationBuilder.InsertData(
                table: "VaiTroQuyen",
                columns: new[] { "Id", "DaXoa", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "PhamVi", "QuyenId", "VaiTroId" },
                values: new object[] { 141, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 29, 3 });

            migrationBuilder.CreateIndex(
                name: "IX_BienDongLuong_KyGocId",
                table: "BienDongLuong",
                column: "KyGocId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_BienDongLuong_SoTien",
                table: "BienDongLuong",
                sql: "[SoTien] > 0");

            migrationBuilder.CreateIndex(
                name: "IX_HeSoHieuQuaThang_KyLuongId_NhanVienId",
                table: "HeSoHieuQuaThang",
                columns: new[] { "KyLuongId", "NhanVienId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_HeSoHieuQuaThang_NhanVienId",
                table: "HeSoHieuQuaThang",
                column: "NhanVienId");

            migrationBuilder.AddForeignKey(
                name: "FK_BienDongLuong_KyLuong_KyGocId",
                table: "BienDongLuong",
                column: "KyGocId",
                principalTable: "KyLuong",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BienDongLuong_KyLuong_KyGocId",
                table: "BienDongLuong");

            migrationBuilder.DropTable(
                name: "HeSoHieuQuaThang");

            migrationBuilder.DropIndex(
                name: "IX_BienDongLuong_KyGocId",
                table: "BienDongLuong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_BienDongLuong_SoTien",
                table: "BienDongLuong");

            migrationBuilder.DeleteData(
                table: "BieuThueTNCN",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BieuThueTNCN",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BieuThueTNCN",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "BieuThueTNCN",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "BieuThueTNCN",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "KhoanLuong",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DropColumn(
                name: "KyGocId",
                table: "BienDongLuong");

            migrationBuilder.DropColumn(
                name: "CanTinhLai",
                table: "BangLuong");
        }
    }
}
