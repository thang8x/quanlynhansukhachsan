/*
==============================================================================
  HOTEL HRMS - SEED DATA: 01_master.sql (MASTER MODULE)
  Môi trường : CHỈ HotelHR_Dev (có guard chặn Production)
  Tính chất  : Idempotent (chạy lặp lại an toàn, KHÔNG DELETE/TRUNCATE)
  Chạy bằng  : sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -d HotelHR_Dev -i 01_master.sql
  Quy ước    : Toàn bộ bản ghi mẫu dùng tiền tố TD / [TESTDATA], dữ liệu giả lập
               không chứa thông tin cá nhân thật. Giữ nguyên NV000001 hiện hữu.
==============================================================================
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

DECLARE @CurDb NVARCHAR(128) = DB_NAME();
IF @CurDb <> N'HotelHR_Dev'
BEGIN
    RAISERROR(N'STOP: Script 01_master.sql chỉ được phép chạy trên HotelHR_Dev (hiện tại: %s).', 16, 1, @CurDb);
    RETURN;
END;

DECLARE @Now DATETIME2 = SYSUTCDATETIME();
DECLARE @Tag NVARCHAR(100) = N'seed-td';
DECLARE @Note NVARCHAR(200) = N'[TESTDATA] Dữ liệu mẫu kiểm thử HRMS';

BEGIN TRY
BEGIN TRANSACTION;

/*----------------------------------------------------------------------------
  1. Kiểm tra dữ liệu gốc bắt buộc từ EF Core HasData
----------------------------------------------------------------------------*/
IF NOT EXISTS (SELECT 1 FROM dbo.BoPhan WHERE Ma = N'FO')
   OR NOT EXISTS (SELECT 1 FROM dbo.ChucDanh WHERE Ma = N'LT-NV')
   OR NOT EXISTS (SELECT 1 FROM dbo.CapBac WHERE Ma = N'CB01')
   OR NOT EXISTS (SELECT 1 FROM dbo.ChucVu WHERE Ma = N'TRUONG_BO_PHAN')
   OR NOT EXISTS (SELECT 1 FROM dbo.LoaiPhuCap WHERE Ma = N'AN_CA')
   OR NOT EXISTS (SELECT 1 FROM dbo.LoaiNghiPhep WHERE Ma = N'PHEP_NAM')
   OR NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE Id = 3001)
   OR NOT EXISTS (SELECT 1 FROM dbo.TinhThanh WHERE Id = 1)
BEGIN
    RAISERROR(N'Thiếu dữ liệu gốc từ EF migration HasData. Hãy kiểm tra schema.sql / migrations.', 16, 1);
END;

/*----------------------------------------------------------------------------
  2. CapBac: cập nhật khung lương & hệ số Service Charge NẾU đang = 0
     (Đảm bảo tính toán Service Charge & kiểm thử khung lương thực tế)
----------------------------------------------------------------------------*/
UPDATE dbo.CapBac SET LuongToiThieu = 5310000,  LuongToiDa = 10000000, HeSoDiemSVC = 1.00, NgayCapNhat = @Now, NguoiCapNhat = @Tag WHERE Ma = N'CB01' AND LuongToiDa = 0;
UPDATE dbo.CapBac SET LuongToiThieu = 8000000,  LuongToiDa = 14000000, HeSoDiemSVC = 1.25, NgayCapNhat = @Now, NguoiCapNhat = @Tag WHERE Ma = N'CB02' AND LuongToiDa = 0;
UPDATE dbo.CapBac SET LuongToiThieu = 10000000, LuongToiDa = 18000000, HeSoDiemSVC = 1.50, NgayCapNhat = @Now, NguoiCapNhat = @Tag WHERE Ma = N'CB03' AND LuongToiDa = 0;
UPDATE dbo.CapBac SET LuongToiThieu = 13000000, LuongToiDa = 24000000, HeSoDiemSVC = 2.00, NgayCapNhat = @Now, NguoiCapNhat = @Tag WHERE Ma = N'CB04' AND LuongToiDa = 0;
UPDATE dbo.CapBac SET LuongToiThieu = 16000000, LuongToiDa = 35000000, HeSoDiemSVC = 2.50, NgayCapNhat = @Now, NguoiCapNhat = @Tag WHERE Ma = N'CB05' AND LuongToiDa = 0;
UPDATE dbo.CapBac SET LuongToiThieu = 35000000, LuongToiDa = 90000000, HeSoDiemSVC = 0.00, NgayCapNhat = @Now, NguoiCapNhat = @Tag WHERE Ma = N'CB06' AND LuongToiDa = 0;

/*----------------------------------------------------------------------------
  3. NguoiKyDaiDien (thêm 1 người được ủy quyền nếu chưa có)
----------------------------------------------------------------------------*/
IF NOT EXISTS (SELECT 1 FROM dbo.NguoiKyDaiDien WHERE SoGiayUyQuyen = N'01/UQ-TD-2026' AND DaXoa = 0)
BEGIN
    INSERT INTO dbo.NguoiKyDaiDien
        (HoTen, ChucVu, NhanVienId, LaDaiDienPhapLuat, SoGiayUyQuyen, NgayUyQuyen, HieuLucTu, HieuLucDen, LaMacDinh, DangHoatDong, NgayTao, NguoiTao, DaXoa)
    VALUES
        (N'Trần Minh Phó Giám Đốc', N'Phó Tổng Giám đốc', NULL, 0, N'01/UQ-TD-2026', '2026-01-02', '2026-01-02', NULL,
         CASE WHEN EXISTS (SELECT 1 FROM dbo.NguoiKyDaiDien WHERE LaMacDinh = 1 AND DaXoa = 0) THEN 0 ELSE 1 END,
         1, @Now, @Tag, 0);
END;

/*----------------------------------------------------------------------------
  4. MauVanBan & MauVanBanPhienBan (metadata giả lập, LaMacDinh = 0)
----------------------------------------------------------------------------*/
DECLARE @MauDefs TABLE (Ten NVARCHAR(200), LoaiVanBan INT, LoaiHopDong INT NULL, TenFile NVARCHAR(200));
INSERT INTO @MauDefs VALUES
    (N'[TESTDATA] Mẫu HĐ Thử việc', 1, 1, N'TD_Mau_HD_ThuViec.docx'),
    (N'[TESTDATA] Mẫu HĐ XĐTH',     1, 2, N'TD_Mau_HD_XDTH.docx'),
    (N'[TESTDATA] Mẫu HĐ KXĐTH',    1, 3, N'TD_Mau_HD_KXDTH.docx'),
    (N'[TESTDATA] Mẫu Phụ lục HĐ',  2, NULL, N'TD_Mau_PhuLuc.docx');

INSERT INTO dbo.MauVanBan
    (Ten, LoaiVanBan, LoaiHopDong, LaMacDinh, DangHoatDong, PhienBanHienTai, GhiChu, NgayTao, NguoiTao, DaXoa)
SELECT m.Ten, m.LoaiVanBan, m.LoaiHopDong, 0, 1, 1, @Note, @Now, @Tag, 0
FROM @MauDefs m
WHERE NOT EXISTS (SELECT 1 FROM dbo.MauVanBan x WHERE x.Ten = m.Ten AND x.DaXoa = 0);

INSERT INTO dbo.MauVanBanPhienBan
    (MauVanBanId, PhienBan, TenFile, DuongDan, KichThuoc, BamSha256, DanhSachTruong, GhiChuThayDoi, NgayTao, NguoiTao, DaXoa)
