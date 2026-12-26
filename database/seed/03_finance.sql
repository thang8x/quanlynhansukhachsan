/*
==============================================================================
  HOTEL HRMS - SEED DATA: 03_finance.sql (FINANCE MODULE)
  Môi trường : CHỈ HotelHR_Dev (chạy SAU 01_master.sql & 02_operation.sql)
  Tính chất  : Idempotent, KHÔNG DELETE/TRUNCATE
  Quy định   : Áp dụng quy định Việt Nam hiện hành năm 2026:
               - Lương tối thiểu vùng I (NĐ 293/2025): 5.310.000 đ/tháng (trần BHTN 106.200.000)
               - Lương cơ sở / tham chiếu (NĐ 161/2026): 2.530.000 đ/tháng (trần BHXH/BHYT 50.600.000)
               - Tỷ lệ NLĐ: BHXH 8%, BHYT 1.5%, BHTN 1% (tổng 10.5%); Đoàn phí 0.5% (max 253.000)
               - Tỷ lệ DN : Hưu trí 14%, ÔĐ-TS 3%, TNLĐ 0.5%, BHYT 3%, BHTN 1% (21.5%); KPCĐ 2%
               - Giảm trừ TNCN (NQ 110/2025): Bản thân 15.500.000/tháng; NPT 6.200.000/tháng
               - Biểu thuế lũy tiến 5 bậc 2026: 5% / 10% / 20% / 30% / 35%
               - Không cư trú: 20% TNCT; Thời vụ không cam kết 08: 10% TNCT
  Chạy bằng  : sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -d HotelHR_Dev -i 03_finance.sql
==============================================================================
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

DECLARE @CurDb NVARCHAR(128) = DB_NAME();
IF @CurDb <> N'HotelHR_Dev'
BEGIN
    RAISERROR(N'STOP: Script 03_finance.sql chỉ được phép chạy trên HotelHR_Dev (hiện tại: %s).', 16, 1, @CurDb);
    RETURN;
END;

DECLARE @Now DATETIME2 = SYSUTCDATETIME();
DECLARE @Tag NVARCHAR(100) = N'seed-td';
DECLARE @Note NVARCHAR(200) = N'[TESTDATA] Dữ liệu mẫu kiểm thử HRMS';
DECLARE @UsrGM INT = ISNULL((SELECT TOP 1 Id FROM dbo.NguoiDung WHERE UserName = N'gm.demo'), (SELECT TOP 1 Id FROM dbo.NguoiDung WHERE UserName = N'admin'));
DECLARE @Ky11 INT = (SELECT Id FROM dbo.KyLuong WHERE Nam = 2026 AND Thang = 11 AND DaXoa = 0);
DECLARE @Ky12 INT = (SELECT Id FROM dbo.KyLuong WHERE Nam = 2026 AND Thang = 12 AND DaXoa = 0);

IF @Ky11 IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.BangCong WHERE KyLuongId = @Ky11 AND DaXoa = 0)
BEGIN
    RAISERROR(N'Hãy chạy 01_master.sql và 02_operation.sql trước khi chạy 03_finance.sql.', 16, 1);
    RETURN;
END;

-- Hằng số quy định 2026
DECLARE @TranBHXH DECIMAL(18,2) = 50600000.00; -- 20 * 2.530.000
DECLARE @TranBHTN DECIMAL(18,2) = 106200000.00; -- 20 * 5.310.000
DECLARE @TranDoanPhi DECIMAL(18,2) = 253000.00; -- 10% * 2.530.000
DECLARE @GiamTruBanThan DECIMAL(18,2) = 15500000.00;
DECLARE @GiamTruNPT DECIMAL(18,2) = 6200000.00;
DECLARE @QuySVC11 DECIMAL(18,2) = (SELECT QuyServiceCharge FROM dbo.KyLuong WHERE Id = @Ky11);
DECLARE @ThamSoJson NVARCHAR(MAX) = N'{"Nam":2026,"LuongCoSo":2530000,"LTTVungI":5310000,"TranBHXH":50600000,"TranBHTN":106200000,"GiamTruBanThan":15500000,"GiamTruNPT":6200000,"TyLeNLD":10.5,"TyLeDN":21.5,"KPCD":2.0,"DoanPhi":0.5,"BieuThue":"5-bac-2026"}';

BEGIN TRY
BEGIN TRANSACTION;

/*============================================================================
  1. HoSoThueNam (2026) – Ủy quyền QTT & Cam kết 08
============================================================================*/
INSERT INTO dbo.HoSoThueNam (NhanVienId, Nam, UyQuyenQuyetToan, NgayUyQuyen, CamKet08, NgayCamKet, DuongDanTaiLieu, NgayTao, NguoiTao, DaXoa)
SELECT nv.Id, 2026,
       CASE WHEN nv.TrangThai = 2 AND nv.LoaiHinhLamViec = 1 AND nv.TinhTrangCuTru = 1 THEN 1 ELSE 0 END,
       CASE WHEN nv.TrangThai = 2 AND nv.LoaiHinhLamViec = 1 AND nv.TinhTrangCuTru = 1 THEN '2026-12-01' ELSE NULL END,
       CASE WHEN nv.MaNhanVien = 'TD007' THEN 1 ELSE 0 END,
       CASE WHEN nv.MaNhanVien = 'TD007' THEN '2026-11-02' ELSE NULL END,
       CASE WHEN nv.MaNhanVien = 'TD007' THEN N'/demo-fake/thue/TD007_CamKet08.pdf' ELSE NULL END,
       @Now, @Tag, 0
