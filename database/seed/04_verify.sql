/*
==============================================================================
  HOTEL HRMS - VERIFY SCRIPT: 04_verify.sql
  Môi trường : CHỈ HotelHR_Dev (read-only SELECT, KHÔNG thay đổi dữ liệu)
  Chạy bằng  : sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -d HotelHR_Dev -i 04_verify.sql
==============================================================================
*/
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;

IF DB_NAME() <> N'HotelHR_Dev'
BEGIN
    RAISERROR(N'STOP: Script 04_verify.sql chỉ chạy trên HotelHR_Dev.', 16, 1);
    RETURN;
END;

PRINT N'=== 1. SO LUONG BAN GHI TESTDATA (seed-td) ===';
SELECT N'NhanVien (TD)'        AS HangMuc, COUNT(*) AS SoDong FROM dbo.NhanVien WHERE MaNhanVien LIKE 'TD%' AND DaXoa = 0
UNION ALL SELECT N'NhanVien (Goc giu nguyen)', COUNT(*) FROM dbo.NhanVien WHERE MaNhanVien = 'NV000001' AND DaXoa = 0
UNION ALL SELECT N'BoPhan co TruongBP',        COUNT(*) FROM dbo.BoPhan WHERE TruongBoPhanId IS NOT NULL AND DaXoa = 0
UNION ALL SELECT N'NguoiDung da lien ket NV',  COUNT(*) FROM dbo.NguoiDung WHERE NhanVienId IS NOT NULL
UNION ALL SELECT N'NguoiPhuThuoc (TD)',        COUNT(*) FROM dbo.NguoiPhuThuoc WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'ChungChi (TD)',             COUNT(*) FROM dbo.ChungChi WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'TaiLieu (TD)',              COUNT(*) FROM dbo.TaiLieu WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'Ca (Tong)',                 COUNT(*) FROM dbo.Ca WHERE DaXoa = 0
UNION ALL SELECT N'CaDoanGio (Tong)',          COUNT(*) FROM dbo.CaDoanGio WHERE DaXoa = 0
UNION ALL SELECT N'NgayLe (Tong)',             COUNT(*) FROM dbo.NgayLe WHERE DaXoa = 0
UNION ALL SELECT N'MauXoayVong / Kip / DinhBien', (SELECT COUNT(*) FROM dbo.MauXoayVong WHERE NguoiTao=N'seed-td') + (SELECT COUNT(*) FROM dbo.Kip WHERE NguoiTao=N'seed-td') + (SELECT COUNT(*) FROM dbo.DinhBien WHERE NguoiTao=N'seed-td')
UNION ALL SELECT N'KhoanLuong',                COUNT(*) FROM dbo.KhoanLuong WHERE DaXoa = 0
UNION ALL SELECT N'BieuThueTNCN',              COUNT(*) FROM dbo.BieuThueTNCN WHERE DaXoa = 0
UNION ALL SELECT N'PhieuNhuCauTuyenDung (TD)', COUNT(*) FROM dbo.PhieuNhuCauTuyenDung WHERE SoPhieu LIKE 'TD-NC-%' AND DaXoa = 0
UNION ALL SELECT N'HoSoTuyenDung (TD)',        COUNT(*) FROM dbo.HoSoTuyenDung WHERE MaHoSo LIKE 'TDHS%' AND DaXoa = 0
UNION ALL SELECT N'PhongVanUngVien (TD)',      COUNT(*) FROM dbo.PhongVanUngVien WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'DeNghiTuyenDung (TD)',      COUNT(*) FROM dbo.DeNghiTuyenDung WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'QuyetDinhNhanSu (TD)',      COUNT(*) FROM dbo.QuyetDinhNhanSu WHERE SoQuyetDinh LIKE 'TD-QD-%' AND DaXoa = 0
UNION ALL SELECT N'BoNhiemChucVu (TD)',        COUNT(*) FROM dbo.BoNhiemChucVu WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'HopDong (TD)',              COUNT(*) FROM dbo.HopDong WHERE SoHopDong LIKE 'TD-HD-%' AND DaXoa = 0
UNION ALL SELECT N'PhuLucHopDong (TD)',        COUNT(*) FROM dbo.PhuLucHopDong WHERE SoPhuLuc LIKE 'TD-PL-%' AND DaXoa = 0
UNION ALL SELECT N'HopDongPhuCap (TD)',        COUNT(*) FROM dbo.HopDongPhuCap WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'LichLamViec (TD)',          COUNT(*) FROM dbo.LichLamViec WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'LogChamCong (TD)',          COUNT(*) FROM dbo.LogChamCong WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'NgayCong (TD)',             COUNT(*) FROM dbo.NgayCong WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'DonTu (TD)',                COUNT(*) FROM dbo.DonTu WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'PhieuOTPhanDoan (TD)',      COUNT(*) FROM dbo.PhieuOTPhanDoan WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'SoDuNghi (TD)',             COUNT(*) FROM dbo.SoDuNghi WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'KyLuong (2026-11..2027-01)',COUNT(*) FROM dbo.KyLuong WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'BangCong (11/2026)',        COUNT(*) FROM dbo.BangCong WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'BangLuongChiTiet (11/2026)',COUNT(*) FROM dbo.BangLuongChiTiet WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'KhoanLuongDong (11/2026)',  COUNT(*) FROM dbo.KhoanLuongDong WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'HoSoKeKhai (TD)',           COUNT(*) FROM dbo.HoSoKeKhai WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'BienDongBaoHiem (TD)',      COUNT(*) FROM dbo.BienDongBaoHiem WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'BangDongBaoHiemChiTiet',    COUNT(*) FROM dbo.BangDongBaoHiemChiTiet WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'QuyetToanThueChiTiet (TD)', COUNT(*) FROM dbo.QuyetToanThueChiTiet WHERE NguoiTao = N'seed-td' AND DaXoa = 0
UNION ALL SELECT N'ChungTuKhauTruThue (TD)',   COUNT(*) FROM dbo.ChungTuKhauTruThue WHERE NguoiTao = N'seed-td' AND DaXoa = 0;