SELECT mv.Id, 1, m.TenFile,
       N'/demo-fake/mau-van-ban/' + m.TenFile,
       18432,
       REPLICATE('a', 63) + CAST(mv.Id % 10 AS CHAR(1)),
       N'["NLD.HoTen","NLD.SoCCCD","HD.SoHopDong","HD.LuongCoBan"]',
       @Note, @Now, @Tag, 0
FROM @MauDefs m
JOIN dbo.MauVanBan mv ON mv.Ten = m.Ten AND mv.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.MauVanBanPhienBan pv WHERE pv.MauVanBanId = mv.Id AND pv.PhienBan = 1 AND pv.DaXoa = 0);

/*----------------------------------------------------------------------------
  5. Ca & CaDoanGio (bổ sung ca xoay vòng, ca đêm qua nửa đêm, ca gãy 2 đoạn)
----------------------------------------------------------------------------*/
DECLARE @BpFO INT = (SELECT Id FROM dbo.BoPhan WHERE Ma = N'FO');
DECLARE @BpBEP INT = (SELECT Id FROM dbo.BoPhan WHERE Ma = N'BEP');

DECLARE @CaDefs TABLE (
    Ma NVARCHAR(50), Ten NVARCHAR(200), BoPhanId INT NULL, LaCaNghi BIT,
    SoCongQuyDoi DECIMAL(18,2), PhutNghi INT, NghiTinhCong BIT, DungSai INT, Mau NVARCHAR(20)
);
INSERT INTO @CaDefs VALUES
    (N'TD-SANG',  N'Ca Sáng (06:00–14:30)',      NULL,   0, 1.00, 30, 0, 5, N'#0F6CBD'),
    (N'TD-CHIEU', N'Ca Chiều (14:00–22:30)',     NULL,   0, 1.00, 30, 0, 5, N'#C239B3'),
    (N'TD-DEM',   N'Ca Đêm (22:00–06:30)',       NULL,   0, 1.00, 30, 0, 5, N'#4F6BED'),
    (N'TD-GAY',   N'Ca Gãy Bếp (10–14, 17–21)',  @BpBEP, 0, 1.00, 0,  0, 5, N'#CA5010'),
    (N'TD-BSANG', N'Ca Bếp Sáng (05:30–14:00)',  @BpBEP, 0, 1.00, 30, 0, 5, N'#107C10'),
    (N'TD-BTOI',  N'Ca Bếp Tối (14:00–22:30)',   @BpBEP, 0, 1.00, 30, 0, 5, N'#8764B8');

INSERT INTO dbo.Ca
    (Ma, Ten, BoPhanId, LaCaNghi, SoCongQuyDoi, PhutNghiGiuaCa, NghiGiuaCaTinhCong,
     DungSaiDiMuonPhut, DungSaiVeSomPhut, MauHienThi, DangHoatDong, NgayTao, NguoiTao, DaXoa)
SELECT c.Ma, c.Ten, c.BoPhanId, c.LaCaNghi, c.SoCongQuyDoi, c.PhutNghi, c.NghiTinhCong,
       c.DungSai, c.DungSai, c.Mau, 1, @Now, @Tag, 0
FROM @CaDefs c
WHERE NOT EXISTS (SELECT 1 FROM dbo.Ca x WHERE x.Ma = c.Ma AND x.DaXoa = 0);

DECLARE @DoanDefs TABLE (MaCa NVARCHAR(50), ThuTu INT, GioBD TIME, GioKT TIME);
INSERT INTO @DoanDefs VALUES
    (N'TD-SANG',  1, '06:00:00', '14:30:00'),
    (N'TD-CHIEU', 1, '14:00:00', '22:30:00'),
    (N'TD-DEM',   1, '22:00:00', '06:30:00'), -- qua nửa đêm
    (N'TD-GAY',   1, '10:00:00', '14:00:00'), -- ca gãy đoạn 1
    (N'TD-GAY',   2, '17:00:00', '21:00:00'), -- ca gãy đoạn 2
    (N'TD-BSANG', 1, '05:30:00', '14:00:00'),
    (N'TD-BTOI',  1, '14:00:00', '22:30:00');

INSERT INTO dbo.CaDoanGio (CaId, ThuTu, GioBatDau, GioKetThuc, NgayTao, NguoiTao, DaXoa)
SELECT ca.Id, d.ThuTu, d.GioBD, d.GioKT, @Now, @Tag, 0
FROM @DoanDefs d
JOIN dbo.Ca ca ON ca.Ma = d.MaCa AND ca.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.CaDoanGio x WHERE x.CaId = ca.Id AND x.ThuTu = d.ThuTu AND x.DaXoa = 0);

/*----------------------------------------------------------------------------
  6. NgayLe (2026 & 2027 – tránh trùng ngày 2027-01-01 đã có)
----------------------------------------------------------------------------*/
DECLARE @LeDefs TABLE (Ngay DATE, Ten NVARCHAR(200), Loai INT);
INSERT INTO @LeDefs VALUES
    ('2026-01-01', N'Tết Dương lịch', 1),
    ('2026-02-16', N'Tết Âm lịch (29 Tết)', 1),
    ('2026-02-17', N'Tết Âm lịch (Mùng 1)', 1),
    ('2026-02-18', N'Tết Âm lịch (Mùng 2)', 1),
    ('2026-02-19', N'Tết Âm lịch (Mùng 3)', 1),
    ('2026-02-20', N'Tết Âm lịch (Mùng 4)', 1),
    ('2026-04-26', N'Giỗ Tổ Hùng Vương', 1),
    ('2026-04-27', N'Nghỉ bù Giỗ Tổ Hùng Vương', 2),
    ('2026-04-30', N'Ngày Chiến thắng', 1),
    ('2026-05-01', N'Quốc tế Lao động', 1),
    ('2026-09-01', N'Quốc khánh (ngày liền kề)', 1),
    ('2026-09-02', N'Quốc khánh', 1),
    ('2027-01-01', N'Tết Dương lịch', 1),
    ('2027-02-05', N'Tết Âm lịch (29 Tết)', 1),
    ('2027-02-06', N'Tết Âm lịch (Mùng 1)', 1),
    ('2027-02-07', N'Tết Âm lịch (Mùng 2)', 1),
    ('2027-02-08', N'Tết Âm lịch (Mùng 3)', 1),
    ('2027-02-09', N'Tết Âm lịch (Mùng 4)', 1),
    ('2027-04-16', N'Giỗ Tổ Hùng Vương', 1),
    ('2027-04-30', N'Ngày Chiến thắng', 1),
    ('2027-05-01', N'Quốc tế Lao động', 1),
    ('2027-09-02', N'Quốc khánh', 1),
    ('2027-09-03', N'Quốc khánh (ngày liền kề)', 1);

INSERT INTO dbo.NgayLe (Ngay, Ten, Loai, NgayTao, NguoiTao, DaXoa)
SELECT l.Ngay, l.Ten, l.Loai, @Now, @Tag, 0
FROM @LeDefs l
WHERE NOT EXISTS (SELECT 1 FROM dbo.NgayLe x WHERE x.Ngay = l.Ngay AND x.DaXoa = 0);

