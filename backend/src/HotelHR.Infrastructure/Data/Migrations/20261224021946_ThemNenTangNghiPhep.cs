using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemNenTangNghiPhep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "SoNgayPhepNamRieng",
                table: "NhanVien",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Loai",
                table: "NgayLe",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<byte>(
                name: "SoNgayPhepNamCoBan",
                table: "ChucDanh",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)12);

            migrationBuilder.CreateTable(
                name: "LoaiNghiPhep",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Nhom = table.Column<int>(type: "int", nullable: false),
                    TraLuong = table.Column<int>(type: "int", nullable: false),
                    QuyTru = table.Column<int>(type: "int", nullable: true),
                    DonViToiThieu = table.Column<int>(type: "int", nullable: false),
                    GioiHanNgay = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    CachDemNgay = table.Column<int>(type: "int", nullable: false),
                    CanGiayTo = table.Column<bool>(type: "bit", nullable: false),
                    NguongCap2Ngay = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    DangSuDung = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiNghiPhep", x => x.Id);
                    table.CheckConstraint("CK_LoaiNghiPhep_DonViGio", "[DonViToiThieu] <> 3 OR [QuyTru] = 2");
                    table.CheckConstraint("CK_LoaiNghiPhep_QuyTru", "[QuyTru] IS NULL OR [Nhom] IN (1, 2)");
                    table.CheckConstraint("CK_LoaiNghiPhep_SoNgay", "([GioiHanNgay] IS NULL OR [GioiHanNgay] > 0) AND ([NguongCap2Ngay] IS NULL OR [NguongCap2Ngay] > 0)");
                });

            migrationBuilder.CreateTable(
                name: "NgayNghiTuanKhaiBao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(type: "int", nullable: false),
                    Ngay = table.Column<DateOnly>(type: "date", nullable: false),
                    LaNgayNghi = table.Column<bool>(type: "bit", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NgayNghiTuanKhaiBao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NgayNghiTuanKhaiBao_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 1,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 2,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 3,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 4,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 5,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 6,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 7,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 8,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 9,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 10,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 11,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 12,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 13,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 14,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 15,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 16,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 17,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 18,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 19,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 20,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 21,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 22,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 23,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 24,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 25,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 26,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.UpdateData(
                table: "ChucDanh",
                keyColumn: "Id",
                keyValue: 27,
                column: "SoNgayPhepNamCoBan",
                value: (byte)12);

            migrationBuilder.InsertData(
                table: "LoaiNghiPhep",
                columns: new[] { "Id", "CachDemNgay", "CanGiayTo", "DaXoa", "DangSuDung", "DonViToiThieu", "GioiHanNgay", "Ma", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "NguongCap2Ngay", "Nhom", "QuyTru", "Ten", "ThuTu", "TraLuong" },
                values: new object[,]
                {
                    { 1, 1, false, false, true, 1, null, "PHEP_NAM", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 5m, 1, 1, "Nghỉ phép năm", 10, 1 },
                    { 2, 1, false, false, true, 3, null, "NGHI_BU", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 2, 2, "Nghỉ bù", 20, 1 },
                    { 3, 1, true, false, true, 2, 3m, "KET_HON", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 4, null, "Nghỉ kết hôn", 30, 1 },
                    { 4, 1, false, false, true, 2, 1m, "CON_KET_HON", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 4, null, "Con kết hôn", 40, 1 },
                    { 5, 1, false, false, true, 2, 3m, "TU_TUAT", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 4, null, "Nghỉ tang (tứ thân phụ mẫu, vợ/chồng, con)", 50, 1 },
                    { 6, 1, false, false, true, 2, 1m, "VIEC_RIENG_KHONG_LUONG", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 7, null, "Việc riêng không lương (người thân mất, anh chị em kết hôn)", 60, 3 },
                    { 7, 1, false, false, true, 1, null, "KHONG_LUONG", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 5m, 7, null, "Nghỉ không lương", 70, 3 },
                    { 8, 1, true, false, true, 1, null, "OM_DAU", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 5, null, "Nghỉ ốm đau", 80, 2 },
                    { 9, 1, true, false, true, 1, null, "CON_OM", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 5, null, "Nghỉ chăm con ốm", 90, 2 },
                    { 10, 2, true, false, true, 2, null, "THAI_SAN_SINH_CON", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 6, null, "Thai sản – sinh con", 100, 2 },
                    { 11, 1, true, false, true, 2, null, "THAI_SAN_KHAC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 6, null, "Thai sản – khám thai, sảy thai, biện pháp tránh thai", 110, 2 },
                    { 12, 1, true, false, true, 2, null, "TNLD_BNN", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 5, null, "Tai nạn lao động, bệnh nghề nghiệp", 120, 2 },
                    { 13, 1, false, false, true, 2, null, "NGHI_LE", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", null, 3, null, "Nghỉ lễ, Tết", 130, 1 }
                });

            migrationBuilder.InsertData(
                table: "Quyen",
                columns: new[] { "Id", "CoPhamVi", "Ma", "PhanHe", "Ten" },
                values: new object[] { 52, false, "PHEP.QUAN_LY", "Đơn từ", "Cấu hình loại nghỉ, ngày lễ, định mức; điều chỉnh số dư nghỉ" });

            migrationBuilder.InsertData(
                table: "ThamSoHeThong",
                columns: new[] { "Id", "DaXoa", "GiaTri", "Ma", "MoTa", "NgayCapNhat", "NgayHieuLuc", "NgayTao", "NguoiCapNhat", "NguoiTao" },
                values: new object[,]
                {
                    { 13, false, "5", "PHEP_THAM_NIEN_SO_NAM", "Số năm thâm niên để được cộng thêm 1 ngày phép năm", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 14, false, "03-31", "PHEP_TON_HAN", "Hạn dùng phép tồn năm trước (tháng-ngày của năm sau)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 15, false, "0.5", "PHEP_THANG_DU_DIEU_KIEN_TY_LE", "Tỷ lệ ngày làm + nghỉ hưởng lương tối thiểu để tháng được tính phép", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 16, false, "3", "NGHI_BU_HAN_THANG", "Hạn sử dụng giờ nghỉ bù (tháng)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 17, false, "1", "NGHI_BU_HE_SO_QUY_DOI", "Số giờ nghỉ bù quy đổi cho mỗi giờ OT", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 18, false, "8", "NGHI_BU_LE_TRUNG_GIO", "Số giờ nghỉ bù khi ngày lễ trùng ngày nghỉ tuần (Xoay ca)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 19, false, "30", "NGHI_BU_SAP_HET_HAN_NGAY", "Số ngày trước hạn để cảnh báo nghỉ bù sắp hết hạn", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 20, false, "8", "OT_GIO_CHUAN_NGAY", "Số giờ chuẩn một ngày làm việc của lịch quy ước", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 21, false, "40", "OT_TRAN_THANG", "Trần giờ làm thêm một tháng", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 22, false, "200", "OT_TRAN_NAM", "Trần giờ làm thêm một năm", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 23, false, "0.5", "OT_TRAN_NGAY_TY_LE", "Trần giờ làm thêm một ngày (tỷ lệ giờ chuẩn)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 24, false, "12", "OT_TRAN_NGAY_GIO", "Tổng giờ làm tối đa một ngày (chuẩn + thêm)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 25, false, "0.8", "OT_CANH_BAO_TY_LE", "Tỷ lệ trần để cảnh báo và chuyển duyệt cấp 2", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 26, false, "1.5", "OT_HE_SO_NGAY_THUONG", "Hệ số làm thêm ngày thường", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 27, false, "2", "OT_HE_SO_NGHI_TUAN", "Hệ số làm thêm ngày nghỉ tuần", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 28, false, "3", "OT_HE_SO_LE", "Hệ số làm thêm ngày lễ, Tết", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 29, false, "0.3", "OT_PHU_TROI_DEM", "Phụ trội làm việc ban đêm", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 30, false, "0.2", "OT_PHU_TROI_DEM_OT", "Phụ trội làm thêm ban đêm (× hệ số ngày)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 31, false, "22:00", "OT_DEM_TU", "Giờ bắt đầu khung đêm", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 32, false, "06:00", "OT_DEM_DEN", "Giờ kết thúc khung đêm", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 33, false, "3", "OT_PHIEU_SAU_SO_NGAY", "Số ngày tối đa được lập phiếu OT sau sự kiện", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 34, false, "true", "OT_LE_TRONG_CA_TINH_TRAN", "Giờ làm ngày lễ trong ca có tính vào trần OT (true/false)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 35, false, "180", "DON_NGHI_TOI_DA_NGAY", "Độ dài tối đa một đơn nghỉ (ngày lịch)", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 36, false, "14", "BH_NGUONG_TAM_DUNG_NGAY", "Số ngày nghỉ không lương / ốm trong tháng để báo tạm dừng BHXH", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" },
                    { 37, false, "0.3", "LICH_NGHI_CANH_BAO_TY_LE", "Lịch nghỉ phép: tỷ lệ NV bộ phận nghỉ cùng ngày để cảnh báo", null, new DateOnly(2026, 1, 1), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed" }
                });

            migrationBuilder.InsertData(
                table: "VaiTroQuyen",
                columns: new[] { "Id", "DaXoa", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "PhamVi", "QuyenId", "VaiTroId" },
                values: new object[,]
                {
                    { 140, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 18, 2 },
                    { 138, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 52, 1 },
                    { 139, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 52, 2 }
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_NhanVien_SoNgayPhepNamRieng",
                table: "NhanVien",
                sql: "[SoNgayPhepNamRieng] IS NULL OR [SoNgayPhepNamRieng] BETWEEN 12 AND 16");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ChucDanh_SoNgayPhepNamCoBan",
                table: "ChucDanh",
                sql: "[SoNgayPhepNamCoBan] BETWEEN 12 AND 16");

            migrationBuilder.CreateIndex(
                name: "IX_LoaiNghiPhep_Ma",
                table: "LoaiNghiPhep",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NgayNghiTuanKhaiBao_NhanVienId_Ngay",
                table: "NgayNghiTuanKhaiBao",
                columns: new[] { "NhanVienId", "Ngay" },
                unique: true,
                filter: "[DaXoa] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoaiNghiPhep");

            migrationBuilder.DropTable(
                name: "NgayNghiTuanKhaiBao");

            migrationBuilder.DropCheckConstraint(
                name: "CK_NhanVien_SoNgayPhepNamRieng",
                table: "NhanVien");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ChucDanh_SoNgayPhepNamCoBan",
                table: "ChucDanh");

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "ThamSoHeThong",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "VaiTroQuyen",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Quyen",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DropColumn(
                name: "SoNgayPhepNamRieng",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "Loai",
                table: "NgayLe");

            migrationBuilder.DropColumn(
                name: "SoNgayPhepNamCoBan",
                table: "ChucDanh");
        }
    }
}
