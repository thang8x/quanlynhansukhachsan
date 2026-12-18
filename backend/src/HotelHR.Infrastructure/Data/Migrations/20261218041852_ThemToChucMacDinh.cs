using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemToChucMacDinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BoPhan",
                columns: new[] { "Id", "BoPhanChaId", "DaXoa", "DangHoatDong", "HuongServiceCharge", "Ma", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "NhomLaoDongMacDinh", "Ten", "TruongBoPhanId", "VanHanh24x7" },
                values: new object[,]
                {
                    { 1, null, false, true, true, "FO", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Tiền sảnh", null, true },
                    { 5, null, false, true, true, "HK", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Buồng phòng", null, true },
                    { 9, null, false, true, true, "FB", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "F&B Service", null, true },
                    { 14, null, false, true, false, "BEP", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Bếp", null, true },
                    { 19, null, false, true, false, "KT", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Kỹ thuật", null, true },
                    { 20, null, false, true, true, "AN", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "An ninh", null, true },
                    { 21, null, false, true, false, "SM", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, "Kinh doanh – Tiếp thị", null, false },
                    { 22, null, false, true, false, "HCNS", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, "Hành chính – Nhân sự", null, false },
                    { 23, null, false, true, false, "KTOAN", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, "Kế toán", null, false }
                });

            migrationBuilder.InsertData(
                table: "CapBac",
                columns: new[] { "Id", "Bac", "DaXoa", "HeSoDiemSVC", "LuongToiDa", "LuongToiThieu", "Ma", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten" },
                values: new object[,]
                {
                    { 1, 1, false, 0m, 0m, 0m, "CB01", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên" },
                    { 2, 2, false, 0m, 0m, 0m, "CB02", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên chính / Trưởng nhóm" },
                    { 3, 3, false, 0m, 0m, 0m, "CB03", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Giám sát / Trưởng ca" },
                    { 4, 4, false, 0m, 0m, 0m, "CB04", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trợ lý quản lý" },
                    { 5, 5, false, 0m, 0m, 0m, "CB05", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Quản lý bộ phận" },
                    { 6, 6, false, 0m, 0m, 0m, "CB06", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ban điều hành" }
                });

            migrationBuilder.InsertData(
                table: "BoPhan",
                columns: new[] { "Id", "BoPhanChaId", "DaXoa", "DangHoatDong", "HuongServiceCharge", "Ma", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "NhomLaoDongMacDinh", "Ten", "TruongBoPhanId", "VanHanh24x7" },
                values: new object[,]
                {
                    { 2, 1, false, true, true, "FO-LT", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Lễ tân", null, true },
                    { 3, 1, false, true, true, "FO-CON", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Concierge / Hành lý", null, true },
                    { 4, 1, false, true, true, "FO-TD", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Tổng đài", null, true },
                    { 6, 5, false, true, true, "HK-BP", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Buồng", null, true },
                    { 7, 5, false, true, true, "HK-GL", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Giặt là", null, false },
                    { 8, 5, false, true, true, "HK-KVC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Khu vực công cộng", null, false },
                    { 10, 9, false, true, true, "FB-NH", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Nhà hàng", null, false },
                    { 11, 9, false, true, true, "FB-BAR", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Bar", null, false },
                    { 12, 9, false, true, true, "FB-RS", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Room Service", null, true },
                    { 13, 9, false, true, true, "FB-TIEC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Tiệc / Banquet", null, false },
                    { 15, 14, false, true, false, "BEP-NONG", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Bếp nóng", null, false },
                    { 16, 14, false, true, false, "BEP-LANH", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Bếp lạnh", null, false },
                    { 17, 14, false, true, false, "BEP-BANH", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Bếp bánh", null, false },
                    { 18, 14, false, true, false, "BEP-STW", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, "Steward", null, false }
                });

            migrationBuilder.InsertData(
                table: "ChucDanh",
                columns: new[] { "Id", "BoPhanId", "DaXoa", "DangHoatDong", "Ma", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten", "TrinhDoYeuCau" },
                values: new object[,]
                {
                    { 6, 5, false, true, "HK-NVB", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên buồng", 3 },
                    { 7, 5, false, true, "HK-GS", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Giám sát buồng", 2 },
                    { 8, 5, false, true, "HK-GL", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên giặt là", 3 },
                    { 9, 5, false, true, "HK-VS", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên vệ sinh công cộng", 3 },
                    { 10, 9, false, true, "FB-PV", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên phục vụ", 3 },
                    { 11, 9, false, true, "FB-TC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trưởng ca F&B", 2 },
                    { 12, 9, false, true, "FB-BAR", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Bartender", 2 },
                    { 13, 9, false, true, "FB-RS", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên room service", 3 },
                    { 14, 9, false, true, "FB-TIEC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên tiệc", 3 },
                    { 15, 14, false, true, "BEP-COM", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Commis", 2 },
                    { 16, 14, false, true, "BEP-DEMI", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Demi Chef", 2 },
                    { 17, 14, false, true, "BEP-CDP", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chef de Partie", 2 },
                    { 18, 14, false, true, "BEP-SOUS", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Sous Chef", 1 },
                    { 19, 14, false, true, "BEP-EXE", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Bếp trưởng", 1 },
                    { 20, 14, false, true, "BEP-STW", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Steward", 3 },
                    { 21, 19, false, true, "KT-KTV", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Kỹ thuật viên", 2 },
                    { 22, 19, false, true, "KT-TC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trưởng ca kỹ thuật", 2 },
                    { 23, 20, false, true, "AN-NV", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên an ninh", 3 },
                    { 24, 20, false, true, "AN-TC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trưởng ca an ninh", 2 },
                    { 25, 21, false, true, "SM-NV", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên kinh doanh", 1 },
                    { 26, 22, false, true, "HCNS-CV", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chuyên viên nhân sự", 1 },
                    { 27, 23, false, true, "KTOAN-KTV", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Kế toán viên", 1 },
                    { 1, 2, false, true, "LT-NV", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên lễ tân", 2 },
                    { 2, 2, false, true, "LT-TC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trưởng ca lễ tân", 1 },
                    { 3, 3, false, true, "CON-HL", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên hành lý", 3 },
                    { 4, 3, false, true, "CON-CC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Concierge", 2 },
                    { 5, 4, false, true, "TD-NV", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhân viên tổng đài", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "CapBac",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CapBac",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CapBac",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CapBac",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CapBac",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CapBac",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "BoPhan",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