/*----------------------------------------------------------------------------
  7. MauXoayVong, MauXoayVongChiTiet, Kip, DinhBien
----------------------------------------------------------------------------*/
IF NOT EXISTS (SELECT 1 FROM dbo.MauXoayVong WHERE Ma = N'TD-MXV-3CA' AND DaXoa = 0)
    INSERT INTO dbo.MauXoayVong (Ma, Ten, BoPhanId, SoNgayChuKy, MoTa, NgayTao, NguoiTao, DaXoa)
    VALUES (N'TD-MXV-3CA', N'Xoay 3 ca 4 kíp (8 ngày)', @BpFO, 8, @Note, @Now, @Tag, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.MauXoayVong WHERE Ma = N'TD-MXV-BEP' AND DaXoa = 0)
    INSERT INTO dbo.MauXoayVong (Ma, Ten, BoPhanId, SoNgayChuKy, MoTa, NgayTao, NguoiTao, DaXoa)
    VALUES (N'TD-MXV-BEP', N'Bếp xoay ca gãy (7 ngày)', @BpBEP, 7, @Note, @Now, @Tag, 0);

DECLARE @Mxv3 INT = (SELECT Id FROM dbo.MauXoayVong WHERE Ma = N'TD-MXV-3CA' AND DaXoa = 0);
DECLARE @MxvB INT = (SELECT Id FROM dbo.MauXoayVong WHERE Ma = N'TD-MXV-BEP' AND DaXoa = 0);
DECLARE @CaSang INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-SANG' AND DaXoa = 0);
DECLARE @CaChieu INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-CHIEU' AND DaXoa = 0);
DECLARE @CaDem INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-DEM' AND DaXoa = 0);
DECLARE @CaGay INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-GAY' AND DaXoa = 0);
DECLARE @CaBSang INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-BSANG' AND DaXoa = 0);
DECLARE @CaBToi INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'TD-BTOI' AND DaXoa = 0);
DECLARE @CaOff INT = (SELECT Id FROM dbo.Ca WHERE Ma = N'OFF' AND DaXoa = 0);

DECLARE @MxvCt TABLE (MxvId INT, NgayThu INT, CaId INT);
INSERT INTO @MxvCt VALUES
    (@Mxv3, 1, @CaSang), (@Mxv3, 2, @CaSang), (@Mxv3, 3, @CaChieu), (@Mxv3, 4, @CaChieu),
    (@Mxv3, 5, @CaDem),  (@Mxv3, 6, @CaDem),  (@Mxv3, 7, @CaOff),   (@Mxv3, 8, @CaOff),
    (@MxvB, 1, @CaBSang),(@MxvB, 2, @CaBSang),(@MxvB, 3, @CaGay),   (@MxvB, 4, @CaGay),
    (@MxvB, 5, @CaBToi), (@MxvB, 6, @CaBToi), (@MxvB, 7, @CaOff);

INSERT INTO dbo.MauXoayVongChiTiet (MauXoayVongId, NgayThu, CaId, NgayTao, NguoiTao, DaXoa)
SELECT m.MxvId, m.NgayThu, m.CaId, @Now, @Tag, 0
FROM @MxvCt m
WHERE NOT EXISTS (SELECT 1 FROM dbo.MauXoayVongChiTiet x WHERE x.MauXoayVongId = m.MxvId AND x.NgayThu = m.NgayThu AND x.DaXoa = 0);

DECLARE @KipDefs TABLE (Ma NVARCHAR(50), Ten NVARCHAR(100), BoPhanId INT, MxvId INT, NgayBD DATE);
INSERT INTO @KipDefs VALUES
    (N'TD-KIP-A', N'Kíp A - Tiền sảnh', @BpFO,  @Mxv3, '2026-11-01'),
    (N'TD-KIP-B', N'Kíp B - Tiền sảnh', @BpFO,  @Mxv3, '2026-11-03'),
    (N'TD-KIP-C', N'Kíp C - Tiền sảnh', @BpFO,  @Mxv3, '2026-11-05'),
    (N'TD-KIP-D', N'Kíp D - Tiền sảnh', @BpFO,  @Mxv3, '2026-11-07'),
    (N'TD-BEP-1', N'Kíp 1 - Bếp',       @BpBEP, @MxvB, '2026-11-01'),
    (N'TD-BEP-2', N'Kíp 2 - Bếp',       @BpBEP, @MxvB, '2026-11-04');

INSERT INTO dbo.Kip (Ma, Ten, BoPhanId, MauXoayVongId, NgayBatDauChuKy, NgayTao, NguoiTao, DaXoa)
SELECT k.Ma, k.Ten, k.BoPhanId, k.MxvId, k.NgayBD, @Now, @Tag, 0
FROM @KipDefs k
WHERE NOT EXISTS (SELECT 1 FROM dbo.Kip x WHERE x.BoPhanId = k.BoPhanId AND x.Ma = k.Ma AND x.DaXoa = 0);

DECLARE @DinhBienDefs TABLE (BoPhanMa NVARCHAR(50), CaId INT, LoaiNgay INT, SoNguoi INT);
INSERT INTO @DinhBienDefs VALUES
    (N'FO', @CaSang, 1, 2), (N'FO', @CaSang, 2, 2), (N'FO', @CaSang, 3, 2),
    (N'FO', @CaChieu,1, 2), (N'FO', @CaChieu,2, 2), (N'FO', @CaChieu,3, 2),
    (N'FO', @CaDem,  1, 1), (N'FO', @CaDem,  2, 1), (N'FO', @CaDem,  3, 1),
    (N'BEP',@CaBSang,1, 2), (N'BEP',@CaBSang,2, 2), (N'BEP',@CaBSang,3, 2),
    (N'BEP',@CaGay,  1, 1), (N'BEP',@CaGay,  2, 2), (N'BEP',@CaGay,  3, 2),
    (N'BEP',@CaBToi, 1, 1), (N'BEP',@CaBToi, 2, 2), (N'BEP',@CaBToi, 3, 2);

INSERT INTO dbo.DinhBien (BoPhanId, CaId, LoaiNgay, SoNguoiToiThieu, NgayTao, NguoiTao, DaXoa)
SELECT bp.Id, d.CaId, d.LoaiNgay, d.SoNguoi, @Now, @Tag, 0
FROM @DinhBienDefs d
JOIN dbo.BoPhan bp ON bp.Ma = d.BoPhanMa AND bp.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.DinhBien x WHERE x.BoPhanId = bp.Id AND x.CaId = d.CaId AND x.LoaiNgay = d.LoaiNgay AND x.DaXoa = 0);