FROM dbo.NhanVien nv
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.DaXoa = 0 AND nv.NgayVaoLam <= '2026-11-30'
  AND NOT EXISTS (SELECT 1 FROM dbo.HoSoThueNam x WHERE x.NhanVienId = nv.Id AND x.Nam = 2026 AND x.DaXoa = 0);

/*============================================================================
  2. BienDongLuong (thưởng, tạm ứng, phạt – kỳ 11/2026 và 12/2026)
============================================================================*/
DECLARE @BdDefs TABLE (Ky INT, MaNv NVARCHAR(20), MaKL NVARCHAR(50), SoTien DECIMAL(18,2), GhiChu NVARCHAR(200));
INSERT INTO @BdDefs VALUES
    (@Ky11, 'TD017', 'THUONG',       2000000.00, N'[TESTDATA] Thưởng VIP theo TD-QD-2026-015'),
    (@Ky11, 'TD019', 'PHAT_KY_LUAT', 300000.00,  N'[TESTDATA] Khấu trừ kỷ luật đi trễ'),
    (@Ky11, 'TD025', 'TAM_UNG',      2000000.00, N'[TESTDATA] Tạm ứng lương giữa tháng'),
    (@Ky11, 'TD037', 'THUONG',       5000000.00, N'[TESTDATA] Thưởng doanh số đặt phòng T11'),
    (@Ky11, 'TD040', 'THUONG',       10000000.00,N'[TESTDATA] Thưởng điều hành T11'),
    (@Ky11, 'TD013', 'QUY_DOI_PHEP', 1500000.00, N'[TESTDATA] Thanh toán phép chưa nghỉ khi nghỉ việc'),
    (@Ky11, 'TD036', 'QUY_DOI_PHEP', 1200000.00, N'[TESTDATA] Thanh toán phép chưa nghỉ khi nghỉ việc'),
    (@Ky12, 'TD001', 'THUONG',       3000000.00, N'[TESTDATA] Thưởng công suất phòng Noel/Tết');

INSERT INTO dbo.BienDongLuong (KyLuongId, NhanVienId, KhoanLuongId, SoTien, Nguon, GhiChu, NgayTao, NguoiTao, DaXoa)
SELECT b.Ky, nv.Id, kl.Id, b.SoTien, 1, b.GhiChu, @Now, @Tag, 0
FROM @BdDefs b
JOIN dbo.NhanVien nv ON nv.MaNhanVien = b.MaNv AND nv.DaXoa = 0
JOIN dbo.KhoanLuong kl ON kl.Ma = b.MaKL AND kl.DaXoa = 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.BienDongLuong x WHERE x.KyLuongId = b.Ky AND x.NhanVienId = nv.Id AND x.KhoanLuongId = kl.Id AND x.DaXoa = 0);

/*============================================================================
  3. Tính lương tháng 11/2026 (BangLuong, BangLuongChiTiet, KhoanLuongDong)
     Dựa trên dữ liệu thật từ BangCong, vw_LuongApDung, CapBac, NguoiPhuThuoc
============================================================================*/
IF NOT EXISTS (SELECT 1 FROM dbo.BangLuong WHERE KyLuongId = @Ky11 AND DaXoa = 0)
BEGIN
    INSERT INTO dbo.BangLuong (KyLuongId, TrangThai, ThoiDiemTinh, NguoiDuyetId, ThoiDiemDuyet, ThoiDiemKhoa, TongThucLinh, NgayTao, NguoiTao, DaXoa)
    VALUES (@Ky11, 4, '2026-12-03T10:00:00', @UsrGM, '2026-12-04T15:00:00', '2026-12-05T09:00:00', 0, @Now, @Tag, 0);
END;

DECLARE @Bl11 INT = (SELECT Id FROM dbo.BangLuong WHERE KyLuongId = @Ky11 AND DaXoa = 0);

