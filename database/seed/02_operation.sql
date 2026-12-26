/*
==============================================================================
  HOTEL HRMS - SEED DATA: 02_operation.sql (OPERATION MODULE)
  Môi trường : CHỈ HotelHR_Dev (chạy SAU 01_master.sql)
  Tính chất  : Idempotent, KHÔNG DELETE/TRUNCATE, giữ nguyên NV000001 & HD-2026-00001
  Bao phủ    : Tuyển dụng, Quyết định & Bổ nhiệm, Hợp đồng & Phụ lục,
               Lịch làm việc & Chấm công (3 mốc: 11/2026, 12/2026, 01/2027),
               Kỳ phép năm, Đơn từ TPH (Nghỉ/OT/Đổi ca/Giải trình), SoDuNghi,
               Xác nhận & Bảng công tháng 11/2026.
  Chạy bằng  : sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -d HotelHR_Dev -i 02_operation.sql
==============================================================================
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

DECLARE @CurDb NVARCHAR(128) = DB_NAME();
IF @CurDb <> N'HotelHR_Dev'
BEGIN
    RAISERROR(N'STOP: Script 02_operation.sql chỉ được phép chạy trên HotelHR_Dev (hiện tại: %s).', 16, 1, @CurDb);
    RETURN;
END;

DECLARE @Now DATETIME2 = SYSUTCDATETIME();
DECLARE @Tag NVARCHAR(100) = N'seed-td';
DECLARE @Note NVARCHAR(200) = N'[TESTDATA] Dữ liệu mẫu kiểm thử HRMS';

DECLARE @UsrAdmin INT = (SELECT TOP 1 Id FROM dbo.NguoiDung WHERE UserName = N'admin');
DECLARE @UsrHR    INT = ISNULL((SELECT TOP 1 Id FROM dbo.NguoiDung WHERE UserName = N'hr.demo'), @UsrAdmin);
DECLARE @UsrTBP   INT = ISNULL((SELECT TOP 1 Id FROM dbo.NguoiDung WHERE UserName = N'tbp.demo'), @UsrAdmin);
DECLARE @UsrGM    INT = ISNULL((SELECT TOP 1 Id FROM dbo.NguoiDung WHERE UserName = N'gm.demo'), @UsrAdmin);
DECLARE @NguoiKyDef INT = (SELECT TOP 1 Id FROM dbo.NguoiKyDaiDien WHERE LaMacDinh = 1 AND DaXoa = 0);
DECLARE @NguoiKyUQ  INT = ISNULL((SELECT TOP 1 Id FROM dbo.NguoiKyDaiDien WHERE SoGiayUyQuyen = N'01/UQ-TD-2026' AND DaXoa = 0), @NguoiKyDef);
DECLARE @Ky11 INT = (SELECT Id FROM dbo.KyLuong WHERE Nam = 2026 AND Thang = 11 AND DaXoa = 0);
DECLARE @Ky12 INT = (SELECT Id FROM dbo.KyLuong WHERE Nam = 2026 AND Thang = 12 AND DaXoa = 0);
DECLARE @Ky01 INT = (SELECT Id FROM dbo.KyLuong WHERE Nam = 2027 AND Thang = 1  AND DaXoa = 0);

IF @Ky11 IS NULL OR @Ky12 IS NULL OR @Ky01 IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.NhanVien WHERE MaNhanVien = N'TD001' AND DaXoa = 0)
BEGIN
    RAISERROR(N'Hãy chạy 01_master.sql trước khi chạy 02_operation.sql.', 16, 1);
    RETURN;
END;

BEGIN TRY
BEGIN TRANSACTION;

/*============================================================================
  PHẦN A: TUYỂN DỤNG (8 bảng)
============================================================================*/
DECLARE @PhieuDefs TABLE (SoPhieu VARCHAR(20), NgayLap DATE, BpMa NVARCHAR(20), CdMa NVARCHAR(20), SoLuong INT, DaTN INT, LoaiHinh INT, Nhom INT, LyDo INT, TrangThai INT, NgayCanCo DATE, TuTV DATE NULL, DenTV DATE NULL, ThayMa NVARCHAR(20) NULL);
INSERT INTO @PhieuDefs VALUES
    ('TD-NC-2026-001', '2026-10-01', 'FB-NH',  'FB-PV',   2, 1, 1, 2, 2, 4, '2026-12-15', NULL,         NULL,         NULL),    -- DangTuyen (1 đã tiếp nhận TD023)
    ('TD-NC-2026-002', '2026-10-05', 'HK-BP',  'HK-NVB',  1, 0, 1, 2, 1, 3, '2026-12-20', NULL,         NULL,         'TD013'), -- ChoDuyet thay thế TD013
    ('TD-NC-2026-003', '2026-10-10', 'FO-LT',  'LT-NV',   1, 1, 1, 2, 2, 6, '2026-12-10', NULL,         NULL,         NULL),    -- HoanThanh (TD004)
    ('TD-NC-2026-004', '2026-11-01', 'BEP-NONG','BEP-COM',1, 0, 1, 2, 2, 2, '2027-01-15', NULL,         NULL,         NULL),    -- ChoThamDinh
    ('TD-NC-2026-005', '2026-11-10', 'FB-TIEC','FB-TIEC', 3, 0, 3, 2, 4, 1, '2027-02-01', '2027-02-01', '2027-02-28', NULL),    -- Nhap (thời vụ)
    ('TD-NC-2026-006', '2026-09-15', 'SM',     'SM-NV',   1, 0, 1, 1, 3, 5, '2026-12-30', NULL,         NULL,         NULL),    -- TamDung
    ('TD-NC-2026-007', '2026-09-20', 'KT',     'KT-KTV',  1, 0, 1, 2, 2, 7, '2026-11-30', NULL,         NULL,         NULL),    -- TuChoi
    ('TD-NC-2026-008', '2026-09-25', 'AN',     'AN-NV',   1, 0, 1, 2, 1, 8, '2026-12-01', NULL,         NULL,         'TD036'); -- DaHuy

INSERT INTO dbo.PhieuNhuCauTuyenDung (
    SoPhieu, NgayLap, NguoiDeXuatId, BoPhanId, ChucDanhId, CapBacId,
    SoLuong, SoDaTiepNhan, LoaiHinhLamViec, NhomLaoDong, LyDo, NhanVienThayTheId,
    ThoiVuTuNgay, ThoiVuDenNgay, MoTaCongViec, TrinhDoToiThieuId,
    YeuCauKinhNghiem, YeuCauNgoaiNgu, YeuCauChungChi,
    LuongDuKienTu, LuongDuKienDen, NgayCanCo, TrangThai, NguoiDuyetId, NgayDuyet,
    NgayTao, NguoiTao, DaXoa
)
SELECT
    p.SoPhieu, p.NgayLap, @UsrTBP, bp.Id, cd.Id, cb.Id,
    p.SoLuong, p.DaTN, p.LoaiHinh, p.Nhom, p.LyDo, nvThay.Id,
    p.TuTV, p.DenTV, @Note + N' – nhu cầu ' + p.SoPhieu, 4004,
    N'Ưu tiên có kinh nghiệm khách sạn', N'Tiếng Anh giao tiếp cơ bản', N'ATTP/KSK theo quy định',
    7000000, 12000000, p.NgayCanCo, p.TrangThai,
    CASE WHEN p.TrangThai IN (4, 5, 6, 7) THEN @UsrGM ELSE NULL END,
    CASE WHEN p.TrangThai IN (4, 5, 6, 7) THEN DATEADD(DAY, 3, CAST(p.NgayLap AS DATETIME2)) ELSE NULL END,
    @Now, @Tag, 0
FROM @PhieuDefs p
JOIN dbo.BoPhan bp ON bp.Ma = p.BpMa AND bp.DaXoa = 0
JOIN dbo.ChucDanh cd ON cd.Ma = p.CdMa AND cd.DaXoa = 0
JOIN dbo.CapBac cb ON cb.Bac = 1 AND cb.DaXoa = 0
LEFT JOIN dbo.NhanVien nvThay ON nvThay.MaNhanVien = p.ThayMa AND nvThay.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.PhieuNhuCauTuyenDung x WHERE x.SoPhieu = p.SoPhieu AND x.DaXoa = 0);

-- 20 Hồ sơ ứng viên (MaHoSo VARCHAR(10), đủ 7 trạng thái 1..7, gồm ứng tuyển lại & tái tuyển)
DECLARE @HsDefs TABLE (MaHoSo VARCHAR(10), SoPhieu VARCHAR(20), HoTen NVARCHAR(100), TenKD NVARCHAR(100), GioiTinh INT, NgayNop DATE, NguonId INT, TrangThai INT, LyDoKT INT NULL, NvMa NVARCHAR(20) NULL, NvCuMa NVARCHAR(20) NULL, GocMa VARCHAR(10) NULL, AnDanh BIT);
INSERT INTO @HsDefs VALUES
    ('TDHS260001', 'TD-NC-2026-001', N'Châu Minh Quân',      N'chau minh quan',      1, '2026-10-12', 8002, 6, NULL, 'TD023', NULL,    NULL,         0), -- DaTiepNhan (TD023)
    ('TDHS260002', 'TD-NC-2026-003', N'Ngô Thị Nhân Viên Mới',N'ngo thi nhan vien moi',2,'2026-10-18', 8001, 6, NULL, 'TD004', NULL,    NULL,         0), -- DaTiepNhan (TD004)
    ('TDHS260003', 'TD-NC-2026-001', N'Nguyễn Hải Đăng',     N'nguyen hai dang',     1, '2026-10-15', 8002, 5, NULL, NULL,    NULL,    NULL,         0), -- NhanViec
    ('TDHS260004', 'TD-NC-2026-001', N'Trần Thu Thảo',       N'tran thu thao',       2, '2026-10-20', 8003, 4, NULL, NULL,    NULL,    NULL,         0), -- DeNghi
    ('TDHS260005', 'TD-NC-2026-001', N'Phạm Minh Tiến',      N'pham minh tien',      1, '2026-10-22', 8004, 3, NULL, NULL,    NULL,    NULL,         0), -- PhongVan
    ('TDHS260006', 'TD-NC-2026-001', N'Lê Ngọc Hân',         N'le ngoc han',         2, '2026-10-25', 8005, 3, NULL, NULL,    NULL,    NULL,         0), -- PhongVan
    ('TDHS260007', 'TD-NC-2026-001', N'Vũ Hoàng Long',       N'vu hoang long',       1, '2026-10-26', 8002, 2, NULL, NULL,    NULL,    NULL,         0), -- SangLoc
    ('TDHS260008', 'TD-NC-2026-001', N'Đỗ Thị Khánh Linh',   N'do thi khanh linh',   2, '2026-10-28', 8001, 2, NULL, NULL,    NULL,    NULL,         0), -- SangLoc
    ('TDHS260009', 'TD-NC-2026-001', N'Hoàng Văn Dũng',      N'hoang van dung',      1, '2026-11-01', 8003, 1, NULL, NULL,    NULL,    NULL,         0), -- Moi
    ('TDHS260010', 'TD-NC-2026-001', N'Bùi Thị Bích',        N'bui thi bich',        2, '2026-11-02', 8002, 1, NULL, NULL,    NULL,    NULL,         0), -- Moi
    ('TDHS260011', 'TD-NC-2026-001', N'Đinh Văn Cường',      N'dinh van cuong',      1, '2026-10-08', 8002, 7, 9001, NULL,    NULL,    NULL,         0), -- KhongTuyen (gốc)
    ('TDHS260012', 'TD-NC-2026-001', N'Đinh Văn Cường',      N'dinh van cuong',      1, '2026-11-18', 8002, 3, NULL, NULL,    NULL,    'TDHS260011', 0), -- Ứng tuyển lại
    ('TDHS260013', 'TD-NC-2026-002', N'Lý Văn Sơn',          N'ly van son',          1, '2026-12-01', 8004, 2, NULL, NULL,    'TD013', NULL,         0), -- Tái tuyển NV cũ
    ('TDHS260014', 'TD-NC-2026-001', N'Mai Văn Hậu',         N'mai van hau',         1, '2026-10-09', 8003, 7, 9002, NULL,    NULL,    NULL,         0),
    ('TDHS260015', 'TD-NC-2026-001', N'Nguyễn Kiều Trang',   N'nguyen kieu trang',   2, '2026-10-10', 8002, 7, 9003, NULL,    NULL,    NULL,         0),
    ('TDHS260016', 'TD-NC-2026-003', N'Phan Quốc Anh',       N'phan quoc anh',       1, '2026-10-14', 8001, 7, 9004, NULL,    NULL,    NULL,         0),
    ('TDHS260017', 'TD-NC-2026-003', N'Tô Thị Minh',         N'to thi minh',         2, '2026-10-16', 8002, 7, 9005, NULL,    NULL,    NULL,         0),
    ('TDHS260018', 'TD-NC-2026-004', N'Vương Gia Hưng',      N'vuong gia hung',      1, '2026-11-05', 8005, 1, NULL, NULL,    NULL,    NULL,         0),
    ('TDHS260019', 'TD-NC-2026-004', N'Trịnh Thị Ngọc',      N'trinh thi ngoc',      2, '2026-11-06', 8003, 2, NULL, NULL,    NULL,    NULL,         0),
    ('TDHS260020', 'TD-NC-2026-006', N'Ứng viên đã ẩn danh', N'ung vien da an danh', 1, '2025-09-01', 8002, 7, 9001, NULL,    NULL,    NULL,         1); -- Đã ẩn danh

