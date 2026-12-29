BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [CanhBao] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [CoCanhBaoChan] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [CongChuan] decimal(6,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [CongHuongLuong] decimal(6,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [CongThucTe] decimal(6,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [DoanPhi] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [HeSoHieuQua] decimal(4,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [LuongHieuQua] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [ThuNhapMienThue] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [ThucLinhLuong] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [TienSVCChiRieng] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [TongKhauTruKhac] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [TongLuongThoiGian] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [TongOT] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [TongPhuCap] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [TongSVC] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD [TongThuongKhac] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [HinhThucChiSVC] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [LyDoTraLai] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [NguoiKhoaId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [NguoiTrinhId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [SoNhanVien] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [ThamSoSnapshot] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [ThoiDiemTrinh] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [TongBaoHiemNLD] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [TongSVCChiRieng] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [TongThuNhap] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD [TongThueTNCN] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    CREATE TABLE [LichSuBangLuong] (
        [Id] int NOT NULL IDENTITY,
        [BangLuongId] int NOT NULL,
        [HanhDong] int NOT NULL,
        [TuTrangThai] int NULL,
        [DenTrangThai] int NOT NULL,
        [NguoiThucHienId] int NOT NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        [ThongTinThem] nvarchar(max) NULL,
        CONSTRAINT [PK_LichSuBangLuong] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LichSuBangLuong_BangLuong_BangLuongId] FOREIGN KEY ([BangLuongId]) REFERENCES [BangLuong] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    CREATE INDEX [IX_BangLuongChiTiet_BangLuongId_BoPhanId] ON [BangLuongChiTiet] ([BangLuongId], [BoPhanId]) INCLUDE ([ThucLinh], [TongThuNhap]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    CREATE INDEX [IX_BangLuong_NguoiKhoaId] ON [BangLuong] ([NguoiKhoaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    CREATE INDEX [IX_BangLuong_NguoiTrinhId] ON [BangLuong] ([NguoiTrinhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    CREATE INDEX [IX_LichSuBangLuong_BangLuongId_ThoiDiem] ON [LichSuBangLuong] ([BangLuongId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD CONSTRAINT [FK_BangLuong_NguoiDung_NguoiKhoaId] FOREIGN KEY ([NguoiKhoaId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    ALTER TABLE [BangLuong] ADD CONSTRAINT [FK_BangLuong_NguoiDung_NguoiTrinhId] FOREIGN KEY ([NguoiTrinhId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229031014_MoRongBangLuong'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261229031014_MoRongBangLuong', N'10.0.16');
END;

COMMIT;
GO