-- Tính toán trung gian chính xác từng NV
;WITH LuongHieuLuc AS (
    SELECT v.NhanVienId, v.HopDongId, v.LuongCoBan, v.LuongHieuQua, v.LuongDongBaoHiem, v.ChucDanhId, v.HinhThucTraLuong,
           ROW_NUMBER() OVER (PARTITION BY v.NhanVienId ORDER BY v.TuNgay DESC) AS rn
    FROM dbo.vw_LuongApDung v
    WHERE v.TuNgay <= '2026-11-30'
      AND (v.NgayKetThucHopDong IS NULL OR v.NgayKetThucHopDong >= '2026-11-01')
),
NptAgg AS (
    SELECT NhanVienId, COUNT(*) AS SoNPT
    FROM dbo.NguoiPhuThuoc
    WHERE DaXoa = 0 AND TrangThaiDangKy = 3
      AND GiamTruTuNgay <= '2026-11-30'
      AND (GiamTruDenNgay IS NULL OR GiamTruDenNgay >= '2026-11-01')
    GROUP BY NhanVienId
),
PcAgg AS (
    SELECT hp.HopDongId,
           SUM(CASE WHEN lpc.Ma = 'AN_CA'       THEN ISNULL(hp.SoTien, 0) ELSE 0 END) AS PcAnCa,
           SUM(CASE WHEN lpc.Ma = 'TRACH_NHIEM' THEN ISNULL(hp.SoTien, 0) ELSE 0 END) AS PcTrachNhiem,
           SUM(CASE WHEN lpc.Ma = 'DOC_HAI'     THEN ISNULL(hp.SoTien, 0) ELSE 0 END) AS PcDocHai,
           SUM(CASE WHEN lpc.Ma = 'XANG_XE'     THEN ISNULL(hp.SoTien, 0) ELSE 0 END) AS PcXangXe,
           SUM(CASE WHEN lpc.Ma = 'DIEN_THOAI'  THEN ISNULL(hp.SoTien, 0) ELSE 0 END) AS PcDienThoai
    FROM dbo.HopDongPhuCap hp
    JOIN dbo.LoaiPhuCap lpc ON lpc.Id = hp.LoaiPhuCapId
    WHERE hp.DaXoa = 0 AND hp.NgayHieuLuc <= '2026-11-30'
    GROUP BY hp.HopDongId
),
BdAgg AS (
    SELECT b.NhanVienId,
           SUM(CASE WHEN kl.Ma = 'THUONG'       THEN b.SoTien ELSE 0 END) AS Thuong,
           SUM(CASE WHEN kl.Ma = 'QUY_DOI_PHEP' THEN b.SoTien ELSE 0 END) AS QuyDoiPhep,
           SUM(CASE WHEN kl.Ma = 'TAM_UNG'      THEN b.SoTien ELSE 0 END) AS TamUng,
           SUM(CASE WHEN kl.Ma = 'PHAT_KY_LUAT' THEN b.SoTien ELSE 0 END) AS Phat
    FROM dbo.BienDongLuong b
    JOIN dbo.KhoanLuong kl ON kl.Id = b.KhoanLuongId
    WHERE b.KyLuongId = @Ky11 AND b.DaXoa = 0
    GROUP BY b.NhanVienId
),
BaseCalc AS (
    SELECT
        nv.Id AS NhanVienId, nv.MaNhanVien, nv.BoPhanId, nv.NhomLaoDong, nv.TinhTrangCuTru, nv.LaDoanVienCongDoan, nv.TrangThai AS TrangThaiNV,
        nv.SoTaiKhoan, dmNh.TenVietTat AS NganHang,
        lh.HopDongId, lh.ChucDanhId, lh.HinhThucTraLuong, lh.LuongCoBan, lh.LuongHieuQua, lh.LuongDongBaoHiem,
        bc.CongChuan, bc.CongThucTe, bc.CongPhepNam, bc.GioLamThucTe, bc.GioDem,
        bc.GioOT150, bc.GioOT200, bc.GioOT300, bc.GioOTDem, bc.CongKhongLuong,
        ISNULL(npt.SoNPT, 0) AS SoNPT,
        ISNULL(htn.CamKet08, 0) AS CamKet08,
        CASE WHEN lh.HinhThucTraLuong = 2 THEN ROUND(lh.LuongCoBan * 8, 0) ELSE ROUND(lh.LuongCoBan / bc.CongChuan, 0) END AS DonGiaNgay,
        CASE WHEN lh.HinhThucTraLuong = 2 THEN lh.LuongCoBan ELSE ROUND(lh.LuongCoBan / bc.CongChuan / 8.0, 0) END AS DonGiaGio,
        -- Trọng số SVC: chỉ XoayCa + HuongServiceCharge = 1 + đang làm (không thai sản)
        CASE WHEN nv.NhomLaoDong = 2 AND bp.HuongServiceCharge = 1 AND nv.TrangThai <> 3 AND (bc.CongThucTe + bc.CongPhepNam) > 0
             THEN CAST(cb.HeSoDiemSVC * ((bc.CongThucTe + bc.CongPhepNam) / bc.CongChuan) AS DECIMAL(18,6))
             ELSE CAST(0 AS DECIMAL(18,6)) END AS TrongSoSVC,
        -- Có đóng BHXH tháng 11 không? (HĐ có LuongDongBaoHiem > 0, không nghỉ KL >= 14 ngày, không thai sản, không thời vụ)
        CASE WHEN lh.LuongDongBaoHiem > 0 AND bc.CongKhongLuong < 14 AND nv.TrangThai <> 3 AND nv.LoaiHinhLamViec <> 3 AND nv.TinhTrangCuTru = 1
             THEN 1 ELSE 0 END AS CoDongBH,
        ISNULL(pc.PcAnCa, 0) AS PcAnCa,
        ISNULL(pc.PcTrachNhiem, 0) AS PcTrachNhiem,
        ISNULL(pc.PcDocHai, 0) AS PcDocHai,
        ISNULL(pc.PcXangXe, 0) AS PcXangXe,
        ISNULL(pc.PcDienThoai, 0) AS PcDienThoai,
        ISNULL(bd.Thuong, 0) AS Thuong,
        ISNULL(bd.QuyDoiPhep, 0) AS QuyDoiPhep,
        ISNULL(bd.TamUng, 0) AS TamUng,
        ISNULL(bd.Phat, 0) AS Phat
    FROM dbo.BangCong bc
    JOIN dbo.NhanVien nv ON nv.Id = bc.NhanVienId
    JOIN dbo.BoPhan bp ON bp.Id = nv.BoPhanId
    JOIN dbo.CapBac cb ON cb.Id = nv.CapBacId
    JOIN LuongHieuLuc lh ON lh.NhanVienId = nv.Id AND lh.rn = 1
    LEFT JOIN dbo.DanhMuc dmNh ON dmNh.Id = nv.NganHangId
    LEFT JOIN NptAgg npt ON npt.NhanVienId = nv.Id
    LEFT JOIN dbo.HoSoThueNam htn ON htn.NhanVienId = nv.Id AND htn.Nam = 2026 AND htn.DaXoa = 0
    LEFT JOIN PcAgg pc ON pc.HopDongId = lh.HopDongId
    LEFT JOIN BdAgg bd ON bd.NhanVienId = nv.Id
    WHERE bc.KyLuongId = @Ky11 AND bc.DaXoa = 0
)
SELECT
    c.*,
    -- Phân bổ quỹ Service Charge
    CASE WHEN c.TrongSoSVC > 0
         THEN ROUND(@QuySVC11 * c.TrongSoSVC / NULLIF(SUM(c.TrongSoSVC) OVER (), 0), 0)
         ELSE 0 END AS TienSVC,
    -- Lương theo công / giờ
    CASE WHEN c.HinhThucTraLuong = 2 THEN ROUND(c.LuongCoBan * c.GioLamThucTe, 0)
         ELSE ROUND(c.LuongCoBan * (c.CongThucTe + c.CongPhepNam) / c.CongChuan, 0) END AS TienLuongCB,
    CASE WHEN c.HinhThucTraLuong = 2 THEN 0
         ELSE ROUND(c.LuongHieuQua * (c.CongThucTe + c.CongPhepNam) / c.CongChuan, 0) END AS TienLuongHQ,
    CASE WHEN c.PcAnCa > 0 AND (c.CongThucTe + c.CongPhepNam) > 0
         THEN ROUND(c.PcAnCa * CASE WHEN (c.CongThucTe + c.CongPhepNam) > c.CongChuan THEN 1.0 ELSE (c.CongThucTe + c.CongPhepNam) / c.CongChuan END, 0)
         ELSE 0 END AS TienAnCa,
    ROUND(c.GioDem * c.DonGiaGio * 0.30, 0) AS TienCaDem,
    ROUND(c.GioOT150 * c.DonGiaGio * 1.50, 0) AS TienOT150,
    ROUND(c.GioOT200 * c.DonGiaGio * 2.00, 0) AS TienOT200,
    ROUND(c.GioOT300 * c.DonGiaGio * 3.00, 0) AS TienOT300,
    -- BHXH/BHYT/BHTN (có áp trần 50.6tr BHXH/BHYT & 106.2tr BHTN!)
    CASE WHEN c.CoDongBH = 1 THEN ROUND(CASE WHEN c.LuongDongBaoHiem > @TranBHXH THEN @TranBHXH ELSE c.LuongDongBaoHiem END * 0.080, 0) ELSE 0 END AS BhxhNLD,
    CASE WHEN c.CoDongBH = 1 THEN ROUND(CASE WHEN c.LuongDongBaoHiem > @TranBHXH THEN @TranBHXH ELSE c.LuongDongBaoHiem END * 0.015, 0) ELSE 0 END AS BhytNLD,
    CASE WHEN c.CoDongBH = 1 THEN ROUND(CASE WHEN c.LuongDongBaoHiem > @TranBHTN THEN @TranBHTN ELSE c.LuongDongBaoHiem END * 0.010, 0) ELSE 0 END AS BhtnNLD,
    CASE WHEN c.CoDongBH = 1 AND c.LaDoanVienCongDoan = 1
         THEN CASE WHEN ROUND(c.LuongDongBaoHiem * 0.005, 0) > @TranDoanPhi THEN @TranDoanPhi ELSE ROUND(c.LuongDongBaoHiem * 0.005, 0) END
         ELSE 0 END AS DoanPhiNLD