INSERT INTO dbo.HoSoTuyenDung (
    MaHoSo, PhieuNhuCauTuyenDungId, HoSoGocId, NgayNop, NguonUngTuyenId, NguoiGioiThieuId,
    LuongMongMuon, NgayCoTheDiLam, DongYXuLyDuLieu, NgayDongY,
    HoTen, TenKhongDau, GioiTinh, NgaySinh, NoiSinhTinhThanhId, QueQuanTinhThanhId, QuocTichId,
    SoDienThoai, Email, DiaChiLienHe, TrinhDoHocVanId,
    KinhNghiem, NgoaiNgu, SoCCCD, DanTocId, TonGiaoId, TinhTrangHonNhan, NganHangId,
    TrangThai, LyDoKhongTuyenId, GhiChuKetQua, NgayKetThuc,
    NhanVienId, NhanVienCuId, QuyetDinhTiepNhanId, DaAnDanh, NgayAnDanh,
    NgayTao, NguoiTao, DaXoa
)
SELECT
    h.MaHoSo, p.Id, NULL, h.NgayNop, h.NguonId, NULL,
    9000000, DATEADD(DAY, 15, h.NgayNop), 1, CAST(h.NgayNop AS DATETIME2),
    h.HoTen, h.TenKD, h.GioiTinh, '1999-05-01', 1, 1, 3001,
    CASE WHEN h.AnDanh = 1 THEN NULL ELSE '090088' + RIGHT(h.MaHoSo, 4) END,
    CASE WHEN h.AnDanh = 1 THEN NULL ELSE LOWER(h.MaHoSo) + N'@testdata.invalid' END,
    CASE WHEN h.AnDanh = 1 THEN NULL ELSE N'Địa chỉ giả lập – ' + h.MaHoSo END,
    4005, N'1–2 năm kinh nghiệm khách sạn', N'Tiếng Anh giao tiếp',
    CASE WHEN h.AnDanh = 1 THEN NULL ELSE N'001199' + RIGHT(h.MaHoSo, 6) END,
    1001, 2001, 1, 6001,
    h.TrangThai, h.LyDoKT, @Note,
    CASE WHEN h.TrangThai IN (6, 7) THEN DATEADD(DAY, 20, h.NgayNop) ELSE NULL END,
    nv.Id, nvCu.Id, NULL, h.AnDanh,
    CASE WHEN h.AnDanh = 1 THEN '2026-10-01T00:00:00' ELSE NULL END,
    @Now, @Tag, 0
FROM @HsDefs h
JOIN dbo.PhieuNhuCauTuyenDung p ON p.SoPhieu = h.SoPhieu AND p.DaXoa = 0
LEFT JOIN dbo.NhanVien nv ON nv.MaNhanVien = h.NvMa AND nv.DaXoa = 0
LEFT JOIN dbo.NhanVien nvCu ON nvCu.MaNhanVien = h.NvCuMa AND nvCu.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.HoSoTuyenDung x WHERE x.MaHoSo = h.MaHoSo AND x.DaXoa = 0);

-- Cập nhật 2 pha: HoSoGocId (ứng tuyển lại)
UPDATE hs
SET hs.HoSoGocId = goc.Id
FROM dbo.HoSoTuyenDung hs
JOIN @HsDefs d ON d.MaHoSo = hs.MaHoSo AND d.GocMa IS NOT NULL
JOIN dbo.HoSoTuyenDung goc ON goc.MaHoSo = d.GocMa AND goc.DaXoa = 0
WHERE hs.HoSoGocId IS NULL;

-- Gắn NhanVien.HoSoTuyenDungId (2 chiều) cho TD023 & TD004
UPDATE nv SET nv.HoSoTuyenDungId = hs.Id
FROM dbo.NhanVien nv
JOIN @HsDefs d ON d.NvMa = nv.MaNhanVien
JOIN dbo.HoSoTuyenDung hs ON hs.MaHoSo = d.MaHoSo AND hs.DaXoa = 0
WHERE nv.HoSoTuyenDungId IS NULL;

-- Chứng chỉ & Tệp hồ sơ ứng viên (metadata giả)
INSERT INTO dbo.HoSoTuyenDungChungChi (HoSoTuyenDungId, Loai, Ten, SoHieu, NoiCap, NgayCap, NgayHetHan, NgayTao, NguoiTao, DaXoa)
SELECT hs.Id, 2, N'Giấy khám sức khỏe ứng viên', N'TD-UVCC-' + RIGHT(hs.MaHoSo, 4), N'BV Mẫu', '2026-09-01', '2027-09-01', @Now, @Tag, 0
FROM dbo.HoSoTuyenDung hs
WHERE hs.MaHoSo IN ('TDHS260001','TDHS260002','TDHS260003','TDHS260004','TDHS260005','TDHS260006','TDHS260007','TDHS260008','TDHS260012','TDHS260013')
  AND NOT EXISTS (SELECT 1 FROM dbo.HoSoTuyenDungChungChi x WHERE x.HoSoTuyenDungId = hs.Id AND x.DaXoa = 0);

INSERT INTO dbo.HoSoTuyenDungTep (HoSoTuyenDungId, Loai, TenFile, DuongDan, KieuNoiDung, KichThuoc, NgayTao, NguoiTao, DaXoa)
SELECT hs.Id, 1, hs.MaHoSo + N'_CV.pdf', N'/demo-fake/tuyen-dung/' + hs.MaHoSo + N'_CV.pdf', N'application/pdf', 210000, @Now, @Tag, 0
FROM dbo.HoSoTuyenDung hs
WHERE hs.MaHoSo LIKE 'TDHS2600%' AND hs.DaAnDanh = 0 AND CAST(RIGHT(hs.MaHoSo, 2) AS INT) <= 10
  AND NOT EXISTS (SELECT 1 FROM dbo.HoSoTuyenDungTep x WHERE x.HoSoTuyenDungId = hs.Id AND x.DaXoa = 0);

-- Phỏng vấn & Đánh giá (đủ 4 trạng thái & 3 kết quả)
DECLARE @PvDefs TABLE (MaHoSo VARCHAR(10), Vong INT, ThoiGian DATETIME2, HinhThuc INT, NguoiPV INT, TrangThai INT, KetQua INT NULL, Diem DECIMAL(18,2) NULL);
INSERT INTO @PvDefs VALUES
    ('TDHS260001', 1, '2026-10-18T09:00:00', 1, @UsrTBP, 2, 1, 4.33),
    ('TDHS260002', 1, '2026-10-22T09:30:00', 1, @UsrHR,  2, 1, 4.00),
    ('TDHS260003', 1, '2026-10-20T14:00:00', 1, @UsrTBP, 2, 1, 4.67),
    ('TDHS260004', 1, '2026-10-25T10:00:00', 2, @UsrTBP, 2, 1, 4.00),
    ('TDHS260005', 1, '2026-12-28T09:00:00', 1, @UsrTBP, 1, NULL, NULL), -- DaLenLich
    ('TDHS260006', 1, '2026-12-29T10:30:00', 3, @UsrTBP, 1, NULL, NULL), -- ThucHanh
    ('TDHS260011', 1, '2026-10-13T15:00:00', 1, @UsrTBP, 2, 2, 2.33), -- KhongDat
    ('TDHS260012', 1, '2026-12-27T14:00:00', 1, @UsrTBP, 1, NULL, NULL), -- Ứng tuyển lại
    ('TDHS260014', 1, '2026-10-14T10:00:00', 2, @UsrHR,  2, 3, 3.00), -- CanNhac
    ('TDHS260015', 1, '2026-10-15T11:00:00', 1, @UsrTBP, 2, 2, 2.00),
    ('TDHS260017', 1, '2026-10-19T09:00:00', 1, @UsrHR,  4, NULL, NULL), -- VangMat
    ('TDHS260016', 1, '2026-10-17T09:00:00', 1, @UsrHR,  3, NULL, NULL); -- DaHuy

INSERT INTO dbo.PhongVanUngVien (HoSoTuyenDungId, Vong, ThoiGian, HinhThuc, DiaDiem, NguoiPhongVanId, TrangThai, KetQua, DiemTrungBinh, NhanXet, NgayTao, NguoiTao, DaXoa)
SELECT hs.Id, pv.Vong, pv.ThoiGian, pv.HinhThuc, N'Phòng họp tầng 2 (DEMO)', pv.NguoiPV, pv.TrangThai, pv.KetQua, pv.Diem, @Note, @Now, @Tag, 0
FROM @PvDefs pv
JOIN dbo.HoSoTuyenDung hs ON hs.MaHoSo = pv.MaHoSo AND hs.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.PhongVanUngVien x WHERE x.HoSoTuyenDungId = hs.Id AND x.Vong = pv.Vong AND x.NguoiPhongVanId = pv.NguoiPV AND x.DaXoa = 0);

INSERT INTO dbo.PhongVanDanhGia (PhongVanUngVienId, TieuChiId, Diem, GhiChu, NgayTao, NguoiTao, DaXoa)
SELECT p.Id, tc.Id,
       CASE WHEN p.KetQua = 1 THEN 4 WHEN p.KetQua = 3 THEN 3 ELSE 2 END,
       @Note, @Now, @Tag, 0
FROM dbo.PhongVanUngVien p
JOIN dbo.HoSoTuyenDung hs ON hs.Id = p.HoSoTuyenDungId AND hs.MaHoSo LIKE 'TDHS26%'
CROSS APPLY (VALUES (10001),(10002),(10005)) tc(Id)
WHERE p.TrangThai = 2 AND p.KetQua IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM dbo.PhongVanDanhGia x WHERE x.PhongVanUngVienId = p.Id AND x.TieuChiId = tc.Id AND x.DaXoa = 0);

-- Đề nghị tuyển dụng (6 đề nghị – đảm bảo unique 1 đề nghị đang mở / hồ sơ)
DECLARE @DnDefs TABLE (MaHoSo VARCHAR(10), Lan INT, BpMa NVARCHAR(20), CdMa NVARCHAR(20), LuongTV DECIMAL(18,2), LuongCT DECIMAL(18,2), NgayTV INT, NgayVL DATE, HanPH DATE, TrangThai INT);
INSERT INTO @DnDefs VALUES
    ('TDHS260001', 1, 'FB-NH', 'FB-PV', 7200000, 8000000, 30, '2026-12-15', '2026-12-05', 4), -- DongY (TD023)
    ('TDHS260002', 1, 'FO-LT', 'LT-NV', 7650000, 9000000, 30, '2026-12-10', '2026-12-01', 4), -- DongY (TD004)
    ('TDHS260003', 1, 'FB-NH', 'FB-PV', 7200000, 8200000, 30, '2027-01-05', '2026-12-30', 3), -- DaGui
    ('TDHS260004', 1, 'FB-NH', 'FB-PV', 7000000, 8000000, 30, '2027-01-10', '2027-01-02', 2), -- ChoDuyet
    ('TDHS260016', 1, 'FO-LT', 'LT-NV', 7500000, 8500000, 30, '2026-11-15', '2026-11-05', 5), -- TuChoi
    ('TDHS260016', 2, 'FO-LT', 'LT-NV', 7650000, 9000000, 30, '2026-11-20', '2026-11-10', 6); -- DaHuy (lần 2)

INSERT INTO dbo.DeNghiTuyenDung (
    HoSoTuyenDungId, LanDeNghi, BoPhanId, ChucDanhId, CapBacId,
    LoaiHinhLamViec, NhomLaoDong, LuongThuViec, LuongChinhThuc, SoNgayThuViec,
    NgayVaoLamDuKien, HanPhanHoi, CanDuyet, LyDoCanDuyet, TrangThai, NguoiDuyetId, NgayDuyet, NgayPhanHoi, GhiChu,
    NgayTao, NguoiTao, DaXoa
)
SELECT hs.Id, d.Lan, bp.Id, cd.Id, cb.Id, 1, 2, d.LuongTV, d.LuongCT, d.NgayTV,
       d.NgayVL, d.HanPH, 1, N'Duyệt GM theo hạn mức', d.TrangThai,
       CASE WHEN d.TrangThai IN (3, 4, 5) THEN @UsrGM ELSE NULL END,
       CASE WHEN d.TrangThai IN (3, 4, 5) THEN DATEADD(DAY, -10, CAST(d.HanPH AS DATETIME2)) ELSE NULL END,
       CASE WHEN d.TrangThai IN (4, 5) THEN CAST(d.HanPH AS DATETIME2) ELSE NULL END,
       @Note, @Now, @Tag, 0
FROM @DnDefs d
JOIN dbo.HoSoTuyenDung hs ON hs.MaHoSo = d.MaHoSo AND hs.DaXoa = 0
JOIN dbo.BoPhan bp ON bp.Ma = d.BpMa AND bp.DaXoa = 0
JOIN dbo.ChucDanh cd ON cd.Ma = d.CdMa AND cd.DaXoa = 0
JOIN dbo.CapBac cb ON cb.Bac = 1 AND cb.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.DeNghiTuyenDung x WHERE x.HoSoTuyenDungId = hs.Id AND x.LanDeNghi = d.Lan AND x.DaXoa = 0);

INSERT INTO dbo.LichSuXuLyTuyenDung (PhieuNhuCauTuyenDungId, HoSoTuyenDungId, DeNghiTuyenDungId, HanhDong, TrangThaiTruoc, TrangThaiSau, NguoiThucHienId, ThoiDiem, YKien, NgayTao, NguoiTao, DaXoa)
SELECT p.Id, NULL, NULL, 1, NULL, p.TrangThai, @UsrTBP, CAST(p.NgayLap AS DATETIME2), @Note, @Now, @Tag, 0
FROM dbo.PhieuNhuCauTuyenDung p
WHERE p.SoPhieu LIKE 'TD-NC-%' AND NOT EXISTS (SELECT 1 FROM dbo.LichSuXuLyTuyenDung x WHERE x.PhieuNhuCauTuyenDungId = p.Id);

INSERT INTO dbo.LichSuXuLyTuyenDung (PhieuNhuCauTuyenDungId, HoSoTuyenDungId, DeNghiTuyenDungId, HanhDong, TrangThaiTruoc, TrangThaiSau, NguoiThucHienId, ThoiDiem, YKien, NgayTao, NguoiTao, DaXoa)
SELECT NULL, h.Id, NULL, 1, NULL, h.TrangThai, @UsrHR, CAST(h.NgayNop AS DATETIME2), @Note, @Now, @Tag, 0
FROM dbo.HoSoTuyenDung h
WHERE h.MaHoSo LIKE 'TDHS26%' AND NOT EXISTS (SELECT 1 FROM dbo.LichSuXuLyTuyenDung x WHERE x.HoSoTuyenDungId = h.Id);