/*----------------------------------------------------------------------------
  8. KhoanLuong (danh mục khoản thu nhập / khấu trừ dùng chung)
     Loai: 1=ThuNhap, 2=KhauTru | CachTinh: 1=CoDinh, 2=TheoCong, 3=NhapTay, 4=CongThuc
----------------------------------------------------------------------------*/
DECLARE @KlDefs TABLE (Ma NVARCHAR(50), Ten NVARCHAR(200), Loai INT, ChiuThue BIT, TinhBH BIT, CachTinh INT, CongThuc NVARCHAR(200) NULL, ThuTu INT, LaHeThong BIT);
INSERT INTO @KlDefs VALUES
    (N'LUONG_CB',       N'Lương cơ bản theo công',      1, 1, 1, 2, NULL, 10, 1),
    (N'LUONG_HQ',       N'Lương hiệu quả công việc',    1, 1, 0, 2, NULL, 20, 1),
    (N'PC_AN_CA',       N'Phụ cấp ăn ca',               1, 0, 0, 2, NULL, 30, 1),
    (N'PC_XANG_XE',     N'Phụ cấp xăng xe',             1, 1, 0, 1, NULL, 31, 0),
    (N'PC_DIEN_THOAI',  N'Phụ cấp điện thoại',          1, 1, 0, 1, NULL, 32, 0),
    (N'PC_TRACH_NHIEM', N'Phụ cấp trách nhiệm',         1, 1, 1, 1, NULL, 33, 0),
    (N'PC_DOC_HAI',     N'Phụ cấp độc hại',             1, 1, 1, 1, NULL, 34, 0),
    (N'PC_NGOAI_NGU',   N'Phụ cấp ngoại ngữ',           1, 1, 0, 1, NULL, 35, 0),
    (N'PC_CA_DEM',      N'Phụ cấp làm đêm (30%)',       1, 0, 0, 4, N'GioDem * DonGiaGio * 0.3', 40, 1),
    (N'OT_150',         N'Làm thêm ngày thường (150%)', 1, 0, 0, 4, N'GioOT150 * DonGiaGio * 1.5', 50, 1),
    (N'OT_200',         N'Làm thêm nghỉ tuần (200%)',   1, 0, 0, 4, N'GioOT200 * DonGiaGio * 2.0', 51, 1),
    (N'OT_300',         N'Làm thêm ngày lễ (300%)',     1, 0, 0, 4, N'GioOT300 * DonGiaGio * 3.0', 52, 1),
    (N'OT_DEM',         N'Phụ trội làm thêm ban đêm',   1, 0, 0, 4, N'GioOTDem * DonGiaGio * 0.5', 53, 1),
    (N'SERVICE_CHARGE', N'Phí phục vụ (Service Charge)',1, 1, 0, 3, NULL, 60, 1),
    (N'THUONG',         N'Thưởng hiệu suất / lễ',       1, 1, 0, 3, NULL, 70, 0),
    (N'QUY_DOI_PHEP',   N'Thanh toán phép / nghỉ bù',   1, 1, 0, 3, NULL, 75, 1),
    (N'BH_NLD',         N'Khấu trừ BHXH/BHYT/BHTN NLĐ', 2, 0, 0, 4, N'Min(LuongBH, 50600000)*0.095 + Min(LuongBH, 106200000)*0.01', 100, 1),
    (N'DOAN_PHI',       N'Đoàn phí công đoàn (0.5%)',   2, 0, 0, 4, N'Min(LuongBH*0.005, 253000)', 105, 1),
    (N'THUE_TNCN',      N'Thuế TNCN khấu trừ',          2, 0, 0, 4, N'BieuThueLuyTien5Bac2026', 110, 1),
    (N'TAM_UNG',        N'Tạm ứng lương',               2, 0, 0, 3, NULL, 120, 0),
    (N'PHAT_KY_LUAT',   N'Khấu trừ phạt / vi phạm',     2, 0, 0, 3, NULL, 125, 0);

INSERT INTO dbo.KhoanLuong
    (Ma, Ten, Loai, ChiuThue, TinhBaoHiem, CachTinh, CongThuc, ThuTuHienThi, LaHeThong, DangHoatDong, NgayTao, NguoiTao, DaXoa)
SELECT k.Ma, k.Ten, k.Loai, k.ChiuThue, k.TinhBH, k.CachTinh, k.CongThuc, k.ThuTu, k.LaHeThong, 1, @Now, @Tag, 0
FROM @KlDefs k
WHERE NOT EXISTS (SELECT 1 FROM dbo.KhoanLuong x WHERE x.Ma = k.Ma AND x.DaXoa = 0);

/*----------------------------------------------------------------------------
  9. BieuThueTNCN (Biểu thuế lũy tiến 5 bậc hiệu lực 2026-01-01 theo luật thuế TNCN 2026)
     ThueSuat lưu dạng % (5.00 = 5%)
----------------------------------------------------------------------------*/
DECLARE @BtDefs TABLE (Bac INT, Tu DECIMAL(18,2), Den DECIMAL(18,2) NULL, Suat DECIMAL(18,2));
INSERT INTO @BtDefs VALUES
    (1, 0,          10000000, 5.00),
    (2, 10000000,   30000000, 10.00),
    (3, 30000000,   50000000, 20.00),
    (4, 50000000,   80000000, 30.00),
    (5, 80000000,   NULL,     35.00);

INSERT INTO dbo.BieuThueTNCN (NgayHieuLuc, Bac, ThuNhapTu, ThuNhapDen, ThueSuat, NgayTao, NguoiTao, DaXoa)
SELECT '2026-01-01', b.Bac, b.Tu, b.Den, b.Suat, @Now, @Tag, 0
FROM @BtDefs b
WHERE NOT EXISTS (SELECT 1 FROM dbo.BieuThueTNCN x WHERE x.NgayHieuLuc = '2026-01-01' AND x.Bac = b.Bac AND x.DaXoa = 0);

/*----------------------------------------------------------------------------
  10. 45 Nhân viên giả lập (TD001–TD045) phân bố khách sạn vừa và nhỏ
      9 khối cấp 1 mỗi khối có 1 Trưởng bộ phận (FO, HK, FB, BEP, KT, AN, SM, HCNS, KTOAN)
      Tổng: FO=7, HK=8, FB=8, BEP=7, KT=3, AN=3, SM=3, HCNS=3, KTOAN=3 => 45 NV
----------------------------------------------------------------------------*/
CREATE TABLE #NvPlan (
    Ma NVARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100),
    TenKhongDau NVARCHAR(100),
    GioiTinh INT,          -- 1=Nam, 2=Nu
    NgaySinh DATE,
    BpMa NVARCHAR(20),
    CdMa NVARCHAR(20),
    CapBacBac INT,
    QuanLyMa NVARCHAR(20) NULL,
    KipMa NVARCHAR(20) NULL,
    NgayVaoLam DATE,
    LoaiHinh INT,          -- 1=ToanThoiGian, 2=BanThoiGian, 3=ThoiVu
    Nhom INT,              -- 1=BO, 2=XoayCa
    TrangThai INT,         -- 1=ThuViec, 2=ChinhThuc, 3=TamNghi, 4=DaNghiViec
    NgayNghi DATE NULL,
    LyDoNghiId INT NULL,
    LaDoanVien BIT,
    CuTru INT,             -- 1=CuTru, 2=KhongCuTru
    TrangThaiBH INT,       -- 1=ChuaThamGia, 2=DangDong, 3=TamDung, 4=DaBaoGiam
    QuocTichId INT,
    HocVanId INT,
    NganHangId INT,
    TinhId INT,
    PhepRieng TINYINT NULL,
    LaTbp BIT,
    TaiKhoan NVARCHAR(50) NULL
);