INTO #PayrollCalc
FROM BaseCalc c;

-- Tính tổng thu nhập, TNCT, TNTT và Thuế TNCN 5 bậc 2026
SELECT
    p.*,
    (p.TienLuongCB + p.TienLuongHQ + p.TienAnCa + p.PcTrachNhiem + p.PcDocHai + p.PcXangXe + p.PcDienThoai
     + p.TienCaDem + p.TienOT150 + p.TienOT200 + p.TienOT300 + p.TienSVC + p.Thuong + p.QuyDoiPhep) AS TongThuNhap,
    -- TNCT = trừ ăn ca (<= 730k), trừ làm đêm & phần tăng thêm OT (tạm tính miễn toàn bộ để minh họa chuẩn)
    (p.TienLuongCB + p.TienLuongHQ + p.PcTrachNhiem + p.PcDocHai + p.PcXangXe + p.PcDienThoai
     + p.TienSVC + p.Thuong + p.QuyDoiPhep) AS TNCT,
    (p.BhxhNLD + p.BhytNLD + p.BhtnNLD) AS TongBH_NLD
INTO #PayrollCalc2
FROM #PayrollCalc p;

SELECT
    p.*,
    CASE
        WHEN p.TinhTrangCuTru = 2 THEN p.TNCT -- không cư trú tính thẳng 20% trên TNCT
        WHEN p.CoDongBH = 0 AND p.CamKet08 = 1 THEN 0
        WHEN p.CoDongBH = 0 AND p.CamKet08 = 0 THEN p.TNCT
        WHEN p.TNCT - p.TongBH_NLD - @GiamTruBanThan - (p.SoNPT * @GiamTruNPT) > 0
             THEN p.TNCT - p.TongBH_NLD - @GiamTruBanThan - (p.SoNPT * @GiamTruNPT)
        ELSE 0
    END AS TNTT
INTO #PayrollCalc3
FROM #PayrollCalc2 p;

SELECT
    p.*,
    CASE
        WHEN p.TinhTrangCuTru = 2 THEN ROUND(p.TNCT * 0.20, 0) -- Không cư trú 20%
        WHEN p.CoDongBH = 0 AND p.CamKet08 = 1 THEN 0          -- Cam kết 08
        WHEN p.CoDongBH = 0 AND p.CamKet08 = 0 AND p.TNCT >= 2000000 THEN ROUND(p.TNCT * 0.10, 0) -- Vãng lai >= 2tr: 10%
        WHEN p.TNTT <= 0 THEN 0
        WHEN p.TNTT <= 10000000 THEN ROUND(p.TNTT * 0.05, 0)
        WHEN p.TNTT <= 30000000 THEN 500000 + ROUND((p.TNTT - 10000000) * 0.10, 0)
        WHEN p.TNTT <= 50000000 THEN 2500000 + ROUND((p.TNTT - 30000000) * 0.20, 0)
        WHEN p.TNTT <= 80000000 THEN 6500000 + ROUND((p.TNTT - 50000000) * 0.30, 0)
        ELSE 15500000 + ROUND((p.TNTT - 80000000) * 0.35, 0)
    END AS ThueTNCN