/*============================================================================
  PHẦN B: QUYẾT ĐỊNH NHÂN SỰ, BỔ NHIỆM & LỊCH SỬ CÔNG TÁC
  (PhuLucHopDongId để NULL, cập nhật 2 pha sau khi tạo PhuLucHopDong)
============================================================================*/
DECLARE @QdDefs TABLE (SoQD NVARCHAR(50), Loai INT, MaNv NVARCHAR(20), NgayKy DATE NULL, NgayHL DATE, TrangThai INT, BpMoi NVARCHAR(20) NULL, CdMoi NVARCHAR(20) NULL, ChucVuMa NVARCHAR(30) NULL, KiemNhiem BIT, LuongCB DECIMAL(18,2) NULL, LuongHQ DECIMAL(18,2) NULL, LuongBH DECIMAL(18,2) NULL, SoTien DECIMAL(18,2) NULL, LyDoNghi INT NULL, NoiDung NVARCHAR(300));
INSERT INTO @QdDefs VALUES
    -- 9 quyết định bổ nhiệm Trưởng bộ phận (đã áp dụng = 3)
    ('TD-QD-2020-001', 2, 'TD001', '2020-01-02', '2020-01-05', 3, 'FO',    NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm TBP Tiền sảnh'),
    ('TD-QD-2019-002', 2, 'TD008', '2019-09-01', '2019-09-05', 3, 'HK',    NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm TBP Buồng phòng'),
    ('TD-QD-2021-003', 2, 'TD016', '2021-01-02', '2021-01-05', 3, 'FB',    NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm TBP F&B'),
    ('TD-QD-2019-004', 2, 'TD024', '2019-01-02', '2019-01-05', 3, 'BEP',   NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm Bếp trưởng'),
    ('TD-QD-2020-005', 2, 'TD031', '2020-06-01', '2020-06-05', 3, 'KT',    NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm TBP Kỹ thuật'),
    ('TD-QD-2020-006', 2, 'TD034', '2020-05-01', '2020-05-05', 3, 'AN',    NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm TBP An ninh'),
    ('TD-QD-2021-007', 2, 'TD037', '2021-02-01', '2021-02-05', 3, 'SM',    NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm TBP Kinh doanh'),
    ('TD-QD-2018-008', 2, 'TD040', '2018-01-02', '2018-01-05', 3, 'HCNS',  NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm Tổng quản lý kiêm TBP HCNS'),
    ('TD-QD-2020-009', 2, 'TD043', '2020-08-01', '2020-08-05', 3, 'KTOAN', NULL, 'TRUONG_BO_PHAN', 0, NULL, NULL, NULL, NULL, NULL, N'Bổ nhiệm Kế toán trưởng'),
    -- Bổ nhiệm kiêm nhiệm, tiếp nhận, điều chuyển, thay đổi lương, khen thưởng, kỷ luật, thôi việc, nháp/đã ký/đã hủy
    ('TD-QD-2026-010', 2, 'TD009', '2026-03-01', '2026-03-05', 3, 'HK-KVC',NULL, 'GIAM_SAT',       1, NULL, NULL, NULL, NULL, NULL, N'Kiêm nhiệm giám sát KVC'),
    ('TD-QD-2026-011', 1, 'TD023', '2026-12-12', '2026-12-15', 3, 'FB-NH', 'FB-PV', NULL,          0, 7200000, 1000000, 7200000, NULL, NULL, N'Tiếp nhận NV từ tuyển dụng'),
    ('TD-QD-2026-012', 1, 'TD004', '2026-12-08', '2026-12-10', 3, 'FO-LT', 'LT-NV', NULL,          0, 7650000, 1500000, 7650000, NULL, NULL, N'Tiếp nhận NV Lễ tân mới'),
    ('TD-QD-2026-013', 4, 'TD021', '2026-05-25', '2026-06-01', 3, 'FB-RS', 'FB-RS', NULL,          0, NULL, NULL, NULL, NULL, NULL, N'Điều chuyển nội bộ FB sang Room Service'),
    ('TD-QD-2026-014', 5, 'TD038', '2026-08-25', '2026-09-01', 3, NULL,    NULL,    NULL,          0, 13000000, 4500000, 13000000, NULL, NULL, N'Điều chỉnh tăng lương định kỳ'),
    ('TD-QD-2026-015', 6, 'TD017', '2026-11-28', '2026-11-30', 3, NULL,    NULL,    NULL,          0, NULL, NULL, NULL, 2000000, NULL, N'Khen thưởng phục vụ đoàn khách VIP'),
    ('TD-QD-2026-016', 7, 'TD019', '2026-11-18', '2026-11-20', 2, NULL,    NULL,    NULL,          0, NULL, NULL, NULL, 300000,  NULL, N'Nhắc nhở / kỷ luật đi trễ nhiều lần'),
    ('TD-QD-2026-017', 8, 'TD013', '2026-11-15', '2026-11-25', 3, NULL,    NULL,    NULL,          0, NULL, NULL, NULL, NULL,    7004, N'Chấm dứt HĐLĐ theo nguyện vọng'),
    ('TD-QD-2026-018', 8, 'TD036', '2026-11-20', '2026-11-30', 3, NULL,    NULL,    NULL,          0, NULL, NULL, NULL, NULL,    7003, N'Thôi việc nhân viên an ninh'),
    ('TD-QD-2026-019', 3, 'TD009', NULL,         '2027-02-01', 1, 'HK-KVC',NULL, 'GIAM_SAT',       1, NULL, NULL, NULL, NULL, NULL, N'Dự thảo miễn nhiệm kiêm nhiệm'),
    ('TD-QD-2026-020', 5, 'TD002', '2026-12-20', '2027-01-01', 2, NULL,    NULL,    NULL,          0, 12000000, 2500000, 12000000, NULL, NULL, N'Đã ký tăng lương từ 01/01/2027'),
    ('TD-QD-2026-021', 6, 'TD020', NULL,         '2026-12-15', 4, NULL,    NULL,    NULL,          0, NULL, NULL, NULL, 1000000, NULL, N'Quyết định khen thưởng đã hủy');

INSERT INTO dbo.QuyetDinhNhanSu (
    SoQuyetDinh, Loai, NhanVienId, NgayKy, NgayHieuLuc, NgayHetHieuLuc,
    NguoiKy, ChucVuNguoiKy, TrangThai, NoiDung,
    BoPhanMoiId, ChucDanhMoiId, CapBacMoiId, ChucVuId, LaKiemNhiem,
    LuongCoBanMoi, LuongHieuQuaMoi, LuongDongBaoHiemMoi, SoTien, LyDoNghiViecId,
    LyDoHuy, ThoiDiemApDung, NgayTao, NguoiTao, DaXoa
)
SELECT
    CASE WHEN q.TrangThai IN (2, 3) THEN q.SoQD ELSE q.SoQD END,
    q.Loai, nv.Id, q.NgayKy, q.NgayHL, NULL,
    N'Đặng Văn Tổng Quản Lý', N'Tổng Giám đốc', q.TrangThai, @Note + N' – ' + q.NoiDung,
    bp.Id, cd.Id, NULL, cv.Id, q.KiemNhiem,
    q.LuongCB, q.LuongHQ, q.LuongBH, q.SoTien, q.LyDoNghi,
    CASE WHEN q.TrangThai = 4 THEN N'Hủy dữ liệu mẫu' ELSE NULL END,
    CASE WHEN q.TrangThai = 3 THEN CAST(q.NgayHL AS DATETIME2) ELSE NULL END,
    @Now, @Tag, 0
FROM @QdDefs q
JOIN dbo.NhanVien nv ON nv.MaNhanVien = q.MaNv AND nv.DaXoa = 0
LEFT JOIN dbo.BoPhan bp ON bp.Ma = q.BpMoi AND bp.DaXoa = 0
LEFT JOIN dbo.ChucDanh cd ON cd.Ma = q.CdMoi AND cd.DaXoa = 0
LEFT JOIN dbo.ChucVu cv ON cv.Ma = q.ChucVuMa AND cv.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.QuyetDinhNhanSu x WHERE x.SoQuyetDinh = q.SoQD AND x.DaXoa = 0);

-- Gắn QuyetDinhTiepNhanId ngược lại cho HoSoTuyenDung
UPDATE hs SET hs.QuyetDinhTiepNhanId = qd.Id
FROM dbo.HoSoTuyenDung hs
JOIN dbo.QuyetDinhNhanSu qd ON qd.SoQuyetDinh = CASE hs.MaHoSo WHEN 'TDHS260001' THEN 'TD-QD-2026-011' WHEN 'TDHS260002' THEN 'TD-QD-2026-012' END
WHERE hs.MaHoSo IN ('TDHS260001','TDHS260002') AND hs.QuyetDinhTiepNhanId IS NULL;

-- QuyetDinhPhuCap (đúng CHECK chỉ 1 trong 2 SoTienMoi / TyLeMoi)
INSERT INTO dbo.QuyetDinhPhuCap (QuyetDinhId, LoaiPhuCapId, SoTienMoi, TyLeMoi, NgayTao, NguoiTao, DaXoa)
SELECT qd.Id, lpc.Id, 2000000.00, NULL, @Now, @Tag, 0
FROM dbo.QuyetDinhNhanSu qd
JOIN dbo.LoaiPhuCap lpc ON lpc.Ma = N'TRACH_NHIEM'
WHERE qd.SoQuyetDinh IN ('TD-QD-2020-001','TD-QD-2019-002','TD-QD-2021-003','TD-QD-2019-004','TD-QD-2020-005','TD-QD-2020-006','TD-QD-2021-007','TD-QD-2018-008','TD-QD-2020-009')
  AND NOT EXISTS (SELECT 1 FROM dbo.QuyetDinhPhuCap x WHERE x.QuyetDinhId = qd.Id AND x.LoaiPhuCapId = lpc.Id AND x.DaXoa = 0);

-- BoNhiemChucVu: 9 TBP chính thức + 1 kiêm nhiệm (TD009)
INSERT INTO dbo.BoNhiemChucVu (NhanVienId, ChucVuId, BoPhanId, TuNgay, DenNgay, LaKiemNhiem, QuyetDinhBoNhiemId, QuyetDinhMienNhiemId, NgayTao, NguoiTao, DaXoa)
SELECT qd.NhanVienId, qd.ChucVuId, qd.BoPhanMoiId, qd.NgayHieuLuc, NULL, qd.LaKiemNhiem, qd.Id, NULL, @Now, @Tag, 0
FROM dbo.QuyetDinhNhanSu qd
WHERE qd.Loai = 2 AND qd.TrangThai = 3 AND qd.ChucVuId IS NOT NULL AND qd.BoPhanMoiId IS NOT NULL
  AND qd.SoQuyetDinh LIKE 'TD-QD-%'
  AND NOT EXISTS (SELECT 1 FROM dbo.BoNhiemChucVu x WHERE x.QuyetDinhBoNhiemId = qd.Id AND x.DaXoa = 0);

-- LichSuCongTac: tiếp nhận cho toàn bộ 45 NV + điều chuyển / nghỉ việc
INSERT INTO dbo.LichSuCongTac (NhanVienId, LoaiThayDoi, NgayHieuLuc, BoPhanCuId, BoPhanMoiId, ChucDanhCuId, ChucDanhMoiId, CapBacCuId, CapBacMoiId, NhomLaoDongCu, NhomLaoDongMoi, GhiChu, QuyetDinhId, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, 1, nv.NgayVaoLam, NULL, nv.BoPhanId, NULL, nv.ChucDanhId, NULL, nv.CapBacId, NULL, nv.NhomLaoDong, @Note + N' – tiếp nhận ban đầu', NULL, @Now, @Tag, 0
FROM dbo.NhanVien nv
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.DaXoa = 0
  AND NOT EXISTS (SELECT 1 FROM dbo.LichSuCongTac x WHERE x.NhanVienId = nv.Id AND x.LoaiThayDoi = 1 AND x.DaXoa = 0);

INSERT INTO dbo.LichSuCongTac (NhanVienId, LoaiThayDoi, NgayHieuLuc, BoPhanCuId, BoPhanMoiId, ChucDanhCuId, ChucDanhMoiId, CapBacCuId, CapBacMoiId, NhomLaoDongCu, NhomLaoDongMoi, GhiChu, QuyetDinhId, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, 6, nv.NgayNghiViec, nv.BoPhanId, NULL, nv.ChucDanhId, NULL, nv.CapBacId, NULL, nv.NhomLaoDong, NULL, @Note + N' – nghỉ việc', qd.Id, @Now, @Tag, 0
FROM dbo.NhanVien nv
JOIN dbo.QuyetDinhNhanSu qd ON qd.NhanVienId = nv.Id AND qd.Loai = 8 AND qd.TrangThai = 3
WHERE nv.MaNhanVien IN ('TD013','TD036') AND nv.NgayNghiViec IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM dbo.LichSuCongTac x WHERE x.NhanVienId = nv.Id AND x.LoaiThayDoi = 6 AND x.DaXoa = 0);

/*============================================================================
  PHẦN C: HỢP ĐỒNG & PHỤ LỤC (6 bảng)
============================================================================*/
CREATE TABLE #HdPlan (
    MaNv NVARCHAR(20), SoHD NVARCHAR(50), Loai INT, TrangThai INT,
    NgayKy DATE, NgayHL DATE, NgayHH DATE NULL, NgayCD DATE NULL,
    HinhThuc INT, LuongCB DECIMAL(18,2), LuongHQ DECIMAL(18,2), LuongBH DECIMAL(18,2),
    HdTruoc NVARCHAR(50) NULL, QdChamDut NVARCHAR(50) NULL, Nguon INT
);
-- HĐ cũ / hết hạn / nối tiếp (chuỗi XĐTH lần 1 -> 2, Thử việc -> XĐTH)
INSERT INTO #HdPlan VALUES
    ('TD003', 'TD-HD-TD003-01', 1, 3, '2026-01-10', '2026-01-12', '2026-02-10', NULL,         1, 7000000, 1200000, 0,       NULL,             NULL,             1),
    ('TD003', 'TD-HD-TD003-02', 2, 2, '2026-02-09', '2026-02-11', '2027-01-10', NULL,         1, 8000000, 1500000, 8000000, 'TD-HD-TD003-01', NULL,             5), -- Sắp hết hạn (15 ngày!)
    ('TD005', 'TD-HD-TD005-01', 2, 3, '2024-01-12', '2024-01-15', '2025-01-14', NULL,         1, 8500000, 1500000, 8500000, NULL,             NULL,             1),
    ('TD005', 'TD-HD-TD005-02', 2, 2, '2025-01-12', '2025-01-15', '2027-01-14', NULL,         1, 9500000, 2000000, 9500000, 'TD-HD-TD005-01', NULL,             5), -- XĐTH lần 2 sắp hết!
    ('TD021', 'TD-HD-TD021-01', 1, 3, '2024-08-12', '2024-08-15', '2024-09-13', NULL,         1, 6800000, 1000000, 0,       NULL,             NULL,             1),
    ('TD021', 'TD-HD-TD021-02', 2, 2, '2024-09-12', '2024-09-14', '2027-09-13', NULL,         1, 7800000, 1500000, 7800000, 'TD-HD-TD021-01', NULL,             5), -- Có 2 phụ lục
    ('TD027', 'TD-HD-TD027-01', 2, 3, '2024-01-01', '2024-01-01', '2024-12-31', NULL,         1, 7500000, 1200000, 7500000, NULL,             NULL,             1),
    ('TD027', 'TD-HD-TD027-02', 2, 2, '2024-12-28', '2025-01-01', '2027-01-15', NULL,         1, 8200000, 1500000, 8200000, 'TD-HD-TD027-01', NULL,             5); -- XĐTH lần 2 còn 20 ngày

-- HĐ chính / hiện tại cho các NV còn lại
INSERT INTO #HdPlan VALUES
    ('TD001', 'TD-HD-TD001-01', 3, 2, '2019-02-25', '2019-03-01', NULL,         NULL,         1, 18000000, 4000000, 18000000, NULL, NULL, 1),
    ('TD002', 'TD-HD-TD002-01', 3, 2, '2020-06-12', '2020-06-15', NULL,         NULL,         1, 11000000, 2000000, 11000000, NULL, NULL, 1),
    ('TD004', 'TD-HD-TD004-01', 1, 2, '2026-12-08', '2026-12-10', '2027-01-08', NULL,         1, 7650000,  1500000, 0,        NULL, NULL, 2), -- Thử việc mới
    ('TD006', 'TD-HD-TD006-01', 2, 2, '2025-04-28', '2025-05-02', '2027-05-01', NULL,         1, 7200000,  1000000, 7200000,  NULL, NULL, 1),
    ('TD007', 'TD-HD-TD007-01', 4, 2, '2026-11-01', '2026-11-02', '2027-01-31', NULL,         1, 6500000,  0,       0,        NULL, NULL, 1), -- Thời vụ
    ('TD008', 'TD-HD-TD008-01', 3, 2, '2018-08-28', '2018-09-01', NULL,         NULL,         1, 16000000, 3000000, 16000000, NULL, NULL, 1),
    ('TD009', 'TD-HD-TD009-01', 3, 2, '2021-03-28', '2021-04-01', NULL,         NULL,         1, 10000000, 2000000, 10000000, NULL, NULL, 1),
    ('TD010', 'TD-HD-TD010-01', 3, 2, '2022-06-28', '2022-07-01', NULL,         NULL,         1, 7500000,  1200000, 7500000,  NULL, NULL, 1),
    ('TD011', 'TD-HD-TD011-01', 3, 2, '2023-03-10', '2023-03-15', NULL,         NULL,         1, 7500000,  1200000, 7500000,  NULL, NULL, 1), -- Thai sản
    ('TD012', 'TD-HD-TD012-01', 2, 2, '2024-01-28', '2024-02-01', '2027-01-31', NULL,         1, 7200000,  1000000, 7200000,  NULL, NULL, 1),
    ('TD013', 'TD-HD-TD013-01', 2, 4, '2023-07-28', '2023-08-01', '2026-11-25', '2026-11-25', 1, 7000000,  800000,  7000000,  NULL, 'TD-QD-2026-017', 1), -- Chấm dứt
    ('TD014', 'TD-HD-TD014-01', 3, 2, '2022-01-05', '2022-01-10', NULL,         NULL,         1, 8000000,  1200000, 8000000,  NULL, NULL, 1),
    ('TD015', 'TD-HD-TD015-01', 2, 2, '2025-01-28', '2025-02-01', '2027-01-31', NULL,         1, 5310000,  800000,  5310000,  NULL, NULL, 1), -- Đúng sàn vùng I
    ('TD016', 'TD-HD-TD016-01', 3, 2, '2019-10-28', '2019-11-01', NULL,         NULL,         1, 17000000, 4000000, 17000000, NULL, NULL, 1),
    ('TD017', 'TD-HD-TD017-01', 3, 2, '2021-01-12', '2021-01-15', NULL,         NULL,         1, 11000000, 2000000, 11000000, NULL, NULL, 1),
    ('TD018', 'TD-HD-TD018-01', 2, 2, '2024-05-28', '2024-06-01', '2027-05-31', NULL,         1, 7500000,  1200000, 7500000,  NULL, NULL, 1),
    ('TD019', 'TD-HD-TD019-01', 2, 2, '2025-02-25', '2025-03-01', '2027-02-28', NULL,         1, 7200000,  1000000, 7200000,  NULL, NULL, 1),
    ('TD020', 'TD-HD-TD020-01', 3, 2, '2023-04-28', '2023-05-01', NULL,         NULL,         1, 9000000,  1800000, 9000000,  NULL, NULL, 1),
    ('TD022', 'TD-HD-TD022-01', 4, 2, '2026-11-04', '2026-11-05', '2027-01-25', NULL,         1, 6000000,  0,       0,        NULL, NULL, 1), -- Thời vụ 10%
    ('TD023', 'TD-HD-TD023-01', 1, 5, '2026-12-15', '2026-12-15', '2027-01-13', NULL,         1, 7200000,  1000000, 0,        NULL, NULL, 2), -- ChoDuyet (hàng chờ GM)
    ('TD024', 'TD-HD-TD024-01', 3, 2, '2017-12-28', '2018-01-01', NULL,         NULL,         1, 25000000, 6000000, 25000000, NULL, NULL, 1),
    ('TD025', 'TD-HD-TD025-01', 3, 2, '2020-08-28', '2020-09-01', NULL,         NULL,         1, 16000000, 3000000, 16000000, NULL, NULL, 1),
    ('TD026', 'TD-HD-TD026-01', 3, 2, '2022-04-07', '2022-04-10', NULL,         NULL,         1, 11500000, 2000000, 11500000, NULL, NULL, 1),
    ('TD028', 'TD-HD-TD028-01', 3, 2, '2023-01-28', '2023-02-01', NULL,         NULL,         1, 9000000,  1500000, 9000000,  NULL, NULL, 1),
    ('TD029', 'TD-HD-TD029-01', 2, 2, '2024-04-28', '2024-05-01', '2027-04-30', NULL,         1, 8800000,  1500000, 8800000,  NULL, NULL, 1),
    ('TD030', 'TD-HD-TD030-01', 2, 2, '2025-03-28', '2025-04-01', '2027-03-31', NULL,         2, 35000,    0,       5310000,  NULL, NULL, 1), -- Lương theo giờ (35k/h)
    ('TD031', 'TD-HD-TD031-01', 3, 2, '2019-05-28', '2019-06-01', NULL,         NULL,         1, 16000000, 3000000, 16000000, NULL, NULL, 1),
    ('TD032', 'TD-HD-TD032-01', 3, 2, '2022-01-28', '2022-02-01', NULL,         NULL,         1, 10000000, 2000000, 10000000, NULL, NULL, 1),
    ('TD033', 'TD-HD-TD033-01', 2, 2, '2024-08-28', '2024-09-01', '2027-08-31', NULL,         1, 8000000,  1200000, 8000000,  NULL, NULL, 1),
    ('TD034', 'TD-HD-TD034-01', 3, 2, '2018-04-28', '2018-05-01', NULL,         NULL,         1, 14000000, 2500000, 14000000, NULL, NULL, 1),
    ('TD035', 'TD-HD-TD035-01', 3, 2, '2021-09-28', '2021-10-01', NULL,         NULL,         1, 9500000,  1500000, 9500000,  NULL, NULL, 1),
    ('TD036', 'TD-HD-TD036-01', 2, 4, '2023-10-28', '2023-11-01', '2026-11-30', '2026-11-30', 1, 7500000,  1000000, 7500000,  NULL, 'TD-QD-2026-018', 1), -- Chấm dứt
    ('TD037', 'TD-HD-TD037-01', 3, 2, '2020-01-28', '2020-02-01', NULL,         NULL,         1, 22000000, 8000000, 22000000, NULL, NULL, 1),
    ('TD038', 'TD-HD-TD038-01', 3, 2, '2023-01-12', '2023-01-15', NULL,         NULL,         1, 12000000, 4000000, 12000000, NULL, NULL, 1), -- Có phụ lục
    ('TD039', 'TD-HD-TD039-01', 2, 2, '2026-08-28', '2026-09-01', '2027-08-31', NULL,         1, 28000000, 7000000, 0,        NULL, NULL, 1), -- Không cư trú 20%
    ('TD040', 'TD-HD-TD040-01', 3, 2, '2016-12-28', '2017-01-01', NULL,         NULL,         1, 55000000, 10000000,55000000, NULL, NULL, 1), -- Chạm trần BHXH 50.6tr!
    ('TD041', 'TD-HD-TD041-01', 3, 2, '2021-02-25', '2021-03-01', NULL,         NULL,         1, 14000000, 3000000, 14000000, NULL, NULL, 1),
    ('TD042', 'TD-HD-TD042-01', 2, 2, '2026-06-28', '2026-07-01', '2027-06-30', NULL,         1, 9500000,  1500000, 9500000,  NULL, NULL, 1),
    ('TD043', 'TD-HD-TD043-01', 3, 2, '2019-07-28', '2019-08-01', NULL,         NULL,         1, 24000000, 6000000, 24000000, NULL, NULL, 1),
    ('TD044', 'TD-HD-TD044-01', 3, 2, '2022-09-28', '2022-10-01', NULL,         NULL,         1, 12000000, 2000000, 12000000, NULL, NULL, 1),
    ('TD045', 'TD-HD-TD045-01', 1, 1, '2026-12-20', '2026-12-20', '2027-01-18', NULL,         1, 8500000,  1500000, 0,        NULL, NULL, 1); -- Nhap (HĐ của tôi ẩn nháp)

INSERT INTO dbo.HopDong (
    SoHopDong, NhanVienId, Loai, NgayKy, NgayHieuLuc, NgayHetHan,
    ChucDanhId, BoPhanId, NhomLaoDong, HinhThucTraLuong,
    LuongCoBan, LuongHieuQua, LuongDongBaoHiem,
    TyLeLuongThuViec, LuongCoBanChinhThuc, LuongHieuQuaChinhThuc, LuongChinhThucDuKien,
    TrangThai, HopDongTruocId, NgayChamDut, LyDoChamDutLoai, LyDoChamDut,
    DiaDiemLamViec, ThoiGioLamViec, HoSoTuyenDungId, QuyetDinhChamDutId,
    NguonTao, NguoiDuyetId, NgayDuyet, NguoiKyDaiDienId, NgayXacNhanKy, GhiChu,
    NgayTao, NguoiTao, DaXoa
)
SELECT
    h.SoHD, nv.Id, h.Loai, h.NgayKy, h.NgayHL, h.NgayHH,
    nv.ChucDanhId, nv.BoPhanId, nv.NhomLaoDong, h.HinhThuc,
    h.LuongCB, h.LuongHQ, h.LuongBH,
    CASE WHEN h.Loai = 1 THEN 85.00 ELSE NULL END,
    CASE WHEN h.Loai = 1 THEN ROUND(h.LuongCB / 0.85, -3) ELSE NULL END,
    CASE WHEN h.Loai = 1 THEN h.LuongHQ ELSE NULL END,
    CASE WHEN h.Loai = 1 THEN ROUND(h.LuongCB / 0.85, -3) + h.LuongHQ ELSE NULL END,
    h.TrangThai, NULL, h.NgayCD,
    CASE WHEN h.TrangThai = 4 THEN 4 ELSE NULL END,
    CASE WHEN h.TrangThai = 4 THEN @Note + N' – chấm dứt thỏa thuận' ELSE NULL END,
    N'Khách sạn Mẫu – 01 Đường Mẫu, Hà Nội',
    CASE WHEN nv.NhomLaoDong = 1 THEN N'40h/tuần (T2–T6)' ELSE N'48h/tuần theo lịch xoay ca' END,
    nv.HoSoTuyenDungId, qd.Id,
    h.Nguon,
    CASE WHEN h.TrangThai IN (2, 3, 4) THEN @UsrGM ELSE NULL END,
    CASE WHEN h.TrangThai IN (2, 3, 4) THEN DATEADD(DAY, -1, CAST(h.NgayKy AS DATETIME2)) ELSE NULL END,
    @NguoiKyDef,
    CASE WHEN h.TrangThai IN (2, 3, 4) THEN CAST(h.NgayKy AS DATETIME2) ELSE NULL END,
    @Note, @Now, @Tag, 0
FROM #HdPlan h
JOIN dbo.NhanVien nv ON nv.MaNhanVien = h.MaNv AND nv.DaXoa = 0
LEFT JOIN dbo.QuyetDinhNhanSu qd ON qd.SoQuyetDinh = h.QdChamDut AND qd.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.HopDong x WHERE x.SoHopDong = h.SoHD AND x.DaXoa = 0);

-- Cập nhật 2 pha: HopDongTruocId
UPDATE hd
SET hd.HopDongTruocId = hdTruoc.Id
FROM dbo.HopDong hd
JOIN #HdPlan p ON p.SoHD = hd.SoHopDong AND p.HdTruoc IS NOT NULL
JOIN dbo.HopDong hdTruoc ON hdTruoc.SoHopDong = p.HdTruoc AND hdTruoc.DaXoa = 0
WHERE hd.HopDongTruocId IS NULL;

DROP TABLE #HdPlan;

-- PhuLucHopDong (5 phụ lục, gồm phụ lục liên kết 2 chiều với TD-QD-2026-014)
DECLARE @PlDefs TABLE (SoHD NVARCHAR(50), SoPL NVARCHAR(50), STT INT, NgayKy DATE, NgayHL DATE, TrangThai INT, LuongCB DECIMAL(18,2) NULL, LuongHQ DECIMAL(18,2) NULL, LuongBH DECIMAL(18,2) NULL, SoQD NVARCHAR(50) NULL, NoiDung NVARCHAR(200));
INSERT INTO @PlDefs VALUES
    ('TD-HD-TD021-02', 'TD-PL-TD021-01', 1, '2025-09-01', '2025-09-14', 2, 8300000,  NULL,    8300000,  NULL,            N'Tăng lương định kỳ sau 1 năm'),
    ('TD-HD-TD021-02', 'TD-PL-TD021-02', 2, '2026-05-25', '2026-06-01', 2, 8800000,  1800000, 8800000,  'TD-QD-2026-013',N'Điều chuyển & điều chỉnh lương'),
    ('TD-HD-TD038-01', 'TD-PL-TD038-01', 1, '2025-01-10', '2025-01-15', 2, 12500000, 4200000, 12500000, NULL,            N'Điều chỉnh lương năm 2025'),
    ('TD-HD-TD038-01', 'TD-PL-TD038-02', 2, '2026-08-25', '2026-09-01', 2, 13000000, 4500000, 13000000, 'TD-QD-2026-014',N'Tăng lương theo QĐ 014'),
    ('TD-HD-TD002-01', 'TD-PL-TD002-01', 1, '2026-12-20', '2027-01-01', 6, 12000000, 2500000, 12000000, 'TD-QD-2026-020',N'Chờ ký – tăng lương từ 01/01/2027');

INSERT INTO dbo.PhuLucHopDong (
    HopDongId, SoPhuLuc, SoThuTu, NgayKy, NgayHieuLuc,
    LuongCoBanMoi, LuongHieuQuaMoi, LuongDongBaoHiemMoi, ChucDanhMoiId,
    NoiDung, QuyetDinhId, NguonTao, TrangThai, NguoiDuyetId, NgayDuyet, NguoiKyDaiDienId, NgayXacNhanKy,
    NgayTao, NguoiTao, DaXoa
)
SELECT hd.Id, p.SoPL, p.STT, p.NgayKy, p.NgayHL,
       p.LuongCB, p.LuongHQ, p.LuongBH, NULL,
       @Note + N' – ' + p.NoiDung, qd.Id,
       CASE WHEN qd.Id IS NOT NULL THEN 3 ELSE 1 END, p.TrangThai,
       @UsrGM, CAST(p.NgayKy AS DATETIME2), @NguoiKyUQ,
       CASE WHEN p.TrangThai = 2 THEN CAST(p.NgayKy AS DATETIME2) ELSE NULL END,
       @Now, @Tag, 0
FROM @PlDefs p
JOIN dbo.HopDong hd ON hd.SoHopDong = p.SoHD AND hd.DaXoa = 0
LEFT JOIN dbo.QuyetDinhNhanSu qd ON qd.SoQuyetDinh = p.SoQD AND qd.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.PhuLucHopDong x WHERE x.SoPhuLuc = p.SoPL AND x.DaXoa = 0);

-- Phá vòng FK 2 chiều: QuyetDinhNhanSu.PhuLucHopDongId
UPDATE qd SET qd.PhuLucHopDongId = pl.Id
FROM dbo.QuyetDinhNhanSu qd
JOIN dbo.PhuLucHopDong pl ON pl.QuyetDinhId = qd.Id AND pl.DaXoa = 0
WHERE qd.PhuLucHopDongId IS NULL AND qd.SoQuyetDinh LIKE 'TD-QD-%';

-- HopDongPhuCap (AN_CA = 730k, TRACH_NHIEM cho TBP, DOC_HAI cho giặt là TD014, XANG_XE cho SM)
DECLARE @PcAnCa INT = (SELECT Id FROM dbo.LoaiPhuCap WHERE Ma = N'AN_CA');
DECLARE @PcTrachNhiem INT = (SELECT Id FROM dbo.LoaiPhuCap WHERE Ma = N'TRACH_NHIEM');
DECLARE @PcDocHai INT = (SELECT Id FROM dbo.LoaiPhuCap WHERE Ma = N'DOC_HAI');
DECLARE @PcXangXe INT = (SELECT Id FROM dbo.LoaiPhuCap WHERE Ma = N'XANG_XE');
DECLARE @PcDienThoai INT = (SELECT Id FROM dbo.LoaiPhuCap WHERE Ma = N'DIEN_THOAI');

INSERT INTO dbo.HopDongPhuCap (HopDongId, PhuLucHopDongId, LoaiPhuCapId, SoTien, TyLe, NgayHieuLuc, NgayTao, NguoiTao, DaXoa)
SELECT hd.Id, NULL, @PcAnCa, 730000.00, NULL, hd.NgayHieuLuc, @Now, @Tag, 0
FROM dbo.HopDong hd
WHERE hd.SoHopDong LIKE 'TD-HD-%' AND hd.HinhThucTraLuong = 1
  AND NOT EXISTS (SELECT 1 FROM dbo.HopDongPhuCap x WHERE x.HopDongId = hd.Id AND x.LoaiPhuCapId = @PcAnCa AND x.NgayHieuLuc = hd.NgayHieuLuc AND x.DaXoa = 0);

INSERT INTO dbo.HopDongPhuCap (HopDongId, PhuLucHopDongId, LoaiPhuCapId, SoTien, TyLe, NgayHieuLuc, NgayTao, NguoiTao, DaXoa)
SELECT hd.Id, NULL, @PcTrachNhiem, 2000000.00, NULL, hd.NgayHieuLuc, @Now, @Tag, 0
FROM dbo.HopDong hd
JOIN dbo.NhanVien nv ON nv.Id = hd.NhanVienId
WHERE hd.SoHopDong LIKE 'TD-HD-%' AND nv.MaNhanVien IN ('TD001','TD008','TD016','TD024','TD031','TD034','TD037','TD040','TD043')
  AND NOT EXISTS (SELECT 1 FROM dbo.HopDongPhuCap x WHERE x.HopDongId = hd.Id AND x.LoaiPhuCapId = @PcTrachNhiem AND x.NgayHieuLuc = hd.NgayHieuLuc AND x.DaXoa = 0);

INSERT INTO dbo.HopDongPhuCap (HopDongId, PhuLucHopDongId, LoaiPhuCapId, SoTien, TyLe, NgayHieuLuc, NgayTao, NguoiTao, DaXoa)
SELECT hd.Id, NULL, @PcDocHai, 800000.00, NULL, hd.NgayHieuLuc, @Now, @Tag, 0
FROM dbo.HopDong hd
JOIN dbo.NhanVien nv ON nv.Id = hd.NhanVienId
WHERE hd.SoHopDong LIKE 'TD-HD-%' AND nv.MaNhanVien = 'TD014'
  AND NOT EXISTS (SELECT 1 FROM dbo.HopDongPhuCap x WHERE x.HopDongId = hd.Id AND x.LoaiPhuCapId = @PcDocHai AND x.NgayHieuLuc = hd.NgayHieuLuc AND x.DaXoa = 0);

INSERT INTO dbo.HopDongPhuCap (HopDongId, PhuLucHopDongId, LoaiPhuCapId, SoTien, TyLe, NgayHieuLuc, NgayTao, NguoiTao, DaXoa)
SELECT hd.Id, NULL, @PcXangXe, 500000.00, NULL, hd.NgayHieuLuc, @Now, @Tag, 0
FROM dbo.HopDong hd
JOIN dbo.NhanVien nv ON nv.Id = hd.NhanVienId
WHERE hd.SoHopDong LIKE 'TD-HD-%' AND nv.MaNhanVien IN ('TD037','TD038','TD039')
  AND NOT EXISTS (SELECT 1 FROM dbo.HopDongPhuCap x WHERE x.HopDongId = hd.Id AND x.LoaiPhuCapId = @PcXangXe AND x.NgayHieuLuc = hd.NgayHieuLuc AND x.DaXoa = 0);

-- PhuLucPhuCapDeXuat (cho phụ lục TD-PL-TD038-02 và TD-PL-TD002-01)
INSERT INTO dbo.PhuLucPhuCapDeXuat (PhuLucHopDongId, LoaiPhuCapId, SoTienMoi, TyLeMoi, NgayTao, NguoiTao, DaXoa)
SELECT pl.Id, @PcDienThoai, 400000.00, NULL, @Now, @Tag, 0
FROM dbo.PhuLucHopDong pl
WHERE pl.SoPhuLuc IN ('TD-PL-TD038-02','TD-PL-TD002-01')
  AND NOT EXISTS (SELECT 1 FROM dbo.PhuLucPhuCapDeXuat x WHERE x.PhuLucHopDongId = pl.Id AND x.LoaiPhuCapId = @PcDienThoai AND x.DaXoa = 0);

-- LichSuXuLyHopDong (đúng CHECK chỉ 1 trong 2 HopDongId / PhuLucHopDongId)
INSERT INTO dbo.LichSuXuLyHopDong (HopDongId, PhuLucHopDongId, HanhDong, TuTrangThai, DenTrangThai, NguoiThucHienId, ThoiDiem, YKien, NgayTao, NguoiTao, DaXoa)
SELECT hd.Id, NULL, CASE WHEN hd.TrangThai = 2 THEN 8 ELSE 2 END, 1, hd.TrangThai, @UsrGM, CAST(hd.NgayKy AS DATETIME2), @Note, @Now, @Tag, 0
FROM dbo.HopDong hd
WHERE hd.SoHopDong LIKE 'TD-HD-%'
  AND NOT EXISTS (SELECT 1 FROM dbo.LichSuXuLyHopDong x WHERE x.HopDongId = hd.Id AND x.DaXoa = 0);

-- LichSuInVanBan (MaTraCuu CHAR(8) duy nhất, metadata giả)
DECLARE @MauPB INT = (SELECT TOP 1 Id FROM dbo.MauVanBanPhienBan WHERE TenFile LIKE 'TD_Mau_HD_%' ORDER BY Id);
INSERT INTO dbo.LichSuInVanBan (HopDongId, PhuLucHopDongId, MauVanBanPhienBanId, NguoiKyDaiDienId, LanIn, MaTraCuu, DinhDang, TenFile, DuongDan, KichThuoc, BamSha256, DuLieuTron, ConHieuLuc, NgayTao, NguoiTao, DaXoa)
SELECT hd.Id, NULL, @MauPB, @NguoiKyDef, 1,
       'TDIN' + RIGHT('0000' + CAST(ROW_NUMBER() OVER (ORDER BY hd.Id) AS VARCHAR), 4),
       2, hd.SoHopDong + N'.pdf', N'/demo-fake/in-van-ban/' + hd.SoHopDong + N'.pdf', 124500,
       REPLICATE('b', 60) + RIGHT('0000' + CAST(ROW_NUMBER() OVER (ORDER BY hd.Id) AS VARCHAR), 4),
       N'{"SoHopDong":"' + hd.SoHopDong + N'"}', 1, @Now, @Tag, 0
FROM dbo.HopDong hd
WHERE hd.SoHopDong IN ('TD-HD-TD001-01','TD-HD-TD002-01','TD-HD-TD003-02','TD-HD-TD004-01','TD-HD-TD008-01','TD-HD-TD016-01','TD-HD-TD024-01','TD-HD-TD040-01')
  AND NOT EXISTS (SELECT 1 FROM dbo.LichSuInVanBan x WHERE x.HopDongId = hd.Id AND x.LanIn = 1);

/*============================================================================
  PHẦN D: KỲ PHÉP NĂM (2025, 2026 đã có Id=1, 2027) & LỊCH LÀM VIỆC 3 MỐC
============================================================================*/
IF NOT EXISTS (SELECT 1 FROM dbo.KyPhepNam WHERE Nam = 2025 AND DaXoa = 0)
    INSERT INTO dbo.KyPhepNam (Nam, TrangThai, HanTon, ThoiDiemChotNam, NguoiChotNamId, ThoiDiemChotTon, NguoiChotTonId, KyLuongQuyDoiId, GhiChu, NgayTao, NguoiTao, DaXoa)
    VALUES (2025, 3, '2026-03-31', '2026-01-05T08:00:00', @UsrHR, '2026-04-02T09:00:00', @UsrHR, @Ky11, @Note, @Now, @Tag, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.KyPhepNam WHERE Nam = 2027 AND DaXoa = 0)
    INSERT INTO dbo.KyPhepNam (Nam, TrangThai, HanTon, ThoiDiemChotNam, NguoiChotNamId, ThoiDiemChotTon, NguoiChotTonId, KyLuongQuyDoiId, GhiChu, NgayTao, NguoiTao, DaXoa)
    VALUES (2027, 1, '2028-03-31', NULL, NULL, NULL, NULL, NULL, @Note, @Now, @Tag, 0);

DECLARE @Kpn2026 INT = (SELECT Id FROM dbo.KyPhepNam WHERE Nam = 2026 AND DaXoa = 0);

INSERT INTO dbo.KyPhepNamNhanVien (KyPhepNamId, NhanVienId, DinhMuc, DaCap, DaDung, TonChuyen, TonDaDung, TonQuyDoiTien, GioBuQuyDoi, GioBuDaDung, GioBuChuyenTien, NgayTao, NguoiTao, DaXoa)
SELECT @Kpn2026, nv.Id,
       ISNULL(nv.SoNgayPhepNamRieng, 12) + CASE WHEN DATEDIFF(YEAR, nv.NgayVaoLam, '2026-12-31') >= 5 THEN 1 ELSE 0 END,
       CASE WHEN YEAR(nv.NgayVaoLam) = 2026 THEN 13 - MONTH(nv.NgayVaoLam) ELSE ISNULL(nv.SoNgayPhepNamRieng, 12) + CASE WHEN DATEDIFF(YEAR, nv.NgayVaoLam, '2026-12-31') >= 5 THEN 1 ELSE 0 END END,
       CASE WHEN nv.MaNhanVien IN ('TD010','TD018') THEN 2.00 ELSE 1.00 END,
       CASE WHEN YEAR(nv.NgayVaoLam) < 2026 THEN 2.00 ELSE 0.00 END,
       CASE WHEN YEAR(nv.NgayVaoLam) < 2026 THEN 2.00 ELSE 0.00 END,
       0, CASE WHEN nv.MaNhanVien = 'TD010' THEN 4.00 ELSE 0.00 END, 0, 0,
       @Now, @Tag, 0
FROM dbo.NhanVien nv
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.DaXoa = 0 AND nv.TrangThai <> 4
  AND NOT EXISTS (SELECT 1 FROM dbo.KyPhepNamNhanVien x WHERE x.KyPhepNamId = @Kpn2026 AND x.NhanVienId = nv.Id AND x.DaXoa = 0);

-- Sinh dải ngày 3 mốc: 2026-11-01 đến 2027-01-15 (76 ngày)
;WITH N AS (
    SELECT 0 AS i
    UNION ALL SELECT i + 1 FROM N WHERE i < 75
)
SELECT DATEADD(DAY, i, CAST('2026-11-01' AS DATE)) AS Ngay
INTO #Dates
FROM N
OPTION (MAXRECURSION 100);

DECLARE @CaHC INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'HC' AND DaXoa = 0);
DECLARE @CaOff INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'OFF' AND DaXoa = 0);
DECLARE @CaSang INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-SANG' AND DaXoa = 0);
DECLARE @CaChieu INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-CHIEU' AND DaXoa = 0);
DECLARE @CaDem INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-DEM' AND DaXoa = 0);
DECLARE @CaGay INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-GAY' AND DaXoa = 0);
DECLARE @CaBSang INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-BSANG' AND DaXoa = 0);
DECLARE @CaBToi INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-BTOI' AND DaXoa = 0);

-- NgayNghiTuanKhaiBao (cho 3 NV xoay ca nghỉ thứ Tư, đi làm Chủ nhật)
INSERT INTO dbo.NgayNghiTuanKhaiBao (NhanVienId, Ngay, LaNgayNghi, GhiChu, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, d.Ngay, CASE WHEN ((DATEDIFF(DAY, '1900-01-01', d.Ngay) % 7) = 2) THEN 1 ELSE 0 END, @Note, @Now, @Tag, 0
FROM dbo.NhanVien nv
CROSS JOIN #Dates d
WHERE nv.MaNhanVien IN ('TD010','TD018','TD020')
  AND ((DATEDIFF(DAY, '1900-01-01', d.Ngay) % 7) IN (2, 6)) -- 2=Wed, 6=Sun (1900-01-01 là Mon=0)
  AND NOT EXISTS (SELECT 1 FROM dbo.NgayNghiTuanKhaiBao x WHERE x.NhanVienId = nv.Id AND x.Ngay = d.Ngay AND x.DaXoa = 0);

-- LichLamViec cho 45 NV trong khoảng NgayVaoLam <= Ngay <= NgayNghiViec
-- DATEDIFF(DAY, '1900-01-01', d.Ngay) % 7 => 0=T2, 1=T3, 2=T4, 3=T5, 4=T6, 5=T7, 6=CN
INSERT INTO dbo.LichLamViec (NhanVienId, Ngay, CaId, TrangThai, KipId, BoPhanLamViecId, GhiChu, DaThayDoiSauCongBo, Nguon, ThoiDiemCongBo, NgayTao, NguoiTao, DaXoa)
SELECT
    nv.Id, d.Ngay,
    CASE
        -- Nhóm BO: T2–T6 HC, T7–CN OFF
        WHEN nv.NhomLaoDong = 1 THEN CASE WHEN (DATEDIFF(DAY, '1900-01-01', d.Ngay) % 7) IN (5, 6) THEN @CaOff ELSE @CaHC END
        -- NV có kíp xoay vòng (FO, BEP)
        WHEN k.Id IS NOT NULL THEN mxvct.CaId
        -- Xoay ca còn lại: nghỉ 1 ngày/tuần xoay theo mã NV
        WHEN (DATEDIFF(DAY, '1900-01-01', d.Ngay) % 7) = (CAST(RIGHT(nv.MaNhanVien, 3) AS INT) % 7) THEN @CaOff
        WHEN nv.MaNhanVien IN ('TD025','TD028') THEN @CaGay
        WHEN nv.MaNhanVien IN ('TD035') THEN @CaDem
        WHEN CAST(RIGHT(nv.MaNhanVien, 3) AS INT) % 2 = 0 THEN @CaSang
        ELSE @CaChieu
    END,
    CASE WHEN d.Ngay < '2026-12-01' THEN 3 WHEN d.Ngay <= '2026-12-31' THEN 2 ELSE 1 END, -- 11=DaKhoa, 12=DaCongBo, 01/2027=Nhap
    nv.KipId, nv.BoPhanId, NULL, 0,
    CASE WHEN nv.NhomLaoDong = 1 THEN 2 WHEN k.Id IS NOT NULL THEN 1 ELSE 3 END,
    CASE WHEN d.Ngay <= '2026-12-31' THEN '2026-11-25T10:00:00' ELSE NULL END,
    @Now, @Tag, 0
FROM dbo.NhanVien nv
CROSS JOIN #Dates d
LEFT JOIN dbo.Kip k ON k.Id = nv.KipId
LEFT JOIN dbo.MauXoayVong mxv ON mxv.Id = k.MauXoayVongId
LEFT JOIN dbo.MauXoayVongChiTiet mxvct ON mxvct.MauXoayVongId = mxv.Id
    AND mxvct.NgayThu = ((ABS(DATEDIFF(DAY, k.NgayBatDauChuKy, d.Ngay)) % mxv.SoNgayChuKy) + 1)
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.DaXoa = 0
  AND d.Ngay >= nv.NgayVaoLam
  AND (nv.NgayNghiViec IS NULL OR d.Ngay <= nv.NgayNghiViec)
  AND NOT EXISTS (SELECT 1 FROM dbo.LichLamViec x WHERE x.NhanVienId = nv.Id AND x.Ngay = d.Ngay AND x.DaXoa = 0);

DROP TABLE #Dates;

/*============================================================================
  PHẦN E: CHẤM CÔNG (11/2026 cả tháng + 12/2026 đến 2026-12-25)
============================================================================*/
IF NOT EXISTS (SELECT 1 FROM dbo.LichSuImportChamCong WHERE TenFile = N'TD_ChamCong_2026_11.xlsx' AND DaXoa = 0)
    INSERT INTO dbo.LichSuImportChamCong (TenFile, SoDongHopLe, SoDongLoi, ChiTietLoi, NgayTao, NguoiTao, DaXoa) VALUES
        (N'TD_ChamCong_2026_11.xlsx', 1980, 3, N'[{"row":45,"err":"Sai định dạng giờ"},{"row":112,"err":"Thiếu mã NV"}]', @Now, @Tag, 0),
        (N'TD_ChamCong_2026_12_Dot1.xlsx', 1500, 1, N'[{"row":88,"err":"Log trùng lặp"}]', @Now, @Tag, 0);

DECLARE @Imp11 INT = (SELECT TOP 1 Id FROM dbo.LichSuImportChamCong WHERE TenFile = N'TD_ChamCong_2026_11.xlsx');

-- Sinh bảng tạm các ngày công cần chấm (bỏ OFF và bỏ TD011 thai sản)
SELECT
    ll.Id AS LichLamViecId, ll.NhanVienId, nv.MaNhanVien, ll.Ngay, ll.CaId,
    d1.GioBatDau AS GioBD, d1.GioKetThuc AS GioKT,
    CASE WHEN d1.GioKetThuc < d1.GioBatDau THEN 1 ELSE 0 END AS QuaDem,
    CASE
        WHEN nv.MaNhanVien = 'TD029' AND ll.Ngay IN ('2026-12-10','2026-12-18') THEN 4 -- ThieuCham
        WHEN nv.MaNhanVien = 'TD012' AND ll.Ngay BETWEEN '2026-11-02' AND '2026-11-15' THEN 5 -- Vang 14 ngày (nghỉ KL)
        WHEN nv.MaNhanVien = 'TD010' AND ll.Ngay = '2026-11-12' THEN 6 -- NghiPhep
        WHEN nv.MaNhanVien = 'TD018' AND ll.Ngay IN ('2026-11-19','2026-12-22') THEN 6 -- NghiPhep
        WHEN nv.MaNhanVien = 'TD019' AND ll.Ngay IN ('2026-11-05','2026-11-17') THEN 2 -- DiMuon > 5p
        WHEN nv.MaNhanVien = 'TD006' AND ll.Ngay = '2026-12-03' THEN 2 -- DiMuon 12p
        WHEN nv.MaNhanVien = 'TD015' AND ll.Ngay = '2026-11-10' THEN 1 -- Biên: trễ đúng 5p (trong dung sai -> DuCong!)
        ELSE 1
    END AS TrangThaiNC
INTO #CcWork
FROM dbo.LichLamViec ll
JOIN dbo.NhanVien nv ON nv.Id = ll.NhanVienId
JOIN dbo.Ca ca ON ca.Id = ll.CaId AND ca.LaCaNghi = 0
JOIN dbo.CaDoanGio d1 ON d1.CaId = ca.Id AND d1.ThuTu = 1
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.TrangThai <> 3 -- bỏ TD011 thai sản
  AND ll.Ngay BETWEEN '2026-11-01' AND '2026-12-25'
  AND NOT EXISTS (SELECT 1 FROM dbo.NgayCong nc WHERE nc.LichLamViecId = ll.Id AND nc.DaXoa = 0);

-- LogChamCong (giờ vào + ra cho các ngày có đi làm)
INSERT INTO dbo.LogChamCong (NhanVienId, ThoiDiem, Nguon, LichSuImportId, MaThietBi, LyDo, NgayGhiNhan, NgayTao, NguoiTao, DaXoa)
SELECT w.NhanVienId,
       DATEADD(HOUR, -7, DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00:00', w.GioBD) + CASE WHEN w.TrangThaiNC = 2 THEN 12 WHEN w.MaNhanVien='TD015' AND w.Ngay='2026-11-10' THEN 5 ELSE 0 END,
               CAST(w.Ngay AS DATETIME2))),
       1, @Imp11, N'TD-MCC-01', NULL, w.Ngay, @Now, @Tag, 0
FROM #CcWork w
WHERE w.TrangThaiNC IN (1, 2, 4); -- ThieuCham vẫn có log vào

INSERT INTO dbo.LogChamCong (NhanVienId, ThoiDiem, Nguon, LichSuImportId, MaThietBi, LyDo, NgayGhiNhan, NgayTao, NguoiTao, DaXoa)
SELECT w.NhanVienId,
       DATEADD(HOUR, -7, CASE
           WHEN w.QuaDem = 1 THEN DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00:00', w.GioKT), DATEADD(DAY, 1, CAST(w.Ngay AS DATETIME2)))
           WHEN w.CaId = @CaGay THEN DATEADD(HOUR, 11, DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00:00', w.GioBD), CAST(w.Ngay AS DATETIME2)))
           ELSE DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00:00', w.GioKT), CAST(w.Ngay AS DATETIME2)) END),
       1, @Imp11, N'TD-MCC-01', NULL, w.Ngay, @Now, @Tag, 0
FROM #CcWork w
WHERE w.TrangThaiNC IN (1, 2); -- ThieuCham KHÔNG có log ra

-- NgayCong (GioRaThucTe luôn > GioVaoThucTe)
INSERT INTO dbo.NgayCong (
    LichLamViecId, NhanVienId, Ngay, GioVaoThucTe, GioRaThucTe,
    PhutDiMuon, PhutVeSom, GioLamThucTe, GioDem, GioOTPhatSinh,
    SoCong, SoCongNghi, GioOTCongNhan, TrangThai, LaNhapTay, LyDoDieuChinh, MaCanhBao, ThoiDiemTinh,
    NgayTao, NguoiTao, DaXoa
)
SELECT
    w.LichLamViecId, w.NhanVienId, w.Ngay,
    CASE WHEN w.TrangThaiNC IN (1, 2, 4)
         THEN DATEADD(HOUR, -7, DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00:00', w.GioBD) + CASE WHEN w.TrangThaiNC = 2 THEN 12 WHEN w.MaNhanVien='TD015' AND w.Ngay='2026-11-10' THEN 5 ELSE 0 END,
              CAST(w.Ngay AS DATETIME2)))
         ELSE NULL END,
    CASE WHEN w.TrangThaiNC IN (1, 2)
         THEN DATEADD(HOUR, -7, CASE
              WHEN w.QuaDem = 1 THEN DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00:00', w.GioKT), DATEADD(DAY, 1, CAST(w.Ngay AS DATETIME2)))
              WHEN w.CaId = @CaGay THEN DATEADD(HOUR, 11, DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00:00', w.GioBD), CAST(w.Ngay AS DATETIME2))) -- 10:00 -> 21:00
              ELSE DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00:00', w.GioKT), CAST(w.Ngay AS DATETIME2)) END)
         ELSE NULL END,
    CASE WHEN w.TrangThaiNC = 2 THEN 12 ELSE 0 END, 0,
    CASE WHEN w.TrangThaiNC IN (1, 2) THEN 8.00 ELSE 0.00 END,
    CASE WHEN w.TrangThaiNC IN (1, 2) AND w.QuaDem = 1 THEN 8.00 ELSE 0.00 END,
    0.00,
    CASE WHEN w.TrangThaiNC IN (1, 2) THEN 1.00 ELSE 0.00 END,
    CASE WHEN w.TrangThaiNC = 6 THEN 1.00 ELSE 0.00 END,
    0.00,
    w.TrangThaiNC, 0,
    CASE WHEN w.TrangThaiNC = 4 THEN N'Thiếu log ra – cần giải trình' ELSE NULL END,
    CASE WHEN w.TrangThaiNC = 4 THEN N'THIEU_CHAM' ELSE NULL END,
    @Now, @Now, @Tag, 0
FROM #CcWork w;

DROP TABLE #CcWork;

/*============================================================================
  PHẦN F: ĐƠN TỪ (TPH DonTu), PHÂN ĐOẠN OT, LỊCH SỬ DUYỆT & SỐ DƯ NGHỈ
  Loai: 1=NghiPhep, 2=DangKyOT, 3=DoiCa, 4=GiaiTrinhChamCong
============================================================================*/
DECLARE @LnpPhep INT = (SELECT Id FROM dbo.LoaiNghiPhep WHERE Ma = N'PHEP_NAM');
DECLARE @LnpKL   INT = (SELECT Id FROM dbo.LoaiNghiPhep WHERE Ma = N'KHONG_LUONG');
DECLARE @LnpTS   INT = (SELECT Id FROM dbo.LoaiNghiPhep WHERE Ma = N'THAI_SAN_SINH_CON');
DECLARE @LnpKH   INT = (SELECT Id FROM dbo.LoaiNghiPhep WHERE Ma = N'KET_HON');
DECLARE @LnpBu   INT = (SELECT Id FROM dbo.LoaiNghiPhep WHERE Ma = N'NGHI_BU');

-- 1. Đơn nghỉ phép (6 kịch bản trọng tâm)
IF NOT EXISTS (SELECT 1 FROM dbo.DonTu WHERE LyDo = N'[TESTDATA] NP-TD010-2026-11')
BEGIN
    DECLARE @Nv10 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD010');
    DECLARE @Nv11 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD011');
    DECLARE @Nv12 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD012');
    DECLARE @Nv18 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD018');
    DECLARE @Nv03 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD003');
    DECLARE @Nv05 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD005');
    DECLARE @IdDon INT;

    -- TD010: Phép năm 1 ngày tháng 11 (DaDuyet = 4)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, LoaiNghi, LoaiNghiPhepId, TuNgay, DenNgay, SoNgay, BuoiBatDau, BuoiKetThuc, NgayTao, NguoiTao, DaXoa)
    VALUES (1, @Nv10, 4, '2026-11-08T08:00:00', N'[TESTDATA] NP-TD010-2026-11', 0, 1, @LnpPhep, '2026-11-12', '2026-11-12', 1.00, 1, 1, @Now, @Tag, 0);
    SET @IdDon = SCOPE_IDENTITY();
    INSERT INTO dbo.DonNghiPhepNgay (DonTuId, Ngay, Buoi, SoNgay, NgayTao, NguoiTao, DaXoa) VALUES (@IdDon, '2026-11-12', 1, 1.00, @Now, @Tag, 0);
    INSERT INTO dbo.LichSuDuyet (DonTuId, HanhDong, TrangThaiTruoc, TrangThaiSau, NguoiThucHienId, ThoiDiem, GhiChu, NgayTao, NguoiTao, DaXoa) VALUES (@IdDon, 2, 1, 4, @UsrTBP, '2026-11-09T09:00:00', @Note, @Now, @Tag, 0);

    -- TD011: Nghỉ thai sản (DaDuyet, BHXH)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, LoaiNghi, LoaiNghiPhepId, TuNgay, DenNgay, SoNgay, BuoiBatDau, BuoiKetThuc, NgayTao, NguoiTao, DaXoa)
    VALUES (1, @Nv11, 4, '2026-10-10T08:00:00', N'[TESTDATA] NP-TD011-THAI_SAN', 1, 6, @LnpTS, '2026-10-15', '2027-04-14', 180.00, 1, 1, @Now, @Tag, 0);

    -- TD012: Nghỉ không lương đúng 14 ngày tháng 11 (ngưỡng báo tạm dừng BHXH!)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, LoaiNghi, LoaiNghiPhepId, TuNgay, DenNgay, SoNgay, BuoiBatDau, BuoiKetThuc, NgayTao, NguoiTao, DaXoa)
    VALUES (1, @Nv12, 4, '2026-10-25T08:00:00', N'[TESTDATA] NP-TD012-KL14NGAY', 1, 7, @LnpKL, '2026-11-02', '2026-11-15', 14.00, 1, 1, @Now, @Tag, 0);

    -- TD018: Phép năm tháng 11 (DaDuyet) + Đơn chờ duyệt tháng 12 (ChoDuyet = 1)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, LoaiNghi, LoaiNghiPhepId, TuNgay, DenNgay, SoNgay, BuoiBatDau, BuoiKetThuc, NgayTao, NguoiTao, DaXoa)
    VALUES (1, @Nv18, 4, '2026-11-14T08:00:00', N'[TESTDATA] NP-TD018-2026-11', 0, 1, @LnpPhep, '2026-11-19', '2026-11-19', 1.00, 1, 1, @Now, @Tag, 0);
    SET @IdDon = SCOPE_IDENTITY();
    INSERT INTO dbo.DonNghiPhepNgay (DonTuId, Ngay, Buoi, SoNgay, NgayTao, NguoiTao, DaXoa) VALUES (@IdDon, '2026-11-19', 1, 1.00, @Now, @Tag, 0);

    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, LoaiNghi, LoaiNghiPhepId, TuNgay, DenNgay, SoNgay, BuoiBatDau, BuoiKetThuc, NgayTao, NguoiTao, DaXoa)
    VALUES (1, @Nv18, 1, '2026-12-24T08:00:00', N'[TESTDATA] NP-TD018-CHO_DUYET', 0, 1, @LnpPhep, '2026-12-30', '2026-12-30', 0.50, 2, 2, @Now, @Tag, 0);
    SET @IdDon = SCOPE_IDENTITY();
    INSERT INTO dbo.DonNghiPhepNgay (DonTuId, Ngay, Buoi, SoNgay, NgayTao, NguoiTao, DaXoa) VALUES (@IdDon, '2026-12-30', 2, 0.50, @Now, @Tag, 0);

    -- TD003: Đơn nghỉ kết hôn (Chờ GM duyệt cấp 2 = 3)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, LoaiNghi, LoaiNghiPhepId, TuNgay, DenNgay, SoNgay, BuoiBatDau, BuoiKetThuc, NgayTao, NguoiTao, DaXoa)
    VALUES (1, @Nv03, 3, '2026-12-20T09:00:00', N'[TESTDATA] NP-TD003-KET_HON', 1, 4, @LnpKH, '2027-01-05', '2027-01-07', 3.00, 1, 1, @Now, @Tag, 0);

    -- TD005: Đơn nghỉ phép năm đã hủy (DaHuy = 6)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, LoaiNghi, LoaiNghiPhepId, TuNgay, DenNgay, SoNgay, BuoiBatDau, BuoiKetThuc, NgayTao, NguoiTao, DaXoa)
    VALUES (1, @Nv05, 6, '2026-12-10T09:00:00', N'[TESTDATA] NP-TD005-DA_HUY', 0, 1, @LnpPhep, '2026-12-20', '2026-12-21', 2.00, 1, 1, @Now, @Tag, 0);
