/* =============================================================================
   m6a_don_luong_seed_td.sql
   Mục đích : Gỡ CHỈ phần dữ liệu lương test 'seed-td' xung đột với seed Module 6 đợt 6A
              (migration ThemCauHinhVaBienDongLuong: khoản lương hệ thống Id 1–28, biểu thuế 2026).
   Phạm vi  : KhoanLuongDong, BangLuongChiTiet, BangLuong, BienDongLuong, KhoanLuong, BieuThueTNCN
              có NguoiTao = 'seed-td'. GIỮ NGUYÊN mọi dữ liệu khác (NV, HĐ, công, phép, KyLuong, BH…).
   Môi trường: CHỈ HotelHR_Dev. Chạy TRƯỚC khi áp migration 6A.
   Chạy     : sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -f 65001 -d HotelHR_Dev -i database\seed\m6a_don_luong_seed_td.sql
   Ghi chú  : Bảng lương test 11/2026 bị xóa; kỳ 11/2026 giữ nguyên trạng thái. 01_master.sql / 03_finance.sql
              cần cập nhật theo mã khoản mới (module-6/03 §5) trước khi chạy lại.
   ============================================================================= */
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'HotelHR_Dev'
BEGIN
    RAISERROR(N'Script chỉ chạy trên HotelHR_Dev.', 16, 1);
    RETURN;
END;

DECLARE @Tag NVARCHAR(100) = N'seed-td';

-- Chặn nếu có dữ liệu KHÔNG phải seed-td phụ thuộc các khoản / bảng sắp xóa.
IF EXISTS (SELECT 1 FROM dbo.KhoanLuongDong d JOIN dbo.KhoanLuong k ON k.Id = d.KhoanLuongId
           WHERE k.NguoiTao = @Tag AND d.NguoiTao <> @Tag)
   OR EXISTS (SELECT 1 FROM dbo.BienDongLuong b JOIN dbo.KhoanLuong k ON k.Id = b.KhoanLuongId
              WHERE k.NguoiTao = @Tag AND b.NguoiTao <> @Tag)
   OR EXISTS (SELECT 1 FROM dbo.BangLuongChiTiet c JOIN dbo.BangLuong l ON l.Id = c.BangLuongId
              WHERE l.NguoiTao = @Tag AND c.NguoiTao <> @Tag)
BEGIN
    RAISERROR(N'Có dữ liệu ngoài seed-td tham chiếu khoản / bảng lương seed-td – dừng, không xóa gì.', 16, 1);
    RETURN;
END;

BEGIN TRANSACTION;

DELETE d FROM dbo.KhoanLuongDong d WHERE d.NguoiTao = @Tag;
PRINT CONCAT(N'KhoanLuongDong   : ', @@ROWCOUNT);
DELETE FROM dbo.BangLuongChiTiet WHERE NguoiTao = @Tag;
PRINT CONCAT(N'BangLuongChiTiet : ', @@ROWCOUNT);
DELETE FROM dbo.BangLuong WHERE NguoiTao = @Tag;
PRINT CONCAT(N'BangLuong        : ', @@ROWCOUNT);
DELETE FROM dbo.BienDongLuong WHERE NguoiTao = @Tag;
PRINT CONCAT(N'BienDongLuong    : ', @@ROWCOUNT);
DELETE FROM dbo.KhoanLuong WHERE NguoiTao = @Tag;
PRINT CONCAT(N'KhoanLuong       : ', @@ROWCOUNT);
DELETE FROM dbo.BieuThueTNCN WHERE NguoiTao = @Tag;
PRINT CONCAT(N'BieuThueTNCN     : ', @@ROWCOUNT);

-- Bảng trống ⇒ đặt lại identity để seed HasData (Id tường minh) không vướng giá trị cũ.
IF NOT EXISTS (SELECT 1 FROM dbo.KhoanLuong) DBCC CHECKIDENT ('dbo.KhoanLuong', RESEED, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.BieuThueTNCN) DBCC CHECKIDENT ('dbo.BieuThueTNCN', RESEED, 0);

COMMIT TRANSACTION;
PRINT N'Đã gỡ phần lương seed-td. Áp migration 6A tiếp theo.';