INTO #PayrollFinal
FROM #PayrollCalc3 p;

INSERT INTO dbo.BangLuongChiTiet (
    BangLuongId, NhanVienId, HopDongId, BoPhanId, ChucDanhId, NhomLaoDong, HinhThucTraLuong,
    LuongCoBan, LuongDongBaoHiem, NgayCongChuan, DonGiaNgay, DonGiaGio, SoNguoiPhuThuoc,
    NganHang, SoTaiKhoan, TongThuNhap, ThuNhapChiuThue, ThuNhapTinhThue,
    KhauTruBaoHiem, ThueTNCN, ThucLinh, ThamSoSnapshot,
    NgayTao, NguoiTao, DaXoa
)
SELECT
    @Bl11, f.NhanVienId, f.HopDongId, f.BoPhanId, f.ChucDanhId, f.NhomLaoDong, f.HinhThucTraLuong,
    f.LuongCoBan, f.LuongDongBaoHiem, f.CongChuan, f.DonGiaNgay, f.DonGiaGio, f.SoNPT,
    f.NganHang, f.SoTaiKhoan, f.TongThuNhap, f.TNCT, f.TNTT,
    f.TongBH_NLD, f.ThueTNCN,
    f.TongThuNhap - f.TongBH_NLD - f.DoanPhiNLD - f.ThueTNCN - f.TamUng - f.Phat,
    @ThamSoJson, @Now, @Tag, 0
FROM #PayrollFinal f
WHERE NOT EXISTS (SELECT 1 FROM dbo.BangLuongChiTiet x WHERE x.BangLuongId = @Bl11 AND x.NhanVienId = f.NhanVienId AND x.DaXoa = 0);

-- KhoanLuongDong (chi tiết từng khoản của BangLuongChiTiet)
INSERT INTO dbo.KhoanLuongDong (BangLuongChiTietId, KhoanLuongId, SoLuong, DonGia, HeSo, SoTien, GhiChu, NgayTao, NguoiTao, DaXoa)
SELECT ct.Id, kl.Id, d.SoLuong, d.DonGia, d.HeSo, d.SoTien, d.GhiChu, @Now, @Tag, 0
FROM #PayrollFinal f
JOIN dbo.BangLuongChiTiet ct ON ct.BangLuongId = @Bl11 AND ct.NhanVienId = f.NhanVienId
CROSS APPLY (VALUES
    ('LUONG_CB',       CASE WHEN f.HinhThucTraLuong = 2 THEN f.GioLamThucTe ELSE f.CongThucTe + f.CongPhepNam END, CASE WHEN f.HinhThucTraLuong = 2 THEN f.DonGiaGio ELSE f.DonGiaNgay END, 100.00, f.TienLuongCB, NULL),
    ('LUONG_HQ',       f.CongThucTe + f.CongPhepNam, NULL, 100.00, f.TienLuongHQ, NULL),
    ('PC_AN_CA',       f.CongThucTe + f.CongPhepNam, NULL, 100.00, f.TienAnCa, NULL),
    ('PC_TRACH_NHIEM', 1, f.PcTrachNhiem, 100.00, f.PcTrachNhiem, NULL),
    ('PC_DOC_HAI',     1, f.PcDocHai,     100.00, f.PcDocHai, NULL),
    ('PC_XANG_XE',     1, f.PcXangXe,     100.00, f.PcXangXe, NULL),
    ('PC_DIEN_THOAI',  1, f.PcDienThoai,  100.00, f.PcDienThoai, NULL),
    ('PC_CA_DEM',      f.GioDem,   f.DonGiaGio, 30.00,  f.TienCaDem, NULL),
    ('OT_150',         f.GioOT150, f.DonGiaGio, 150.00, f.TienOT150, NULL),
    ('OT_200',         f.GioOT200, f.DonGiaGio, 200.00, f.TienOT200, NULL),
    ('OT_300',         f.GioOT300, f.DonGiaGio, 300.00, f.TienOT300, NULL),
    ('SERVICE_CHARGE', f.TrongSoSVC, NULL, NULL, f.TienSVC, NULL),
    ('THUONG',         1, NULL, NULL, f.Thuong, NULL),
    ('QUY_DOI_PHEP',   1, NULL, NULL, f.QuyDoiPhep, NULL),
    ('BH_NLD',         1, f.LuongDongBaoHiem, 10.50, f.TongBH_NLD, NULL),
    ('DOAN_PHI',       1, f.LuongDongBaoHiem, 0.50,  f.DoanPhiNLD, NULL),
    ('THUE_TNCN',      1, f.TNTT, NULL, f.ThueTNCN, NULL),
    ('TAM_UNG',        1, NULL, NULL, f.TamUng, NULL),
    ('PHAT_KY_LUAT',   1, NULL, NULL, f.Phat, NULL)
) d(MaKL, SoLuong, DonGia, HeSo, SoTien, GhiChu)
JOIN dbo.KhoanLuong kl ON kl.Ma = d.MaKL
WHERE d.SoTien > 0
  AND NOT EXISTS (SELECT 1 FROM dbo.KhoanLuongDong x WHERE x.BangLuongChiTietId = ct.Id AND x.KhoanLuongId = kl.Id AND x.DaXoa = 0);