PRINT N'=== 2. KIEM TRA PHAN BO 45 NHAN VIEN THEO 9 KHOI CAP 1 ===';
SELECT ISNULL(cha.Ma, bp.Ma) AS KhoiCap1,
       COUNT(*) AS SoNhanVien,
       SUM(CASE WHEN tbp.TruongBoPhanId IS NOT NULL THEN 1 ELSE 0 END) AS SoTruongBoPhan
FROM dbo.NhanVien nv
JOIN dbo.BoPhan bp ON bp.Id = nv.BoPhanId
LEFT JOIN dbo.BoPhan cha ON cha.Id = bp.BoPhanChaId
LEFT JOIN (SELECT DISTINCT TruongBoPhanId FROM dbo.BoPhan WHERE TruongBoPhanId IS NOT NULL AND DaXoa = 0) tbp ON tbp.TruongBoPhanId = nv.Id
WHERE nv.MaNhanVien LIKE 'TD%' AND nv.DaXoa = 0
GROUP BY ISNULL(cha.Ma, bp.Ma)
ORDER BY KhoiCap1;

PRINT N'=== 3. KIEM TRA TOAN VEN LIEN MODULE (Ky vong: tat ca = 0 vi pham) ===';
SELECT N'NV co >1 HD hieu luc' AS KiemTra, COUNT(*) AS SoViPham
FROM (SELECT NhanVienId FROM dbo.HopDong WHERE TrangThai = 2 AND DaXoa = 0 GROUP BY NhanVienId HAVING COUNT(*) > 1) t
UNION ALL SELECT N'NV nghi viec van con HD hieu luc', COUNT(*)
FROM dbo.NhanVien nv JOIN dbo.HopDong hd ON hd.NhanVienId = nv.Id AND hd.TrangThai = 2 AND hd.DaXoa = 0
WHERE nv.TrangThai = 4 AND nv.DaXoa = 0
UNION ALL SELECT N'NV nghi viec con lich sau NgayNghiViec', COUNT(*)
FROM dbo.NhanVien nv JOIN dbo.LichLamViec ll ON ll.NhanVienId = nv.Id AND ll.DaXoa = 0
WHERE nv.NgayNghiViec IS NOT NULL AND ll.Ngay > nv.NgayNghiViec
UNION ALL SELECT N'Ngay HD hieu luc < NgayVaoLam (TD)', COUNT(*)
FROM dbo.NhanVien nv JOIN dbo.HopDong hd ON hd.NhanVienId = nv.Id AND hd.DaXoa = 0
WHERE nv.MaNhanVien LIKE 'TD%' AND hd.NgayHieuLuc < nv.NgayVaoLam
UNION ALL SELECT N'NV BO duoc chia Service Charge', COUNT(*)
FROM dbo.BangLuongChiTiet ct
JOIN dbo.KhoanLuongDong d ON d.BangLuongChiTietId = ct.Id
JOIN dbo.KhoanLuong kl ON kl.Id = d.KhoanLuongId AND kl.Ma = 'SERVICE_CHARGE'
WHERE ct.NhomLaoDong = 1 AND d.SoTien > 0
UNION ALL SELECT N'Tong BangLuong <> SUM(BangLuongChiTiet)', COUNT(*)
FROM dbo.BangLuong bl
WHERE bl.TongThucLinh <> (SELECT ISNULL(SUM(ThucLinh), 0) FROM dbo.BangLuongChiTiet ct WHERE ct.BangLuongId = bl.Id AND ct.DaXoa = 0)
UNION ALL SELECT N'Tong BangDongBH <> SUM(ChiTiet)', COUNT(*)
FROM dbo.BangDongBaoHiem b
WHERE b.TongNLD <> (SELECT ISNULL(SUM(BhxhNLD + BhytNLD + BhtnNLD), 0) FROM dbo.BangDongBaoHiemChiTiet c WHERE c.BangDongBaoHiemId = b.Id)
   OR b.TongDN  <> (SELECT ISNULL(SUM(HuuTriDN + OmDauThaiSanDN + TnldBnnDN + BhytDN + BhtnDN), 0) FROM dbo.BangDongBaoHiemChiTiet c WHERE c.BangDongBaoHiemId = b.Id)
