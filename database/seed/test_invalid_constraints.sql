/*
==============================================================================
  HOTEL HRMS - NEGATIVE CONSTRAINT TESTS: test_invalid_constraints.sql
  Môi trường : CHỈ HotelHR_Dev
  Tính chất  : Mọi test case chạy trong BEGIN TRAN -> TRY/CATCH -> ROLLBACK
               (KHÔNG lưu bất kỳ dữ liệu lỗi nào vào database).
  Chạy bằng  : sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -d HotelHR_Dev -i test_invalid_constraints.sql
==============================================================================
*/
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;

IF DB_NAME() <> N'HotelHR_Dev'
BEGIN
    RAISERROR(N'STOP: Chỉ chạy trên HotelHR_Dev.', 16, 1);
    RETURN;
END;

DECLARE @Results TABLE (CaseId VARCHAR(10), Description NVARCHAR(200), Status VARCHAR(10), ErrNumber INT, ErrMsg NVARCHAR(300));
DECLARE @Nv1 INT = (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien = 'TD001');
DECLARE @Bp1 INT = (SELECT BoPhanId FROM dbo.NhanVien WHERE Id = @Nv1);
DECLARE @Cd1 INT = (SELECT ChucDanhId FROM dbo.NhanVien WHERE Id = @Nv1);
DECLARE @Hd1 INT = (SELECT TOP 1 Id FROM dbo.HopDong WHERE NhanVienId = @Nv1 AND TrangThai = 2);
DECLARE @Pc1 INT = (SELECT Id FROM dbo.LoaiPhuCap WHERE Ma = 'AN_CA');