-- Cập nhật TongThucLinh của BangLuong 11/2026
UPDATE dbo.BangLuong
SET TongThucLinh = (SELECT ISNULL(SUM(ThucLinh), 0) FROM dbo.BangLuongChiTiet WHERE BangLuongId = @Bl11 AND DaXoa = 0)
WHERE Id = @Bl11;

/*============================================================================
  4. Hồ sơ kê khai (HoSoKeKhai – đủ chính thức & bổ sung)
     Loai: 1=BhxhBienDong, 2=BhxhHuongCheDo, 3=ThueKhauTru, 4=ThueQuyetToan,
           5=ThueDangKyNPT, 6=LaoDong6Thang, 7=LaoDongNam
============================================================================*/
DECLARE @HkDefs TABLE (Loai INT, Nam INT, Thang INT NULL, Quy INT NULL, Tu DATE, Den DATE, LanBS INT, TrangThai INT, NgayNop DATE NULL, MaTN NVARCHAR(50) NULL, FileNop NVARCHAR(200));
INSERT INTO @HkDefs VALUES
    (1, 2026, 11, NULL, '2026-11-01', '2026-11-30', 0, 5, '2026-12-08', N'TD-BHXH-202611',  N'/demo-fake/ke-khai/D02_LT_2026_11.xlsx'),
    (2, 2026, 11, NULL, '2026-11-01', '2026-11-30', 0, 4, '2026-12-10', N'TD-HSB-202611',   N'/demo-fake/ke-khai/01B_HSB_2026_11.xlsx'),
    (3, 2026, 11, NULL, '2026-11-01', '2026-11-30', 0, 6, '2026-12-15', N'TD-05KK-202611',  N'/demo-fake/ke-khai/05KK_2026_11.xml'), -- BiTraLai
    (3, 2026, 11, NULL, '2026-11-01', '2026-11-30', 1, 4, '2026-12-18', N'TD-05KK-202611B', N'/demo-fake/ke-khai/05KK_2026_11_BS1.xml'), -- Bổ sung lần 1
    (5, 2026, 11, NULL, '2026-11-01', '2026-11-30', 0, 4, '2026-11-10', N'TD-NPT-202611',   N'/demo-fake/ke-khai/07_DKNPT_2026_11.xlsx'),
    (4, 2026, NULL, NULL, '2026-01-01', '2026-12-31', 0, 1, NULL,       NULL,               N'/demo-fake/ke-khai/05QTT_2026_Nhap.xlsx'),
    (7, 2026, NULL, NULL, '2026-01-01', '2026-12-31', 0, 2, NULL,       NULL,               N'/demo-fake/ke-khai/BaoCaoLaoDong_2026.xlsx');

INSERT INTO dbo.HoSoKeKhai (Loai, Nam, Thang, Quy, TuNgay, DenNgay, LanBoSung, TrangThai, NgayNop, MaTiepNhan, KetQua, DuongDanFileNop, DuongDanFileKetQua, SoLieuTongHop, NgayTao, NguoiTao, DaXoa)
SELECT h.Loai, h.Nam, h.Thang, h.Quy, h.Tu, h.Den, h.LanBS, h.TrangThai, h.NgayNop, h.MaTN,
       CASE WHEN h.TrangThai = 5 THEN N'Đã chấp nhận' WHEN h.TrangThai = 6 THEN N'Sai chỉ tiêu tổng TNCT – đã lập bản bổ sung' ELSE NULL END,
       h.FileNop, CASE WHEN h.TrangThai = 5 THEN h.FileNop + N'.ok.pdf' ELSE NULL END,
       N'{"ghiChu":"[TESTDATA]"}', @Now, @Tag, 0
FROM @HkDefs h
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.HoSoKeKhai x
    WHERE x.Loai = h.Loai AND x.Nam = h.Nam AND ISNULL(x.Thang, -1) = ISNULL(h.Thang, -1)
      AND ISNULL(x.Quy, -1) = ISNULL(h.Quy, -1) AND x.LanBoSung = h.LanBS AND x.DaXoa = 0
);

DECLARE @HkD02 INT = (SELECT Id FROM dbo.HoSoKeKhai WHERE Loai = 1 AND Nam = 2026 AND Thang = 11 AND LanBoSung = 0);
DECLARE @HkHsb INT = (SELECT Id FROM dbo.HoSoKeKhai WHERE Loai = 2 AND Nam = 2026 AND Thang = 11 AND LanBoSung = 0);
DECLARE @HkNpt INT = (SELECT Id FROM dbo.HoSoKeKhai WHERE Loai = 5 AND Nam = 2026 AND Thang = 11 AND LanBoSung = 0);
DECLARE @HkQtt INT = (SELECT Id FROM dbo.HoSoKeKhai WHERE Loai = 4 AND Nam = 2026 AND Thang IS NULL AND Quy IS NULL AND LanBoSung = 0);

-- Gắn NPT đã gửi đăng ký tháng 11 vào lô 07/ĐK-NPT
UPDATE dbo.NguoiPhuThuoc SET HoSoKeKhaiId = @HkNpt
WHERE TrangThaiDangKy = 2 AND HoSoKeKhaiId IS NULL AND NhanVienId IN (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien LIKE 'TD%');