UNION ALL SELECT N'DonTu OT xuyen nam khong du 2 phan doan', CASE WHEN (SELECT COUNT(*) FROM dbo.PhieuOTPhanDoan pd JOIN dbo.DonTu d ON d.Id=pd.DonTuId WHERE d.LyDo=N'[TESTDATA] OT-TD017-XUYEN_NAM') = 2 THEN 0 ELSE 1 END
UNION ALL SELECT N'TD040 vuot tran BHXH 50.6tr', COUNT(*)
FROM dbo.BangDongBaoHiemChiTiet c JOIN dbo.NhanVien nv ON nv.Id = c.NhanVienId
WHERE nv.MaNhanVien = 'TD040' AND c.LuongDongBH > 50600000;

PRINT N'=== 4. KIEM TRA 3 SQL VIEWS ===';
SELECT 'vw_KpiNhanSu' AS ViewName, COUNT(*) AS SoDong FROM dbo.vw_KpiNhanSu
UNION ALL SELECT 'vw_LuongApDung', COUNT(*) FROM dbo.vw_LuongApDung
UNION ALL SELECT 'vw_TienDoTuyenDung', COUNT(*) FROM dbo.vw_TienDoTuyenDung;

PRINT N'=== 5. TOM TAT BANG LUONG & BHXH KY 11/2026 ===';
SELECT kl.Nam, kl.Thang, bl.TongThucLinh,
       (SELECT SUM(TongThuNhap) FROM dbo.BangLuongChiTiet WHERE BangLuongId = bl.Id) AS TongThuNhap,
       (SELECT SUM(KhauTruBaoHiem) FROM dbo.BangLuongChiTiet WHERE BangLuongId = bl.Id) AS TongBH_NLD,
       (SELECT SUM(ThueTNCN) FROM dbo.BangLuongChiTiet WHERE BangLuongId = bl.Id) AS TongThueTNCN,
       (SELECT SUM(d.SoTien) FROM dbo.KhoanLuongDong d JOIN dbo.KhoanLuong k ON k.Id=d.KhoanLuongId AND k.Ma='SERVICE_CHARGE' JOIN dbo.BangLuongChiTiet ct ON ct.Id=d.BangLuongChiTietId WHERE ct.BangLuongId=bl.Id) AS TongSVC_DaChia
FROM dbo.BangLuong bl
JOIN dbo.KyLuong kl ON kl.Id = bl.KyLuongId;

SELECT Nam, Thang, TongNLD, TongDN, TongPhaiNop, ChenhLech
FROM dbo.BangDongBaoHiem b
JOIN dbo.KyLuong kl ON kl.Id = b.KyLuongId;

PRINT N'=== 6. LIEN KET TAI KHOAN DEMO ===';
SELECT u.UserName, nv.MaNhanVien, bp.Ma AS BoPhan, nv.TrangThai
FROM dbo.NguoiDung u
LEFT JOIN dbo.NhanVien nv ON nv.Id = u.NhanVienId
LEFT JOIN dbo.BoPhan bp ON bp.Id = nv.BoPhanId
ORDER BY u.Id;
GO