INSERT INTO #NvPlan VALUES
-- FO (7): 1 TBP + 6 NV
('TD001', N'Nguyễn Minh Khôi',     N'nguyen minh khoi',     1, '1986-04-12', 'FO',     'LT-TC',     5, 'TD040', NULL,       '2019-03-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6001, 1,  NULL, 1, NULL),
('TD002', N'Trần Thị Bảo Ngọc',    N'tran thi bao ngoc',    2, '1991-08-20', 'FO-LT',  'LT-TC',     3, 'TD001', 'TD-KIP-A', '2020-06-15', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6001, 13, NULL, 0, NULL),
('TD003', N'Phạm Thị Lễ Tân',      N'pham thi le tan',      2, '1997-02-14', 'FO-LT',  'LT-NV',     1, 'TD001', 'TD-KIP-B', '2026-01-12', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4005, 6002, 1,  NULL, 0, 'nv.demo'),
('TD004', N'Ngô Thị Nhân Viên Mới',N'ngo thi nhan vien moi',2, '2001-05-08', 'FO-LT',  'LT-NV',     1, 'TD001', 'TD-KIP-C', '2026-12-10', 1, 2, 1, NULL,         NULL, 0, 1, 1, 3001, 4005, 6001, 11, NULL, 0, 'moi.demo'),
('TD005', N'Lê Hoàng Phúc',        N'le hoang phuc',        1, '1994-11-03', 'FO-CON', 'CON-CC',    2, 'TD001', 'TD-KIP-D', '2024-01-15', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6003, 10, NULL, 0, NULL),
('TD006', N'Đỗ Văn Tùng',          N'do van tung',          1, '1999-07-19', 'FO-CON', 'CON-HL',    1, 'TD001', 'TD-KIP-A', '2025-05-02', 1, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4002, 6001, 16, NULL, 0, NULL),
('TD007', N'Bùi Thị Mai Anh',      N'bui thi mai anh',      2, '2002-09-25', 'FO-TD',  'TD-NV',     1, 'TD001', 'TD-KIP-B', '2026-11-02', 3, 2, 2, NULL,         NULL, 0, 1, 1, 3001, 4004, 6005, 1,  NULL, 0, NULL),
-- HK (8): 1 TBP + 7 NV
('TD008', N'Vũ Thị Thanh Hương',   N'vu thi thanh huong',   2, '1985-10-10', 'HK',     'HK-GS',     5, 'TD040', NULL,       '2018-09-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4005, 6002, 13, NULL, 1, NULL),
('TD009', N'Hoàng Thị Lan',        N'hoang thi lan',        2, '1989-03-22', 'HK-BP',  'HK-GS',     3, 'TD008', NULL,       '2021-04-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6001, 17, NULL, 0, NULL),
('TD010', N'Đặng Thị Hồng Nhung',  N'dang thi hong nhung',  2, '1993-12-11', 'HK-BP',  'HK-NVB',    1, 'TD008', NULL,       '2022-07-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4002, 6002, 16, NULL, 0, NULL),
('TD011', N'Nguyễn Thị Thu Trang', N'nguyen thi thu trang', 2, '1995-06-30', 'HK-BP',  'HK-NVB',    1, 'TD008', NULL,       '2023-03-15', 1, 2, 3, NULL,         NULL, 1, 1, 3, 3001, 4002, 6001, 1,  NULL, 0, NULL), -- TamNghi thai sản
('TD012', N'Phan Thị Kim Oanh',    N'phan thi kim oanh',    2, '1996-01-17', 'HK-BP',  'HK-NVB',    1, 'TD008', NULL,       '2024-02-01', 1, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4002, 6003, 17, NULL, 0, NULL), -- Nghỉ KL 14 ngày
('TD013', N'Lý Văn Sơn',           N'ly van son',           1, '1992-05-05', 'HK-BP',  'HK-NVB',    1, 'TD008', NULL,       '2023-08-01', 1, 2, 4, '2026-11-25', 7004, 0, 1, 4, 3001, 4002, 6001, 11, NULL, 0, NULL), -- Đã nghỉ việc
('TD014', N'Trịnh Thị Thảo',       N'trinh thi thao',       2, '1990-08-08', 'HK-GL',  'HK-GL',     2, 'TD008', NULL,       '2022-01-10', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4002, 6002, 1,  14,   0, NULL), -- Độc hại
('TD015', N'Cao Văn Hải',          N'cao van hai',          1, '1998-02-28', 'HK-KVC', 'HK-VS',     1, 'TD008', NULL,       '2025-02-01', 1, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4002, 6001, 16, NULL, 0, NULL), -- Lương sàn vùng I
-- FB (8): 1 TBP + 7 NV
('TD016', N'Lê Văn Trưởng Ca',     N'le van truong ca',     1, '1987-07-07', 'FB',     'FB-TC',     5, 'TD040', NULL,       '2019-11-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6001, 1,  NULL, 1, 'tbp.demo'),
('TD017', N'Đinh Quang Dũng',      N'dinh quang dung',      1, '1992-03-14', 'FB-NH',  'FB-TC',     3, 'TD016', NULL,       '2021-01-15', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4005, 6003, 21, NULL, 0, NULL), -- OT xuyên năm
('TD018', N'Nguyễn Văn Nhà Hàng',  N'nguyen van nha hang',  1, '1998-11-22', 'FB-NH',  'FB-PV',     1, 'TD016', NULL,       '2024-06-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6001, 1,  NULL, 0, 'nvfb.demo'),
('TD019', N'Võ Thị Phương Linh',   N'vo thi phuong linh',   2, '2000-04-02', 'FB-NH',  'FB-PV',     1, 'TD016', NULL,       '2025-03-01', 1, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4004, 6005, 20, NULL, 0, NULL),
('TD020', N'Tạ Quốc Bảo',          N'ta quoc bao',          1, '1995-09-12', 'FB-BAR', 'FB-BAR',    2, 'TD016', NULL,       '2023-05-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6001, 28, NULL, 0, NULL), -- OT sát trần 80%
('TD021', N'Mai Thị Yến Nhi',      N'mai thi yen nhi',      2, '1997-10-29', 'FB-RS',  'FB-RS',     1, 'TD016', NULL,       '2024-08-15', 1, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4004, 6002, 24, NULL, 0, NULL), -- 2 phụ lục
('TD022', N'Phùng Văn Đạt',        N'phung van dat',        1, '2003-01-20', 'FB-TIEC','FB-TIEC',   1, 'TD016', NULL,       '2026-11-05', 3, 2, 2, NULL,         NULL, 0, 1, 1, 3001, 4002, 6001, 1,  NULL, 0, NULL), -- Thời vụ 10% TNCN
('TD023', N'Châu Minh Quân',       N'chau minh quan',       1, '2001-06-18', 'FB-NH',  'FB-PV',     1, 'TD016', NULL,       '2026-12-15', 1, 2, 1, NULL,         NULL, 0, 1, 1, 3001, 4005, 6001, 28, NULL, 0, NULL), -- Từ tuyển dụng
-- BEP (7): 1 TBP + 6 NV (SVC = 0)
('TD024', N'Nguyễn Văn Bếp Trưởng',N'nguyen van bep truong',1, '1982-02-10', 'BEP',     'BEP-EXE',  5, 'TD040', NULL,       '2018-01-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6001, 1,  NULL, 1, NULL),
('TD025', N'Lâm Quốc Thịnh',       N'lam quoc thinh',       1, '1989-12-01', 'BEP-NONG','BEP-SOUS', 4, 'TD024', 'TD-BEP-1', '2020-09-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4005, 6002, 21, NULL, 0, NULL), -- Ca gãy
('TD026', N'Trương Văn Hòa',       N'truong van hoa',       1, '1993-07-23', 'BEP-NONG','BEP-CDP',  3, 'TD024', 'TD-BEP-2', '2022-04-10', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6001, 16, NULL, 0, NULL), -- ATTP hết hạn
('TD027', N'Kiều Văn Nam',         N'kieu van nam',         1, '1996-05-15', 'BEP-NONG','BEP-COM',  1, 'TD024', 'TD-BEP-1', '2024-01-01', 1, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4004, 6003, 17, NULL, 0, NULL), -- XĐTH lần 2 sắp hết
('TD028', N'Hồ Thị Ngọc Ánh',      N'ho thi ngoc anh',      2, '1994-10-04', 'BEP-LANH','BEP-DEMI', 2, 'TD024', 'TD-BEP-2', '2023-02-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6001, 20, NULL, 0, NULL),
('TD029', N'Dương Thị Bích Trâm',  N'duong thi bich tram',  2, '1997-08-19', 'BEP-BANH','BEP-DEMI', 2, 'TD024', 'TD-BEP-1', '2024-05-01', 1, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4004, 6005, 1,  NULL, 0, NULL), -- Thiếu log
('TD030', N'Quách Văn Lộc',        N'quach van loc',        1, '1999-11-30', 'BEP-STW', 'BEP-STW',  1, 'TD024', 'TD-BEP-2', '2025-04-01', 2, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4002, 6001, 33, NULL, 0, NULL), -- Lương theo giờ
-- KT (3): 1 TBP + 2 NV (SVC = 0)
('TD031', N'Bạch Minh Đức',        N'bach minh duc',        1, '1984-06-21', 'KT',      'KT-TC',    5, 'TD040', NULL,       '2019-06-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6002, 13, NULL, 1, NULL),
('TD032', N'Chu Văn Thắng',        N'chu van thang',        1, '1990-01-09', 'KT',      'KT-TC',    3, 'TD031', NULL,       '2022-02-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6001, 11, NULL, 0, NULL),
('TD033', N'Nghiêm Văn Long',      N'nghiem van long',      1, '1996-09-14', 'KT',      'KT-KTV',   1, 'TD031', NULL,       '2024-09-01', 1, 2, 2, NULL,         NULL, 0, 1, 2, 3001, 4004, 6003, 1,  NULL, 0, NULL), -- PCCC sắp hết
-- AN (3): 1 TBP + 2 NV (SVC = 1)
('TD034', N'Vương Đình Hùng',      N'vuong dinh hung',      1, '1981-03-03', 'AN',      'AN-TC',    5, 'TD040', NULL,       '2018-05-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6002, 10, NULL, 1, NULL),
('TD035', N'Tô Văn Mạnh',          N'to van manh',          1, '1991-07-17', 'AN',      'AN-TC',    3, 'TD034', NULL,       '2021-10-01', 1, 2, 2, NULL,         NULL, 1, 1, 2, 3001, 4004, 6001, 16, NULL, 0, NULL),
('TD036', N'Lưu Văn Kiên',         N'luu van kien',         1, '1995-04-26', 'AN',      'AN-NV',    1, 'TD034', NULL,       '2023-11-01', 1, 2, 4, '2026-11-30', 7003, 0, 1, 4, 3001, 4002, 6001, 17, NULL, 0, NULL), -- Nghỉ việc 30/11
-- SM (3): 1 TBP + 2 NV (BO, SVC = 0)
('TD037', N'Đào Thị Minh Châu',    N'dao thi minh chau',    2, '1988-09-09', 'SM',      'SM-NV',    5, 'TD040', NULL,       '2020-02-01', 1, 1, 2, NULL,         NULL, 1, 1, 2, 3001, 4007, 6005, 1,  NULL, 1, NULL),
('TD038', N'Hà Ngọc Tú',           N'ha ngoc tu',           2, '1994-05-11', 'SM',      'SM-NV',    2, 'TD037', NULL,       '2023-01-15', 1, 1, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6001, 21, NULL, 0, NULL),
('TD039', N'Lucas Moreau Demo',    N'lucas moreau demo',    1, '1992-10-15', 'SM',      'SM-NV',    3, 'TD037', NULL,       '2026-09-01', 1, 1, 2, NULL,         NULL, 0, 2, 1, 3004, 4006, 6005, 28, NULL, 0, NULL), -- Không cư trú 20%
-- HCNS (3): 1 TBP (GM) + 2 NV (BO, SVC = 0)
('TD040', N'Đặng Văn Tổng Quản Lý',N'dang van tong quan ly',1, '1978-01-15', 'HCNS',    'HCNS-CV',  6, NULL,    NULL,       '2017-01-01', 1, 1, 2, NULL,         NULL, 1, 1, 2, 3001, 4007, 6001, 1,  NULL, 1, 'gm.demo'),
('TD041', N'Trần Thị Nhân Sự',     N'tran thi nhan su',     2, '1990-06-28', 'HCNS',    'HCNS-CV',  3, 'TD040', NULL,       '2021-03-01', 1, 1, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6001, 1,  NULL, 0, 'hr.demo'),
('TD042', N'Nguyễn Phương Thảo',   N'nguyen phuong thao',   2, '1998-03-07', 'HCNS',    'HCNS-CV',  1, 'TD040', NULL,       '2026-07-01', 1, 1, 2, NULL,         NULL, 0, 1, 2, 3001, 4006, 6002, 26, NULL, 0, NULL), -- Vào giữa năm
-- KTOAN (3): 1 TBP + 2 NV (BO, SVC = 0)
('TD043', N'Võ Thị Kế Toán',       N'vo thi ke toan',       2, '1986-11-18', 'KTOAN',   'KTOAN-KTV',5, 'TD040', NULL,       '2019-08-01', 1, 1, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6002, 28, NULL, 1, 'kt.demo'),
('TD044', N'Lê Thu Hà',            N'le thu ha',            2, '1995-02-24', 'KTOAN',   'KTOAN-KTV',2, 'TD043', NULL,       '2022-10-01', 1, 1, 2, NULL,         NULL, 1, 1, 2, 3001, 4006, 6001, 1,  NULL, 0, NULL),
('TD045', N'Phạm Quốc Việt',       N'pham quoc viet',       1, '2000-12-12', 'KTOAN',   'KTOAN-KTV',1, 'TD043', NULL,       '2026-12-20', 1, 1, 1, NULL,         NULL, 0, 1, 1, 3001, 4006, 6001, 13, NULL, 0, NULL); -- Mới chờ duyệt HĐ

INSERT INTO dbo.NhanVien (
    MaNhanVien, HoTen, TenKhongDau, GioiTinh, NgaySinh,
    SoCCCD, NgayCapCCCD, NoiCapCCCD, MaSoThue, MaSoBHXH,
    SoDienThoai, Email, DiaChiThuongTru, DiaChiTamTru,
    LienHeKhanCapTen, LienHeKhanCapSdt,
    NganHangId, ChiNhanhNganHang, SoTaiKhoan, ChuTaiKhoan,
    BoPhanId, ChucDanhId, CapBacId, QuanLyTrucTiepId, KipId,
    NgayVaoLam, LoaiHinhLamViec, NhomLaoDong, TrangThai, NgayNghiViec, LyDoNghiViecId, GhiChuNghiViec,
    DanTocId, TonGiaoId, QuocTichId, TrinhDoHocVanId, TinhTrangHonNhan, NoiSinhTinhThanhId, QueQuanTinhThanhId, QueQuan,
    LaDoanVienCongDoan, NgayThamGiaBHXH, NoiKCBMa, NoiKCBTen, TinhTrangCuTru, TrangThaiBaoHiem, SoNgayPhepNamRieng,
    NgayTao, NguoiTao, DaXoa
)
SELECT
    p.Ma, p.HoTen, p.TenKhongDau, p.GioiTinh, p.NgaySinh,
    N'001099000' + RIGHT(p.Ma, 3),
    '2022-06-01', N'Cục Cảnh sát QLHC về TTXH',
    N'8800000' + RIGHT(p.Ma, 3),
    CASE WHEN p.TrangThaiBH IN (2, 3, 4) THEN N'0126000' + RIGHT(p.Ma, 3) ELSE NULL END,
    N'0900000' + RIGHT(p.Ma, 3),
    LOWER(p.Ma) + N'@testdata.invalid',
    N'Số ' + RIGHT(p.Ma, 3) + N' Đường Mẫu, Hà Nội',
    N'Số ' + RIGHT(p.Ma, 3) + N' Đường Mẫu, Hà Nội',
    N'Người thân ' + p.Ma, N'0900111' + RIGHT(p.Ma, 3),
    p.NganHangId, N'CN Hoàn Kiếm (DEMO)', N'190000000' + RIGHT(p.Ma, 3), UPPER(p.TenKhongDau),
    bp.Id, cd.Id, cb.Id, NULL, k.Id,
    p.NgayVaoLam, p.LoaiHinh, p.Nhom, p.TrangThai, p.NgayNghi, p.LyDoNghiId,
    CASE WHEN p.TrangThai = 4 THEN @Note + N' – nghỉ việc' ELSE NULL END,
    1001, 2001, p.QuocTichId, p.HocVanId,
    CASE WHEN CAST(RIGHT(p.Ma, 3) AS INT) % 2 = 0 THEN 2 ELSE 1 END,
    p.TinhId, p.TinhId, N'Quê quán giả lập',
    p.LaDoanVien,
    CASE WHEN p.TrangThaiBH IN (2, 3, 4) THEN p.NgayVaoLam ELSE NULL END,
    CASE WHEN p.TrangThaiBH IN (2, 3, 4) THEN N'01001' ELSE NULL END,
    CASE WHEN p.TrangThaiBH IN (2, 3, 4) THEN N'BV Đa khoa Mẫu Hà Nội' ELSE NULL END,
    p.CuTru, p.TrangThaiBH, p.PhepRieng,
    @Now, @Tag, 0
FROM #NvPlan p
JOIN dbo.BoPhan bp ON bp.Ma = p.BpMa AND bp.DaXoa = 0
JOIN dbo.ChucDanh cd ON cd.Ma = p.CdMa AND cd.DaXoa = 0
JOIN dbo.CapBac cb ON cb.Bac = p.CapBacBac AND cb.DaXoa = 0
LEFT JOIN dbo.Kip k ON k.Ma = p.KipMa AND k.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.NhanVien x WHERE x.MaNhanVien = p.Ma AND x.DaXoa = 0);

-- Cập nhật 2 pha: QuanLyTrucTiepId
UPDATE nv
SET nv.QuanLyTrucTiepId = ql.Id, nv.NgayCapNhat = @Now, nv.NguoiCapNhat = @Tag
FROM dbo.NhanVien nv
JOIN #NvPlan p ON p.Ma = nv.MaNhanVien
JOIN dbo.NhanVien ql ON ql.MaNhanVien = p.QuanLyMa AND ql.DaXoa = 0
WHERE nv.QuanLyTrucTiepId IS NULL AND nv.DaXoa = 0;

-- Cập nhật 2 pha: BoPhan.TruongBoPhanId cho đúng 9 khối cấp 1
UPDATE bp
SET bp.TruongBoPhanId = nv.Id, bp.NgayCapNhat = @Now, bp.NguoiCapNhat = @Tag
FROM dbo.BoPhan bp
JOIN #NvPlan p ON p.BpMa = bp.Ma AND p.LaTbp = 1
JOIN dbo.NhanVien nv ON nv.MaNhanVien = p.Ma AND nv.DaXoa = 0
WHERE bp.TruongBoPhanId IS NULL AND bp.DaXoa = 0;

-- Liên kết tài khoản demo cố định (chỉ khi đang NULL)
UPDATE u
SET u.NhanVienId = nv.Id
FROM dbo.NguoiDung u
JOIN #NvPlan p ON p.TaiKhoan = u.UserName
JOIN dbo.NhanVien nv ON nv.MaNhanVien = p.Ma AND nv.DaXoa = 0
WHERE u.NhanVienId IS NULL
  AND NOT EXISTS (SELECT 1 FROM dbo.NguoiDung u2 WHERE u2.NhanVienId = nv.Id);

/*----------------------------------------------------------------------------
  11. NguoiPhuThuoc (22 bản ghi – đủ 4 trạng thái TrangThaiDangKy 1..4)
      QuanHeId: 5001=CON, 5002=VO, 5003=CHONG, 5004=CHA, 5005=ME
----------------------------------------------------------------------------*/
DECLARE @NptDefs TABLE (MaNv NVARCHAR(20), HoTen NVARCHAR(100), NgaySinh DATE, QuanHeId INT, TuNgay DATE, DenNgay DATE NULL, TrangThai INT, NgayDK DATE NULL);
INSERT INTO @NptDefs VALUES
    ('TD001', N'Nguyễn Gia Huy (Con)',    '2016-05-10', 5001, '2020-01-01', NULL,         3, '2020-01-15'),
    ('TD001', N'Nguyễn Gia Hân (Con)',    '2019-09-20', 5001, '2020-01-01', NULL,         3, '2020-01-15'),
    ('TD002', N'Trần Bảo Lâm (Con)',      '2018-03-14', 5001, '2021-01-01', NULL,         3, '2021-01-10'),
    ('TD008', N'Vũ Minh Anh (Con)',       '2015-11-02', 5001, '2019-01-01', NULL,         3, '2019-01-20'),
    ('TD008', N'Vũ Văn Cử (Cha)',         '1955-04-01', 5004, '2021-01-01', '2026-06-30', 4, '2021-02-01'), -- Ngừng giảm trừ giữa năm
    ('TD009', N'Hoàng Minh Khang (Con)',  '2017-07-07', 5001, '2022-01-01', NULL,         3, '2022-01-12'),
    ('TD010', N'Đặng Thị Mai (Mẹ)',       '1959-02-02', 5005, '2023-01-01', NULL,         3, '2023-01-15'),
    ('TD011', N'Nguyễn Bé Mới (Con)',     '2026-10-15', 5001, '2026-11-01', NULL,         2, '2026-11-05'), -- Đã gửi đăng ký
    ('TD016', N'Lê Minh Tuấn (Con)',      '2016-08-08', 5001, '2020-01-01', NULL,         3, '2020-02-01'),
    ('TD017', N'Đinh Ngọc Diệp (Con)',    '2020-12-12', 5001, '2022-01-01', NULL,         3, '2022-01-10'),
    ('TD024', N'Nguyễn Văn Đức (Con)',    '2012-03-03', 5001, '2019-01-01', NULL,         3, '2019-01-10'),
    ('TD024', N'Nguyễn Thị Hoa (Vợ)',     '1985-06-06', 5002, '2019-01-01', NULL,         3, '2019-01-10'),
    ('TD025', N'Lâm Bảo Trâm (Con)',      '2019-01-25', 5001, '2021-01-01', NULL,         3, '2021-01-15'),
    ('TD031', N'Bạch Gia Khánh (Con)',    '2014-10-10', 5001, '2020-01-01', NULL,         3, '2020-01-15'),
    ('TD034', N'Vương Thị Lan (Vợ)',      '1984-07-07', 5002, '2019-01-01', NULL,         3, '2019-01-20'),
    ('TD037', N'Đào Minh Quân (Con)',     '2017-04-04', 5001, '2021-01-01', NULL,         3, '2021-01-10'),
    ('TD037', N'Đào Minh Thư (Con)',      '2020-08-08', 5001, '2021-01-01', NULL,         3, '2021-01-10'),
    ('TD038', N'Hà Bé Sóc (Con)',         '2026-06-01', 5001, '2026-06-01', NULL,         1, NULL),         -- Chưa đăng ký (giữa năm)
    ('TD040', N'Đặng Minh Khoa (Con)',    '2010-09-09', 5001, '2018-01-01', NULL,         3, '2018-01-10'),
    ('TD041', N'Trần Gia Bảo (Con)',      '2019-11-11', 5001, '2022-01-01', NULL,         3, '2022-01-10'),
    ('TD043', N'Võ Minh Khôi (Con)',      '2015-05-05', 5001, '2020-01-01', NULL,         3, '2020-01-15'),
    ('TD044', N'Lê Thị Tuyết (Mẹ)',       '1960-03-03', 5005, '2023-01-01', NULL,         3, '2023-01-10');

INSERT INTO dbo.NguoiPhuThuoc
    (NhanVienId, HoTen, NgaySinh, MaSoThue, SoCCCD, GiamTruTuNgay, GiamTruDenNgay, QuanHeId, HoSoKeKhaiId, NgayDangKy, TrangThaiDangKy, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, n.HoTen, n.NgaySinh,
       CASE WHEN n.TrangThai IN (3, 4) THEN N'8900' + RIGHT(n.MaNv, 3) + CAST(n.QuanHeId % 10 AS NVARCHAR) + N'01' ELSE NULL END,
       N'001200' + RIGHT(n.MaNv, 3) + CAST(n.QuanHeId % 10 AS NVARCHAR) + N'01',
       n.TuNgay, n.DenNgay, n.QuanHeId, NULL, n.NgayDK, n.TrangThai, @Now, @Tag, 0
FROM @NptDefs n
JOIN dbo.NhanVien nv ON nv.MaNhanVien = n.MaNv AND nv.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.NguoiPhuThuoc x WHERE x.NhanVienId = nv.Id AND x.HoTen = n.HoTen AND x.DaXoa = 0);

/*----------------------------------------------------------------------------
  12. ChungChi (còn hạn, sắp hết hạn ≤ 30 ngày, đã hết hạn)
      Loai: 1=ATTP, 2=KhamSucKhoe, 3=NgoaiNgu, 4=PCCC, 5=NghiepVu, 6=Khac
----------------------------------------------------------------------------*/
INSERT INTO dbo.ChungChi (NhanVienId, Loai, Ten, SoHieu, NoiCap, NgayCap, NgayHetHan, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, c.Loai, c.Ten, N'TD-CC-' + p.Ma + N'-' + CAST(c.Loai AS NVARCHAR), N'Trung tâm Kiểm định Mẫu', c.Cap, c.Het, @Now, @Tag, 0
FROM #NvPlan p
JOIN dbo.NhanVien nv ON nv.MaNhanVien = p.Ma AND nv.DaXoa = 0
CROSS APPLY (
    SELECT 2 AS Loai, N'Giấy khám sức khỏe định kỳ' AS Ten, CAST('2026-01-10' AS DATE) AS Cap,
           CASE WHEN p.Ma = 'TD006' THEN CAST('2027-01-15' AS DATE) ELSE CAST('2027-06-30' AS DATE) END AS Het
    UNION ALL
    SELECT 1, N'Chứng nhận vệ sinh ATTP', '2025-12-01',
           CASE WHEN p.Ma = 'TD026' THEN '2026-12-10' ELSE '2027-12-01' END
    WHERE p.BpMa LIKE 'FB%' OR p.BpMa LIKE 'BEP%'
    UNION ALL
    SELECT 4, N'Chứng chỉ PCCC & CNCH', '2026-01-12',
           CASE WHEN p.Ma = 'TD033' THEN '2027-01-12' ELSE '2028-01-12' END
    WHERE p.BpMa IN ('KT', 'AN')
    UNION ALL
    SELECT 3, N'Chứng chỉ Tiếng Anh giao tiếp KS', '2025-05-01', '2027-05-01'
    WHERE p.BpMa LIKE 'FO%' OR p.BpMa = 'SM'
) c
WHERE NOT EXISTS (SELECT 1 FROM dbo.ChungChi x WHERE x.NhanVienId = nv.Id AND x.Loai = c.Loai AND x.DaXoa = 0);

/*----------------------------------------------------------------------------
  13. TaiLieu (metadata giả lập – không có file vật lý)
      Loai: 1=CV, 2=BangCap, 3=GiayKhamSucKhoe, 4=GiayToTuyThan
----------------------------------------------------------------------------*/
INSERT INTO dbo.TaiLieu (NhanVienId, Loai, TenFile, DuongDan, KieuNoiDung, KichThuoc, MoTa, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, t.Loai,
       p.Ma + N'_' + t.Ten,
       N'/demo-fake/tai-lieu/' + p.Ma + N'/' + t.Ten,
       N'application/pdf', t.Size, @Note, @Now, @Tag, 0
FROM #NvPlan p
JOIN dbo.NhanVien nv ON nv.MaNhanVien = p.Ma AND nv.DaXoa = 0
CROSS APPLY (VALUES (4, N'CCCD.pdf', 142000), (2, N'BangCap.pdf', 265000)) t(Loai, Ten, Size)
WHERE CAST(RIGHT(p.Ma, 3) AS INT) <= 15
  AND NOT EXISTS (SELECT 1 FROM dbo.TaiLieu x WHERE x.NhanVienId = nv.Id AND x.Loai = t.Loai AND x.DaXoa = 0);

/*----------------------------------------------------------------------------
  14. KyLuong (3 mốc thời gian: 11/2026 DaKhoa, 12/2026 Mo, 01/2027 Mo)
      (Tạo ở cuối 01_master vì cả Operation & Finance đều tham chiếu KyLuongId)
----------------------------------------------------------------------------*/
IF NOT EXISTS (SELECT 1 FROM dbo.KyLuong WHERE Nam = 2026 AND Thang = 11 AND DaXoa = 0)
    INSERT INTO dbo.KyLuong (Nam, Thang, TuNgay, DenNgay, TrangThai, HanXacNhanCong, ThoiDiemChotCong, QuyServiceCharge, NgayTao, NguoiTao, DaXoa)
    VALUES (2026, 11, '2026-11-01', '2026-11-30', 3, '2026-12-02', '2026-12-02T09:00:00', 120000000.00, @Now, @Tag, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.KyLuong WHERE Nam = 2026 AND Thang = 12 AND DaXoa = 0)
    INSERT INTO dbo.KyLuong (Nam, Thang, TuNgay, DenNgay, TrangThai, HanXacNhanCong, ThoiDiemChotCong, QuyServiceCharge, NgayTao, NguoiTao, DaXoa)
    VALUES (2026, 12, '2026-12-01', '2026-12-31', 1, '2027-01-02', NULL, 135000000.00, @Now, @Tag, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.KyLuong WHERE Nam = 2027 AND Thang = 1 AND DaXoa = 0)
    INSERT INTO dbo.KyLuong (Nam, Thang, TuNgay, DenNgay, TrangThai, HanXacNhanCong, ThoiDiemChotCong, QuyServiceCharge, NgayTao, NguoiTao, DaXoa)
    VALUES (2027, 1, '2027-01-01', '2027-01-31', 1, '2027-02-02', NULL, 0.00, @Now, @Tag, 0);

DROP TABLE #NvPlan;

COMMIT TRANSACTION;
PRINT N'01_master.sql hoàn tất thành công.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE(), @ErrLine INT = ERROR_LINE();
    RAISERROR(N'Lỗi 01_master.sql tại dòng %d: %s', 16, 1, @ErrLine, @ErrMsg);
END CATCH;
GO