/*============================================================================
  5. Bảo hiểm xã hội: BienDongBaoHiem, HoSoHuongCheDo, BangDongBaoHiem*
============================================================================*/
IF NOT EXISTS (SELECT 1 FROM dbo.BienDongBaoHiem WHERE GhiChu LIKE N'[TESTDATA]%')
BEGIN
    INSERT INTO dbo.BienDongBaoHiem (NhanVienId, PhuongAn, TuThang, DenThang, LuongDongCu, LuongDongMoi, ChucDanhMoi, HopDongId, HoSoKeKhaiId, TrangThai, GhiChu, NgayTao, NguoiTao, DaXoa)
    SELECT nv.Id, x.PA, x.Tu, x.Den, x.Cu, x.Moi, cd.Ten, hd.Id, x.HkId, x.TT, N'[TESTDATA] ' + x.Ghi, @Now, @Tag, 0
    FROM (VALUES
        ('TD003', 1, '2026-02-01', NULL,         NULL,     8000000,  @HkD02, 3, N'Tăng mới sau thử việc'),
        ('TD042', 1, '2026-07-01', NULL,         NULL,     9500000,  @HkD02, 3, N'Tăng mới vào làm giữa năm'),
        ('TD038', 3, '2026-09-01', NULL,         12500000, 13000000, @HkD02, 2, N'Điều chỉnh mức đóng theo phụ lục 02'),
        ('TD021', 4, '2026-06-01', NULL,         8300000,  8800000,  @HkD02, 2, N'Điều chỉnh chức danh & mức đóng'),
        ('TD011', 5, '2026-11-01', '2027-04-01', 7500000,  NULL,     @HkD02, 2, N'Tạm dừng thai sản'),
        ('TD012', 6, '2026-11-01', '2026-11-01', 7200000,  NULL,     NULL,   1, N'Cảnh báo tạm dừng do nghỉ KL 14 ngày'),
        ('TD013', 8, '2026-12-01', NULL,         7000000,  NULL,     @HkD02, 2, N'Báo giảm nghỉ việc 25/11/2026'),
        ('TD036', 8, '2026-12-01', NULL,         7500000,  NULL,     @HkD02, 2, N'Báo giảm nghỉ việc 30/11/2026'),
        ('TD036', 9, '2026-11-01', '2026-11-01', 7500000,  7800000,  NULL,   1, N'Truy thu BHXH chênh lệch'),
        ('TD015', 10,'2026-11-01', '2026-11-01', 5500000,  5310000,  NULL,   1, N'Thoái thu điều chỉnh về sàn vùng I')
    ) x(MaNv, PA, Tu, Den, Cu, Moi, HkId, TT, Ghi)
    JOIN dbo.NhanVien nv ON nv.MaNhanVien = x.MaNv
    JOIN dbo.ChucDanh cd ON cd.Id = nv.ChucDanhId
    JOIN dbo.HopDong hd ON hd.NhanVienId = nv.Id AND hd.TrangThai IN (2, 4) AND hd.DaXoa = 0;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.HoSoHuongCheDo WHERE SoSeriChungNhan = N'TD-CT-TS-001')
BEGIN
    INSERT INTO dbo.HoSoHuongCheDo (NhanVienId, LoaiCheDo, TuNgay, DenNgay, SoNgay, DonTuId, SoSeriChungNhan, HoSoKeKhaiId, SoTienDeNghi, SoTienDuocDuyet, NgayNhanTien, DaChiTraNLD, GhiChu, NgayTao, NguoiTao, DaXoa)
    VALUES
        ((SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD011'), 2, '2026-10-15', '2027-04-14', 180.00,
         (SELECT TOP 1 Id FROM dbo.DonTu WHERE LyDo = N'[TESTDATA] NP-TD011-THAI_SAN'),
         N'TD-CT-TS-001', @HkHsb, 45000000.00, 45000000.00, '2026-12-20', 1, @Note + N' – thai sản sinh con', @Now, @Tag, 0);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.BangDongBaoHiem WHERE KyLuongId = @Ky11 AND DaXoa = 0)
    INSERT INTO dbo.BangDongBaoHiem (KyLuongId, TrangThai, TongNLD, TongDN, TongPhaiNop, SoDaNop, NgayNop, SoTheoC12, ChenhLech, NgayTao, NguoiTao, DaXoa)
    VALUES (@Ky11, 5, 0, 0, 0, 0, '2026-12-10', 0, 0, @Now, @Tag, 0);

DECLARE @Bdbh11 INT = (SELECT Id FROM dbo.BangDongBaoHiem WHERE KyLuongId = @Ky11 AND DaXoa = 0);

INSERT INTO dbo.BangDongBaoHiemChiTiet (
    BangDongBaoHiemId, NhanVienId, LuongDongBH,
    BhxhNLD, BhytNLD, BhtnNLD, DoanPhiNLD,
    HuuTriDN, OmDauThaiSanDN, TnldBnnDN, BhytDN, BhtnDN, KpcdDN,
    DieuChinh, TyLeSnapshot, NgayTao, NguoiTao, DaXoa
)
SELECT
    @Bdbh11, f.NhanVienId,
    CASE WHEN f.LuongDongBaoHiem > @TranBHXH THEN @TranBHXH ELSE f.LuongDongBaoHiem END,
    f.BhxhNLD, f.BhytNLD, f.BhtnNLD, f.DoanPhiNLD,
    ROUND(CASE WHEN f.LuongDongBaoHiem > @TranBHXH THEN @TranBHXH ELSE f.LuongDongBaoHiem END * 0.140, 0),
    ROUND(CASE WHEN f.LuongDongBaoHiem > @TranBHXH THEN @TranBHXH ELSE f.LuongDongBaoHiem END * 0.030, 0),
    ROUND(CASE WHEN f.LuongDongBaoHiem > @TranBHXH THEN @TranBHXH ELSE f.LuongDongBaoHiem END * 0.005, 0),
    ROUND(CASE WHEN f.LuongDongBaoHiem > @TranBHXH THEN @TranBHXH ELSE f.LuongDongBaoHiem END * 0.030, 0),
    ROUND(CASE WHEN f.LuongDongBaoHiem > @TranBHTN THEN @TranBHTN ELSE f.LuongDongBaoHiem END * 0.010, 0),
    ROUND(CASE WHEN f.LuongDongBaoHiem > @TranBHXH THEN @TranBHXH ELSE f.LuongDongBaoHiem END * 0.020, 0),
    0,
    N'{"NLD":{"BHXH":8,"BHYT":1.5,"BHTN":1,"DP":0.5},"DN":{"HT":14,"ODTS":3,"TNLD":0.5,"BHYT":3,"BHTN":1,"KPCD":2}}',
    @Now, @Tag, 0
