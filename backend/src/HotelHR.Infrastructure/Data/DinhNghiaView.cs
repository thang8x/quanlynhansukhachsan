namespace HotelHR.Infrastructure.Data;

/// <summary>
/// Định nghĩa view SQL (module-2/03 §5, D9) – dùng chung cho migration (<c>migrationBuilder.Sql</c>) và test SQLite
/// (<c>EnsureCreated</c> không tạo view). Viết cú pháp chung: không <c>TOP</c>, không hàm riêng SQL Server.
/// Lọc phạm vi người dùng làm ở service, không đưa vào view.
/// </summary>
public static class DinhNghiaView
{
    public const string TienDoTuyenDung = "vw_TienDoTuyenDung";

    /// <summary>Tiến độ từng phiếu nhu cầu + phễu hồ sơ theo trạng thái (FR-TD-16). Số trạng thái khớp <c>TrangThaiHoSoTuyenDung</c>.</summary>
    public const string TaoTienDoTuyenDung = """
        CREATE VIEW vw_TienDoTuyenDung AS
        SELECT p.Id AS PhieuNhuCauTuyenDungId, p.SoPhieu, p.BoPhanId, bp.Ten AS TenBoPhan,
               p.ChucDanhId, cd.Ten AS TenChucDanh, p.TrangThai, p.SoLuong, p.SoDaTiepNhan,
               p.NgayLap, p.NgayDuyet, p.NgayCanCo,
               SUM(CASE WHEN h.TrangThai = 1 THEN 1 ELSE 0 END) AS SoMoi,
               SUM(CASE WHEN h.TrangThai = 2 THEN 1 ELSE 0 END) AS SoSangLoc,
               SUM(CASE WHEN h.TrangThai = 3 THEN 1 ELSE 0 END) AS SoPhongVan,
               SUM(CASE WHEN h.TrangThai = 4 THEN 1 ELSE 0 END) AS SoDeNghi,
               SUM(CASE WHEN h.TrangThai IN (5, 6) THEN 1 ELSE 0 END) AS SoNhanViec,
               SUM(CASE WHEN h.TrangThai = 7 THEN 1 ELSE 0 END) AS SoKhongTuyen
        FROM PhieuNhuCauTuyenDung p
        JOIN BoPhan bp ON bp.Id = p.BoPhanId
        JOIN ChucDanh cd ON cd.Id = p.ChucDanhId
        LEFT JOIN HoSoTuyenDung h ON h.PhieuNhuCauTuyenDungId = p.Id AND h.DaXoa = 0
        WHERE p.DaXoa = 0
        GROUP BY p.Id, p.SoPhieu, p.BoPhanId, bp.Ten, p.ChucDanhId, cd.Ten, p.TrangThai,
                 p.SoLuong, p.SoDaTiepNhan, p.NgayLap, p.NgayDuyet, p.NgayCanCo
        """;

    public const string XoaTienDoTuyenDung = "DROP VIEW vw_TienDoTuyenDung";

    /// <summary>
    /// SQL Server: bọc trong <c>EXEC(N'…')</c> để chạy được trong khối <c>IF … BEGIN</c> của script idempotent
    /// (<c>CREATE VIEW</c> phải là lệnh đầu tiên của batch).
    /// </summary>
    public static string BocExec(string sql) => $"EXEC(N'{sql.Replace("'", "''")}')";

    /// <summary>Mọi lệnh tạo view theo thứ tự – <c>SqliteTestHost</c> chạy sau <c>EnsureCreated</c>.</summary>
    public static readonly IReadOnlyList<string> TaoTatCa = [TaoTienDoTuyenDung];
}