END;

-- 2. Phiếu OT (gồm OT xuyên đêm/năm 31/12/2026 -> 01/01/2027 và OT sát trần 80% = 32h/tháng!)
IF NOT EXISTS (SELECT 1 FROM dbo.DonTu WHERE LyDo = N'[TESTDATA] OT-TD017-XUYEN_NAM')
BEGIN
    DECLARE @Nv17 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD017');
    DECLARE @Nv20 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD020');
    DECLARE @Nv32 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD032');
    DECLARE @IdOT INT;

    -- TD017: OT xuyên đêm & xuyên năm 22:00 31/12/2026 -> 06:00 01/01/2027 (UTC: 15:00 -> 23:00)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, NgayOT, ThoiDiemBatDau, ThoiDiemKetThuc, SoGio, SoGioDem, LoaiOT, HinhThucBu, DaXacNhanGio, GioCongNhan, ThoiDiemBatDauThucTe, ThoiDiemKetThucThucTe, ThoiDiemXacNhan, NgayTao, NguoiTao, DaXoa)
    VALUES (2, @Nv17, 4, '2026-12-25T10:00:00', N'[TESTDATA] OT-TD017-XUYEN_NAM', 1, '2026-12-31', '2026-12-31T15:00:00', '2026-12-31T23:00:00', 8.00, 8.00, 1, 1, 1, 8.00, '2026-12-31T15:00:00', '2026-12-31T23:00:00', '2026-12-25T15:00:00', @Now, @Tag, 0);
    SET @IdOT = SCOPE_IDENTITY();
    INSERT INTO dbo.PhieuOTPhanDoan (DonTuId, TuLuc, DenLuc, NgayLich, LoaiNgay, LaDem, SoGio, HeSo, LaTheoGioCongNhan, NgayTao, NguoiTao, DaXoa) VALUES
        (@IdOT, '2026-12-31T15:00:00', '2026-12-31T17:00:00', '2026-12-31', 1, 1, 2.00, 2.10, 1, @Now, @Tag, 0), -- 1.5 + 0.3 + 0.2*1.5 = 2.1
        (@IdOT, '2026-12-31T17:00:00', '2026-12-31T23:00:00', '2027-01-01', 3, 1, 6.00, 3.90, 1, @Now, @Tag, 0); -- 3.0 + 0.3 + 0.2*3.0 = 3.9

    -- TD018: OT tháng 11 trả tiền (4h ngày thường = 1.5)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, NgayOT, ThoiDiemBatDau, ThoiDiemKetThuc, SoGio, SoGioDem, LoaiOT, HinhThucBu, DaXacNhanGio, GioCongNhan, ThoiDiemBatDauThucTe, ThoiDiemKetThucThucTe, ThoiDiemXacNhan, NgayTao, NguoiTao, DaXoa)
    VALUES (2, (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD018'), 4, '2026-11-10T08:00:00', N'[TESTDATA] OT-TD018-T11-TIEN', 0, '2026-11-10', '2026-11-10T11:00:00', '2026-11-10T15:00:00', 4.00, 0.00, 1, 1, 1, 4.00, '2026-11-10T11:00:00', '2026-11-10T15:00:00', '2026-11-11T08:00:00', @Now, @Tag, 0);
    SET @IdOT = SCOPE_IDENTITY();
    INSERT INTO dbo.PhieuOTPhanDoan (DonTuId, TuLuc, DenLuc, NgayLich, LoaiNgay, LaDem, SoGio, HeSo, LaTheoGioCongNhan, NgayTao, NguoiTao, DaXoa)
    VALUES (@IdOT, '2026-11-10T11:00:00', '2026-11-10T15:00:00', '2026-11-10', 1, 0, 4.00, 1.50, 1, @Now, @Tag, 0);

    -- TD010: OT tháng 11 quy đổi nghỉ bù (4h)
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, NgayOT, ThoiDiemBatDau, ThoiDiemKetThuc, SoGio, SoGioDem, LoaiOT, HinhThucBu, DaXacNhanGio, GioCongNhan, ThoiDiemBatDauThucTe, ThoiDiemKetThucThucTe, ThoiDiemXacNhan, NgayTao, NguoiTao, DaXoa)
    VALUES (2, (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD010'), 4, '2026-11-14T08:00:00', N'[TESTDATA] OT-TD010-T11-BU', 0, '2026-11-14', '2026-11-14T11:00:00', '2026-11-14T15:00:00', 4.00, 0.00, 1, 2, 1, 4.00, '2026-11-14T11:00:00', '2026-11-14T15:00:00', '2026-11-15T08:00:00', @Now, @Tag, 0);
    SET @IdOT = SCOPE_IDENTITY();
    INSERT INTO dbo.PhieuOTPhanDoan (DonTuId, TuLuc, DenLuc, NgayLich, LoaiNgay, LaDem, SoGio, HeSo, LaTheoGioCongNhan, NgayTao, NguoiTao, DaXoa)
    VALUES (@IdOT, '2026-11-14T11:00:00', '2026-11-14T15:00:00', '2026-11-14', 1, 0, 4.00, 1.50, 1, @Now, @Tag, 0);

    -- TD020: OT tháng 11 sát trần cảnh báo 80% = 32h (8 phiếu × 4h -> hoặc 4 ngày × 4h + 2 CN × 8h = 32h)
    DECLARE @OtDates TABLE (Ngay DATE, LoaiOT INT, Gio DECIMAL(18,2), HeSo DECIMAL(18,2));
    INSERT INTO @OtDates VALUES
        ('2026-11-03', 1, 4.00, 1.50), ('2026-11-06', 1, 4.00, 1.50), ('2026-11-11', 1, 4.00, 1.50), ('2026-11-18', 1, 4.00, 1.50),
        ('2026-11-15', 2, 8.00, 2.00), ('2026-11-22', 2, 8.00, 2.00);
    DECLARE @d DATE, @lt INT, @g DECIMAL(18,2), @hs DECIMAL(18,2);
    DECLARE curOT CURSOR LOCAL FOR SELECT Ngay, LoaiOT, Gio, HeSo FROM @OtDates;
    OPEN curOT; FETCH NEXT FROM curOT INTO @d, @lt, @g, @hs;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, NgayOT, ThoiDiemBatDau, ThoiDiemKetThuc, SoGio, SoGioDem, LoaiOT, HinhThucBu, DaXacNhanGio, GioCongNhan, ThoiDiemBatDauThucTe, ThoiDiemKetThucThucTe, ThoiDiemXacNhan, NgayTao, NguoiTao, DaXoa)
        VALUES (2, @Nv20, 4, CAST(@d AS DATETIME2), N'[TESTDATA] OT-TD020-T11-' + CONVERT(VARCHAR(10), @d, 23), 1, @d, DATEADD(HOUR, 11, CAST(@d AS DATETIME2)), DATEADD(HOUR, 11 + CAST(@g AS INT), CAST(@d AS DATETIME2)), @g, 0, @lt, 1, 1, @g, DATEADD(HOUR, 11, CAST(@d AS DATETIME2)), DATEADD(HOUR, 11 + CAST(@g AS INT), CAST(@d AS DATETIME2)), DATEADD(DAY, 1, CAST(@d AS DATETIME2)), @Now, @Tag, 0);
        SET @IdOT = SCOPE_IDENTITY();
        INSERT INTO dbo.PhieuOTPhanDoan (DonTuId, TuLuc, DenLuc, NgayLich, LoaiNgay, LaDem, SoGio, HeSo, LaTheoGioCongNhan, NgayTao, NguoiTao, DaXoa)
        VALUES (@IdOT, DATEADD(HOUR, 11, CAST(@d AS DATETIME2)), DATEADD(HOUR, 11 + CAST(@g AS INT), CAST(@d AS DATETIME2)), @d, @lt, 0, @g, @hs, 1, @Now, @Tag, 0);
        FETCH NEXT FROM curOT INTO @d, @lt, @g, @hs;
    END;
    CLOSE curOT; DEALLOCATE curOT;

    -- TD032: OT ngày nghỉ tuần chờ duyệt tháng 12
    INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, NgayOT, ThoiDiemBatDau, ThoiDiemKetThuc, SoGio, SoGioDem, LoaiOT, HinhThucBu, DaXacNhanGio, NgayTao, NguoiTao, DaXoa)
    VALUES (2, @Nv32, 1, '2026-12-24T08:00:00', N'[TESTDATA] OT-TD032-CHO_DUYET', 0, '2026-12-27', '2026-12-27T01:00:00', '2026-12-27T05:00:00', 4.00, 0.00, 2, 1, 0, @Now, @Tag, 0);
END;

-- 3. Đơn đổi ca (1 đồng ý chờ duyệt, 1 từ chối)
IF NOT EXISTS (SELECT 1 FROM dbo.DonTu WHERE LyDo = N'[TESTDATA] DC-TD018-TD019')
BEGIN
    DECLARE @Nv18d INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD018');
    DECLARE @Nv19d INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD019');
    DECLARE @L18 INT = (SELECT TOP 1 Id FROM dbo.LichLamViec WHERE NhanVienId = @Nv18d AND Ngay = '2026-12-28');
    DECLARE @L19 INT = (SELECT TOP 1 Id FROM dbo.LichLamViec WHERE NhanVienId = @Nv19d AND Ngay = '2026-12-28');
    IF @L18 IS NOT NULL AND @L19 IS NOT NULL
    BEGIN
        INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, LichLamViecId, NhanVienNhanId, LichLamViecDoiId, ThoiDiemNguoiNhanDongY, NgayTao, NguoiTao, DaXoa)
        VALUES (3, @Nv18d, 1, '2026-12-25T10:00:00', N'[TESTDATA] DC-TD018-TD019', 0, @L18, @Nv19d, @L19, '2026-12-25T11:00:00', @Now, @Tag, 0);
    END;
