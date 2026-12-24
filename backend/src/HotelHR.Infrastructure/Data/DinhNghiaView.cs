namespace HotelHR.Infrastructure.Data;

/// <summary>
/// Định nghĩa view SQL (module-2/03 §5, D9) – dùng chung cho migration (<c>migrationBuilder.Sql</c>) và test SQLite
/// (<c>EnsureCreated</c> không tạo view). Viết cú pháp chung: không <c>TOP</c>, không hàm riêng SQL Server.
/// Lọc phạm vi người dùng làm ở service, không đưa vào view.
/// </summary>
public static class DinhNghiaView
{
    public const string KpiNhanSu = "vw_KpiNhanSu";
    public const string TienDoTuyenDung = "vw_TienDoTuyenDung";
    public const string LuongApDung = "vw_LuongApDung";

    /// <summary>Số nhân viên theo bộ phận, trạng thái và nhóm lao động (Dashboard 2.8).</summary>
    public const string TaoKpiNhanSu = """
        CREATE VIEW vw_KpiNhanSu AS
        SELECT nv.BoPhanId, bp.BoPhanChaId, bp.Ten AS TenBoPhan,
               nv.TrangThai, nv.NhomLaoDong, COUNT(*) AS SoNhanVien
        FROM NhanVien nv
        JOIN BoPhan bp ON bp.Id = nv.BoPhanId
        WHERE nv.DaXoa = 0
        GROUP BY nv.BoPhanId, bp.BoPhanChaId, bp.Ten, nv.TrangThai, nv.NhomLaoDong
        """;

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
    public const string XoaKpiNhanSu = "DROP VIEW vw_KpiNhanSu";

    public static IReadOnlyList<string> TaoTatCa => [TaoKpiNhanSu, TaoTienDoTuyenDung, TaoLuongApDung];

    public const string XoaLuongApDung = "DROP VIEW vw_LuongApDung";

    // Phụ lục hiệu lực của cùng HĐ (alias tùy biến) – mã trạng thái khớp TrangThaiHopDong (HieuLuc = 2).
    private static string PhuLucHieuLuc(string a) => $"{a}.HopDongId = d.HopDongId AND {a}.TrangThai = 2 AND {a}.DaXoa = 0";

    /// <summary>Giá trị lũy kế: phụ lục mới nhất (ngày hiệu lực ≤ đầu đoạn) có trường khác null, nếu không thì HĐ.</summary>
    private static string LuyKe(string cotPhuLuc, string cotHopDong) => $"""
        COALESCE((SELECT p3.{cotPhuLuc} FROM PhuLucHopDong p3
                  WHERE {PhuLucHieuLuc("p3")} AND p3.{cotPhuLuc} IS NOT NULL
                    AND p3.NgayHieuLuc = (SELECT MAX(p4.NgayHieuLuc) FROM PhuLucHopDong p4
                                          WHERE {PhuLucHieuLuc("p4")} AND p4.{cotPhuLuc} IS NOT NULL
                                            AND p4.NgayHieuLuc <= d.TuNgay)), h.{cotHopDong})
        """;

    /// <summary>
    /// Đoạn lương áp dụng (module-3/03 §5, v0.9): một dòng cho mức gốc HĐ (hiệu lực / hết hạn / chấm dứt) và một dòng
    /// cho mỗi phụ lục hiệu lực. Truy vấn con tương quan theo <c>MAX(NgayHieuLuc)</c> (unique theo HĐ + ngày) thay
    /// <c>OUTER APPLY … TOP 1</c> để chạy được cả SQLite. Đoạn gốc dùng "≥" khi tìm phụ lục kế tiếp: phụ lục trùng
    /// ngày hiệu lực HĐ làm đoạn gốc rỗng (service bỏ qua).
    /// </summary>
    public static readonly string TaoLuongApDung = $"""
        CREATE VIEW vw_LuongApDung AS
        SELECT h.NhanVienId, d.HopDongId, d.PhuLucHopDongId, d.TuNgay,
               (SELECT MIN(p2.NgayHieuLuc) FROM PhuLucHopDong p2
                WHERE {PhuLucHieuLuc("p2")}
                  AND (p2.NgayHieuLuc > d.TuNgay OR (d.PhuLucHopDongId IS NULL AND p2.NgayHieuLuc = d.TuNgay))) AS TuNgayKeTiep,
               COALESCE(h.NgayChamDut, h.NgayHetHan) AS NgayKetThucHopDong,
               {LuyKe("LuongCoBanMoi", "LuongCoBan")} AS LuongCoBan,
               {LuyKe("LuongHieuQuaMoi", "LuongHieuQua")} AS LuongHieuQua,
               {LuyKe("LuongDongBaoHiemMoi", "LuongDongBaoHiem")} AS LuongDongBaoHiem,
               {LuyKe("ChucDanhMoiId", "ChucDanhId")} AS ChucDanhId,
               h.HinhThucTraLuong
        FROM (SELECT hd.Id AS HopDongId, NULL AS PhuLucHopDongId, hd.NgayHieuLuc AS TuNgay
              FROM HopDong hd WHERE hd.DaXoa = 0 AND hd.TrangThai IN (2, 3, 4)
              UNION ALL
              SELECT pl.HopDongId, pl.Id, pl.NgayHieuLuc
              FROM PhuLucHopDong pl WHERE pl.DaXoa = 0 AND pl.TrangThai = 2) d
        JOIN HopDong h ON h.Id = d.HopDongId
        WHERE h.DaXoa = 0 AND h.TrangThai IN (2, 3, 4)
        """;
}
