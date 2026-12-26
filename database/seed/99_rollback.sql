/*
==============================================================================
  HOTEL HRMS - SAFE ROLLBACK SCRIPT: 99_rollback.sql
  Môi trường : CHỈ HotelHR_Dev
  Mục đích   : Gỡ BỎ CHỈ dữ liệu test do bộ script seed-td tạo ra (tiền tố TD /
               NguoiTao = 'seed-td'). GIỮ NGUYÊN NV000001, HD-2026-00001,
               dữ liệu HasData gốc và mọi bản ghi người dùng tạo thủ công.
  CẢNH BÁO   : CHỈ chạy khi muốn dọn sạch bộ Test Data để seed lại từ đầu.
  Chạy bằng  : sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -d HotelHR_Dev -i 99_rollback.sql
==============================================================================
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;

IF DB_NAME() <> N'HotelHR_Dev'
BEGIN
    RAISERROR(N'STOP: Script 99_rollback.sql chỉ được phép chạy trên HotelHR_Dev.', 16, 1);
    RETURN;
END;

DECLARE @Tag NVARCHAR(100) = N'seed-td';

BEGIN TRY
BEGIN TRANSACTION;

-- 1. Ngắt các liên kết ngược & vòng FK trước khi xóa bản ghi TD
UPDATE dbo.NguoiDung SET NhanVienId = NULL WHERE NhanVienId IN (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien LIKE 'TD%' AND NguoiTao = @Tag);
UPDATE dbo.BoPhan SET TruongBoPhanId = NULL WHERE TruongBoPhanId IN (SELECT Id FROM dbo.NhanVien WHERE MaNhanVien LIKE 'TD%' AND NguoiTao = @Tag);
UPDATE dbo.QuyetDinhNhanSu SET PhuLucHopDongId = NULL WHERE NguoiTao = @Tag;
UPDATE dbo.NhanVien SET HoSoTuyenDungId = NULL, QuanLyTrucTiepId = NULL WHERE MaNhanVien LIKE 'TD%' AND NguoiTao = @Tag;
UPDATE dbo.HoSoTuyenDung SET NhanVienId = NULL, QuyetDinhTiepNhanId = NULL, HoSoGocId = NULL, NhanVienCuId = NULL WHERE MaHoSo LIKE 'TDHS%' AND NguoiTao = @Tag;
UPDATE dbo.HopDong SET HopDongTruocId = NULL, QuyetDinhChamDutId = NULL, LichSuInDaKyId = NULL WHERE SoHopDong LIKE 'TD-HD-%' AND NguoiTao = @Tag;
UPDATE dbo.NguoiPhuThuoc SET HoSoKeKhaiId = NULL WHERE NguoiTao = @Tag;

-- 2. Xóa FINANCE (từ con -> cha)
DELETE FROM dbo.ChungTuKhauTruThue WHERE NguoiTao = @Tag;
DELETE FROM dbo.QuyetToanThueChiTiet WHERE NguoiTao = @Tag;
DELETE FROM dbo.HoSoThueNam WHERE NguoiTao = @Tag;
DELETE FROM dbo.BangDongBaoHiemChiTiet WHERE NguoiTao = @Tag;
DELETE FROM dbo.BangDongBaoHiem WHERE NguoiTao = @Tag;
DELETE FROM dbo.HoSoHuongCheDo WHERE NguoiTao = @Tag;
DELETE FROM dbo.BienDongBaoHiem WHERE NguoiTao = @Tag;
DELETE FROM dbo.HoSoKeKhai WHERE NguoiTao = @Tag;
DELETE FROM dbo.KhoanLuongDong WHERE NguoiTao = @Tag;
DELETE FROM dbo.BangLuongChiTiet WHERE NguoiTao = @Tag;
DELETE FROM dbo.BangLuong WHERE NguoiTao = @Tag;
DELETE FROM dbo.BienDongLuong WHERE NguoiTao = @Tag;

-- 3. Xóa OPERATION (Bảng công, Đơn từ, Chấm công, Lịch, Hợp đồng, Quyết định, Tuyển dụng)
DELETE FROM dbo.BangCong WHERE NguoiTao = @Tag;
DELETE FROM dbo.XacNhanBangCongBoPhan WHERE NguoiTao = @Tag;
DELETE FROM dbo.SoDuNghi WHERE NguoiTao = @Tag;
DELETE FROM dbo.LichSuDuyet WHERE NguoiTao = @Tag;
DELETE FROM dbo.PhieuOTPhanDoan WHERE NguoiTao = @Tag;
DELETE FROM dbo.DonNghiPhepNgay WHERE NguoiTao = @Tag;
DELETE FROM dbo.DonTu WHERE NguoiTao = @Tag;
DELETE FROM dbo.KyPhepNamNhanVien WHERE NguoiTao = @Tag;
DELETE FROM dbo.KyPhepNam WHERE NguoiTao = @Tag AND Nam <> 2026;
DELETE FROM dbo.NgayCong WHERE NguoiTao = @Tag;
DELETE FROM dbo.LogChamCong WHERE NguoiTao = @Tag;
DELETE FROM dbo.LichSuImportChamCong WHERE NguoiTao = @Tag;
DELETE FROM dbo.LichLamViec WHERE NguoiTao = @Tag;
DELETE FROM dbo.NgayNghiTuanKhaiBao WHERE NguoiTao = @Tag;

DELETE FROM dbo.LichSuInVanBan WHERE NguoiTao = @Tag;
DELETE FROM dbo.LichSuXuLyHopDong WHERE NguoiTao = @Tag;
DELETE FROM dbo.PhuLucPhuCapDeXuat WHERE NguoiTao = @Tag;
DELETE FROM dbo.HopDongPhuCap WHERE NguoiTao = @Tag;
DELETE FROM dbo.PhuLucHopDong WHERE NguoiTao = @Tag;
DELETE FROM dbo.HopDong WHERE NguoiTao = @Tag;

DELETE FROM dbo.LichSuCongTac WHERE NguoiTao = @Tag;
DELETE FROM dbo.BoNhiemChucVu WHERE NguoiTao = @Tag;
DELETE FROM dbo.QuyetDinhPhuCap WHERE NguoiTao = @Tag;
DELETE FROM dbo.QuyetDinhNhanSu WHERE NguoiTao = @Tag;

DELETE FROM dbo.LichSuXuLyTuyenDung WHERE NguoiTao = @Tag;
DELETE FROM dbo.DeNghiTuyenDung WHERE NguoiTao = @Tag;
DELETE FROM dbo.PhongVanDanhGia WHERE NguoiTao = @Tag;
DELETE FROM dbo.PhongVanUngVien WHERE NguoiTao = @Tag;
DELETE FROM dbo.HoSoTuyenDungTep WHERE NguoiTao = @Tag;
DELETE FROM dbo.HoSoTuyenDungChungChi WHERE NguoiTao = @Tag;
DELETE FROM dbo.HoSoTuyenDung WHERE NguoiTao = @Tag;
DELETE FROM dbo.PhieuNhuCauTuyenDung WHERE NguoiTao = @Tag;

-- 4. Xóa MASTER (chỉ dòng có NguoiTao = 'seed-td')
DELETE FROM dbo.TaiLieu WHERE NguoiTao = @Tag;
DELETE FROM dbo.ChungChi WHERE NguoiTao = @Tag;
DELETE FROM dbo.NguoiPhuThuoc WHERE NguoiTao = @Tag;
DELETE FROM dbo.NhanVien WHERE NguoiTao = @Tag;
DELETE FROM dbo.KyLuong WHERE NguoiTao = @Tag;
DELETE FROM dbo.BieuThueTNCN WHERE NguoiTao = @Tag;
DELETE FROM dbo.KhoanLuong WHERE NguoiTao = @Tag;
DELETE FROM dbo.DinhBien WHERE NguoiTao = @Tag;
DELETE FROM dbo.Kip WHERE NguoiTao = @Tag;
DELETE FROM dbo.MauXoayVongChiTiet WHERE NguoiTao = @Tag;
DELETE FROM dbo.MauXoayVong WHERE NguoiTao = @Tag;
DELETE FROM dbo.NgayLe WHERE NguoiTao = @Tag;
DELETE FROM dbo.CaDoanGio WHERE NguoiTao = @Tag;
DELETE FROM dbo.Ca WHERE NguoiTao = @Tag;
DELETE FROM dbo.MauVanBanPhienBan WHERE NguoiTao = @Tag;
DELETE FROM dbo.MauVanBan WHERE NguoiTao = @Tag;
DELETE FROM dbo.NguoiKyDaiDien WHERE NguoiTao = @Tag;

-- Khôi phục CapBac về 0 nếu chính seed-td đã cập nhật
UPDATE dbo.CapBac
SET LuongToiThieu = 0, LuongToiDa = 0, HeSoDiemSVC = 0, NgayCapNhat = NULL, NguoiCapNhat = NULL
WHERE NguoiCapNhat = @Tag;

COMMIT TRANSACTION;
PRINT N'99_rollback.sql hoàn tất: đã gỡ toàn bộ bản ghi seed-td.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE(), @ErrLine INT = ERROR_LINE();
    RAISERROR(N'Lỗi 99_rollback.sql tại dòng %d: %s', 16, 1, @ErrLine, @ErrMsg);
END CATCH;
GO
