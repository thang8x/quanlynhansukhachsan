using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoRongCaChamCong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_NgayCong_SoKhongAm",
                table: "NgayCong");

            migrationBuilder.DropIndex(
                name: "IX_LichLamViec_KipId",
                table: "LichLamViec");

            migrationBuilder.DropCheckConstraint(
                name: "CK_BangCong_SoKhongAm",
                table: "BangCong");

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "XacNhanBangCongBoPhan",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GioOTCongNhan",
                table: "NgayCong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "MaCanhBao",
                table: "NgayCong",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SoCongNghi",
                table: "NgayCong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiDiemTinh",
                table: "NgayCong",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateOnly>(
                name: "NgayGhiNhan",
                table: "LogChamCong",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DaThayDoiSauCongBo",
                table: "LichLamViec",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Nguon",
                table: "LichLamViec",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiDiemCongBo",
                table: "LichLamViec",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BoPhanId",
                table: "BangCong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GioOTPhatSinhChuaPhieu",
                table: "BangCong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SoNgayThieuCham",
                table: "BangCong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiDiemTongHop",
                table: "BangCong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Ca",
                columns: new[] { "Id", "BoPhanId", "DaXoa", "DangHoatDong", "DungSaiDiMuonPhut", "DungSaiVeSomPhut", "LaCaNghi", "Ma", "MauHienThi", "NgayCapNhat", "NgayTao", "NghiGiuaCaTinhCong", "NguoiCapNhat", "NguoiTao", "PhutNghiGiuaCa", "SoCongQuyDoi", "Ten" },
                values: new object[,]
                {
                    { 1, null, false, true, 5, 5, false, "HC", "#0067C0", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "seed", 60, 1m, "Hành chính" },
                    { 2, null, false, true, 0, 0, true, "OFF", "#8A8886", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "seed", 0, 0m, "Nghỉ" }
                });

            migrationBuilder.InsertData(
                table: "ThamSoHeThong",
                columns: new[] { "Id", "DaXoa", "GiaTri", "Ma", "MoTa", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao" },
                values: new object[,]
                {
                    { 38, false, "120", "CC_VAO_TRUOC_PHUT", "Cửa sổ ghép log vào: số phút trước giờ bắt đầu ca", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 39, false, "240", "CC_VAO_SAU_PHUT", "Cửa sổ ghép log vào: số phút sau giờ bắt đầu ca", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 40, false, "240", "CC_RA_TRUOC_PHUT", "Cửa sổ ghép log ra: số phút trước giờ kết thúc ca", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 41, false, "360", "CC_RA_SAU_PHUT", "Cửa sổ ghép log ra: số phút sau giờ kết thúc ca", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 42, false, "true", "CC_TRU_TOAN_BO_KHI_VUOT_DUNG_SAI", "Muộn / sớm vượt dung sai tính toàn bộ số phút (true/false)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 43, false, "15", "CC_OT_PHAT_SINH_TOI_THIEU_PHUT", "Ngưỡng phút OT phát sinh tối thiểu để hiển thị", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 44, false, "3", "CC_GIAI_TRINH_HAN_NGAY", "Hạn gửi giải trình chấm công (ngày)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 45, false, "10000", "CC_IMPORT_TOI_DA_DONG", "Số dòng tối đa một tệp import chấm công", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 46, false, "62", "LICH_SINH_TOI_DA_NGAY", "Khoảng ngày tối đa khi sinh / xem lưới lịch", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 47, false, "12", "LICH_NGHI_GIUA_CA_TOI_THIEU_GIO", "Số giờ nghỉ tối thiểu giữa hai ca liên tiếp", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 48, false, "24", "LICH_NGHI_TUAN_TOI_THIEU_GIO", "Số giờ nghỉ liên tục tối thiểu trong tuần", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 49, false, "HC", "LICH_HC_MA_CA", "Mã ca hành chính dùng cho lịch nhóm BO", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 50, false, "20", "LICH_HC_NGAY_SINH", "Ngày trong tháng job sinh lịch hành chính cho tháng sau", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 51, false, "2", "BANG_CONG_HAN_XAC_NHAN_NGAY", "Ngày trong tháng sau làm hạn TBP xác nhận bảng công", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" }
                });

            migrationBuilder.InsertData(
                table: "CaDoanGio",
                columns: new[] { "Id", "CaId", "DaXoa", "GioBatDau", "GioKetThuc", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "ThuTu" },
                values: new object[] { 1, 1, false, new TimeOnly(8, 0, 0), new TimeOnly(17, 0, 0), null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1 });

            migrationBuilder.AddCheckConstraint(
                name: "CK_NgayCong_SoKhongAm",
                table: "NgayCong",
                sql: "[PhutDiMuon] >= 0 AND [PhutVeSom] >= 0 AND [GioLamThucTe] >= 0 AND [GioDem] >= 0 AND [GioOTPhatSinh] >= 0 AND [SoCong] >= 0 AND [SoCongNghi] >= 0 AND [GioOTCongNhan] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_LogChamCong_NhanVienId_NgayGhiNhan_Nguon",
                table: "LogChamCong",
                columns: new[] { "NhanVienId", "NgayGhiNhan", "Nguon" },
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_KipId_Ngay",
                table: "LichLamViec",
                columns: new[] { "KipId", "Ngay" });

            migrationBuilder.CreateIndex(
                name: "IX_BangCong_BoPhanId",
                table: "BangCong",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_BangCong_KyLuongId_BoPhanId",
                table: "BangCong",
                columns: new[] { "KyLuongId", "BoPhanId" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_BangCong_SoKhongAm",
                table: "BangCong",
                sql: "[CongChuan] >= 0 AND [CongThucTe] >= 0 AND [TongPhutDiMuon] >= 0 AND [TongPhutVeSom] >= 0 AND [GioOT150] >= 0 AND [GioOT200] >= 0 AND [GioOT300] >= 0 AND [GioOTDem] >= 0 AND [GioOTPhatSinhChuaPhieu] >= 0 AND [SoNgayThieuCham] >= 0");

            migrationBuilder.AddForeignKey(
                name: "FK_BangCong_BoPhan_BoPhanId",
                table: "BangCong",
                column: "BoPhanId",
                principalTable: "BoPhan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangCong_BoPhan_BoPhanId",
                table: "BangCong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_NgayCong_SoKhongAm",
                table: "NgayCong");

            migrationBuilder.DropIndex(
                name: "IX_LogChamCong_NhanVienId_NgayGhiNhan_Nguon",
                table: "LogChamCong");

            migrationBuilder.DropIndex(
                name: "IX_LichLamViec_KipId_Ngay",
                table: "LichLamViec");

            migrationBuilder.DropIndex(
                name: "IX_BangCong_BoPhanId",
                table: "BangCong");

            migrationBuilder.DropIndex(
                name: "IX_BangCong_KyLuongId_BoPhanId",
                table: "BangCong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_BangCong_SoKhongAm",
                table: "BangCong");

            migrationBuilder.DeleteData(
                table: "Ca",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CaDoanGio",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Ca",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "XacNhanBangCongBoPhan");

            migrationBuilder.DropColumn(
                name: "GioOTCongNhan",
                table: "NgayCong");

            migrationBuilder.DropColumn(
                name: "MaCanhBao",
                table: "NgayCong");

            migrationBuilder.DropColumn(
                name: "SoCongNghi",
                table: "NgayCong");

            migrationBuilder.DropColumn(
                name: "ThoiDiemTinh",
                table: "NgayCong");

            migrationBuilder.DropColumn(
                name: "NgayGhiNhan",
                table: "LogChamCong");

            migrationBuilder.DropColumn(
                name: "DaThayDoiSauCongBo",
                table: "LichLamViec");

            migrationBuilder.DropColumn(
                name: "Nguon",
                table: "LichLamViec");

            migrationBuilder.DropColumn(
                name: "ThoiDiemCongBo",
                table: "LichLamViec");

            migrationBuilder.DropColumn(
                name: "BoPhanId",
                table: "BangCong");

            migrationBuilder.DropColumn(
                name: "GioOTPhatSinhChuaPhieu",
                table: "BangCong");

            migrationBuilder.DropColumn(
                name: "SoNgayThieuCham",
                table: "BangCong");

            migrationBuilder.DropColumn(
                name: "ThoiDiemTongHop",
                table: "BangCong");

            migrationBuilder.AddCheckConstraint(
                name: "CK_NgayCong_SoKhongAm",
                table: "NgayCong",
                sql: "[PhutDiMuon] >= 0 AND [PhutVeSom] >= 0 AND [GioLamThucTe] >= 0 AND [GioDem] >= 0 AND [GioOTPhatSinh] >= 0 AND [SoCong] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_KipId",
                table: "LichLamViec",
                column: "KipId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_BangCong_SoKhongAm",
                table: "BangCong",
                sql: "[CongChuan] >= 0 AND [CongThucTe] >= 0 AND [TongPhutDiMuon] >= 0 AND [TongPhutVeSom] >= 0 AND [GioOT150] >= 0 AND [GioOT200] >= 0 AND [GioOT300] >= 0 AND [GioOTDem] >= 0");
        }
    }
}
