using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class BoSungNhomLaoDongVaDonViPhuCap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDongPhuCap_SoTien",
                table: "HopDongPhuCap");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDong_ThuViec",
                table: "HopDong");

            migrationBuilder.RenameColumn(
                name: "ThoiGioLamViecMacDinh",
                table: "ThongTinDonVi",
                newName: "ThoiGioLamViecXoayCa");

            migrationBuilder.AddColumn<string>(
                name: "ThoiGioLamViecBo",
                table: "ThongTinDonVi",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CoSoTinh",
                table: "LoaiPhuCap",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonViTinh",
                table: "LoaiPhuCap",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "SoTien",
                table: "HopDongPhuCap",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AddColumn<decimal>(
                name: "TyLe",
                table: "HopDongPhuCap",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongCoBanChinhThuc",
                table: "HopDong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LuongHieuQuaChinhThuc",
                table: "HopDong",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NhomLaoDong",
                table: "HopDong",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<decimal>(
                name: "TyLeLuongThuViec",
                table: "HopDong",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CoSoTinh", "DonViTinh" },
                values: new object[] { null, 1 });

            migrationBuilder.UpdateData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CoSoTinh", "DonViTinh" },
                values: new object[] { null, 1 });

            migrationBuilder.UpdateData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CoSoTinh", "DonViTinh" },
                values: new object[] { null, 1 });

            migrationBuilder.UpdateData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CoSoTinh", "DonViTinh" },
                values: new object[] { null, 1 });

            migrationBuilder.UpdateData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CoSoTinh", "DonViTinh" },
                values: new object[] { null, 1 });

            migrationBuilder.UpdateData(
                table: "LoaiPhuCap",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CoSoTinh", "DonViTinh" },
                values: new object[] { null, 1 });

            migrationBuilder.UpdateData(
                table: "ThongTinDonVi",
                keyColumn: "Id",
                keyValue: 1,
                column: "ThoiGioLamViecBo",
                value: null);

            // Chuyển dữ liệu (analyze/dieu-chinh-lap-hop-dong Q10) – trước khi thêm CHECK:
            // 1) thời giờ mặc định cũ dùng cho cả hai nhóm; 2) HĐ chụp nhóm lao động hiện tại của NV;
            // 3) HĐ thử việc: lương chính thức dự kiến cũ ⇒ CB chính thức, HQ chính thức = 0,
            //    tỷ lệ = (CB + HQ thử việc) / chính thức, chặn trong (0, 100]; lương thử việc đã lưu giữ nguyên.
            // EXEC: biên dịch trễ – script idempotent biên dịch cả batch trước khi cột mới tồn tại.
            migrationBuilder.Sql("EXEC(N'UPDATE [ThongTinDonVi] SET [ThoiGioLamViecBo] = [ThoiGioLamViecXoayCa];');");
            migrationBuilder.Sql(
                "EXEC(N'UPDATE [HopDong] SET [NhomLaoDong] = (SELECT [n].[NhomLaoDong] FROM [NhanVien] AS [n] WHERE [n].[Id] = [HopDong].[NhanVienId]);');");
            migrationBuilder.Sql("""
                EXEC(N'UPDATE [HopDong]
                SET [LuongCoBanChinhThuc] = [LuongChinhThucDuKien],
                    [LuongHieuQuaChinhThuc] = 0,
                    [TyLeLuongThuViec] = CASE
                        WHEN [LuongChinhThucDuKien] <= 0
                             OR ([LuongCoBan] + [LuongHieuQua]) >= [LuongChinhThucDuKien] THEN 100
                        WHEN ([LuongCoBan] + [LuongHieuQua]) <= 0 THEN 0.01
                        ELSE ROUND(([LuongCoBan] + [LuongHieuQua]) * 100.0 / [LuongChinhThucDuKien], 2) END
                WHERE [Loai] = 1 AND [LuongChinhThucDuKien] IS NOT NULL;');
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_LoaiPhuCap_CoSoTinh",
                table: "LoaiPhuCap",
                sql: "([DonViTinh] = 2 AND [CoSoTinh] IS NOT NULL) OR ([DonViTinh] = 1 AND [CoSoTinh] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDongPhuCap_MotGiaTri",
                table: "HopDongPhuCap",
                sql: "([SoTien] IS NULL AND [TyLe] IS NOT NULL) OR ([SoTien] IS NOT NULL AND [TyLe] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDongPhuCap_SoTien",
                table: "HopDongPhuCap",
                sql: "[SoTien] IS NULL OR [SoTien] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDongPhuCap_TyLe",
                table: "HopDongPhuCap",
                sql: "[TyLe] IS NULL OR [TyLe] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDong_ThuViec",
                table: "HopDong",
                sql: "[Loai] <> 1 OR ([LuongChinhThucDuKien] IS NOT NULL AND [LuongCoBanChinhThuc] IS NOT NULL AND [TyLeLuongThuViec] IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDong_TyLeLuongThuViec",
                table: "HopDong",
                sql: "[TyLeLuongThuViec] IS NULL OR ([TyLeLuongThuViec] > 0 AND [TyLeLuongThuViec] <= 100)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_LoaiPhuCap_CoSoTinh",
                table: "LoaiPhuCap");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDongPhuCap_MotGiaTri",
                table: "HopDongPhuCap");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDongPhuCap_SoTien",
                table: "HopDongPhuCap");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDongPhuCap_TyLe",
                table: "HopDongPhuCap");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDong_ThuViec",
                table: "HopDong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HopDong_TyLeLuongThuViec",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "ThoiGioLamViecBo",
                table: "ThongTinDonVi");

            migrationBuilder.DropColumn(
                name: "CoSoTinh",
                table: "LoaiPhuCap");

            migrationBuilder.DropColumn(
                name: "DonViTinh",
                table: "LoaiPhuCap");

            migrationBuilder.DropColumn(
                name: "TyLe",
                table: "HopDongPhuCap");

            migrationBuilder.DropColumn(
                name: "LuongCoBanChinhThuc",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "LuongHieuQuaChinhThuc",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "NhomLaoDong",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "TyLeLuongThuViec",
                table: "HopDong");

            migrationBuilder.RenameColumn(
                name: "ThoiGioLamViecXoayCa",
                table: "ThongTinDonVi",
                newName: "ThoiGioLamViecMacDinh");

            migrationBuilder.AlterColumn<decimal>(
                name: "SoTien",
                table: "HopDongPhuCap",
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

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDongPhuCap_SoTien",
                table: "HopDongPhuCap",
                sql: "[SoTien] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_HopDong_ThuViec",
                table: "HopDong",
                sql: "[Loai] <> 1 OR [LuongChinhThucDuKien] IS NOT NULL");
        }
    }
}