END;

-- 4. Đơn giải trình chấm công cho TD029 (thiếu log ra ngày 2026-12-10 & 2026-12-18)
IF NOT EXISTS (SELECT 1 FROM dbo.DonTu WHERE LyDo = N'[TESTDATA] GT-TD029-2026-12-10')
BEGIN
    DECLARE @Nc1 INT = (SELECT TOP 1 nc.Id FROM dbo.NgayCong nc JOIN dbo.NhanVien nv ON nv.Id = nc.NhanVienId WHERE nv.MaNhanVien = 'TD029' AND nc.Ngay = '2026-12-10');
    IF @Nc1 IS NOT NULL
        INSERT INTO dbo.DonTu (Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2, NgayCongId, GioVaoDeNghi, GioRaDeNghi, NgayTao, NguoiTao, DaXoa)
        VALUES (4, (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD029'), 1, '2026-12-11T09:00:00', N'[TESTDATA] GT-TD029-2026-12-10', 0, @Nc1, '2026-12-10T03:00:00', '2026-12-10T11:30:00', @Now, @Tag, 0);
END;

-- 5. SoDuNghi (cấp phép đầu năm 2026, tồn 2025, trừ phép, hoàn hủy, quy đổi OT nghỉ bù)
INSERT INTO dbo.SoDuNghi (NhanVienId, LoaiQuy, LoaiButToan, SoLuong, NamPhep, NgayHieuLuc, NgayHetHan, DonTuId, ButToanGocId, GhiChu, MaNguon, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, 1, 1,
       CASE WHEN YEAR(nv.NgayVaoLam) = 2026 THEN 13 - MONTH(nv.NgayVaoLam) ELSE ISNULL(nv.SoNgayPhepNamRieng, 12) + CASE WHEN DATEDIFF(YEAR, nv.NgayVaoLam, '2026-12-31') >= 5 THEN 1 ELSE 0 END END,
       2026, '2026-01-01', '2027-03-31', NULL, NULL, @Note + N' – cấp phép 2026', N'TD:CAP:2026', @Now, @Tag, 0
FROM dbo.NhanVien nv
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.DaXoa = 0 AND nv.TrangThai <> 4
  AND NOT EXISTS (SELECT 1 FROM dbo.SoDuNghi x WHERE x.NhanVienId = nv.Id AND x.MaNguon = N'TD:CAP:2026' AND x.DaXoa = 0);

INSERT INTO dbo.SoDuNghi (NhanVienId, LoaiQuy, LoaiButToan, SoLuong, NamPhep, NgayHieuLuc, NgayHetHan, DonTuId, ButToanGocId, GhiChu, MaNguon, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, 1, 10, 2.00, 2025, '2025-12-31', '2026-03-31', NULL, NULL, @Note + N' – tồn 2025', N'TD:TON:2025', @Now, @Tag, 0
FROM dbo.NhanVien nv
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.DaXoa = 0 AND YEAR(nv.NgayVaoLam) < 2026 AND nv.TrangThai <> 4
  AND NOT EXISTS (SELECT 1 FROM dbo.SoDuNghi x WHERE x.NhanVienId = nv.Id AND x.MaNguon = N'TD:TON:2025' AND x.DaXoa = 0);

-- Trừ phép TD010, TD018; Quy đổi OT nghỉ bù TD010
INSERT INTO dbo.SoDuNghi (NhanVienId, LoaiQuy, LoaiButToan, SoLuong, NamPhep, NgayHieuLuc, NgayHetHan, DonTuId, GhiChu, MaNguon, NgayTao, NguoiTao, DaXoa)
SELECT d.NhanVienId, 1, 4, -d.SoNgay, 2026, d.TuNgay, NULL, d.Id, @Note + N' – trừ phép', N'TD:TRU:' + CAST(d.Id AS NVARCHAR), @Now, @Tag, 0
FROM dbo.DonTu d
WHERE d.LyDo IN (N'[TESTDATA] NP-TD010-2026-11', N'[TESTDATA] NP-TD018-2026-11')
  AND NOT EXISTS (SELECT 1 FROM dbo.SoDuNghi x WHERE x.NhanVienId = d.NhanVienId AND x.MaNguon = N'TD:TRU:' + CAST(d.Id AS NVARCHAR));

INSERT INTO dbo.SoDuNghi (NhanVienId, LoaiQuy, LoaiButToan, SoLuong, NamPhep, NgayHieuLuc, NgayHetHan, DonTuId, GhiChu, MaNguon, NgayTao, NguoiTao, DaXoa)
SELECT d.NhanVienId, 2, 7, d.GioCongNhan, NULL, d.NgayOT, DATEADD(MONTH, 3, d.NgayOT), d.Id, @Note + N' – quy đổi OT nghỉ bù', N'TD:BU:' + CAST(d.Id AS NVARCHAR), @Now, @Tag, 0
FROM dbo.DonTu d
WHERE d.LyDo = N'[TESTDATA] OT-TD010-T11-BU'
  AND NOT EXISTS (SELECT 1 FROM dbo.SoDuNghi x WHERE x.NhanVienId = d.NhanVienId AND x.MaNguon = N'TD:BU:' + CAST(d.Id AS NVARCHAR));

/*============================================================================
  PHẦN G: XÁC NHẬN & BẢNG CÔNG THÁNG 11/2026 (tổng hợp trực tiếp từ dữ liệu thật)
============================================================================*/
INSERT INTO dbo.XacNhanBangCongBoPhan (KyLuongId, BoPhanId, NguoiXacNhanId, ThoiDiem, GhiChu, NgayTao, NguoiTao, DaXoa)
SELECT @Ky11, bp.Id, @UsrTBP, '2026-12-01T17:00:00', @Note, @Now, @Tag, 0
FROM dbo.BoPhan bp
WHERE bp.BoPhanChaId IS NULL AND bp.DaXoa = 0
  AND NOT EXISTS (SELECT 1 FROM dbo.XacNhanBangCongBoPhan x WHERE x.KyLuongId = @Ky11 AND x.BoPhanId = bp.Id AND x.DaXoa = 0);

;WITH CcAgg AS (
    SELECT nc.NhanVienId,
           SUM(nc.SoCong) AS CongThucTe,
           SUM(CASE WHEN nc.TrangThai = 6 THEN nc.SoCongNghi ELSE 0 END) AS CongPhep,
           SUM(CASE WHEN nc.TrangThai = 5 THEN 1.00 ELSE 0 END) AS CongKL,
           SUM(nc.PhutDiMuon) AS DiMuon,
           SUM(nc.PhutVeSom) AS VeSom,
           SUM(nc.GioLamThucTe) AS GioLam,
           SUM(nc.GioDem) AS GioDem,
           SUM(CASE WHEN nc.TrangThai = 4 THEN 1 ELSE 0 END) AS ThieuCham
    FROM dbo.NgayCong nc
    WHERE nc.Ngay BETWEEN '2026-11-01' AND '2026-11-30' AND nc.DaXoa = 0
    GROUP BY nc.NhanVienId
),
OtAgg AS (
    SELECT d.NhanVienId,
           SUM(CASE WHEN pd.LoaiNgay = 1 AND pd.LaDem = 0 THEN pd.SoGio ELSE 0 END) AS OT150,
           SUM(CASE WHEN pd.LoaiNgay = 2 AND pd.LaDem = 0 THEN pd.SoGio ELSE 0 END) AS OT200,
           SUM(CASE WHEN pd.LoaiNgay = 3 AND pd.LaDem = 0 THEN pd.SoGio ELSE 0 END) AS OT300,
           SUM(CASE WHEN pd.LaDem = 1 THEN pd.SoGio ELSE 0 END) AS OTDem
    FROM dbo.PhieuOTPhanDoan pd
    JOIN dbo.DonTu d ON d.Id = pd.DonTuId AND d.DaXoa = 0 AND d.TrangThai = 4 AND d.HinhThucBu = 1
    WHERE pd.NgayLich BETWEEN '2026-11-01' AND '2026-11-30'
    GROUP BY d.NhanVienId
)
INSERT INTO dbo.BangCong (
    KyLuongId, NhanVienId, BoPhanId, NhomLaoDong, TrangThai,
    CongChuan, CongThucTe, CongPhepNam, CongNghiBu, CongNghiLe, CongViecRiengCoLuong,
    CongKhongLuong, CongOmDauThaiSan, CongVangKhongPhep,
    TongPhutDiMuon, TongPhutVeSom, GioLamThucTe, GioDem,
    GioOT150, GioOT200, GioOT300, GioOTDem, GioOTPhatSinhChuaPhieu, SoNgayThieuCham, ThoiDiemTongHop,
    NgayTao, NguoiTao, DaXoa
)
SELECT
    @Ky11, nv.Id, nv.BoPhanId, nv.NhomLaoDong, 3, -- DaChot
    CASE WHEN nv.NhomLaoDong = 1 THEN 21.00 ELSE 26.00 END,
    ISNULL(c.CongThucTe, 0),
    ISNULL(c.CongPhep, 0), 0, 0, 0,
    ISNULL(c.CongKL, 0),
    CASE WHEN nv.MaNhanVien = 'TD011' THEN 26.00 ELSE 0.00 END,
    0,
    ISNULL(c.DiMuon, 0), ISNULL(c.VeSom, 0), ISNULL(c.GioLam, 0), ISNULL(c.GioDem, 0),
    ISNULL(o.OT150, 0), ISNULL(o.OT200, 0), ISNULL(o.OT300, 0), ISNULL(o.OTDem, 0),
    0, ISNULL(c.ThieuCham, 0), '2026-12-02T09:00:00',
    @Now, @Tag, 0
FROM dbo.NhanVien nv
LEFT JOIN CcAgg c ON c.NhanVienId = nv.Id
LEFT JOIN OtAgg o ON o.NhanVienId = nv.Id
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.DaXoa = 0
  AND nv.NgayVaoLam <= '2026-11-30' -- 42 NV (chưa tính TD004, TD023, TD045 vào T12)
  AND NOT EXISTS (SELECT 1 FROM dbo.BangCong x WHERE x.KyLuongId = @Ky11 AND x.NhanVienId = nv.Id AND x.DaXoa = 0);

COMMIT TRANSACTION;
PRINT N'02_operation.sql hoàn tất thành công.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE(), @ErrLine INT = ERROR_LINE();
    RAISERROR(N'Lỗi 02_operation.sql tại dòng %d: %s', 16, 1, @ErrLine, @ErrMsg);
END CATCH;
GO