-- INV-01: 2 HĐ hiệu lực cho cùng 1 NV (UX_HopDong_MotHopDongHieuLuc)
BEGIN TRAN;
BEGIN TRY
    INSERT INTO dbo.HopDong (SoHopDong, NhanVienId, Loai, NgayKy, NgayHieuLuc, ChucDanhId, BoPhanId, NhomLaoDong, HinhThucTraLuong, LuongCoBan, LuongHieuQua, LuongDongBaoHiem, TrangThai, NguonTao, NgayTao, DaXoa)
    VALUES ('INV-HD-01', @Nv1, 3, '2026-12-01', '2026-12-01', @Cd1, @Bp1, 2, 1, 10000000, 0, 10000000, 2, 1, SYSUTCDATETIME(), 0);
    INSERT INTO @Results VALUES ('INV-01', N'2 HĐ HieuLuc cùng 1 NV', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-01', N'2 HĐ HieuLuc cùng 1 NV', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

-- INV-02: HĐ XĐTH không có NgayHetHan (CK_HopDong_CoThoiHan)
BEGIN TRAN;
BEGIN TRY
    INSERT INTO dbo.HopDong (SoHopDong, NhanVienId, Loai, NgayKy, NgayHieuLuc, NgayHetHan, ChucDanhId, BoPhanId, NhomLaoDong, HinhThucTraLuong, LuongCoBan, LuongHieuQua, LuongDongBaoHiem, TrangThai, NguonTao, NgayTao, DaXoa)
    VALUES ('INV-HD-02', @Nv1, 2, '2026-12-01', '2026-12-01', NULL, @Cd1, @Bp1, 2, 1, 10000000, 0, 10000000, 1, 1, SYSUTCDATETIME(), 0);
    INSERT INTO @Results VALUES ('INV-02', N'HĐ XĐTH thiếu NgayHetHan', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-02', N'HĐ XĐTH thiếu NgayHetHan', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

-- INV-03: HĐ thử việc thiếu tỷ lệ / lương chính thức (CK_HopDong_ThuViec)
BEGIN TRAN;
BEGIN TRY
    INSERT INTO dbo.HopDong (SoHopDong, NhanVienId, Loai, NgayKy, NgayHieuLuc, NgayHetHan, ChucDanhId, BoPhanId, NhomLaoDong, HinhThucTraLuong, LuongCoBan, LuongHieuQua, LuongDongBaoHiem, TrangThai, NguonTao, NgayTao, DaXoa)
    VALUES ('INV-HD-03', @Nv1, 1, '2026-12-01', '2026-12-01', '2026-12-30', @Cd1, @Bp1, 2, 1, 8000000, 0, 0, 1, 1, SYSUTCDATETIME(), 0);
    INSERT INTO @Results VALUES ('INV-03', N'HĐ thử việc thiếu thông tin chính thức', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-03', N'HĐ thử việc thiếu thông tin chính thức', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

-- INV-04: HopDongPhuCap có cả SoTien và TyLe (CK_HopDongPhuCap_MotGiaTri)
BEGIN TRAN;
BEGIN TRY
    INSERT INTO dbo.HopDongPhuCap (HopDongId, LoaiPhuCapId, SoTien, TyLe, NgayHieuLuc, NgayTao, DaXoa)
    VALUES (@Hd1, @Pc1, 500000, 10, '2026-12-15', SYSUTCDATETIME(), 0);
    INSERT INTO @Results VALUES ('INV-04', N'Phụ cấp vừa có SoTien vừa có TyLe', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-04', N'Phụ cấp vừa có SoTien vừa có TyLe', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

-- INV-05: Trùng lịch ca cùng ngày (LichLamViec unique NhanVienId, Ngay)
BEGIN TRAN;
BEGIN TRY
    INSERT INTO dbo.LichLamViec (NhanVienId, Ngay, CaId, TrangThai, DaThayDoiSauCongBo, Nguon, NgayTao, DaXoa)
    VALUES (@Nv1, '2026-11-15', 1, 1, 0, 3, SYSUTCDATETIME(), 0);
    INSERT INTO @Results VALUES ('INV-05', N'Trùng lịch làm việc cùng ngày', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-05', N'Trùng lịch làm việc cùng ngày', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

-- INV-06: NgayCong có GioRa <= GioVao (CK_NgayCong_GioRa)
BEGIN TRAN;
BEGIN TRY
    UPDATE dbo.NgayCong SET GioRaThucTe = GioVaoThucTe WHERE NhanVienId = @Nv1 AND GioVaoThucTe IS NOT NULL;
    INSERT INTO @Results VALUES ('INV-06', N'NgayCong GioRa <= GioVao', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-06', N'NgayCong GioRa <= GioVao', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

-- INV-07: QuyetDinhNhanSu đã ký nhưng thiếu SoQuyetDinh/NgayKy (CK_QuyetDinhNhanSu_DaKyCoSo)
BEGIN TRAN;
BEGIN TRY
    INSERT INTO dbo.QuyetDinhNhanSu (SoQuyetDinh, Loai, NhanVienId, NgayKy, NgayHieuLuc, NguoiKy, ChucVuNguoiKy, TrangThai, LaKiemNhiem, NgayTao, DaXoa)
    VALUES (NULL, 6, @Nv1, NULL, '2026-12-20', N'GM', N'TGĐ', 2, 0, SYSUTCDATETIME(), 0);
    INSERT INTO @Results VALUES ('INV-07', N'QĐ đã ký thiếu số/ngày ký', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-07', N'QĐ đã ký thiếu số/ngày ký', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

-- INV-08: HoSoKeKhai có cả Thang và Quy (CK_HoSoKeKhai_ThangHoacQuy)
BEGIN TRAN;
BEGIN TRY
    INSERT INTO dbo.HoSoKeKhai (Loai, Nam, Thang, Quy, TuNgay, DenNgay, LanBoSung, TrangThai, NgayTao, DaXoa)
    VALUES (3, 2026, 12, 4, '2026-12-01', '2026-12-31', 0, 1, SYSUTCDATETIME(), 0);
    INSERT INTO @Results VALUES ('INV-08', N'HoSoKeKhai có cả Thang và Quy', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-08', N'HoSoKeKhai có cả Thang và Quy', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

-- INV-09: BoPhan tự làm cha (CK_BoPhan_KhongTuLamCha)
BEGIN TRAN;
BEGIN TRY
    UPDATE dbo.BoPhan SET BoPhanChaId = Id WHERE Ma = 'FO';
    INSERT INTO @Results VALUES ('INV-09', N'BoPhan tự làm cha của chính nó', 'FAIL', 0, N'DB không chặn!');
END TRY
BEGIN CATCH
    INSERT INTO @Results VALUES ('INV-09', N'BoPhan tự làm cha của chính nó', 'PASS', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 200));
END CATCH;
IF @@TRANCOUNT > 0 ROLLBACK;

SELECT CaseId, Status, ErrNumber, Description FROM @Results ORDER BY CaseId;
GO
