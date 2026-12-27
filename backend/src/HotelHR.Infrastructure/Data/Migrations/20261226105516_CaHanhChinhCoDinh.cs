using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHR.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class CaHanhChinhCoDinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LaCaHanhChinh",
                table: "Ca",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Ca",
                keyColumn: "Id",
                keyValue: 1,
                column: "LaCaHanhChinh",
                value: true);

            migrationBuilder.UpdateData(
                table: "Ca",
                keyColumn: "Id",
                keyValue: 2,
                column: "LaCaHanhChinh",
                value: false);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Ca_HanhChinhKhongNghi",
                table: "Ca",
                sql: "NOT ([LaCaNghi] = 1 AND [LaCaHanhChinh] = 1)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Ca_HanhChinhKhongNghi",
                table: "Ca");

            migrationBuilder.DropColumn(
                name: "LaCaHanhChinh",
                table: "Ca");
        }
    }
}
