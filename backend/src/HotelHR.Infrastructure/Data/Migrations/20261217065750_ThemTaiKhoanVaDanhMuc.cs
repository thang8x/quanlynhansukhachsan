using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThemTaiKhoanVaDanhMuc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_NhanVien_NhanVienId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_AspNetUsers_NguoiDuyetId",
                table: "BangLuong");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuDuyet_AspNetUsers_NguoiThucHienId",
                table: "LichSuDuyet");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshToken_AspNetUsers_NguoiDungId",
                table: "RefreshToken");

            migrationBuilder.DropForeignKey(
                name: "FK_XacNhanBangCongBoPhan_AspNetUsers_NguoiXacNhanId",
                table: "XacNhanBangCongBoPhan");

            // [Sửa tay] EF sinh DropTable(AspNetRoles) + CreateTable(VaiTro) vì đổi kiểu CLR IdentityRole<int> → VaiTro,
            // làm mất vai trò và liên kết NguoiDungVaiTro hiện có. Thay bằng đổi tên bảng + thêm cột (giữ dữ liệu).
            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "VaiTro");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VaiTro",
                table: "VaiTro",
                column: "Id");

            migrationBuilder.AddColumn<string>(
                name: "TenHienThi",
                table: "VaiTro",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MoTa",
                table: "VaiTro",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LaHeThong",
                table: "VaiTro",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ThuTu",
                table: "VaiTro",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NhomGiaoDien",
                table: "VaiTro",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims");

            migrationBuilder.DropColumn(
                name: "NganHang",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "QuanHe",
                table: "NguoiPhuThuoc");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "NguoiDungToken");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "NguoiDung");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "NguoiDungVaiTro");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "NguoiDungDangNhapNgoai");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "NguoiDungClaim");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "VaiTroClaim");

            // [Sửa tay] EF đoán nhầm LyDoNghiViec → QueQuan là đổi tên; thực tế là hai cột khác nghĩa.
            migrationBuilder.DropColumn(
                name: "LyDoNghiViec",
                table: "NhanVien");

            migrationBuilder.AddColumn<string>(
                name: "QueQuan",
                table: "NhanVien",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_NhanVienId",
                table: "NguoiDung",
                newName: "IX_NguoiDung_NhanVienId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "NguoiDungVaiTro",
                newName: "IX_NguoiDungVaiTro_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "NguoiDungDangNhapNgoai",
                newName: "IX_NguoiDungDangNhapNgoai_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "NguoiDungClaim",
                newName: "IX_NguoiDungClaim_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "VaiTroClaim",
                newName: "IX_VaiTroClaim_RoleId");

            migrationBuilder.AddColumn<int>(
                name: "DanTocId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuNghiViec",
                table: "NhanVien",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LyDoNghiViecId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NganHangId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuocTichId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TinhTrangHonNhan",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TonGiaoId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrinhDoHocVanId",
                table: "NhanVien",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuanHeId",
                table: "NguoiPhuThuoc",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "BatBuocDoiMatKhau",
                table: "NguoiDung",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "NguoiDung",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LanDangNhapCuoi",
                table: "NguoiDung",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_NguoiDungToken",
                table: "NguoiDungToken",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_NguoiDung",
                table: "NguoiDung",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NguoiDungVaiTro",
                table: "NguoiDungVaiTro",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_NguoiDungDangNhapNgoai",
                table: "NguoiDungDangNhapNgoai",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_NguoiDungClaim",
                table: "NguoiDungClaim",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VaiTroClaim",
                table: "VaiTroClaim",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "LoaiDanhMuc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ChoPhepThem = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiDanhMuc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NhatKyDangNhap",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiDungId = table.Column<int>(type: "int", nullable: true),
                    TenDangNhap = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThanhCong = table.Column<bool>(type: "bit", nullable: false),
                    LyDoThatBai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DiaChiIP = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhatKyDangNhap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhatKyDangNhap_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Quyen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Ma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PhanHe = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CoPhamVi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quyen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DanhMuc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoaiDanhMucId = table.Column<int>(type: "int", nullable: false),
                    Ma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TenVietTat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMuc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhMuc_LoaiDanhMuc_LoaiDanhMucId",
                        column: x => x.LoaiDanhMucId,
                        principalTable: "LoaiDanhMuc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VaiTroQuyen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VaiTroId = table.Column<int>(type: "int", nullable: false),
                    QuyenId = table.Column<int>(type: "int", nullable: false),
                    PhamVi = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTao = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiCapNhat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DaXoa = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTroQuyen", x => x.Id);
                    table.CheckConstraint("CK_VaiTroQuyen_PhamVi", "[PhamVi] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_VaiTroQuyen_Quyen_QuyenId",
                        column: x => x.QuyenId,
                        principalTable: "Quyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VaiTroQuyen_VaiTro_VaiTroId",
                        column: x => x.VaiTroId,
                        principalTable: "VaiTro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "LoaiDanhMuc",
                columns: new[] { "Id", "ChoPhepThem", "DaXoa", "Ma", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten" },
                values: new object[,]
                {
                    { 1, true, false, "DAN_TOC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Dân tộc" },
                    { 2, true, false, "TON_GIAO", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tôn giáo" },
                    { 3, true, false, "QUOC_TICH", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Quốc tịch" },
                    { 4, true, false, "TRINH_DO_HOC_VAN", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trình độ học vấn" },
                    { 5, true, false, "QUAN_HE_GIA_DINH", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Quan hệ gia đình" },
                    { 6, true, false, "NGAN_HANG", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng" },
                    { 7, true, false, "LY_DO_NGHI_VIEC", null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lý do nghỉ việc" }
                });

            migrationBuilder.InsertData(
                table: "Quyen",
                columns: new[] { "Id", "CoPhamVi", "Ma", "PhanHe", "Ten" },
                values: new object[,]
                {
                    { 1, true, "DASHBOARD.XEM", "Dashboard", "Xem dashboard" },
                    { 2, false, "TO_CHUC.XEM", "Tổ chức", "Xem bộ phận, chức danh, cấp bậc" },
                    { 3, false, "TO_CHUC.QUAN_LY", "Tổ chức", "Quản lý bộ phận, chức danh, cấp bậc" },
                    { 4, true, "NHAN_VIEN.XEM", "Nhân viên", "Xem hồ sơ nhân viên" },
                    { 5, false, "NHAN_VIEN.TAO", "Nhân viên", "Tạo hồ sơ nhân viên" },
                    { 6, true, "NHAN_VIEN.SUA", "Nhân viên", "Sửa hồ sơ nhân viên" },
                    { 7, false, "NHAN_VIEN.XOA", "Nhân viên", "Xóa hồ sơ nhân viên" },
                    { 8, true, "HOP_DONG.XEM", "Hợp đồng", "Xem hợp đồng" },
                    { 9, false, "HOP_DONG.QUAN_LY", "Hợp đồng", "Quản lý hợp đồng, phụ lục" },
                    { 10, true, "CA.XEM", "Ca & lịch", "Xem ca và mẫu xoay vòng" },
                    { 11, true, "CA.QUAN_LY", "Ca & lịch", "Quản lý ca, mẫu xoay vòng, định biên" },
                    { 12, true, "LICH.XEM", "Ca & lịch", "Xem lịch phân ca" },
                    { 13, true, "LICH.QUAN_LY", "Ca & lịch", "Phân ca, công bố lịch" },
                    { 14, true, "CHAM_CONG.XEM", "Chấm công", "Xem chấm công" },
                    { 15, true, "CHAM_CONG.SUA", "Chấm công", "Nhập/sửa chấm công thủ công" },
                    { 16, false, "CHAM_CONG.IMPORT", "Chấm công", "Import file chấm công" },
                    { 17, true, "DON.XEM", "Đơn từ", "Xem đơn từ" },
                    { 18, true, "DON.TAO", "Đơn từ", "Gửi đơn / tạo phiếu OT" },
                    { 19, true, "DON.DUYET", "Đơn từ", "Duyệt đơn cấp 1" },
                    { 20, false, "DON.DUYET_CAP2", "Đơn từ", "Duyệt đơn vượt hạn mức (cấp 2)" },
                    { 21, true, "BANG_CONG.XEM", "Bảng công", "Xem bảng công" },
                    { 22, true, "BANG_CONG.XAC_NHAN", "Bảng công", "Xác nhận bảng công bộ phận" },
                    { 23, false, "BANG_CONG.CHOT", "Bảng công", "Chốt bảng công" },
                    { 24, false, "BANG_CONG.MO_KHOA", "Bảng công", "Mở khóa bảng công" },
                    { 25, false, "BANG_LUONG.XEM", "Lương", "Xem bảng lương" },
                    { 26, false, "BANG_LUONG.TINH", "Lương", "Nhập biến động, tính lương" },
                    { 27, false, "BANG_LUONG.DUYET", "Lương", "Duyệt bảng lương" },
                    { 28, false, "BANG_LUONG.KHOA", "Lương", "Khóa bảng lương, xuất chi trả" },
                    { 29, true, "PHIEU_LUONG.XEM", "Lương", "Xem phiếu lương" },
                    { 30, false, "CAU_HINH.XEM", "Cấu hình", "Xem cấu hình tham số" },
                    { 31, false, "CAU_HINH.SUA_HE_THONG", "Cấu hình", "Sửa tham số hệ thống" },
                    { 32, false, "CAU_HINH.SUA_LUONG", "Cấu hình", "Sửa tham số lương, thuế, bảo hiểm" },
                    { 33, false, "DANH_MUC.XEM", "Danh mục", "Xem danh mục dùng chung" },
                    { 34, false, "DANH_MUC.QUAN_LY", "Danh mục", "Quản lý danh mục dùng chung" },
                    { 35, false, "TAI_KHOAN.XEM", "Tài khoản", "Xem tài khoản, nhật ký đăng nhập" },
                    { 36, false, "TAI_KHOAN.QUAN_LY", "Tài khoản", "Tạo, khóa, đặt lại mật khẩu, gán vai trò" },
                    { 37, false, "VAI_TRO.QUAN_LY", "Tài khoản", "Quản lý vai trò và ma trận quyền" }
                });

            // [Sửa tay] Thay InsertData(VaiTro) bằng upsert theo NormalizedName: DB đã có vai trò (seed lúc khởi động ở M1)
            // thì cập nhật thông tin; DB mới thì chèn với Id cố định. Dừng migration nếu vai trò có sẵn lệch Id chuẩn,
            // vì ma trận VaiTroQuyen seed bên dưới dựa trên Id 1–6.
            // Bọc EXEC(...): các cột TenHienThi… vừa ADD trong cùng batch của script, SQL Server phải biên dịch MERGE lúc chạy.
            const string upsertVaiTro = @"
SET IDENTITY_INSERT [VaiTro] ON;
MERGE INTO [VaiTro] AS t
USING (VALUES
    (1, N'Admin', N'ADMIN', N'Quản trị hệ thống', N'Quản trị người dùng, vai trò, cấu hình', 3),
    (2, N'HR', N'HR', N'Nhân sự', N'Hồ sơ, hợp đồng, phép, chốt công toàn khách sạn', 3),
    (3, N'TruongBoPhan', N'TRUONGBOPHAN', N'Trưởng bộ phận', N'Xếp ca, duyệt đơn, xác nhận công trong bộ phận', 2),
    (4, N'KeToan', N'KETOAN', N'Kế toán lương', N'Tính, kiểm tra, khóa bảng lương', 2),
    (5, N'GM', N'GM', N'Tổng quản lý', N'Báo cáo, phê duyệt cấp cao', 2),
    (6, N'NhanVien', N'NHANVIEN', N'Nhân viên', N'Self-service: lịch, công, phép, phiếu lương', 1)
) AS s ([Id], [Name], [NormalizedName], [TenHienThi], [MoTa], [NhomGiaoDien])
ON t.[NormalizedName] = s.[NormalizedName]
WHEN MATCHED THEN UPDATE SET
    t.[TenHienThi] = s.[TenHienThi], t.[MoTa] = s.[MoTa], t.[NhomGiaoDien] = s.[NhomGiaoDien],
    t.[LaHeThong] = 1, t.[ThuTu] = s.[Id]
WHEN NOT MATCHED THEN
    INSERT ([Id], [Name], [NormalizedName], [ConcurrencyStamp], [TenHienThi], [MoTa], [LaHeThong], [ThuTu], [NhomGiaoDien])
    VALUES (s.[Id], s.[Name], s.[NormalizedName], CONCAT(N'00000000-0000-0000-0000-00000000000', s.[Id]),
            s.[TenHienThi], s.[MoTa], 1, s.[Id], s.[NhomGiaoDien]);
SET IDENTITY_INSERT [VaiTro] OFF;
IF EXISTS (SELECT 1 FROM [VaiTro] WHERE [LaHeThong] = 1 AND [Id] <> [ThuTu])
    THROW 50001, N'Vai trò hệ thống hiện có không khớp Id chuẩn 1–6. Cần ánh xạ lại NguoiDungVaiTro trước khi chạy migration.', 1;
";
            migrationBuilder.Sql("EXEC(N'" + upsertVaiTro.Replace("'", "''") + "');");

            migrationBuilder.InsertData(
                table: "DanhMuc",
                columns: new[] { "Id", "DaXoa", "DangHoatDong", "LoaiDanhMucId", "Ma", "MoTa", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "Ten", "TenVietTat", "ThuTu" },
                values: new object[,]
                {
                    { 1001, false, true, 1, "01", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Kinh", null, 1 },
                    { 1002, false, true, 1, "02", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tày", null, 2 },
                    { 1003, false, true, 1, "03", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Thái", null, 3 },
                    { 1004, false, true, 1, "04", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hoa", null, 4 },
                    { 1005, false, true, 1, "05", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khơ-me", null, 5 },
                    { 1006, false, true, 1, "06", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Mường", null, 6 },
                    { 1007, false, true, 1, "07", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nùng", null, 7 },
                    { 1008, false, true, 1, "08", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hmông", null, 8 },
                    { 1009, false, true, 1, "09", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Dao", null, 9 },
                    { 1010, false, true, 1, "10", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Gia-rai", null, 10 },
                    { 1011, false, true, 1, "11", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngái", null, 11 },
                    { 1012, false, true, 1, "12", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ê-đê", null, 12 },
                    { 1013, false, true, 1, "13", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ba-na", null, 13 },
                    { 1014, false, true, 1, "14", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Xơ-đăng", null, 14 },
                    { 1015, false, true, 1, "15", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Sán Chay", null, 15 },
                    { 1016, false, true, 1, "16", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cơ-ho", null, 16 },
                    { 1017, false, true, 1, "17", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chăm", null, 17 },
                    { 1018, false, true, 1, "18", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Sán Dìu", null, 18 },
                    { 1019, false, true, 1, "19", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hrê", null, 19 },
                    { 1020, false, true, 1, "20", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Mnông", null, 20 },
                    { 1021, false, true, 1, "21", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ra-glai", null, 21 },
                    { 1022, false, true, 1, "22", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Xtiêng", null, 22 },
                    { 1023, false, true, 1, "23", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Bru-Vân Kiều", null, 23 },
                    { 1024, false, true, 1, "24", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Thổ", null, 24 },
                    { 1025, false, true, 1, "25", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Giáy", null, 25 },
                    { 1026, false, true, 1, "26", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cơ-tu", null, 26 },
                    { 1027, false, true, 1, "27", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Gié-Triêng", null, 27 },
                    { 1028, false, true, 1, "28", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Mạ", null, 28 },
                    { 1029, false, true, 1, "29", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khơ-mú", null, 29 },
                    { 1030, false, true, 1, "30", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Co", null, 30 },
                    { 1031, false, true, 1, "31", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ta-ôi", null, 31 },
                    { 1032, false, true, 1, "32", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chơ-ro", null, 32 },
                    { 1033, false, true, 1, "33", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Kháng", null, 33 },
                    { 1034, false, true, 1, "34", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Xinh-mun", null, 34 },
                    { 1035, false, true, 1, "35", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hà Nhì", null, 35 },
                    { 1036, false, true, 1, "36", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chu-ru", null, 36 },
                    { 1037, false, true, 1, "37", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lào", null, 37 },
                    { 1038, false, true, 1, "38", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "La Chí", null, 38 },
                    { 1039, false, true, 1, "39", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "La Ha", null, 39 },
                    { 1040, false, true, 1, "40", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phù Lá", null, 40 },
                    { 1041, false, true, 1, "41", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "La Hủ", null, 41 },
                    { 1042, false, true, 1, "42", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lự", null, 42 },
                    { 1043, false, true, 1, "43", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lô Lô", null, 43 },
                    { 1044, false, true, 1, "44", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chứt", null, 44 },
                    { 1045, false, true, 1, "45", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Mảng", null, 45 },
                    { 1046, false, true, 1, "46", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Pà Thẻn", null, 46 },
                    { 1047, false, true, 1, "47", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cơ Lao", null, 47 },
                    { 1048, false, true, 1, "48", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cống", null, 48 },
                    { 1049, false, true, 1, "49", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Bố Y", null, 49 },
                    { 1050, false, true, 1, "50", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Si La", null, 50 },
                    { 1051, false, true, 1, "51", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Pu Péo", null, 51 },
                    { 1052, false, true, 1, "52", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Brâu", null, 52 },
                    { 1053, false, true, 1, "53", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ơ Đu", null, 53 },
                    { 1054, false, true, 1, "54", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Rơ-măm", null, 54 },
                    { 1055, false, true, 1, "NN", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Người nước ngoài", null, 55 },
                    { 2001, false, true, 2, "KHONG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Không", null, 1 },
                    { 2002, false, true, 2, "PHAT_GIAO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phật giáo", null, 2 },
                    { 2003, false, true, 2, "CONG_GIAO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Công giáo", null, 3 },
                    { 2004, false, true, 2, "TIN_LANH", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tin lành", null, 4 },
                    { 2005, false, true, 2, "CAO_DAI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cao Đài", null, 5 },
                    { 2006, false, true, 2, "HOA_HAO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phật giáo Hòa Hảo", null, 6 },
                    { 2007, false, true, 2, "HOI_GIAO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hồi giáo", null, 7 },
                    { 2008, false, true, 2, "BAHAI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tôn giáo Baha'i", null, 8 },
                    { 2009, false, true, 2, "TINH_DO_CU_SI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tịnh độ Cư sĩ Phật hội Việt Nam", null, 9 },
                    { 2010, false, true, 2, "CO_DOC_PHUC_LAM", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cơ đốc Phục lâm", null, 10 },
                    { 2011, false, true, 2, "TU_AN_HIEU_NGHIA", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phật giáo Tứ Ân Hiếu Nghĩa", null, 11 },
                    { 2012, false, true, 2, "MINH_SU_DAO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Minh Sư đạo", null, 12 },
                    { 2013, false, true, 2, "MINH_LY_DAO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Minh Lý đạo – Tam Tông Miếu", null, 13 },
                    { 2014, false, true, 2, "BA_LA_MON", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Bà-la-môn giáo", null, 14 },
                    { 2015, false, true, 2, "MAC_MON", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Giáo hội Các Thánh hữu Ngày sau của Chúa Giê-su Ky-tô", null, 15 },
                    { 2016, false, true, 2, "HIEU_NGHIA_TA_LON", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Phật giáo Hiếu Nghĩa Tà Lơn", null, 16 },
                    { 2017, false, true, 2, "BUU_SON_KY_HUONG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Bửu Sơn Kỳ Hương", null, 17 },
                    { 2018, false, true, 2, "KHAC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khác", null, 18 },
                    { 3001, false, true, 3, "VN", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Việt Nam", null, 1 },
                    { 3002, false, true, 3, "US", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hoa Kỳ", null, 2 },
                    { 3003, false, true, 3, "GB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Vương quốc Anh", null, 3 },
                    { 3004, false, true, 3, "FR", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Pháp", null, 4 },
                    { 3005, false, true, 3, "DE", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Đức", null, 5 },
                    { 3006, false, true, 3, "AU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Úc", null, 6 },
                    { 3007, false, true, 3, "JP", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nhật Bản", null, 7 },
                    { 3008, false, true, 3, "KR", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hàn Quốc", null, 8 },
                    { 3009, false, true, 3, "CN", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trung Quốc", null, 9 },
                    { 3010, false, true, 3, "TW", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Đài Loan", null, 10 },
                    { 3011, false, true, 3, "SG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Singapore", null, 11 },
                    { 3012, false, true, 3, "TH", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Thái Lan", null, 12 },
                    { 3013, false, true, 3, "PH", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Philippines", null, 13 },
                    { 3014, false, true, 3, "IN", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ấn Độ", null, 14 },
                    { 3015, false, true, 3, "RU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nga", null, 15 },
                    { 3016, false, true, 3, "KHAC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khác", null, 16 },
                    { 4001, false, true, 4, "THCS", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trung học cơ sở", null, 1 },
                    { 4002, false, true, 4, "THPT", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trung học phổ thông", null, 2 },
                    { 4003, false, true, 4, "SO_CAP", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Sơ cấp nghề", null, 3 },
                    { 4004, false, true, 4, "TRUNG_CAP", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Trung cấp", null, 4 },
                    { 4005, false, true, 4, "CAO_DANG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cao đẳng", null, 5 },
                    { 4006, false, true, 4, "DAI_HOC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Đại học", null, 6 },
                    { 4007, false, true, 4, "THAC_SI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Thạc sĩ", null, 7 },
                    { 4008, false, true, 4, "TIEN_SI", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Tiến sĩ", null, 8 },
                    { 5001, false, true, 5, "CON", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Con", null, 1 },
                    { 5002, false, true, 5, "VO", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Vợ", null, 2 },
                    { 5003, false, true, 5, "CHONG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chồng", null, 3 },
                    { 5004, false, true, 5, "CHA", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cha", null, 4 },
                    { 5005, false, true, 5, "ME", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Mẹ", null, 5 },
                    { 5006, false, true, 5, "CHA_VO_CHONG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cha vợ/chồng", null, 6 },
                    { 5007, false, true, 5, "ME_VO_CHONG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Mẹ vợ/chồng", null, 7 },
                    { 5008, false, true, 5, "ANH_CHI_EM", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Anh/chị/em ruột", null, 8 },
                    { 5009, false, true, 5, "ONG_BA", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ông/bà", null, 9 },
                    { 5010, false, true, 5, "CHAU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Cháu ruột", null, 10 },
                    { 5011, false, true, 5, "KHAC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khác", null, 11 },
                    { 6001, false, true, 6, "VCB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Ngoại thương Việt Nam", "Vietcombank", 1 },
                    { 6002, false, true, 6, "BIDV", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Đầu tư và Phát triển Việt Nam", "BIDV", 2 },
                    { 6003, false, true, 6, "ICB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Công thương Việt Nam", "VietinBank", 3 },
                    { 6004, false, true, 6, "VBA", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng Nông nghiệp và Phát triển Nông thôn Việt Nam", "Agribank", 4 },
                    { 6005, false, true, 6, "TCB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Kỹ thương Việt Nam", "Techcombank", 5 },
                    { 6006, false, true, 6, "MB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Quân đội", "MB Bank", 6 },
                    { 6007, false, true, 6, "ACB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Á Châu", "ACB", 7 },
                    { 6008, false, true, 6, "VPB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Việt Nam Thịnh Vượng", "VPBank", 8 },
                    { 6009, false, true, 6, "TPB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Tiên Phong", "TPBank", 9 },
                    { 6010, false, true, 6, "STB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Sài Gòn Thương Tín", "Sacombank", 10 },
                    { 6011, false, true, 6, "HDB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Phát triển TP.HCM", "HDBank", 11 },
                    { 6012, false, true, 6, "VIB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Quốc tế Việt Nam", "VIB", 12 },
                    { 6013, false, true, 6, "SHB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Sài Gòn – Hà Nội", "SHB", 13 },
                    { 6014, false, true, 6, "MSB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Hàng Hải Việt Nam", "MSB", 14 },
                    { 6015, false, true, 6, "OCB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Phương Đông", "OCB", 15 },
                    { 6016, false, true, 6, "EIB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Xuất Nhập khẩu Việt Nam", "Eximbank", 16 },
                    { 6017, false, true, 6, "SEAB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Đông Nam Á", "SeABank", 17 },
                    { 6018, false, true, 6, "LPB", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Ngân hàng TMCP Lộc Phát Việt Nam", "LPBank", 18 },
                    { 7001, false, true, 7, "LUONG_THUONG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lương, thưởng chưa phù hợp", null, 1 },
                    { 7002, false, true, 7, "MOI_TRUONG", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Môi trường, áp lực công việc", null, 2 },
                    { 7003, false, true, 7, "CO_HOI_KHAC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Có cơ hội việc làm khác", null, 3 },
                    { 7004, false, true, 7, "GIA_DINH", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Lý do cá nhân, gia đình", null, 4 },
                    { 7005, false, true, 7, "SUC_KHOE", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Sức khỏe", null, 5 },
                    { 7006, false, true, 7, "HOC_TAP", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Đi học", null, 6 },
                    { 7007, false, true, 7, "CHUYEN_NOI_O", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Chuyển nơi ở", null, 7 },
                    { 7008, false, true, 7, "HET_HAN_HD", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Hết hạn hợp đồng, không tái ký", null, 8 },
                    { 7009, false, true, 7, "KHONG_DAT_THU_VIEC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Không đạt thử việc", null, 9 },
                    { 7010, false, true, 7, "KY_LUAT", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Kỷ luật sa thải", null, 10 },
                    { 7011, false, true, 7, "NGHI_HUU", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Nghỉ hưu", null, 11 },
                    { 7012, false, true, 7, "KHAC", null, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", "Khác", null, 12 }
                });

            migrationBuilder.InsertData(
                table: "VaiTroQuyen",
                columns: new[] { "Id", "DaXoa", "NgayCapNhat", "NgayTao", "NguoiCapNhat", "NguoiTao", "PhamVi", "QuyenId", "VaiTroId" },
                values: new object[,]
                {
                    { 1, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 1, 1 },
                    { 2, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 1, 2 },
                    { 3, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 1, 3 },
                    { 4, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 1, 4 },
                    { 5, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 1, 5 },
                    { 6, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 1, 6 },
                    { 7, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 2, 1 },
                    { 8, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 2, 2 },
                    { 9, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 2, 3 },
                    { 10, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 2, 4 },
                    { 11, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 2, 5 },
                    { 12, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 3, 1 },
                    { 13, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 3, 2 },
                    { 14, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 4, 1 },
                    { 15, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 4, 2 },
                    { 16, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 4, 3 },
                    { 17, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 4, 4 },
                    { 18, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 4, 5 },
                    { 19, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 4, 6 },
                    { 20, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 5, 2 },
                    { 21, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 6, 2 },
                    { 22, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 6, 6 },
                    { 23, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 7, 2 },
                    { 24, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 8, 1 },
                    { 25, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 8, 2 },
                    { 26, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 8, 3 },
                    { 27, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 8, 4 },
                    { 28, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 8, 5 },
                    { 29, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 8, 6 },
                    { 30, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 9, 2 },
                    { 31, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 10, 1 },
                    { 32, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 10, 2 },
                    { 33, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 10, 3 },
                    { 34, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 10, 4 },
                    { 35, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 10, 5 },
                    { 36, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 11, 1 },
                    { 37, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 11, 2 },
                    { 38, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 11, 3 },
                    { 39, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 12, 1 },
                    { 40, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 12, 2 },
                    { 41, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 12, 3 },
                    { 42, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 12, 4 },
                    { 43, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 12, 5 },
                    { 44, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 12, 6 },
                    { 45, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 13, 2 },
                    { 46, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 13, 3 },
                    { 47, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 14, 1 },
                    { 48, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 14, 2 },
                    { 49, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 14, 3 },
                    { 50, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 14, 4 },
                    { 51, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 14, 5 },
                    { 52, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 14, 6 },
                    { 53, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 15, 2 },
                    { 54, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 15, 3 },
                    { 55, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 16, 2 },
                    { 56, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 17, 1 },
                    { 57, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 17, 2 },
                    { 58, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 17, 3 },
                    { 59, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 17, 4 },
                    { 60, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 17, 5 },
                    { 61, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 17, 6 },
                    { 62, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 18, 3 },
                    { 63, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 18, 6 },
                    { 64, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 19, 2 },
                    { 65, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 19, 3 },
                    { 66, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 20, 2 },
                    { 67, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 20, 5 },
                    { 68, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 21, 2 },
                    { 69, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 21, 3 },
                    { 70, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 21, 4 },
                    { 71, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 21, 5 },
                    { 72, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 2, 22, 3 },
                    { 73, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 23, 2 },
                    { 74, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 24, 1 },
                    { 75, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 24, 2 },
                    { 76, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 25, 2 },
                    { 77, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 25, 4 },
                    { 78, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 25, 5 },
                    { 79, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 26, 4 },
                    { 80, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 27, 5 },
                    { 81, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 28, 4 },
                    { 82, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 29, 2 },
                    { 83, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 29, 4 },
                    { 84, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 29, 5 },
                    { 85, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 1, 29, 6 },
                    { 86, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 30, 1 },
                    { 87, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 30, 2 },
                    { 88, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 30, 4 },
                    { 89, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 30, 5 },
                    { 90, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 31, 1 },
                    { 91, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 32, 1 },
                    { 92, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 32, 4 },
                    { 93, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 33, 1 },
                    { 94, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 33, 2 },
                    { 95, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 33, 3 },
                    { 96, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 33, 4 },
                    { 97, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 33, 5 },
                    { 98, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 33, 6 },
                    { 99, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 34, 1 },
                    { 100, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 34, 2 },
                    { 101, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 35, 1 },
                    { 102, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 35, 2 },
                    { 103, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 36, 1 },
                    { 104, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 36, 2 },
                    { 105, false, null, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, "seed", 3, 37, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_DanTocId",
                table: "NhanVien",
                column: "DanTocId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_LyDoNghiViecId",
                table: "NhanVien",
                column: "LyDoNghiViecId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_NganHangId",
                table: "NhanVien",
                column: "NganHangId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_QuocTichId",
                table: "NhanVien",
                column: "QuocTichId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TonGiaoId",
                table: "NhanVien",
                column: "TonGiaoId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TrinhDoHocVanId",
                table: "NhanVien",
                column: "TrinhDoHocVanId");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiPhuThuoc_QuanHeId",
                table: "NguoiPhuThuoc",
                column: "QuanHeId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhMuc_LoaiDanhMucId_Ma",
                table: "DanhMuc",
                columns: new[] { "LoaiDanhMucId", "Ma" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DanhMuc_LoaiDanhMucId_ThuTu",
                table: "DanhMuc",
                columns: new[] { "LoaiDanhMucId", "ThuTu" });

            migrationBuilder.CreateIndex(
                name: "IX_LoaiDanhMuc_Ma",
                table: "LoaiDanhMuc",
                column: "Ma",
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_NhatKyDangNhap_NguoiDungId_ThoiDiem",
                table: "NhatKyDangNhap",
                columns: new[] { "NguoiDungId", "ThoiDiem" });

            migrationBuilder.CreateIndex(
                name: "IX_NhatKyDangNhap_ThoiDiem",
                table: "NhatKyDangNhap",
                column: "ThoiDiem");

            migrationBuilder.CreateIndex(
                name: "IX_Quyen_Ma",
                table: "Quyen",
                column: "Ma",
                unique: true);

            // RoleNameIndex đã có sẵn – đi theo bảng khi đổi tên AspNetRoles → VaiTro.

            migrationBuilder.CreateIndex(
                name: "IX_VaiTroQuyen_QuyenId",
                table: "VaiTroQuyen",
                column: "QuyenId");

            migrationBuilder.CreateIndex(
                name: "IX_VaiTroQuyen_VaiTroId_QuyenId",
                table: "VaiTroQuyen",
                columns: new[] { "VaiTroId", "QuyenId" },
                unique: true,
                filter: "[DaXoa] = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_NguoiDung_NguoiDuyetId",
                table: "BangLuong",
                column: "NguoiDuyetId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuDuyet_NguoiDung_NguoiThucHienId",
                table: "LichSuDuyet",
                column: "NguoiThucHienId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDung_NhanVien_NhanVienId",
                table: "NguoiDung",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDungClaim_NguoiDung_UserId",
                table: "NguoiDungClaim",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDungDangNhapNgoai_NguoiDung_UserId",
                table: "NguoiDungDangNhapNgoai",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDungToken_NguoiDung_UserId",
                table: "NguoiDungToken",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDungVaiTro_NguoiDung_UserId",
                table: "NguoiDungVaiTro",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiDungVaiTro_VaiTro_RoleId",
                table: "NguoiDungVaiTro",
                column: "RoleId",
                principalTable: "VaiTro",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiPhuThuoc_DanhMuc_QuanHeId",
                table: "NguoiPhuThuoc",
                column: "QuanHeId",
                principalTable: "DanhMuc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_DanhMuc_DanTocId",
                table: "NhanVien",
                column: "DanTocId",
                principalTable: "DanhMuc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_DanhMuc_LyDoNghiViecId",
                table: "NhanVien",
                column: "LyDoNghiViecId",
                principalTable: "DanhMuc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_DanhMuc_NganHangId",
                table: "NhanVien",
                column: "NganHangId",
                principalTable: "DanhMuc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_DanhMuc_QuocTichId",
                table: "NhanVien",
                column: "QuocTichId",
                principalTable: "DanhMuc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_DanhMuc_TonGiaoId",
                table: "NhanVien",
                column: "TonGiaoId",
                principalTable: "DanhMuc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NhanVien_DanhMuc_TrinhDoHocVanId",
                table: "NhanVien",
                column: "TrinhDoHocVanId",
                principalTable: "DanhMuc",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshToken_NguoiDung_NguoiDungId",
                table: "RefreshToken",
                column: "NguoiDungId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VaiTroClaim_VaiTro_RoleId",
                table: "VaiTroClaim",
                column: "RoleId",
                principalTable: "VaiTro",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_XacNhanBangCongBoPhan_NguoiDung_NguoiXacNhanId",
                table: "XacNhanBangCongBoPhan",
                column: "NguoiXacNhanId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuong_NguoiDung_NguoiDuyetId",
                table: "BangLuong");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuDuyet_NguoiDung_NguoiThucHienId",
                table: "LichSuDuyet");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDung_NhanVien_NhanVienId",
                table: "NguoiDung");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDungClaim_NguoiDung_UserId",
                table: "NguoiDungClaim");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDungDangNhapNgoai_NguoiDung_UserId",
                table: "NguoiDungDangNhapNgoai");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDungToken_NguoiDung_UserId",
                table: "NguoiDungToken");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDungVaiTro_NguoiDung_UserId",
                table: "NguoiDungVaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiDungVaiTro_VaiTro_RoleId",
                table: "NguoiDungVaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiPhuThuoc_DanhMuc_QuanHeId",
                table: "NguoiPhuThuoc");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_DanhMuc_DanTocId",
                table: "NhanVien");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_DanhMuc_LyDoNghiViecId",
                table: "NhanVien");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_DanhMuc_NganHangId",
                table: "NhanVien");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_DanhMuc_QuocTichId",
                table: "NhanVien");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_DanhMuc_TonGiaoId",
                table: "NhanVien");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanVien_DanhMuc_TrinhDoHocVanId",
                table: "NhanVien");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshToken_NguoiDung_NguoiDungId",
                table: "RefreshToken");

            migrationBuilder.DropForeignKey(
                name: "FK_VaiTroClaim_VaiTro_RoleId",
                table: "VaiTroClaim");

            migrationBuilder.DropForeignKey(
                name: "FK_XacNhanBangCongBoPhan_NguoiDung_NguoiXacNhanId",
                table: "XacNhanBangCongBoPhan");

            migrationBuilder.DropTable(
                name: "DanhMuc");

            migrationBuilder.DropTable(
                name: "NhatKyDangNhap");

            migrationBuilder.DropTable(
                name: "VaiTroQuyen");

            migrationBuilder.DropTable(
                name: "LoaiDanhMuc");

            migrationBuilder.DropTable(
                name: "Quyen");

            // [Sửa tay] Đối xứng với Up: bỏ cột mới rồi đổi tên VaiTro → AspNetRoles (giữ dữ liệu vai trò).
            migrationBuilder.DropPrimaryKey(
                name: "PK_VaiTro",
                table: "VaiTro");

            migrationBuilder.DropColumn(name: "TenHienThi", table: "VaiTro");
            migrationBuilder.DropColumn(name: "MoTa", table: "VaiTro");
            migrationBuilder.DropColumn(name: "LaHeThong", table: "VaiTro");
            migrationBuilder.DropColumn(name: "ThuTu", table: "VaiTro");
            migrationBuilder.DropColumn(name: "NhomGiaoDien", table: "VaiTro");

            migrationBuilder.RenameTable(
                name: "VaiTro",
                newName: "AspNetRoles");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_DanTocId",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_LyDoNghiViecId",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_NganHangId",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_QuocTichId",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_TonGiaoId",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NhanVien_TrinhDoHocVanId",
                table: "NhanVien");

            migrationBuilder.DropIndex(
                name: "IX_NguoiPhuThuoc_QuanHeId",
                table: "NguoiPhuThuoc");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VaiTroClaim",
                table: "VaiTroClaim");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NguoiDungVaiTro",
                table: "NguoiDungVaiTro");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NguoiDungToken",
                table: "NguoiDungToken");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NguoiDungDangNhapNgoai",
                table: "NguoiDungDangNhapNgoai");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NguoiDungClaim",
                table: "NguoiDungClaim");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NguoiDung",
                table: "NguoiDung");

            migrationBuilder.DropColumn(
                name: "DanTocId",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "GhiChuNghiViec",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "LyDoNghiViecId",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "NganHangId",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "QuocTichId",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "TinhTrangHonNhan",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "TonGiaoId",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "TrinhDoHocVanId",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "QuanHeId",
                table: "NguoiPhuThuoc");

            migrationBuilder.DropColumn(
                name: "BatBuocDoiMatKhau",
                table: "NguoiDung");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "NguoiDung");

            migrationBuilder.DropColumn(
                name: "LanDangNhapCuoi",
                table: "NguoiDung");

            migrationBuilder.RenameTable(
                name: "VaiTroClaim",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "NguoiDungVaiTro",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "NguoiDungToken",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "NguoiDungDangNhapNgoai",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "NguoiDungClaim",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "NguoiDung",
                newName: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "QueQuan",
                table: "NhanVien");

            migrationBuilder.AddColumn<string>(
                name: "LyDoNghiViec",
                table: "NhanVien",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.RenameIndex(
                name: "IX_VaiTroClaim_RoleId",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_NguoiDungVaiTro_RoleId",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_NguoiDungDangNhapNgoai_UserId",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_NguoiDungClaim_UserId",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_NguoiDung_NhanVienId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_NhanVienId");

            migrationBuilder.AddColumn<string>(
                name: "NganHang",
                table: "NhanVien",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuanHe",
                table: "NguoiPhuThuoc",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_NhanVien_NhanVienId",
                table: "AspNetUsers",
                column: "NhanVienId",
                principalTable: "NhanVien",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuong_AspNetUsers_NguoiDuyetId",
                table: "BangLuong",
                column: "NguoiDuyetId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuDuyet_AspNetUsers_NguoiThucHienId",
                table: "LichSuDuyet",
                column: "NguoiThucHienId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshToken_AspNetUsers_NguoiDungId",
                table: "RefreshToken",
                column: "NguoiDungId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_XacNhanBangCongBoPhan_AspNetUsers_NguoiXacNhanId",
                table: "XacNhanBangCongBoPhan",
                column: "NguoiXacNhanId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