FROM #PayrollFinal f
WHERE f.CoDongBH = 1
  AND NOT EXISTS (SELECT 1 FROM dbo.BangDongBaoHiemChiTiet x WHERE x.BangDongBaoHiemId = @Bdbh11 AND x.NhanVienId = f.NhanVienId AND x.DaXoa = 0);

UPDATE dbo.BangDongBaoHiem
SET TongNLD = s.TongNLD, TongDN = s.TongDN, TongPhaiNop = s.TongNLD + s.TongDN,
    SoDaNop = s.TongNLD + s.TongDN, SoTheoC12 = s.TongNLD + s.TongDN, ChenhLech = 0
FROM dbo.BangDongBaoHiem b
CROSS APPLY (
    SELECT ISNULL(SUM(BhxhNLD + BhytNLD + BhtnNLD), 0) AS TongNLD,
           ISNULL(SUM(HuuTriDN + OmDauThaiSanDN + TnldBnnDN + BhytDN + BhtnDN), 0) AS TongDN
    FROM dbo.BangDongBaoHiemChiTiet WHERE BangDongBaoHiemId = @Bdbh11 AND DaXoa = 0
) s
WHERE b.Id = @Bdbh11;

/*============================================================================
  6. Quyết toán thuế TNCN năm 2026 (mẫu giả lập trên 11 tháng) & Chứng từ khấu trừ
============================================================================*/
INSERT INTO dbo.QuyetToanThueChiTiet (
    HoSoKeKhaiId, NhanVienId, BangKe, TongTNCT, TongMienThue,
    SoThangGiamTruBanThan, SoNPT, TongGiamTruGiaCanh, TongBaoHiem,
    ThuNhapTinhThue, ThuePhaiNop, ThueDaKhauTru, ChenhLech, XuLyTaiKyLuongId,
    NgayTao, NguoiTao, DaXoa
)
SELECT
    @HkQtt, f.NhanVienId,
    CASE WHEN f.TinhTrangCuTru = 1 AND f.CoDongBH = 1 THEN 1 ELSE 2 END,
    f.TNCT * 11,
    (f.TienAnCa + f.TienCaDem + f.TienOT150 + f.TienOT200 + f.TienOT300) * 11,
    CASE WHEN f.TinhTrangCuTru = 1 THEN 11 ELSE 0 END,
    f.SoNPT,
    CASE WHEN f.TinhTrangCuTru = 1 THEN (@GiamTruBanThan + f.SoNPT * @GiamTruNPT) * 11 ELSE 0 END,
    f.TongBH_NLD * 11,
    f.TNTT * 11,
    f.ThueTNCN * 11,
    f.ThueTNCN * 11,
    0, @Ky11, @Now, @Tag, 0
FROM #PayrollFinal f
WHERE NOT EXISTS (SELECT 1 FROM dbo.QuyetToanThueChiTiet x WHERE x.HoSoKeKhaiId = @HkQtt AND x.NhanVienId = f.NhanVienId AND x.DaXoa = 0);

-- Chứng từ khấu trừ thuế (gồm NV nghỉ việc TD013/TD036, thời vụ TD022, không cư trú TD039, và 1 chứng từ đã hủy)
INSERT INTO dbo.ChungTuKhauTruThue (NhanVienId, Nam, TuThang, DenThang, MauSo, KyHieu, SoChungTu, NgayLap, TongTNCT, SoThueDaKhauTru, TrangThai, NgayTao, NguoiTao, DaXoa)
SELECT f.NhanVienId, 2026, 1, 11, N'CTT56', N'TD/26E',
       x.SoCT, '2026-12-10', f.TNCT * x.SoThang, f.ThueTNCN * x.SoThang, x.TT, @Now, @Tag, 0
FROM (VALUES
    ('TD013', '0000001', 11, 2), -- DaPhatHanh
    ('TD036', '0000002', 11, 2),
    ('TD022', '0000003', 1,  2),
    ('TD039', '0000004', 3,  2),
    ('TD040', '0000005', 11, 1), -- Nhap
    ('TD024', '0000006', 11, 3)  -- DaHuy
) x(MaNv, SoCT, SoThang, TT)
JOIN dbo.NhanVien nv ON nv.MaNhanVien = x.MaNv
JOIN #PayrollFinal f ON f.NhanVienId = nv.Id
WHERE NOT EXISTS (SELECT 1 FROM dbo.ChungTuKhauTruThue c WHERE c.KyHieu = N'TD/26E' AND c.SoChungTu = x.SoCT AND c.DaXoa = 0);

DROP TABLE #PayrollFinal, #PayrollCalc3, #PayrollCalc2, #PayrollCalc;

COMMIT TRANSACTION;
PRINT N'03_finance.sql hoàn tất thành công.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE(), @ErrLine INT = ERROR_LINE();
    RAISERROR(N'Lỗi 03_finance.sql tại dòng %d: %s', 16, 1, @ErrLine, @ErrMsg);
END CATCH;
GO
