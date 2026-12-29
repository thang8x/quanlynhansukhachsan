BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    ALTER TABLE [BienDongLuong] ADD [KyGocId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [CanTinhLai] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    CREATE TABLE [HeSoHieuQuaThang] (
        [Id] int NOT NULL IDENTITY,
        [KyLuongId] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [HeSo] decimal(4,2) NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HeSoHieuQuaThang] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HeSoHieuQuaThang_HeSo] CHECK ([HeSo] BETWEEN 0 AND 2),
        CONSTRAINT [FK_HeSoHieuQuaThang_KyLuong_KyLuongId] FOREIGN KEY ([KyLuongId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HeSoHieuQuaThang_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Bac', N'DaXoa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'ThuNhapDen', N'ThuNhapTu', N'ThueSuat') AND [object_id] = OBJECT_ID(N'[BieuThueTNCN]'))
        SET IDENTITY_INSERT [BieuThueTNCN] ON;
    EXEC(N'INSERT INTO [BieuThueTNCN] ([Id], [Bac], [DaXoa], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao], [ThuNhapDen], [ThuNhapTu], [ThueSuat])
    VALUES (1, 1, CAST(0 AS bit), NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 10000000.0, 0.0, 5.0),
    (2, 2, CAST(0 AS bit), NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 30000000.0, 10000000.0, 10.0),
    (3, 3, CAST(0 AS bit), NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 60000000.0, 30000000.0, 20.0),
    (4, 4, CAST(0 AS bit), NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 100000000.0, 60000000.0, 30.0),
    (5, 5, CAST(0 AS bit), NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 100000000.0, 35.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Bac', N'DaXoa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'ThuNhapDen', N'ThuNhapTu', N'ThueSuat') AND [object_id] = OBJECT_ID(N'[BieuThueTNCN]'))
        SET IDENTITY_INSERT [BieuThueTNCN] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CachTinh', N'ChiuThue', N'CongThuc', N'DaXoa', N'DangHoatDong', N'LaHeThong', N'Loai', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'ThuTuHienThi', N'TinhBaoHiem') AND [object_id] = OBJECT_ID(N'[KhoanLuong]'))
        SET IDENTITY_INSERT [KhoanLuong] ON;
    EXEC(N'INSERT INTO [KhoanLuong] ([Id], [CachTinh], [ChiuThue], [CongThuc], [DaXoa], [DangHoatDong], [LaHeThong], [Loai], [Ma], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [ThuTuHienThi], [TinhBaoHiem])
    VALUES (1, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''LUONG_TG'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lương thời gian'', 10, CAST(0 AS bit)),
    (2, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''LUONG_HQ'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lương hiệu quả'', 20, CAST(0 AS bit)),
    (3, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''OT_150'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Làm thêm ngày thường'', 30, CAST(0 AS bit)),
    (4, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''OT_200'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Làm thêm ngày nghỉ tuần'', 31, CAST(0 AS bit)),
    (5, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''OT_300'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Làm thêm ngày lễ, Tết'', 32, CAST(0 AS bit)),
    (6, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''OT_DEM'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Làm thêm ban đêm'', 33, CAST(0 AS bit)),
    (7, 2, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''OT_CHENH_NGHI_BU'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chênh lệch làm thêm nghỉ bù'', 34, CAST(0 AS bit)),
    (8, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''PC_DEM'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp làm đêm'', 40, CAST(0 AS bit)),
    (9, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''PC_AN_CA'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp ăn ca'', 50, CAST(0 AS bit)),
    (10, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''PC_XANG_XE'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp xăng xe'', 51, CAST(0 AS bit)),
    (11, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''PC_DIEN_THOAI'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp điện thoại'', 52, CAST(0 AS bit)),
    (12, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''PC_TRACH_NHIEM'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp trách nhiệm'', 53, CAST(1 AS bit)),
    (13, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''PC_DOC_HAI'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp độc hại'', 54, CAST(1 AS bit)),
    (14, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''PC_NGOAI_NGU'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp ngoại ngữ'', 55, CAST(0 AS bit)),
    (15, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''SVC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Service charge'', 70, CAST(0 AS bit)),
    (16, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''THANH_TOAN_PHEP'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Thanh toán phép năm chưa nghỉ'', 80, CAST(0 AS bit)),
    (17, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''THANH_TOAN_NGHI_BU'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Thanh toán giờ nghỉ bù'', 81, CAST(0 AS bit)),
    (18, 2, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''QUY_DOI_PHEP_TON'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Quy đổi tiền phép tồn'', 82, CAST(0 AS bit)),
    (19, 3, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''THUONG'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Thưởng'', 90, CAST(0 AS bit)),
    (20, 3, CAST(1 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''TRUY_LINH'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Truy lĩnh'', 91, CAST(0 AS bit)),
    (21, 1, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 1, N''HOAN_THUE'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hoàn thuế TNCN'', 92, CAST(0 AS bit)),
    (22, 1, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 2, N''BH_NLD'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''BHXH, BHYT, BHTN người lao động'', 100, CAST(0 AS bit)),
    (23, 1, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 2, N''THUE_TNCN'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Thuế TNCN'', 110, CAST(0 AS bit)),
    (24, 1, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 2, N''DOAN_PHI'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Đoàn phí công đoàn'', 120, CAST(0 AS bit)),
    (25, 3, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 2, N''TAM_UNG'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tạm ứng'', 130, CAST(0 AS bit)),
    (26, 3, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 2, N''TRUY_THU'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Truy thu'', 131, CAST(0 AS bit)),
    (27, 1, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 2, N''TRUY_THU_THUE'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Truy thu thuế TNCN'', 132, CAST(0 AS bit)),
    (28, 3, CAST(0 AS bit), NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), 2, N''KHAU_TRU_KHAC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khấu trừ khác'', 133, CAST(0 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CachTinh', N'ChiuThue', N'CongThuc', N'DaXoa', N'DangHoatDong', N'LaHeThong', N'Loai', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'ThuTuHienThi', N'TinhBaoHiem') AND [object_id] = OBJECT_ID(N'[KhoanLuong]'))
        SET IDENTITY_INSERT [KhoanLuong] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] ON;
    EXEC(N'INSERT INTO [ThamSoHeThong] ([Id], [DaXoa], [GiaTri], [Ma], [MoTa], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao])
    VALUES (56, CAST(0 AS bit), N''2340000'', N''LUONG_CO_SO'', N''Mức lương cơ sở (trần BHXH, BHYT; trần đoàn phí)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (57, CAST(0 AS bit), N''20'', N''BH_TRAN_HE_SO'', N''Trần lương đóng BH = hệ số × lương cơ sở / lương tối thiểu vùng'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (58, CAST(0 AS bit), N''8'', N''BH_TY_LE_BHXH_NLD'', N''Tỷ lệ BHXH người lao động (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (59, CAST(0 AS bit), N''1.5'', N''BH_TY_LE_BHYT_NLD'', N''Tỷ lệ BHYT người lao động (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (60, CAST(0 AS bit), N''1'', N''BH_TY_LE_BHTN_NLD'', N''Tỷ lệ BHTN người lao động (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (61, CAST(0 AS bit), N''17.5'', N''BH_TY_LE_BHXH_DN'', N''Tỷ lệ BHXH doanh nghiệp (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (62, CAST(0 AS bit), N''3'', N''BH_TY_LE_BHYT_DN'', N''Tỷ lệ BHYT doanh nghiệp (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (63, CAST(0 AS bit), N''1'', N''BH_TY_LE_BHTN_DN'', N''Tỷ lệ BHTN doanh nghiệp (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (64, CAST(0 AS bit), N''15500000'', N''THUE_GIAM_TRU_BAN_THAN'', N''Giảm trừ gia cảnh bản thân (đồng / tháng)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (65, CAST(0 AS bit), N''6200000'', N''THUE_GIAM_TRU_NPT'', N''Giảm trừ mỗi người phụ thuộc (đồng / tháng)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (66, CAST(0 AS bit), N''20'', N''THUE_TY_LE_KHONG_CU_TRU'', N''Thuế suất cá nhân không cư trú (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (67, CAST(0 AS bit), N''10'', N''THUE_TY_LE_KHAU_TRU_10'', N''Tỷ lệ khấu trừ HĐ dưới 3 tháng / thời vụ (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (68, CAST(0 AS bit), N''2000000'', N''THUE_NGUONG_KHAU_TRU_10'', N''Ngưỡng thu nhập áp khấu trừ 10% (đồng / lần chi)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (69, CAST(0 AS bit), N''true'', N''DOAN_PHI_BAT'', N''Khấu trừ đoàn phí công đoàn (true/false)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (70, CAST(0 AS bit), N''1'', N''DOAN_PHI_TY_LE'', N''Tỷ lệ đoàn phí trên lương đóng BH (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (71, CAST(0 AS bit), N''234000'', N''DOAN_PHI_TRAN'', N''Mức đoàn phí tối đa (đồng / tháng)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (72, CAST(0 AS bit), N''false'', N''LUONG_TRU_DI_MUON'', N''Trừ lương theo phút đi muộn / về sớm (true/false)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (73, CAST(0 AS bit), N''5000'', N''LUONG_IMPORT_TOI_DA_DONG'', N''Số dòng tối đa một tệp import biến động lương'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (74, CAST(0 AS bit), N''12'', N''LUONG_BAO_CAO_TOI_DA_KY'', N''Số kỳ tối đa một báo cáo quỹ lương'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (75, CAST(0 AS bit), N''GOP_KY_LUONG'', N''SVC_HINH_THUC_CHI_TRA'', N''Hình thức chi service charge: GOP_KY_LUONG / CHI_RIENG'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (76, CAST(0 AS bit), N''2530000'', N''LUONG_CO_SO'', N''Mức lương cơ sở (trần BHXH, BHYT; trần đoàn phí)'', NULL, ''2026-07-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (77, CAST(0 AS bit), N''253000'', N''DOAN_PHI_TRAN'', N''Mức đoàn phí tối đa (đồng / tháng)'', NULL, ''2026-07-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] ON;
    EXEC(N'INSERT INTO [VaiTroQuyen] ([Id], [DaXoa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [PhamVi], [QuyenId], [VaiTroId])
    VALUES (141, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 29, 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    CREATE INDEX [IX_BienDongLuong_KyGocId] ON [BienDongLuong] ([KyGocId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    EXEC(N'ALTER TABLE [BienDongLuong] ADD CONSTRAINT [CK_BienDongLuong_SoTien] CHECK ([SoTien] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HeSoHieuQuaThang_KyLuongId_NhanVienId] ON [HeSoHieuQuaThang] ([KyLuongId], [NhanVienId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    CREATE INDEX [IX_HeSoHieuQuaThang_NhanVienId] ON [HeSoHieuQuaThang] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    ALTER TABLE [BienDongLuong] ADD CONSTRAINT [FK_BienDongLuong_KyLuong_KyGocId] FOREIGN KEY ([KyGocId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228025305_ThemCauHinhVaBienDongLuong'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261228025305_ThemCauHinhVaBienDongLuong', N'10.0.16');
END;

COMMIT;
GO

