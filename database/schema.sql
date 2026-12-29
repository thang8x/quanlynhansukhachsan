IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] int NOT NULL IDENTITY,
        [HoTen] nvarchar(200) NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [AuditLog] (
        [Id] bigint NOT NULL IDENTITY,
        [ThoiDiem] datetime2 NOT NULL,
        [NguoiThucHien] nvarchar(256) NULL,
        [TenBang] nvarchar(128) NOT NULL,
        [KhoaChinh] nvarchar(64) NOT NULL,
        [HanhDong] int NOT NULL,
        [GiaTriCu] nvarchar(max) NULL,
        [GiaTriMoi] nvarchar(max) NULL,
        CONSTRAINT [PK_AuditLog] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [ThamSoHeThong] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(100) NOT NULL,
        [GiaTri] nvarchar(1000) NOT NULL,
        [NgayHieuLuc] date NOT NULL,
        [MoTa] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ThamSoHeThong] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE TABLE [RefreshToken] (
        [Id] int NOT NULL IDENTITY,
        [NguoiDungId] int NOT NULL,
        [TokenHash] nvarchar(128) NOT NULL,
        [TaoLuc] datetime2 NOT NULL,
        [HetHanLuc] datetime2 NOT NULL,
        [ThuHoiLuc] datetime2 NULL,
        CONSTRAINT [PK_RefreshToken] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefreshToken_AspNetUsers_NguoiDungId] FOREIGN KEY ([NguoiDungId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AuditLog_TenBang_KhoaChinh] ON [AuditLog] ([TenBang], [KhoaChinh]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AuditLog_ThoiDiem] ON [AuditLog] ([ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_RefreshToken_NguoiDungId] ON [RefreshToken] ([NguoiDungId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefreshToken_TokenHash] ON [RefreshToken] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ThamSoHeThong_Ma_NgayHieuLuc] ON [ThamSoHeThong] ([Ma], [NgayHieuLuc]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217031705_KhoiTao'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217031705_KhoiTao', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [NhanVienId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [BieuThueTNCN] (
        [Id] int NOT NULL IDENTITY,
        [NgayHieuLuc] date NOT NULL,
        [Bac] int NOT NULL,
        [ThuNhapTu] decimal(18,2) NOT NULL,
        [ThuNhapDen] decimal(18,2) NULL,
        [ThueSuat] decimal(18,2) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BieuThueTNCN] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BieuThueTNCN_Bac] CHECK ([Bac] >= 1),
        CONSTRAINT [CK_BieuThueTNCN_KhoangThuNhap] CHECK ([ThuNhapTu] >= 0 AND ([ThuNhapDen] IS NULL OR [ThuNhapDen] > [ThuNhapTu])),
        CONSTRAINT [CK_BieuThueTNCN_ThueSuat] CHECK ([ThueSuat] BETWEEN 0 AND 100)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [CapBac] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(20) NOT NULL,
        [Ten] nvarchar(100) NOT NULL,
        [Bac] int NOT NULL,
        [LuongToiThieu] decimal(18,2) NOT NULL,
        [LuongToiDa] decimal(18,2) NOT NULL,
        [HeSoDiemSVC] decimal(18,2) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_CapBac] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_CapBac_Bac] CHECK ([Bac] >= 1),
        CONSTRAINT [CK_CapBac_HeSoDiemSVC] CHECK ([HeSoDiemSVC] >= 0),
        CONSTRAINT [CK_CapBac_KhungLuong] CHECK ([LuongToiThieu] >= 0 AND [LuongToiDa] >= [LuongToiThieu])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [KhoanLuong] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(30) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [Loai] int NOT NULL,
        [ChiuThue] bit NOT NULL,
        [TinhBaoHiem] bit NOT NULL,
        [CachTinh] int NOT NULL,
        [CongThuc] nvarchar(1000) NULL,
        [ThuTuHienThi] int NOT NULL,
        [LaHeThong] bit NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_KhoanLuong] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [KyLuong] (
        [Id] int NOT NULL IDENTITY,
        [Nam] int NOT NULL,
        [Thang] int NOT NULL,
        [TuNgay] date NOT NULL,
        [DenNgay] date NOT NULL,
        [TrangThai] int NOT NULL,
        [HanXacNhanCong] date NULL,
        [ThoiDiemChotCong] datetime2 NULL,
        [QuyServiceCharge] decimal(18,2) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_KyLuong] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_KyLuong_KhoangNgay] CHECK ([DenNgay] >= [TuNgay]),
        CONSTRAINT [CK_KyLuong_QuySVC] CHECK ([QuyServiceCharge] >= 0),
        CONSTRAINT [CK_KyLuong_Thang] CHECK ([Thang] BETWEEN 1 AND 12)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [LichSuImportChamCong] (
        [Id] int NOT NULL IDENTITY,
        [TenFile] nvarchar(255) NOT NULL,
        [SoDongHopLe] int NOT NULL,
        [SoDongLoi] int NOT NULL,
        [ChiTietLoi] nvarchar(max) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LichSuImportChamCong] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LichSuImportChamCong_SoDong] CHECK ([SoDongHopLe] >= 0 AND [SoDongLoi] >= 0)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [LoaiPhuCap] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(20) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [ChiuThue] bit NOT NULL,
        [TinhBaoHiem] bit NOT NULL,
        [CachTinh] int NOT NULL,
        [MucMienThue] decimal(18,2) NULL,
        [DangHoatDong] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LoaiPhuCap] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LoaiPhuCap_MucMienThue] CHECK ([MucMienThue] IS NULL OR [MucMienThue] >= 0)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [NgayLe] (
        [Id] int NOT NULL IDENTITY,
        [Ngay] date NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_NgayLe] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [BangLuong] (
        [Id] int NOT NULL IDENTITY,
        [KyLuongId] int NOT NULL,
        [TrangThai] int NOT NULL,
        [ThoiDiemTinh] datetime2 NULL,
        [NguoiDuyetId] int NULL,
        [ThoiDiemDuyet] datetime2 NULL,
        [ThoiDiemKhoa] datetime2 NULL,
        [TongThucLinh] decimal(18,2) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BangLuong] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BangLuong_AspNetUsers_NguoiDuyetId] FOREIGN KEY ([NguoiDuyetId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BangLuong_KyLuong_KyLuongId] FOREIGN KEY ([KyLuongId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [BangCong] (
        [Id] int NOT NULL IDENTITY,
        [KyLuongId] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [NhomLaoDong] int NOT NULL,
        [TrangThai] int NOT NULL,
        [CongChuan] decimal(18,2) NOT NULL,
        [CongThucTe] decimal(18,2) NOT NULL,
        [CongPhepNam] decimal(18,2) NOT NULL,
        [CongNghiBu] decimal(18,2) NOT NULL,
        [CongNghiLe] decimal(18,2) NOT NULL,
        [CongViecRiengCoLuong] decimal(18,2) NOT NULL,
        [CongKhongLuong] decimal(18,2) NOT NULL,
        [CongOmDauThaiSan] decimal(18,2) NOT NULL,
        [CongVangKhongPhep] decimal(18,2) NOT NULL,
        [TongPhutDiMuon] int NOT NULL,
        [TongPhutVeSom] int NOT NULL,
        [GioLamThucTe] decimal(18,2) NOT NULL,
        [GioDem] decimal(18,2) NOT NULL,
        [GioOT150] decimal(18,2) NOT NULL,
        [GioOT200] decimal(18,2) NOT NULL,
        [GioOT300] decimal(18,2) NOT NULL,
        [GioOTDem] decimal(18,2) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BangCong] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BangCong_SoKhongAm] CHECK ([CongChuan] >= 0 AND [CongThucTe] >= 0 AND [TongPhutDiMuon] >= 0 AND [TongPhutVeSom] >= 0 AND [GioOT150] >= 0 AND [GioOT200] >= 0 AND [GioOT300] >= 0 AND [GioOTDem] >= 0),
        CONSTRAINT [FK_BangCong_KyLuong_KyLuongId] FOREIGN KEY ([KyLuongId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [BangLuongChiTiet] (
        [Id] int NOT NULL IDENTITY,
        [BangLuongId] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [HopDongId] int NOT NULL,
        [BoPhanId] int NOT NULL,
        [ChucDanhId] int NOT NULL,
        [NhomLaoDong] int NOT NULL,
        [HinhThucTraLuong] int NOT NULL,
        [LuongCoBan] decimal(18,2) NOT NULL,
        [LuongDongBaoHiem] decimal(18,2) NOT NULL,
        [NgayCongChuan] decimal(18,2) NOT NULL,
        [DonGiaNgay] decimal(18,2) NOT NULL,
        [DonGiaGio] decimal(18,2) NOT NULL,
        [SoNguoiPhuThuoc] int NOT NULL,
        [NganHang] nvarchar(100) NULL,
        [SoTaiKhoan] nvarchar(30) NULL,
        [TongThuNhap] decimal(18,2) NOT NULL,
        [ThuNhapChiuThue] decimal(18,2) NOT NULL,
        [ThuNhapTinhThue] decimal(18,2) NOT NULL,
        [KhauTruBaoHiem] decimal(18,2) NOT NULL,
        [ThueTNCN] decimal(18,2) NOT NULL,
        [ThucLinh] decimal(18,2) NOT NULL,
        [ThamSoSnapshot] nvarchar(max) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BangLuongChiTiet] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BangLuongChiTiet_SoKhongAm] CHECK ([LuongCoBan] >= 0 AND [LuongDongBaoHiem] >= 0 AND [KhauTruBaoHiem] >= 0 AND [ThueTNCN] >= 0 AND [SoNguoiPhuThuoc] >= 0),
        CONSTRAINT [FK_BangLuongChiTiet_BangLuong_BangLuongId] FOREIGN KEY ([BangLuongId]) REFERENCES [BangLuong] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [KhoanLuongDong] (
        [Id] int NOT NULL IDENTITY,
        [BangLuongChiTietId] int NOT NULL,
        [KhoanLuongId] int NOT NULL,
        [SoLuong] decimal(18,2) NULL,
        [DonGia] decimal(18,2) NULL,
        [HeSo] decimal(18,2) NULL,
        [SoTien] decimal(18,2) NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_KhoanLuongDong] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_KhoanLuongDong_BangLuongChiTiet_BangLuongChiTietId] FOREIGN KEY ([BangLuongChiTietId]) REFERENCES [BangLuongChiTiet] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_KhoanLuongDong_KhoanLuong_KhoanLuongId] FOREIGN KEY ([KhoanLuongId]) REFERENCES [KhoanLuong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [BienDongLuong] (
        [Id] int NOT NULL IDENTITY,
        [KyLuongId] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [KhoanLuongId] int NOT NULL,
        [SoTien] decimal(18,2) NOT NULL,
        [Nguon] int NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BienDongLuong] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BienDongLuong_KhoanLuong_KhoanLuongId] FOREIGN KEY ([KhoanLuongId]) REFERENCES [KhoanLuong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BienDongLuong_KyLuong_KyLuongId] FOREIGN KEY ([KyLuongId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [BoPhan] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(20) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [BoPhanChaId] int NULL,
        [TruongBoPhanId] int NULL,
        [VanHanh24x7] bit NOT NULL,
        [NhomLaoDongMacDinh] int NOT NULL,
        [HuongServiceCharge] bit NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BoPhan] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BoPhan_KhongTuLamCha] CHECK ([BoPhanChaId] IS NULL OR [BoPhanChaId] <> [Id]),
        CONSTRAINT [FK_BoPhan_BoPhan_BoPhanChaId] FOREIGN KEY ([BoPhanChaId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [Ca] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(10) NOT NULL,
        [Ten] nvarchar(100) NOT NULL,
        [BoPhanId] int NULL,
        [LaCaNghi] bit NOT NULL,
        [SoCongQuyDoi] decimal(18,2) NOT NULL,
        [PhutNghiGiuaCa] int NOT NULL,
        [NghiGiuaCaTinhCong] bit NOT NULL,
        [DungSaiDiMuonPhut] int NOT NULL,
        [DungSaiVeSomPhut] int NOT NULL,
        [MauHienThi] nvarchar(7) NULL,
        [DangHoatDong] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Ca] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Ca_SoKhongAm] CHECK ([SoCongQuyDoi] >= 0 AND [PhutNghiGiuaCa] >= 0 AND [DungSaiDiMuonPhut] >= 0 AND [DungSaiVeSomPhut] >= 0),
        CONSTRAINT [FK_Ca_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [ChucDanh] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(20) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [BoPhanId] int NOT NULL,
        [TrinhDoYeuCau] int NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ChucDanh] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ChucDanh_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [MauXoayVong] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(20) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [BoPhanId] int NULL,
        [SoNgayChuKy] int NOT NULL,
        [MoTa] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MauXoayVong] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_MauXoayVong_SoNgayChuKy] CHECK ([SoNgayChuKy] >= 1),
        CONSTRAINT [FK_MauXoayVong_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [XacNhanBangCongBoPhan] (
        [Id] int NOT NULL IDENTITY,
        [KyLuongId] int NOT NULL,
        [BoPhanId] int NOT NULL,
        [NguoiXacNhanId] int NOT NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_XacNhanBangCongBoPhan] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_XacNhanBangCongBoPhan_AspNetUsers_NguoiXacNhanId] FOREIGN KEY ([NguoiXacNhanId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_XacNhanBangCongBoPhan_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_XacNhanBangCongBoPhan_KyLuong_KyLuongId] FOREIGN KEY ([KyLuongId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [CaDoanGio] (
        [Id] int NOT NULL IDENTITY,
        [CaId] int NOT NULL,
        [ThuTu] int NOT NULL,
        [GioBatDau] time NOT NULL,
        [GioKetThuc] time NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_CaDoanGio] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_CaDoanGio_KhongRong] CHECK ([GioBatDau] <> [GioKetThuc]),
        CONSTRAINT [CK_CaDoanGio_ThuTu] CHECK ([ThuTu] >= 1),
        CONSTRAINT [FK_CaDoanGio_Ca_CaId] FOREIGN KEY ([CaId]) REFERENCES [Ca] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [DinhBien] (
        [Id] int NOT NULL IDENTITY,
        [BoPhanId] int NOT NULL,
        [CaId] int NOT NULL,
        [LoaiNgay] int NOT NULL,
        [SoNguoiToiThieu] int NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DinhBien] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DinhBien_SoNguoi] CHECK ([SoNguoiToiThieu] >= 0),
        CONSTRAINT [FK_DinhBien_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DinhBien_Ca_CaId] FOREIGN KEY ([CaId]) REFERENCES [Ca] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [Kip] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(20) NOT NULL,
        [Ten] nvarchar(100) NOT NULL,
        [BoPhanId] int NOT NULL,
        [MauXoayVongId] int NOT NULL,
        [NgayBatDauChuKy] date NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Kip] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Kip_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Kip_MauXoayVong_MauXoayVongId] FOREIGN KEY ([MauXoayVongId]) REFERENCES [MauXoayVong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [MauXoayVongChiTiet] (
        [Id] int NOT NULL IDENTITY,
        [MauXoayVongId] int NOT NULL,
        [NgayThu] int NOT NULL,
        [CaId] int NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MauXoayVongChiTiet] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_MauXoayVongChiTiet_NgayThu] CHECK ([NgayThu] >= 1),
        CONSTRAINT [FK_MauXoayVongChiTiet_Ca_CaId] FOREIGN KEY ([CaId]) REFERENCES [Ca] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MauXoayVongChiTiet_MauXoayVong_MauXoayVongId] FOREIGN KEY ([MauXoayVongId]) REFERENCES [MauXoayVong] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [NhanVien] (
        [Id] int NOT NULL IDENTITY,
        [MaNhanVien] nvarchar(10) NOT NULL,
        [HoTen] nvarchar(200) NOT NULL,
        [GioiTinh] int NOT NULL,
        [NgaySinh] date NOT NULL,
        [AnhDaiDien] nvarchar(500) NULL,
        [SoCCCD] nvarchar(12) NULL,
        [NgayCapCCCD] date NULL,
        [NoiCapCCCD] nvarchar(200) NULL,
        [MaSoThue] nvarchar(14) NULL,
        [SoSoBHXH] nvarchar(20) NULL,
        [SoDienThoai] nvarchar(15) NULL,
        [Email] nvarchar(256) NULL,
        [DiaChiThuongTru] nvarchar(500) NULL,
        [DiaChiTamTru] nvarchar(500) NULL,
        [LienHeKhanCapTen] nvarchar(200) NULL,
        [LienHeKhanCapSdt] nvarchar(15) NULL,
        [NganHang] nvarchar(100) NULL,
        [ChiNhanhNganHang] nvarchar(200) NULL,
        [SoTaiKhoan] nvarchar(30) NULL,
        [ChuTaiKhoan] nvarchar(200) NULL,
        [BoPhanId] int NOT NULL,
        [ChucDanhId] int NOT NULL,
        [CapBacId] int NULL,
        [QuanLyTrucTiepId] int NULL,
        [KipId] int NULL,
        [NgayVaoLam] date NOT NULL,
        [LoaiHinhLamViec] int NOT NULL,
        [NhomLaoDong] int NOT NULL,
        [TrangThai] int NOT NULL,
        [NgayNghiViec] date NULL,
        [LyDoNghiViec] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_NhanVien] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_NhanVien_NgayNghiViec] CHECK ([NgayNghiViec] IS NULL OR [NgayNghiViec] >= [NgayVaoLam]),
        CONSTRAINT [FK_NhanVien_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_NhanVien_CapBac_CapBacId] FOREIGN KEY ([CapBacId]) REFERENCES [CapBac] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_NhanVien_ChucDanh_ChucDanhId] FOREIGN KEY ([ChucDanhId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_NhanVien_Kip_KipId] FOREIGN KEY ([KipId]) REFERENCES [Kip] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_NhanVien_NhanVien_QuanLyTrucTiepId] FOREIGN KEY ([QuanLyTrucTiepId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [ChungChi] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [Loai] int NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [SoHieu] nvarchar(50) NULL,
        [NoiCap] nvarchar(200) NULL,
        [NgayCap] date NOT NULL,
        [NgayHetHan] date NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ChungChi] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChungChi_NgayHetHan] CHECK ([NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayCap]),
        CONSTRAINT [FK_ChungChi_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [HopDong] (
        [Id] int NOT NULL IDENTITY,
        [SoHopDong] nvarchar(50) NOT NULL,
        [NhanVienId] int NOT NULL,
        [Loai] int NOT NULL,
        [NgayKy] date NOT NULL,
        [NgayHieuLuc] date NOT NULL,
        [NgayHetHan] date NULL,
        [ChucDanhId] int NOT NULL,
        [BoPhanId] int NOT NULL,
        [HinhThucTraLuong] int NOT NULL,
        [LuongCoBan] decimal(18,2) NOT NULL,
        [LuongDongBaoHiem] decimal(18,2) NOT NULL,
        [TrangThai] int NOT NULL,
        [HopDongTruocId] int NULL,
        [NgayChamDut] date NULL,
        [LyDoChamDut] nvarchar(500) NULL,
        [GhiChu] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HopDong] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HopDong_CoThoiHan] CHECK ([Loai] = 3 OR [NgayHetHan] IS NOT NULL),
        CONSTRAINT [CK_HopDong_Luong] CHECK ([LuongCoBan] >= 0 AND [LuongDongBaoHiem] >= 0),
        CONSTRAINT [CK_HopDong_NgayHetHan] CHECK ([NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayHieuLuc]),
        CONSTRAINT [FK_HopDong_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HopDong_ChucDanh_ChucDanhId] FOREIGN KEY ([ChucDanhId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HopDong_HopDong_HopDongTruocId] FOREIGN KEY ([HopDongTruocId]) REFERENCES [HopDong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HopDong_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [LichLamViec] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [Ngay] date NOT NULL,
        [CaId] int NOT NULL,
        [TrangThai] int NOT NULL,
        [KipId] int NULL,
        [BoPhanLamViecId] int NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LichLamViec] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LichLamViec_BoPhan_BoPhanLamViecId] FOREIGN KEY ([BoPhanLamViecId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichLamViec_Ca_CaId] FOREIGN KEY ([CaId]) REFERENCES [Ca] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichLamViec_Kip_KipId] FOREIGN KEY ([KipId]) REFERENCES [Kip] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichLamViec_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [LichSuCongTac] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [LoaiThayDoi] int NOT NULL,
        [NgayHieuLuc] date NOT NULL,
        [SoQuyetDinh] nvarchar(50) NULL,
        [BoPhanCuId] int NULL,
        [BoPhanMoiId] int NULL,
        [ChucDanhCuId] int NULL,
        [ChucDanhMoiId] int NULL,
        [CapBacCuId] int NULL,
        [CapBacMoiId] int NULL,
        [NhomLaoDongCu] int NULL,
        [NhomLaoDongMoi] int NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LichSuCongTac] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LichSuCongTac_BoPhan_BoPhanCuId] FOREIGN KEY ([BoPhanCuId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuCongTac_BoPhan_BoPhanMoiId] FOREIGN KEY ([BoPhanMoiId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuCongTac_CapBac_CapBacCuId] FOREIGN KEY ([CapBacCuId]) REFERENCES [CapBac] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuCongTac_CapBac_CapBacMoiId] FOREIGN KEY ([CapBacMoiId]) REFERENCES [CapBac] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuCongTac_ChucDanh_ChucDanhCuId] FOREIGN KEY ([ChucDanhCuId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuCongTac_ChucDanh_ChucDanhMoiId] FOREIGN KEY ([ChucDanhMoiId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuCongTac_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [LogChamCong] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [Nguon] int NOT NULL,
        [LichSuImportId] int NULL,
        [MaThietBi] nvarchar(50) NULL,
        [LyDo] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LogChamCong] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LogChamCong_LichSuImportChamCong_LichSuImportId] FOREIGN KEY ([LichSuImportId]) REFERENCES [LichSuImportChamCong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LogChamCong_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [NguoiPhuThuoc] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [HoTen] nvarchar(200) NOT NULL,
        [QuanHe] nvarchar(50) NOT NULL,
        [NgaySinh] date NULL,
        [MaSoThue] nvarchar(14) NULL,
        [SoCCCD] nvarchar(12) NULL,
        [GiamTruTuNgay] date NOT NULL,
        [GiamTruDenNgay] date NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_NguoiPhuThuoc] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_NguoiPhuThuoc_ThoiGianGiamTru] CHECK ([GiamTruDenNgay] IS NULL OR [GiamTruDenNgay] >= [GiamTruTuNgay]),
        CONSTRAINT [FK_NguoiPhuThuoc_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [TaiLieu] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [Loai] int NOT NULL,
        [TenFile] nvarchar(255) NOT NULL,
        [DuongDan] nvarchar(500) NOT NULL,
        [KieuNoiDung] nvarchar(100) NULL,
        [KichThuoc] bigint NOT NULL,
        [MoTa] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_TaiLieu] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_TaiLieu_KichThuoc] CHECK ([KichThuoc] >= 0),
        CONSTRAINT [FK_TaiLieu_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [PhuLucHopDong] (
        [Id] int NOT NULL IDENTITY,
        [HopDongId] int NOT NULL,
        [SoPhuLuc] nvarchar(50) NOT NULL,
        [NgayKy] date NOT NULL,
        [NgayHieuLuc] date NOT NULL,
        [LuongCoBanMoi] decimal(18,2) NULL,
        [LuongDongBaoHiemMoi] decimal(18,2) NULL,
        [ChucDanhMoiId] int NULL,
        [NoiDung] nvarchar(2000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PhuLucHopDong] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PhuLucHopDong_Luong] CHECK (([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0)),
        CONSTRAINT [FK_PhuLucHopDong_ChucDanh_ChucDanhMoiId] FOREIGN KEY ([ChucDanhMoiId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhuLucHopDong_HopDong_HopDongId] FOREIGN KEY ([HopDongId]) REFERENCES [HopDong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [NgayCong] (
        [Id] int NOT NULL IDENTITY,
        [LichLamViecId] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [Ngay] date NOT NULL,
        [GioVaoThucTe] datetime2 NULL,
        [GioRaThucTe] datetime2 NULL,
        [PhutDiMuon] int NOT NULL,
        [PhutVeSom] int NOT NULL,
        [GioLamThucTe] decimal(18,2) NOT NULL,
        [GioDem] decimal(18,2) NOT NULL,
        [GioOTPhatSinh] decimal(18,2) NOT NULL,
        [SoCong] decimal(18,2) NOT NULL,
        [TrangThai] int NOT NULL,
        [LaNhapTay] bit NOT NULL,
        [LyDoDieuChinh] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_NgayCong] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_NgayCong_GioRa] CHECK ([GioVaoThucTe] IS NULL OR [GioRaThucTe] IS NULL OR [GioRaThucTe] > [GioVaoThucTe]),
        CONSTRAINT [CK_NgayCong_SoKhongAm] CHECK ([PhutDiMuon] >= 0 AND [PhutVeSom] >= 0 AND [GioLamThucTe] >= 0 AND [GioDem] >= 0 AND [GioOTPhatSinh] >= 0 AND [SoCong] >= 0),
        CONSTRAINT [FK_NgayCong_LichLamViec_LichLamViecId] FOREIGN KEY ([LichLamViecId]) REFERENCES [LichLamViec] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_NgayCong_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [HopDongPhuCap] (
        [Id] int NOT NULL IDENTITY,
        [HopDongId] int NOT NULL,
        [PhuLucHopDongId] int NULL,
        [LoaiPhuCapId] int NOT NULL,
        [SoTien] decimal(18,2) NOT NULL,
        [NgayHieuLuc] date NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HopDongPhuCap] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HopDongPhuCap_SoTien] CHECK ([SoTien] >= 0),
        CONSTRAINT [FK_HopDongPhuCap_HopDong_HopDongId] FOREIGN KEY ([HopDongId]) REFERENCES [HopDong] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_HopDongPhuCap_LoaiPhuCap_LoaiPhuCapId] FOREIGN KEY ([LoaiPhuCapId]) REFERENCES [LoaiPhuCap] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HopDongPhuCap_PhuLucHopDong_PhuLucHopDongId] FOREIGN KEY ([PhuLucHopDongId]) REFERENCES [PhuLucHopDong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [DonTu] (
        [Id] int NOT NULL IDENTITY,
        [Loai] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [TrangThai] int NOT NULL,
        [NgayGui] datetime2 NOT NULL,
        [LyDo] nvarchar(1000) NULL,
        [CanDuyetCap2] bit NOT NULL,
        [LichLamViecId] int NULL,
        [NhanVienNhanId] int NULL,
        [LichLamViecDoiId] int NULL,
        [ThoiDiemNguoiNhanDongY] datetime2 NULL,
        [NgayCongId] int NULL,
        [GioVaoDeNghi] datetime2 NULL,
        [GioRaDeNghi] datetime2 NULL,
        [LoaiNghi] int NULL,
        [TuNgay] date NULL,
        [DenNgay] date NULL,
        [SoNgay] decimal(18,2) NULL,
        [SoGio] decimal(18,2) NULL,
        [NgayOT] date NULL,
        [ThoiDiemBatDau] datetime2 NULL,
        [ThoiDiemKetThuc] datetime2 NULL,
        [SoGioDem] decimal(18,2) NULL,
        [LoaiOT] int NULL,
        [HinhThucBu] int NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DonTu] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DonTu_KhoangNgayNghi] CHECK ([DenNgay] IS NULL OR [DenNgay] >= [TuNgay]),
        CONSTRAINT [CK_DonTu_SoLuong] CHECK (([SoNgay] IS NULL OR [SoNgay] >= 0) AND ([SoGio] IS NULL OR [SoGio] >= 0) AND ([SoGioDem] IS NULL OR [SoGioDem] >= 0)),
        CONSTRAINT [CK_DonTu_ThoiGianOT] CHECK ([ThoiDiemKetThuc] IS NULL OR [ThoiDiemKetThuc] > [ThoiDiemBatDau]),
        CONSTRAINT [FK_DonTu_LichLamViec_LichLamViecDoiId] FOREIGN KEY ([LichLamViecDoiId]) REFERENCES [LichLamViec] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DonTu_LichLamViec_LichLamViecId] FOREIGN KEY ([LichLamViecId]) REFERENCES [LichLamViec] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DonTu_NgayCong_NgayCongId] FOREIGN KEY ([NgayCongId]) REFERENCES [NgayCong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DonTu_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DonTu_NhanVien_NhanVienNhanId] FOREIGN KEY ([NhanVienNhanId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [LichSuDuyet] (
        [Id] int NOT NULL IDENTITY,
        [DonTuId] int NOT NULL,
        [HanhDong] int NOT NULL,
        [TrangThaiTruoc] int NULL,
        [TrangThaiSau] int NOT NULL,
        [NguoiThucHienId] int NOT NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [GhiChu] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LichSuDuyet] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LichSuDuyet_AspNetUsers_NguoiThucHienId] FOREIGN KEY ([NguoiThucHienId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuDuyet_DonTu_DonTuId] FOREIGN KEY ([DonTuId]) REFERENCES [DonTu] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE TABLE [SoDuNghi] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [LoaiQuy] int NOT NULL,
        [LoaiButToan] int NOT NULL,
        [SoLuong] decimal(18,2) NOT NULL,
        [NamPhep] int NULL,
        [NgayHieuLuc] date NOT NULL,
        [NgayHetHan] date NULL,
        [DonTuId] int NULL,
        [ButToanGocId] int NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_SoDuNghi] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_SoDuNghi_NgayHetHan] CHECK ([NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayHieuLuc]),
        CONSTRAINT [FK_SoDuNghi_DonTu_DonTuId] FOREIGN KEY ([DonTuId]) REFERENCES [DonTu] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SoDuNghi_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SoDuNghi_SoDuNghi_ButToanGocId] FOREIGN KEY ([ButToanGocId]) REFERENCES [SoDuNghi] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_AspNetUsers_NhanVienId] ON [AspNetUsers] ([NhanVienId]) WHERE [NhanVienId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BangCong_KyLuongId_NhanVienId] ON [BangCong] ([KyLuongId], [NhanVienId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BangCong_NhanVienId] ON [BangCong] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BangLuong_KyLuongId] ON [BangLuong] ([KyLuongId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BangLuong_NguoiDuyetId] ON [BangLuong] ([NguoiDuyetId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BangLuongChiTiet_BangLuongId_NhanVienId] ON [BangLuongChiTiet] ([BangLuongId], [NhanVienId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BangLuongChiTiet_BoPhanId] ON [BangLuongChiTiet] ([BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BangLuongChiTiet_ChucDanhId] ON [BangLuongChiTiet] ([ChucDanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BangLuongChiTiet_HopDongId] ON [BangLuongChiTiet] ([HopDongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BangLuongChiTiet_NhanVienId] ON [BangLuongChiTiet] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BienDongLuong_KhoanLuongId] ON [BienDongLuong] ([KhoanLuongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BienDongLuong_KyLuongId_NhanVienId] ON [BienDongLuong] ([KyLuongId], [NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BienDongLuong_NhanVienId] ON [BienDongLuong] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BieuThueTNCN_NgayHieuLuc_Bac] ON [BieuThueTNCN] ([NgayHieuLuc], [Bac]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BoPhan_BoPhanChaId] ON [BoPhan] ([BoPhanChaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BoPhan_Ma] ON [BoPhan] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_BoPhan_TruongBoPhanId] ON [BoPhan] ([TruongBoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_Ca_BoPhanId] ON [Ca] ([BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Ca_Ma] ON [Ca] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CaDoanGio_CaId_ThuTu] ON [CaDoanGio] ([CaId], [ThuTu]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CapBac_Bac] ON [CapBac] ([Bac]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CapBac_Ma] ON [CapBac] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_ChucDanh_BoPhanId] ON [ChucDanh] ([BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ChucDanh_Ma] ON [ChucDanh] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_ChungChi_NgayHetHan] ON [ChungChi] ([NgayHetHan]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_ChungChi_NhanVienId] ON [ChungChi] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DinhBien_BoPhanId_CaId_LoaiNgay] ON [DinhBien] ([BoPhanId], [CaId], [LoaiNgay]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_DinhBien_CaId] ON [DinhBien] ([CaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_DonTu_LichLamViecDoiId] ON [DonTu] ([LichLamViecDoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_DonTu_LichLamViecId] ON [DonTu] ([LichLamViecId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_DonTu_NgayCongId] ON [DonTu] ([NgayCongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_DonTu_NhanVienId_NgayGui] ON [DonTu] ([NhanVienId], [NgayGui]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_DonTu_NhanVienId_NgayOT] ON [DonTu] ([NhanVienId], [NgayOT]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_DonTu_NhanVienNhanId] ON [DonTu] ([NhanVienNhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_DonTu_TrangThai_Loai] ON [DonTu] ([TrangThai], [Loai]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_HopDong_BoPhanId] ON [HopDong] ([BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_HopDong_ChucDanhId] ON [HopDong] ([ChucDanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_HopDong_HopDongTruocId] ON [HopDong] ([HopDongTruocId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_HopDong_NgayHetHan] ON [HopDong] ([NgayHetHan]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HopDong_SoHopDong] ON [HopDong] ([SoHopDong]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_HopDong_MotHopDongHieuLuc] ON [HopDong] ([NhanVienId]) WHERE [TrangThai] = 2 AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HopDongPhuCap_HopDongId_LoaiPhuCapId_NgayHieuLuc] ON [HopDongPhuCap] ([HopDongId], [LoaiPhuCapId], [NgayHieuLuc]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_HopDongPhuCap_LoaiPhuCapId] ON [HopDongPhuCap] ([LoaiPhuCapId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_HopDongPhuCap_PhuLucHopDongId] ON [HopDongPhuCap] ([PhuLucHopDongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_KhoanLuong_Ma] ON [KhoanLuong] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_KhoanLuongDong_BangLuongChiTietId_KhoanLuongId] ON [KhoanLuongDong] ([BangLuongChiTietId], [KhoanLuongId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_KhoanLuongDong_KhoanLuongId] ON [KhoanLuongDong] ([KhoanLuongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Kip_BoPhanId_Ma] ON [Kip] ([BoPhanId], [Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_Kip_MauXoayVongId] ON [Kip] ([MauXoayVongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_KyLuong_Nam_Thang] ON [KyLuong] ([Nam], [Thang]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichLamViec_BoPhanLamViecId] ON [LichLamViec] ([BoPhanLamViecId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichLamViec_CaId] ON [LichLamViec] ([CaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichLamViec_KipId] ON [LichLamViec] ([KipId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichLamViec_Ngay_BoPhanLamViecId] ON [LichLamViec] ([Ngay], [BoPhanLamViecId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LichLamViec_NhanVienId_Ngay] ON [LichLamViec] ([NhanVienId], [Ngay]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuCongTac_BoPhanCuId] ON [LichSuCongTac] ([BoPhanCuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuCongTac_BoPhanMoiId] ON [LichSuCongTac] ([BoPhanMoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuCongTac_CapBacCuId] ON [LichSuCongTac] ([CapBacCuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuCongTac_CapBacMoiId] ON [LichSuCongTac] ([CapBacMoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuCongTac_ChucDanhCuId] ON [LichSuCongTac] ([ChucDanhCuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuCongTac_ChucDanhMoiId] ON [LichSuCongTac] ([ChucDanhMoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuCongTac_NhanVienId_NgayHieuLuc] ON [LichSuCongTac] ([NhanVienId], [NgayHieuLuc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuDuyet_DonTuId_ThoiDiem] ON [LichSuDuyet] ([DonTuId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuDuyet_NguoiThucHienId] ON [LichSuDuyet] ([NguoiThucHienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LichSuImportChamCong_NgayTao] ON [LichSuImportChamCong] ([NgayTao]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LoaiPhuCap_Ma] ON [LoaiPhuCap] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LogChamCong_LichSuImportId] ON [LogChamCong] ([LichSuImportId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_LogChamCong_NhanVienId_ThoiDiem] ON [LogChamCong] ([NhanVienId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_MauXoayVong_BoPhanId] ON [MauXoayVong] ([BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_MauXoayVong_Ma] ON [MauXoayVong] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_MauXoayVongChiTiet_CaId] ON [MauXoayVongChiTiet] ([CaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_MauXoayVongChiTiet_MauXoayVongId_NgayThu] ON [MauXoayVongChiTiet] ([MauXoayVongId], [NgayThu]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NgayCong_LichLamViecId] ON [NgayCong] ([LichLamViecId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NgayCong_NhanVienId_Ngay] ON [NgayCong] ([NhanVienId], [Ngay]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NgayLe_Ngay] ON [NgayLe] ([Ngay]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_NguoiPhuThuoc_NhanVienId] ON [NguoiPhuThuoc] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_NhanVien_BoPhanId_TrangThai] ON [NhanVien] ([BoPhanId], [TrangThai]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_NhanVien_CapBacId] ON [NhanVien] ([CapBacId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_NhanVien_ChucDanhId] ON [NhanVien] ([ChucDanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_NhanVien_KipId] ON [NhanVien] ([KipId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NhanVien_MaNhanVien] ON [NhanVien] ([MaNhanVien]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NhanVien_MaSoThue] ON [NhanVien] ([MaSoThue]) WHERE [MaSoThue] IS NOT NULL AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_NhanVien_QuanLyTrucTiepId] ON [NhanVien] ([QuanLyTrucTiepId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NhanVien_SoCCCD] ON [NhanVien] ([SoCCCD]) WHERE [SoCCCD] IS NOT NULL AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_PhuLucHopDong_ChucDanhMoiId] ON [PhuLucHopDong] ([ChucDanhMoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_PhuLucHopDong_HopDongId_NgayHieuLuc] ON [PhuLucHopDong] ([HopDongId], [NgayHieuLuc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PhuLucHopDong_SoPhuLuc] ON [PhuLucHopDong] ([SoPhuLuc]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_SoDuNghi_ButToanGocId] ON [SoDuNghi] ([ButToanGocId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_SoDuNghi_DonTuId] ON [SoDuNghi] ([DonTuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_SoDuNghi_NhanVienId_LoaiQuy_NgayHieuLuc] ON [SoDuNghi] ([NhanVienId], [LoaiQuy], [NgayHieuLuc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_TaiLieu_NhanVienId] ON [TaiLieu] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_XacNhanBangCongBoPhan_BoPhanId] ON [XacNhanBangCongBoPhan] ([BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_XacNhanBangCongBoPhan_KyLuongId_BoPhanId] ON [XacNhanBangCongBoPhan] ([KyLuongId], [BoPhanId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    CREATE INDEX [IX_XacNhanBangCongBoPhan_NguoiXacNhanId] ON [XacNhanBangCongBoPhan] ([NguoiXacNhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD CONSTRAINT [FK_AspNetUsers_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [BangCong] ADD CONSTRAINT [FK_BangCong_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD CONSTRAINT [FK_BangLuongChiTiet_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD CONSTRAINT [FK_BangLuongChiTiet_ChucDanh_ChucDanhId] FOREIGN KEY ([ChucDanhId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD CONSTRAINT [FK_BangLuongChiTiet_HopDong_HopDongId] FOREIGN KEY ([HopDongId]) REFERENCES [HopDong] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [BangLuongChiTiet] ADD CONSTRAINT [FK_BangLuongChiTiet_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [BienDongLuong] ADD CONSTRAINT [FK_BienDongLuong_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    ALTER TABLE [BoPhan] ADD CONSTRAINT [FK_BoPhan_NhanVien_TruongBoPhanId] FOREIGN KEY ([TruongBoPhanId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217041824_ThemMoHinhDuLieuCotLoi'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217041824_ThemMoHinhDuLieuCotLoi', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetRoleClaims] DROP CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserClaims] DROP CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserLogins] DROP CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserRoles] DROP CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserRoles] DROP CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUsers] DROP CONSTRAINT [FK_AspNetUsers_NhanVien_NhanVienId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserTokens] DROP CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [BangLuong] DROP CONSTRAINT [FK_BangLuong_AspNetUsers_NguoiDuyetId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [LichSuDuyet] DROP CONSTRAINT [FK_LichSuDuyet_AspNetUsers_NguoiThucHienId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [RefreshToken] DROP CONSTRAINT [FK_RefreshToken_AspNetUsers_NguoiDungId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [XacNhanBangCongBoPhan] DROP CONSTRAINT [FK_XacNhanBangCongBoPhan_AspNetUsers_NguoiXacNhanId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetRoles] DROP CONSTRAINT [PK_AspNetRoles];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[AspNetRoles]', N'VaiTro', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [VaiTro] ADD CONSTRAINT [PK_VaiTro] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [VaiTro] ADD [TenHienThi] nvarchar(100) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [VaiTro] ADD [MoTa] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [VaiTro] ADD [LaHeThong] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [VaiTro] ADD [ThuTu] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [VaiTro] ADD [NhomGiaoDien] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserTokens] DROP CONSTRAINT [PK_AspNetUserTokens];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUsers] DROP CONSTRAINT [PK_AspNetUsers];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserRoles] DROP CONSTRAINT [PK_AspNetUserRoles];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserLogins] DROP CONSTRAINT [PK_AspNetUserLogins];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetUserClaims] DROP CONSTRAINT [PK_AspNetUserClaims];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [AspNetRoleClaims] DROP CONSTRAINT [PK_AspNetRoleClaims];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[NhanVien]') AND [c].[name] = N'NganHang');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [NhanVien] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [NhanVien] DROP COLUMN [NganHang];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[NguoiPhuThuoc]') AND [c].[name] = N'QuanHe');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [NguoiPhuThuoc] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [NguoiPhuThuoc] DROP COLUMN [QuanHe];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[AspNetUserTokens]', N'NguoiDungToken', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[AspNetUsers]', N'NguoiDung', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[AspNetUserRoles]', N'NguoiDungVaiTro', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[AspNetUserLogins]', N'NguoiDungDangNhapNgoai', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[AspNetUserClaims]', N'NguoiDungClaim', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[AspNetRoleClaims]', N'VaiTroClaim', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[NhanVien]') AND [c].[name] = N'LyDoNghiViec');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [NhanVien] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [NhanVien] DROP COLUMN [LyDoNghiViec];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [QueQuan] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[NguoiDung].[IX_AspNetUsers_NhanVienId]', N'IX_NguoiDung_NhanVienId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[NguoiDungVaiTro].[IX_AspNetUserRoles_RoleId]', N'IX_NguoiDungVaiTro_RoleId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[NguoiDungDangNhapNgoai].[IX_AspNetUserLogins_UserId]', N'IX_NguoiDungDangNhapNgoai_UserId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[NguoiDungClaim].[IX_AspNetUserClaims_UserId]', N'IX_NguoiDungClaim_UserId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC sp_rename N'[VaiTroClaim].[IX_AspNetRoleClaims_RoleId]', N'IX_VaiTroClaim_RoleId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [DanTocId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [GhiChuNghiViec] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [LyDoNghiViecId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [NganHangId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [QuocTichId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [TinhTrangHonNhan] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [TonGiaoId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [TrinhDoHocVanId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiPhuThuoc] ADD [QuanHeId] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDung] ADD [BatBuocDoiMatKhau] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDung] ADD [GhiChu] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDung] ADD [LanDangNhapCuoi] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungToken] ADD CONSTRAINT [PK_NguoiDungToken] PRIMARY KEY ([UserId], [LoginProvider], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDung] ADD CONSTRAINT [PK_NguoiDung] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungVaiTro] ADD CONSTRAINT [PK_NguoiDungVaiTro] PRIMARY KEY ([UserId], [RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungDangNhapNgoai] ADD CONSTRAINT [PK_NguoiDungDangNhapNgoai] PRIMARY KEY ([LoginProvider], [ProviderKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungClaim] ADD CONSTRAINT [PK_NguoiDungClaim] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [VaiTroClaim] ADD CONSTRAINT [PK_VaiTroClaim] PRIMARY KEY ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE TABLE [LoaiDanhMuc] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(50) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [ChoPhepThem] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LoaiDanhMuc] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE TABLE [NhatKyDangNhap] (
        [Id] bigint NOT NULL IDENTITY,
        [NguoiDungId] int NULL,
        [TenDangNhap] nvarchar(256) NOT NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [ThanhCong] bit NOT NULL,
        [LyDoThatBai] nvarchar(100) NULL,
        [DiaChiIP] nvarchar(45) NULL,
        [UserAgent] nvarchar(500) NULL,
        CONSTRAINT [PK_NhatKyDangNhap] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_NhatKyDangNhap_NguoiDung_NguoiDungId] FOREIGN KEY ([NguoiDungId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE TABLE [Quyen] (
        [Id] int NOT NULL,
        [Ma] nvarchar(50) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [PhanHe] nvarchar(100) NOT NULL,
        [CoPhamVi] bit NOT NULL,
        CONSTRAINT [PK_Quyen] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE TABLE [DanhMuc] (
        [Id] int NOT NULL IDENTITY,
        [LoaiDanhMucId] int NOT NULL,
        [Ma] nvarchar(50) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [TenVietTat] nvarchar(50) NULL,
        [ThuTu] int NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [MoTa] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DanhMuc] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DanhMuc_LoaiDanhMuc_LoaiDanhMucId] FOREIGN KEY ([LoaiDanhMucId]) REFERENCES [LoaiDanhMuc] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE TABLE [VaiTroQuyen] (
        [Id] int NOT NULL IDENTITY,
        [VaiTroId] int NOT NULL,
        [QuyenId] int NOT NULL,
        [PhamVi] int NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_VaiTroQuyen] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_VaiTroQuyen_PhamVi] CHECK ([PhamVi] BETWEEN 1 AND 3),
        CONSTRAINT [FK_VaiTroQuyen_Quyen_QuyenId] FOREIGN KEY ([QuyenId]) REFERENCES [Quyen] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_VaiTroQuyen_VaiTro_VaiTroId] FOREIGN KEY ([VaiTroId]) REFERENCES [VaiTro] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ChoPhepThem', N'DaXoa', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten') AND [object_id] = OBJECT_ID(N'[LoaiDanhMuc]'))
        SET IDENTITY_INSERT [LoaiDanhMuc] ON;
    EXEC(N'INSERT INTO [LoaiDanhMuc] ([Id], [ChoPhepThem], [DaXoa], [Ma], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten])
    VALUES (1, CAST(1 AS bit), CAST(0 AS bit), N''DAN_TOC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Dân tộc''),
    (2, CAST(1 AS bit), CAST(0 AS bit), N''TON_GIAO'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tôn giáo''),
    (3, CAST(1 AS bit), CAST(0 AS bit), N''QUOC_TICH'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Quốc tịch''),
    (4, CAST(1 AS bit), CAST(0 AS bit), N''TRINH_DO_HOC_VAN'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trình độ học vấn''),
    (5, CAST(1 AS bit), CAST(0 AS bit), N''QUAN_HE_GIA_DINH'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Quan hệ gia đình''),
    (6, CAST(1 AS bit), CAST(0 AS bit), N''NGAN_HANG'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng''),
    (7, CAST(1 AS bit), CAST(0 AS bit), N''LY_DO_NGHI_VIEC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lý do nghỉ việc'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ChoPhepThem', N'DaXoa', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten') AND [object_id] = OBJECT_ID(N'[LoaiDanhMuc]'))
        SET IDENTITY_INSERT [LoaiDanhMuc] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] ON;
    EXEC(N'INSERT INTO [Quyen] ([Id], [CoPhamVi], [Ma], [PhanHe], [Ten])
    VALUES (1, CAST(1 AS bit), N''DASHBOARD.XEM'', N''Dashboard'', N''Xem dashboard''),
    (2, CAST(0 AS bit), N''TO_CHUC.XEM'', N''Tổ chức'', N''Xem bộ phận, chức danh, cấp bậc''),
    (3, CAST(0 AS bit), N''TO_CHUC.QUAN_LY'', N''Tổ chức'', N''Quản lý bộ phận, chức danh, cấp bậc''),
    (4, CAST(1 AS bit), N''NHAN_VIEN.XEM'', N''Nhân viên'', N''Xem hồ sơ nhân viên''),
    (5, CAST(0 AS bit), N''NHAN_VIEN.TAO'', N''Nhân viên'', N''Tạo hồ sơ nhân viên''),
    (6, CAST(1 AS bit), N''NHAN_VIEN.SUA'', N''Nhân viên'', N''Sửa hồ sơ nhân viên''),
    (7, CAST(0 AS bit), N''NHAN_VIEN.XOA'', N''Nhân viên'', N''Xóa hồ sơ nhân viên''),
    (8, CAST(1 AS bit), N''HOP_DONG.XEM'', N''Hợp đồng'', N''Xem hợp đồng''),
    (9, CAST(0 AS bit), N''HOP_DONG.QUAN_LY'', N''Hợp đồng'', N''Quản lý hợp đồng, phụ lục''),
    (10, CAST(1 AS bit), N''CA.XEM'', N''Ca & lịch'', N''Xem ca và mẫu xoay vòng''),
    (11, CAST(1 AS bit), N''CA.QUAN_LY'', N''Ca & lịch'', N''Quản lý ca, mẫu xoay vòng, định biên''),
    (12, CAST(1 AS bit), N''LICH.XEM'', N''Ca & lịch'', N''Xem lịch phân ca''),
    (13, CAST(1 AS bit), N''LICH.QUAN_LY'', N''Ca & lịch'', N''Phân ca, công bố lịch''),
    (14, CAST(1 AS bit), N''CHAM_CONG.XEM'', N''Chấm công'', N''Xem chấm công''),
    (15, CAST(1 AS bit), N''CHAM_CONG.SUA'', N''Chấm công'', N''Nhập/sửa chấm công thủ công''),
    (16, CAST(0 AS bit), N''CHAM_CONG.IMPORT'', N''Chấm công'', N''Import file chấm công''),
    (17, CAST(1 AS bit), N''DON.XEM'', N''Đơn từ'', N''Xem đơn từ''),
    (18, CAST(1 AS bit), N''DON.TAO'', N''Đơn từ'', N''Gửi đơn / tạo phiếu OT''),
    (19, CAST(1 AS bit), N''DON.DUYET'', N''Đơn từ'', N''Duyệt đơn cấp 1''),
    (20, CAST(0 AS bit), N''DON.DUYET_CAP2'', N''Đơn từ'', N''Duyệt đơn vượt hạn mức (cấp 2)''),
    (21, CAST(1 AS bit), N''BANG_CONG.XEM'', N''Bảng công'', N''Xem bảng công''),
    (22, CAST(1 AS bit), N''BANG_CONG.XAC_NHAN'', N''Bảng công'', N''Xác nhận bảng công bộ phận''),
    (23, CAST(0 AS bit), N''BANG_CONG.CHOT'', N''Bảng công'', N''Chốt bảng công''),
    (24, CAST(0 AS bit), N''BANG_CONG.MO_KHOA'', N''Bảng công'', N''Mở khóa bảng công''),
    (25, CAST(0 AS bit), N''BANG_LUONG.XEM'', N''Lương'', N''Xem bảng lương''),
    (26, CAST(0 AS bit), N''BANG_LUONG.TINH'', N''Lương'', N''Nhập biến động, tính lương''),
    (27, CAST(0 AS bit), N''BANG_LUONG.DUYET'', N''Lương'', N''Duyệt bảng lương''),
    (28, CAST(0 AS bit), N''BANG_LUONG.KHOA'', N''Lương'', N''Khóa bảng lương, xuất chi trả''),
    (29, CAST(1 AS bit), N''PHIEU_LUONG.XEM'', N''Lương'', N''Xem phiếu lương''),
    (30, CAST(0 AS bit), N''CAU_HINH.XEM'', N''Cấu hình'', N''Xem cấu hình tham số''),
    (31, CAST(0 AS bit), N''CAU_HINH.SUA_HE_THONG'', N''Cấu hình'', N''Sửa tham số hệ thống''),
    (32, CAST(0 AS bit), N''CAU_HINH.SUA_LUONG'', N''Cấu hình'', N''Sửa tham số lương, thuế, bảo hiểm''),
    (33, CAST(0 AS bit), N''DANH_MUC.XEM'', N''Danh mục'', N''Xem danh mục dùng chung''),
    (34, CAST(0 AS bit), N''DANH_MUC.QUAN_LY'', N''Danh mục'', N''Quản lý danh mục dùng chung''),
    (35, CAST(0 AS bit), N''TAI_KHOAN.XEM'', N''Tài khoản'', N''Xem tài khoản, nhật ký đăng nhập''),
    (36, CAST(0 AS bit), N''TAI_KHOAN.QUAN_LY'', N''Tài khoản'', N''Tạo, khóa, đặt lại mật khẩu, gán vai trò''),
    (37, CAST(0 AS bit), N''VAI_TRO.QUAN_LY'', N''Tài khoản'', N''Quản lý vai trò và ma trận quyền'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC(N'
    SET IDENTITY_INSERT [VaiTro] ON;
    MERGE INTO [VaiTro] AS t
    USING (VALUES
        (1, N''Admin'', N''ADMIN'', N''Quản trị hệ thống'', N''Quản trị người dùng, vai trò, cấu hình'', 3),
        (2, N''HR'', N''HR'', N''Nhân sự'', N''Hồ sơ, hợp đồng, phép, chốt công toàn khách sạn'', 3),
        (3, N''TruongBoPhan'', N''TRUONGBOPHAN'', N''Trưởng bộ phận'', N''Xếp ca, duyệt đơn, xác nhận công trong bộ phận'', 2),
        (4, N''KeToan'', N''KETOAN'', N''Kế toán lương'', N''Tính, kiểm tra, khóa bảng lương'', 2),
        (5, N''GM'', N''GM'', N''Tổng quản lý'', N''Báo cáo, phê duyệt cấp cao'', 2),
        (6, N''NhanVien'', N''NHANVIEN'', N''Nhân viên'', N''Self-service: lịch, công, phép, phiếu lương'', 1)
    ) AS s ([Id], [Name], [NormalizedName], [TenHienThi], [MoTa], [NhomGiaoDien])
    ON t.[NormalizedName] = s.[NormalizedName]
    WHEN MATCHED THEN UPDATE SET
        t.[TenHienThi] = s.[TenHienThi], t.[MoTa] = s.[MoTa], t.[NhomGiaoDien] = s.[NhomGiaoDien],
        t.[LaHeThong] = 1, t.[ThuTu] = s.[Id]
    WHEN NOT MATCHED THEN
        INSERT ([Id], [Name], [NormalizedName], [ConcurrencyStamp], [TenHienThi], [MoTa], [LaHeThong], [ThuTu], [NhomGiaoDien])
        VALUES (s.[Id], s.[Name], s.[NormalizedName], CONCAT(N''00000000-0000-0000-0000-00000000000'', s.[Id]),
                s.[TenHienThi], s.[MoTa], 1, s.[Id], s.[NhomGiaoDien]);
    SET IDENTITY_INSERT [VaiTro] OFF;
    IF EXISTS (SELECT 1 FROM [VaiTro] WHERE [LaHeThong] = 1 AND [Id] <> [ThuTu])
        THROW 50001, N''Vai trò hệ thống hiện có không khớp Id chuẩn 1–6. Cần ánh xạ lại NguoiDungVaiTro trước khi chạy migration.'', 1;
    ');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'DangHoatDong', N'LoaiDanhMucId', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'TenVietTat', N'ThuTu') AND [object_id] = OBJECT_ID(N'[DanhMuc]'))
        SET IDENTITY_INSERT [DanhMuc] ON;
    EXEC(N'INSERT INTO [DanhMuc] ([Id], [DaXoa], [DangHoatDong], [LoaiDanhMucId], [Ma], [MoTa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [TenVietTat], [ThuTu])
    VALUES (1001, CAST(0 AS bit), CAST(1 AS bit), 1, N''01'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Kinh'', NULL, 1),
    (1002, CAST(0 AS bit), CAST(1 AS bit), 1, N''02'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tày'', NULL, 2),
    (1003, CAST(0 AS bit), CAST(1 AS bit), 1, N''03'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Thái'', NULL, 3),
    (1004, CAST(0 AS bit), CAST(1 AS bit), 1, N''04'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hoa'', NULL, 4),
    (1005, CAST(0 AS bit), CAST(1 AS bit), 1, N''05'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khơ-me'', NULL, 5),
    (1006, CAST(0 AS bit), CAST(1 AS bit), 1, N''06'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Mường'', NULL, 6),
    (1007, CAST(0 AS bit), CAST(1 AS bit), 1, N''07'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nùng'', NULL, 7),
    (1008, CAST(0 AS bit), CAST(1 AS bit), 1, N''08'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hmông'', NULL, 8),
    (1009, CAST(0 AS bit), CAST(1 AS bit), 1, N''09'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Dao'', NULL, 9),
    (1010, CAST(0 AS bit), CAST(1 AS bit), 1, N''10'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Gia-rai'', NULL, 10),
    (1011, CAST(0 AS bit), CAST(1 AS bit), 1, N''11'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngái'', NULL, 11),
    (1012, CAST(0 AS bit), CAST(1 AS bit), 1, N''12'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ê-đê'', NULL, 12),
    (1013, CAST(0 AS bit), CAST(1 AS bit), 1, N''13'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ba-na'', NULL, 13),
    (1014, CAST(0 AS bit), CAST(1 AS bit), 1, N''14'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Xơ-đăng'', NULL, 14),
    (1015, CAST(0 AS bit), CAST(1 AS bit), 1, N''15'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Sán Chay'', NULL, 15),
    (1016, CAST(0 AS bit), CAST(1 AS bit), 1, N''16'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cơ-ho'', NULL, 16),
    (1017, CAST(0 AS bit), CAST(1 AS bit), 1, N''17'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chăm'', NULL, 17),
    (1018, CAST(0 AS bit), CAST(1 AS bit), 1, N''18'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Sán Dìu'', NULL, 18),
    (1019, CAST(0 AS bit), CAST(1 AS bit), 1, N''19'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hrê'', NULL, 19),
    (1020, CAST(0 AS bit), CAST(1 AS bit), 1, N''20'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Mnông'', NULL, 20),
    (1021, CAST(0 AS bit), CAST(1 AS bit), 1, N''21'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ra-glai'', NULL, 21),
    (1022, CAST(0 AS bit), CAST(1 AS bit), 1, N''22'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Xtiêng'', NULL, 22),
    (1023, CAST(0 AS bit), CAST(1 AS bit), 1, N''23'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Bru-Vân Kiều'', NULL, 23),
    (1024, CAST(0 AS bit), CAST(1 AS bit), 1, N''24'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Thổ'', NULL, 24),
    (1025, CAST(0 AS bit), CAST(1 AS bit), 1, N''25'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Giáy'', NULL, 25),
    (1026, CAST(0 AS bit), CAST(1 AS bit), 1, N''26'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cơ-tu'', NULL, 26),
    (1027, CAST(0 AS bit), CAST(1 AS bit), 1, N''27'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Gié-Triêng'', NULL, 27),
    (1028, CAST(0 AS bit), CAST(1 AS bit), 1, N''28'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Mạ'', NULL, 28),
    (1029, CAST(0 AS bit), CAST(1 AS bit), 1, N''29'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khơ-mú'', NULL, 29),
    (1030, CAST(0 AS bit), CAST(1 AS bit), 1, N''30'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Co'', NULL, 30),
    (1031, CAST(0 AS bit), CAST(1 AS bit), 1, N''31'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ta-ôi'', NULL, 31),
    (1032, CAST(0 AS bit), CAST(1 AS bit), 1, N''32'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chơ-ro'', NULL, 32),
    (1033, CAST(0 AS bit), CAST(1 AS bit), 1, N''33'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Kháng'', NULL, 33),
    (1034, CAST(0 AS bit), CAST(1 AS bit), 1, N''34'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Xinh-mun'', NULL, 34),
    (1035, CAST(0 AS bit), CAST(1 AS bit), 1, N''35'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hà Nhì'', NULL, 35),
    (1036, CAST(0 AS bit), CAST(1 AS bit), 1, N''36'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chu-ru'', NULL, 36),
    (1037, CAST(0 AS bit), CAST(1 AS bit), 1, N''37'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lào'', NULL, 37),
    (1038, CAST(0 AS bit), CAST(1 AS bit), 1, N''38'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''La Chí'', NULL, 38),
    (1039, CAST(0 AS bit), CAST(1 AS bit), 1, N''39'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''La Ha'', NULL, 39),
    (1040, CAST(0 AS bit), CAST(1 AS bit), 1, N''40'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phù Lá'', NULL, 40),
    (1041, CAST(0 AS bit), CAST(1 AS bit), 1, N''41'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''La Hủ'', NULL, 41),
    (1042, CAST(0 AS bit), CAST(1 AS bit), 1, N''42'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lự'', NULL, 42);
    INSERT INTO [DanhMuc] ([Id], [DaXoa], [DangHoatDong], [LoaiDanhMucId], [Ma], [MoTa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [TenVietTat], [ThuTu])
    VALUES (1043, CAST(0 AS bit), CAST(1 AS bit), 1, N''43'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lô Lô'', NULL, 43),
    (1044, CAST(0 AS bit), CAST(1 AS bit), 1, N''44'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chứt'', NULL, 44),
    (1045, CAST(0 AS bit), CAST(1 AS bit), 1, N''45'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Mảng'', NULL, 45),
    (1046, CAST(0 AS bit), CAST(1 AS bit), 1, N''46'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Pà Thẻn'', NULL, 46),
    (1047, CAST(0 AS bit), CAST(1 AS bit), 1, N''47'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cơ Lao'', NULL, 47),
    (1048, CAST(0 AS bit), CAST(1 AS bit), 1, N''48'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cống'', NULL, 48),
    (1049, CAST(0 AS bit), CAST(1 AS bit), 1, N''49'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Bố Y'', NULL, 49),
    (1050, CAST(0 AS bit), CAST(1 AS bit), 1, N''50'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Si La'', NULL, 50),
    (1051, CAST(0 AS bit), CAST(1 AS bit), 1, N''51'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Pu Péo'', NULL, 51),
    (1052, CAST(0 AS bit), CAST(1 AS bit), 1, N''52'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Brâu'', NULL, 52),
    (1053, CAST(0 AS bit), CAST(1 AS bit), 1, N''53'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ơ Đu'', NULL, 53),
    (1054, CAST(0 AS bit), CAST(1 AS bit), 1, N''54'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Rơ-măm'', NULL, 54),
    (1055, CAST(0 AS bit), CAST(1 AS bit), 1, N''NN'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Người nước ngoài'', NULL, 55),
    (2001, CAST(0 AS bit), CAST(1 AS bit), 2, N''KHONG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Không'', NULL, 1),
    (2002, CAST(0 AS bit), CAST(1 AS bit), 2, N''PHAT_GIAO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phật giáo'', NULL, 2),
    (2003, CAST(0 AS bit), CAST(1 AS bit), 2, N''CONG_GIAO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Công giáo'', NULL, 3),
    (2004, CAST(0 AS bit), CAST(1 AS bit), 2, N''TIN_LANH'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tin lành'', NULL, 4),
    (2005, CAST(0 AS bit), CAST(1 AS bit), 2, N''CAO_DAI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cao Đài'', NULL, 5),
    (2006, CAST(0 AS bit), CAST(1 AS bit), 2, N''HOA_HAO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phật giáo Hòa Hảo'', NULL, 6),
    (2007, CAST(0 AS bit), CAST(1 AS bit), 2, N''HOI_GIAO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hồi giáo'', NULL, 7),
    (2008, CAST(0 AS bit), CAST(1 AS bit), 2, N''BAHAI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tôn giáo Baha''''i'', NULL, 8),
    (2009, CAST(0 AS bit), CAST(1 AS bit), 2, N''TINH_DO_CU_SI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tịnh độ Cư sĩ Phật hội Việt Nam'', NULL, 9),
    (2010, CAST(0 AS bit), CAST(1 AS bit), 2, N''CO_DOC_PHUC_LAM'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cơ đốc Phục lâm'', NULL, 10),
    (2011, CAST(0 AS bit), CAST(1 AS bit), 2, N''TU_AN_HIEU_NGHIA'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phật giáo Tứ Ân Hiếu Nghĩa'', NULL, 11),
    (2012, CAST(0 AS bit), CAST(1 AS bit), 2, N''MINH_SU_DAO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Minh Sư đạo'', NULL, 12),
    (2013, CAST(0 AS bit), CAST(1 AS bit), 2, N''MINH_LY_DAO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Minh Lý đạo – Tam Tông Miếu'', NULL, 13),
    (2014, CAST(0 AS bit), CAST(1 AS bit), 2, N''BA_LA_MON'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Bà-la-môn giáo'', NULL, 14),
    (2015, CAST(0 AS bit), CAST(1 AS bit), 2, N''MAC_MON'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Giáo hội Các Thánh hữu Ngày sau của Chúa Giê-su Ky-tô'', NULL, 15),
    (2016, CAST(0 AS bit), CAST(1 AS bit), 2, N''HIEU_NGHIA_TA_LON'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phật giáo Hiếu Nghĩa Tà Lơn'', NULL, 16),
    (2017, CAST(0 AS bit), CAST(1 AS bit), 2, N''BUU_SON_KY_HUONG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Bửu Sơn Kỳ Hương'', NULL, 17),
    (2018, CAST(0 AS bit), CAST(1 AS bit), 2, N''KHAC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khác'', NULL, 18),
    (3001, CAST(0 AS bit), CAST(1 AS bit), 3, N''VN'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Việt Nam'', NULL, 1),
    (3002, CAST(0 AS bit), CAST(1 AS bit), 3, N''US'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hoa Kỳ'', NULL, 2),
    (3003, CAST(0 AS bit), CAST(1 AS bit), 3, N''GB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Vương quốc Anh'', NULL, 3),
    (3004, CAST(0 AS bit), CAST(1 AS bit), 3, N''FR'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Pháp'', NULL, 4),
    (3005, CAST(0 AS bit), CAST(1 AS bit), 3, N''DE'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Đức'', NULL, 5),
    (3006, CAST(0 AS bit), CAST(1 AS bit), 3, N''AU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Úc'', NULL, 6),
    (3007, CAST(0 AS bit), CAST(1 AS bit), 3, N''JP'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhật Bản'', NULL, 7),
    (3008, CAST(0 AS bit), CAST(1 AS bit), 3, N''KR'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hàn Quốc'', NULL, 8),
    (3009, CAST(0 AS bit), CAST(1 AS bit), 3, N''CN'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trung Quốc'', NULL, 9),
    (3010, CAST(0 AS bit), CAST(1 AS bit), 3, N''TW'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Đài Loan'', NULL, 10),
    (3011, CAST(0 AS bit), CAST(1 AS bit), 3, N''SG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Singapore'', NULL, 11);
    INSERT INTO [DanhMuc] ([Id], [DaXoa], [DangHoatDong], [LoaiDanhMucId], [Ma], [MoTa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [TenVietTat], [ThuTu])
    VALUES (3012, CAST(0 AS bit), CAST(1 AS bit), 3, N''TH'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Thái Lan'', NULL, 12),
    (3013, CAST(0 AS bit), CAST(1 AS bit), 3, N''PH'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Philippines'', NULL, 13),
    (3014, CAST(0 AS bit), CAST(1 AS bit), 3, N''IN'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ấn Độ'', NULL, 14),
    (3015, CAST(0 AS bit), CAST(1 AS bit), 3, N''RU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nga'', NULL, 15),
    (3016, CAST(0 AS bit), CAST(1 AS bit), 3, N''KHAC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khác'', NULL, 16),
    (4001, CAST(0 AS bit), CAST(1 AS bit), 4, N''THCS'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trung học cơ sở'', NULL, 1),
    (4002, CAST(0 AS bit), CAST(1 AS bit), 4, N''THPT'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trung học phổ thông'', NULL, 2),
    (4003, CAST(0 AS bit), CAST(1 AS bit), 4, N''SO_CAP'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Sơ cấp nghề'', NULL, 3),
    (4004, CAST(0 AS bit), CAST(1 AS bit), 4, N''TRUNG_CAP'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trung cấp'', NULL, 4),
    (4005, CAST(0 AS bit), CAST(1 AS bit), 4, N''CAO_DANG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cao đẳng'', NULL, 5),
    (4006, CAST(0 AS bit), CAST(1 AS bit), 4, N''DAI_HOC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Đại học'', NULL, 6),
    (4007, CAST(0 AS bit), CAST(1 AS bit), 4, N''THAC_SI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Thạc sĩ'', NULL, 7),
    (4008, CAST(0 AS bit), CAST(1 AS bit), 4, N''TIEN_SI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tiến sĩ'', NULL, 8),
    (5001, CAST(0 AS bit), CAST(1 AS bit), 5, N''CON'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Con'', NULL, 1),
    (5002, CAST(0 AS bit), CAST(1 AS bit), 5, N''VO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Vợ'', NULL, 2),
    (5003, CAST(0 AS bit), CAST(1 AS bit), 5, N''CHONG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chồng'', NULL, 3),
    (5004, CAST(0 AS bit), CAST(1 AS bit), 5, N''CHA'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cha'', NULL, 4),
    (5005, CAST(0 AS bit), CAST(1 AS bit), 5, N''ME'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Mẹ'', NULL, 5),
    (5006, CAST(0 AS bit), CAST(1 AS bit), 5, N''CHA_VO_CHONG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cha vợ/chồng'', NULL, 6),
    (5007, CAST(0 AS bit), CAST(1 AS bit), 5, N''ME_VO_CHONG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Mẹ vợ/chồng'', NULL, 7),
    (5008, CAST(0 AS bit), CAST(1 AS bit), 5, N''ANH_CHI_EM'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Anh/chị/em ruột'', NULL, 8),
    (5009, CAST(0 AS bit), CAST(1 AS bit), 5, N''ONG_BA'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ông/bà'', NULL, 9),
    (5010, CAST(0 AS bit), CAST(1 AS bit), 5, N''CHAU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Cháu ruột'', NULL, 10),
    (5011, CAST(0 AS bit), CAST(1 AS bit), 5, N''KHAC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khác'', NULL, 11),
    (6001, CAST(0 AS bit), CAST(1 AS bit), 6, N''VCB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Ngoại thương Việt Nam'', N''Vietcombank'', 1),
    (6002, CAST(0 AS bit), CAST(1 AS bit), 6, N''BIDV'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Đầu tư và Phát triển Việt Nam'', N''BIDV'', 2),
    (6003, CAST(0 AS bit), CAST(1 AS bit), 6, N''ICB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Công thương Việt Nam'', N''VietinBank'', 3),
    (6004, CAST(0 AS bit), CAST(1 AS bit), 6, N''VBA'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng Nông nghiệp và Phát triển Nông thôn Việt Nam'', N''Agribank'', 4),
    (6005, CAST(0 AS bit), CAST(1 AS bit), 6, N''TCB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Kỹ thương Việt Nam'', N''Techcombank'', 5),
    (6006, CAST(0 AS bit), CAST(1 AS bit), 6, N''MB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Quân đội'', N''MB Bank'', 6),
    (6007, CAST(0 AS bit), CAST(1 AS bit), 6, N''ACB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Á Châu'', N''ACB'', 7),
    (6008, CAST(0 AS bit), CAST(1 AS bit), 6, N''VPB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Việt Nam Thịnh Vượng'', N''VPBank'', 8),
    (6009, CAST(0 AS bit), CAST(1 AS bit), 6, N''TPB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Tiên Phong'', N''TPBank'', 9),
    (6010, CAST(0 AS bit), CAST(1 AS bit), 6, N''STB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Sài Gòn Thương Tín'', N''Sacombank'', 10),
    (6011, CAST(0 AS bit), CAST(1 AS bit), 6, N''HDB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Phát triển TP.HCM'', N''HDBank'', 11),
    (6012, CAST(0 AS bit), CAST(1 AS bit), 6, N''VIB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Quốc tế Việt Nam'', N''VIB'', 12),
    (6013, CAST(0 AS bit), CAST(1 AS bit), 6, N''SHB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Sài Gòn – Hà Nội'', N''SHB'', 13),
    (6014, CAST(0 AS bit), CAST(1 AS bit), 6, N''MSB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Hàng Hải Việt Nam'', N''MSB'', 14),
    (6015, CAST(0 AS bit), CAST(1 AS bit), 6, N''OCB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Phương Đông'', N''OCB'', 15),
    (6016, CAST(0 AS bit), CAST(1 AS bit), 6, N''EIB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Xuất Nhập khẩu Việt Nam'', N''Eximbank'', 16),
    (6017, CAST(0 AS bit), CAST(1 AS bit), 6, N''SEAB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Đông Nam Á'', N''SeABank'', 17),
    (6018, CAST(0 AS bit), CAST(1 AS bit), 6, N''LPB'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngân hàng TMCP Lộc Phát Việt Nam'', N''LPBank'', 18);
    INSERT INTO [DanhMuc] ([Id], [DaXoa], [DangHoatDong], [LoaiDanhMucId], [Ma], [MoTa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [TenVietTat], [ThuTu])
    VALUES (7001, CAST(0 AS bit), CAST(1 AS bit), 7, N''LUONG_THUONG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lương, thưởng chưa phù hợp'', NULL, 1),
    (7002, CAST(0 AS bit), CAST(1 AS bit), 7, N''MOI_TRUONG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Môi trường, áp lực công việc'', NULL, 2),
    (7003, CAST(0 AS bit), CAST(1 AS bit), 7, N''CO_HOI_KHAC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Có cơ hội việc làm khác'', NULL, 3),
    (7004, CAST(0 AS bit), CAST(1 AS bit), 7, N''GIA_DINH'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lý do cá nhân, gia đình'', NULL, 4),
    (7005, CAST(0 AS bit), CAST(1 AS bit), 7, N''SUC_KHOE'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Sức khỏe'', NULL, 5),
    (7006, CAST(0 AS bit), CAST(1 AS bit), 7, N''HOC_TAP'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Đi học'', NULL, 6),
    (7007, CAST(0 AS bit), CAST(1 AS bit), 7, N''CHUYEN_NOI_O'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chuyển nơi ở'', NULL, 7),
    (7008, CAST(0 AS bit), CAST(1 AS bit), 7, N''HET_HAN_HD'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Hết hạn hợp đồng, không tái ký'', NULL, 8),
    (7009, CAST(0 AS bit), CAST(1 AS bit), 7, N''KHONG_DAT_THU_VIEC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Không đạt thử việc'', NULL, 9),
    (7010, CAST(0 AS bit), CAST(1 AS bit), 7, N''KY_LUAT'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Kỷ luật sa thải'', NULL, 10),
    (7011, CAST(0 AS bit), CAST(1 AS bit), 7, N''NGHI_HUU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nghỉ hưu'', NULL, 11),
    (7012, CAST(0 AS bit), CAST(1 AS bit), 7, N''KHAC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khác'', NULL, 12)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'DangHoatDong', N'LoaiDanhMucId', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'TenVietTat', N'ThuTu') AND [object_id] = OBJECT_ID(N'[DanhMuc]'))
        SET IDENTITY_INSERT [DanhMuc] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] ON;
    EXEC(N'INSERT INTO [VaiTroQuyen] ([Id], [DaXoa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [PhamVi], [QuyenId], [VaiTroId])
    VALUES (1, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 1, 1),
    (2, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 1, 2),
    (3, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 1, 3),
    (4, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 1, 4),
    (5, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 1, 5),
    (6, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 1, 6),
    (7, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 2, 1),
    (8, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 2, 2),
    (9, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 2, 3),
    (10, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 2, 4),
    (11, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 2, 5),
    (12, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 3, 1),
    (13, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 3, 2),
    (14, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 4, 1),
    (15, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 4, 2),
    (16, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 4, 3),
    (17, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 4, 4),
    (18, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 4, 5),
    (19, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 4, 6),
    (20, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 5, 2),
    (21, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 6, 2),
    (22, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 6, 6),
    (23, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 7, 2),
    (24, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 8, 1),
    (25, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 8, 2),
    (26, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 8, 3),
    (27, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 8, 4),
    (28, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 8, 5),
    (29, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 8, 6),
    (30, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 9, 2),
    (31, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 10, 1),
    (32, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 10, 2),
    (33, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 10, 3),
    (34, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 10, 4),
    (35, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 10, 5),
    (36, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 11, 1),
    (37, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 11, 2),
    (38, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 11, 3),
    (39, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 12, 1),
    (40, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 12, 2),
    (41, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 12, 3),
    (42, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 12, 4);
    INSERT INTO [VaiTroQuyen] ([Id], [DaXoa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [PhamVi], [QuyenId], [VaiTroId])
    VALUES (43, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 12, 5),
    (44, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 12, 6),
    (45, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 13, 2),
    (46, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 13, 3),
    (47, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 14, 1),
    (48, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 14, 2),
    (49, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 14, 3),
    (50, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 14, 4),
    (51, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 14, 5),
    (52, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 14, 6),
    (53, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 15, 2),
    (54, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 15, 3),
    (55, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 16, 2),
    (56, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 17, 1),
    (57, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 17, 2),
    (58, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 17, 3),
    (59, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 17, 4),
    (60, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 17, 5),
    (61, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 17, 6),
    (62, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 18, 3),
    (63, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 18, 6),
    (64, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 19, 2),
    (65, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 19, 3),
    (66, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 20, 2),
    (67, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 20, 5),
    (68, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 21, 2),
    (69, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 21, 3),
    (70, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 21, 4),
    (71, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 21, 5),
    (72, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 22, 3),
    (73, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 23, 2),
    (74, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 24, 1),
    (75, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 24, 2),
    (76, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 25, 2),
    (77, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 25, 4),
    (78, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 25, 5),
    (79, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 26, 4),
    (80, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 27, 5),
    (81, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 28, 4),
    (82, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 29, 2),
    (83, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 29, 4),
    (84, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 29, 5);
    INSERT INTO [VaiTroQuyen] ([Id], [DaXoa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [PhamVi], [QuyenId], [VaiTroId])
    VALUES (85, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 29, 6),
    (86, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 30, 1),
    (87, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 30, 2),
    (88, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 30, 4),
    (89, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 30, 5),
    (90, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 31, 1),
    (91, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 32, 1),
    (92, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 32, 4),
    (93, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 33, 1),
    (94, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 33, 2),
    (95, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 33, 3),
    (96, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 33, 4),
    (97, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 33, 5),
    (98, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 33, 6),
    (99, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 34, 1),
    (100, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 34, 2),
    (101, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 35, 1),
    (102, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 35, 2),
    (103, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 36, 1),
    (104, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 36, 2),
    (105, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 37, 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NhanVien_DanTocId] ON [NhanVien] ([DanTocId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NhanVien_LyDoNghiViecId] ON [NhanVien] ([LyDoNghiViecId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NhanVien_NganHangId] ON [NhanVien] ([NganHangId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NhanVien_QuocTichId] ON [NhanVien] ([QuocTichId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NhanVien_TonGiaoId] ON [NhanVien] ([TonGiaoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NhanVien_TrinhDoHocVanId] ON [NhanVien] ([TrinhDoHocVanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NguoiPhuThuoc_QuanHeId] ON [NguoiPhuThuoc] ([QuanHeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DanhMuc_LoaiDanhMucId_Ma] ON [DanhMuc] ([LoaiDanhMucId], [Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_DanhMuc_LoaiDanhMucId_ThuTu] ON [DanhMuc] ([LoaiDanhMucId], [ThuTu]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LoaiDanhMuc_Ma] ON [LoaiDanhMuc] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NhatKyDangNhap_NguoiDungId_ThoiDiem] ON [NhatKyDangNhap] ([NguoiDungId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_NhatKyDangNhap_ThoiDiem] ON [NhatKyDangNhap] ([ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Quyen_Ma] ON [Quyen] ([Ma]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    CREATE INDEX [IX_VaiTroQuyen_QuyenId] ON [VaiTroQuyen] ([QuyenId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_VaiTroQuyen_VaiTroId_QuyenId] ON [VaiTroQuyen] ([VaiTroId], [QuyenId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [BangLuong] ADD CONSTRAINT [FK_BangLuong_NguoiDung_NguoiDuyetId] FOREIGN KEY ([NguoiDuyetId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [LichSuDuyet] ADD CONSTRAINT [FK_LichSuDuyet_NguoiDung_NguoiThucHienId] FOREIGN KEY ([NguoiThucHienId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDung] ADD CONSTRAINT [FK_NguoiDung_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungClaim] ADD CONSTRAINT [FK_NguoiDungClaim_NguoiDung_UserId] FOREIGN KEY ([UserId]) REFERENCES [NguoiDung] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungDangNhapNgoai] ADD CONSTRAINT [FK_NguoiDungDangNhapNgoai_NguoiDung_UserId] FOREIGN KEY ([UserId]) REFERENCES [NguoiDung] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungToken] ADD CONSTRAINT [FK_NguoiDungToken_NguoiDung_UserId] FOREIGN KEY ([UserId]) REFERENCES [NguoiDung] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungVaiTro] ADD CONSTRAINT [FK_NguoiDungVaiTro_NguoiDung_UserId] FOREIGN KEY ([UserId]) REFERENCES [NguoiDung] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiDungVaiTro] ADD CONSTRAINT [FK_NguoiDungVaiTro_VaiTro_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [VaiTro] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NguoiPhuThuoc] ADD CONSTRAINT [FK_NguoiPhuThuoc_DanhMuc_QuanHeId] FOREIGN KEY ([QuanHeId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_DanhMuc_DanTocId] FOREIGN KEY ([DanTocId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_DanhMuc_LyDoNghiViecId] FOREIGN KEY ([LyDoNghiViecId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_DanhMuc_NganHangId] FOREIGN KEY ([NganHangId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_DanhMuc_QuocTichId] FOREIGN KEY ([QuocTichId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_DanhMuc_TonGiaoId] FOREIGN KEY ([TonGiaoId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_DanhMuc_TrinhDoHocVanId] FOREIGN KEY ([TrinhDoHocVanId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [RefreshToken] ADD CONSTRAINT [FK_RefreshToken_NguoiDung_NguoiDungId] FOREIGN KEY ([NguoiDungId]) REFERENCES [NguoiDung] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [VaiTroClaim] ADD CONSTRAINT [FK_VaiTroClaim_VaiTro_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [VaiTro] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    ALTER TABLE [XacNhanBangCongBoPhan] ADD CONSTRAINT [FK_XacNhanBangCongBoPhan_NguoiDung_NguoiXacNhanId] FOREIGN KEY ([NguoiXacNhanId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217065750_ThemTaiKhoanVaDanhMuc'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217065750_ThemTaiKhoanVaDanhMuc', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LichSuCongTac]') AND [c].[name] = N'SoQuyetDinh');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [LichSuCongTac] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [LichSuCongTac] DROP COLUMN [SoQuyetDinh];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC sp_rename N'[NhanVien].[SoSoBHXH]', N'MaSoBHXH', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [QuyetDinhId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [LaDoanVienCongDoan] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [NgayThamGiaBHXH] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [NoiKCBMa] nvarchar(10) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [NoiKCBTen] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [TinhTrangCuTru] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [TrangThaiBaoHiem] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NguoiPhuThuoc] ADD [HoSoKeKhaiId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NguoiPhuThuoc] ADD [NgayDangKy] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NguoiPhuThuoc] ADD [TrangThaiDangKy] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [LichSuCongTac] ADD [QuyetDinhId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [BangDongBaoHiem] (
        [Id] int NOT NULL IDENTITY,
        [KyLuongId] int NOT NULL,
        [TrangThai] int NOT NULL,
        [TongNLD] decimal(18,2) NOT NULL,
        [TongDN] decimal(18,2) NOT NULL,
        [TongPhaiNop] decimal(18,2) NOT NULL,
        [SoDaNop] decimal(18,2) NULL,
        [NgayNop] date NULL,
        [SoTheoC12] decimal(18,2) NULL,
        [ChenhLech] decimal(18,2) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BangDongBaoHiem] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BangDongBaoHiem_Tong] CHECK ([TongNLD] >= 0 AND [TongDN] >= 0 AND [TongPhaiNop] >= 0 AND ([SoDaNop] IS NULL OR [SoDaNop] >= 0) AND ([SoTheoC12] IS NULL OR [SoTheoC12] >= 0)),
        CONSTRAINT [FK_BangDongBaoHiem_KyLuong_KyLuongId] FOREIGN KEY ([KyLuongId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [ChucVu] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(30) NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [CapQuanLy] int NOT NULL,
        [LoaiPhuCapId] int NULL,
        [MucPhuCapMacDinh] decimal(18,2) NULL,
        [VaiTroGoiYId] int NULL,
        [DangHoatDong] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ChucVu] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChucVu_CapQuanLy] CHECK ([CapQuanLy] >= 1),
        CONSTRAINT [CK_ChucVu_MucPhuCap] CHECK ([MucPhuCapMacDinh] IS NULL OR [MucPhuCapMacDinh] >= 0),
        CONSTRAINT [FK_ChucVu_LoaiPhuCap_LoaiPhuCapId] FOREIGN KEY ([LoaiPhuCapId]) REFERENCES [LoaiPhuCap] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ChucVu_VaiTro_VaiTroGoiYId] FOREIGN KEY ([VaiTroGoiYId]) REFERENCES [VaiTro] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [ChungTuKhauTruThue] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [Nam] int NOT NULL,
        [TuThang] int NOT NULL,
        [DenThang] int NOT NULL,
        [MauSo] nvarchar(30) NULL,
        [KyHieu] nvarchar(30) NULL,
        [SoChungTu] nvarchar(30) NULL,
        [NgayLap] date NOT NULL,
        [TongTNCT] decimal(18,2) NOT NULL,
        [SoThueDaKhauTru] decimal(18,2) NOT NULL,
        [TrangThai] int NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ChungTuKhauTruThue] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChungTuKhauTruThue_Ky] CHECK ([TuThang] >= 1 AND [DenThang] <= 12 AND [DenThang] >= [TuThang] AND [Nam] >= 2000),
        CONSTRAINT [CK_ChungTuKhauTruThue_SoTien] CHECK ([TongTNCT] >= 0 AND [SoThueDaKhauTru] >= 0),
        CONSTRAINT [FK_ChungTuKhauTruThue_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [HoSoKeKhai] (
        [Id] int NOT NULL IDENTITY,
        [Loai] int NOT NULL,
        [Nam] int NOT NULL,
        [Thang] int NULL,
        [Quy] int NULL,
        [TuNgay] date NOT NULL,
        [DenNgay] date NOT NULL,
        [LanBoSung] int NOT NULL,
        [TrangThai] int NOT NULL,
        [NgayNop] date NULL,
        [MaTiepNhan] nvarchar(100) NULL,
        [KetQua] nvarchar(2000) NULL,
        [DuongDanFileNop] nvarchar(500) NULL,
        [DuongDanFileKetQua] nvarchar(500) NULL,
        [SoLieuTongHop] nvarchar(max) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HoSoKeKhai] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HoSoKeKhai_Ky] CHECK ([DenNgay] >= [TuNgay] AND [Nam] >= 2000),
        CONSTRAINT [CK_HoSoKeKhai_LanBoSung] CHECK ([LanBoSung] >= 0),
        CONSTRAINT [CK_HoSoKeKhai_Quy] CHECK ([Quy] IS NULL OR ([Quy] >= 1 AND [Quy] <= 4)),
        CONSTRAINT [CK_HoSoKeKhai_Thang] CHECK ([Thang] IS NULL OR ([Thang] >= 1 AND [Thang] <= 12)),
        CONSTRAINT [CK_HoSoKeKhai_ThangHoacQuy] CHECK ([Thang] IS NULL OR [Quy] IS NULL)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [HoSoThueNam] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [Nam] int NOT NULL,
        [UyQuyenQuyetToan] bit NOT NULL,
        [NgayUyQuyen] date NULL,
        [CamKet08] bit NOT NULL,
        [NgayCamKet] date NULL,
        [DuongDanTaiLieu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HoSoThueNam] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HoSoThueNam_Nam] CHECK ([Nam] >= 2000),
        CONSTRAINT [FK_HoSoThueNam_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [BangDongBaoHiemChiTiet] (
        [Id] int NOT NULL IDENTITY,
        [BangDongBaoHiemId] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [LuongDongBH] decimal(18,2) NOT NULL,
        [BhxhNLD] decimal(18,2) NOT NULL,
        [BhytNLD] decimal(18,2) NOT NULL,
        [BhtnNLD] decimal(18,2) NOT NULL,
        [DoanPhiNLD] decimal(18,2) NOT NULL,
        [HuuTriDN] decimal(18,2) NOT NULL,
        [OmDauThaiSanDN] decimal(18,2) NOT NULL,
        [TnldBnnDN] decimal(18,2) NOT NULL,
        [BhytDN] decimal(18,2) NOT NULL,
        [BhtnDN] decimal(18,2) NOT NULL,
        [KpcdDN] decimal(18,2) NOT NULL,
        [DieuChinh] decimal(18,2) NOT NULL,
        [TyLeSnapshot] nvarchar(max) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BangDongBaoHiemChiTiet] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BangDongBaoHiemChiTiet_SoTien] CHECK ([LuongDongBH] >= 0 AND [BhxhNLD] >= 0 AND [BhytNLD] >= 0 AND [BhtnNLD] >= 0 AND [DoanPhiNLD] >= 0 AND [HuuTriDN] >= 0 AND [OmDauThaiSanDN] >= 0 AND [TnldBnnDN] >= 0 AND [BhytDN] >= 0 AND [BhtnDN] >= 0 AND [KpcdDN] >= 0),
        CONSTRAINT [FK_BangDongBaoHiemChiTiet_BangDongBaoHiem_BangDongBaoHiemId] FOREIGN KEY ([BangDongBaoHiemId]) REFERENCES [BangDongBaoHiem] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_BangDongBaoHiemChiTiet_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [QuyetDinhNhanSu] (
        [Id] int NOT NULL IDENTITY,
        [SoQuyetDinh] nvarchar(50) NOT NULL,
        [Loai] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [NgayKy] date NOT NULL,
        [NgayHieuLuc] date NOT NULL,
        [NgayHetHieuLuc] date NULL,
        [NguoiKy] nvarchar(200) NULL,
        [ChucVuNguoiKy] nvarchar(200) NULL,
        [TrangThai] int NOT NULL,
        [NoiDung] nvarchar(4000) NULL,
        [BoPhanMoiId] int NULL,
        [ChucDanhMoiId] int NULL,
        [CapBacMoiId] int NULL,
        [ChucVuId] int NULL,
        [LaKiemNhiem] bit NOT NULL,
        [LuongCoBanMoi] decimal(18,2) NULL,
        [LuongDongBaoHiemMoi] decimal(18,2) NULL,
        [PhuLucHopDongId] int NULL,
        [ThoiDiemApDung] datetime2 NULL,
        [DuongDanBanScan] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_QuyetDinhNhanSu] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_QuyetDinhNhanSu_Luong] CHECK (([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0)),
        CONSTRAINT [CK_QuyetDinhNhanSu_NgayHetHieuLuc] CHECK ([NgayHetHieuLuc] IS NULL OR [NgayHetHieuLuc] >= [NgayHieuLuc]),
        CONSTRAINT [FK_QuyetDinhNhanSu_BoPhan_BoPhanMoiId] FOREIGN KEY ([BoPhanMoiId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_QuyetDinhNhanSu_CapBac_CapBacMoiId] FOREIGN KEY ([CapBacMoiId]) REFERENCES [CapBac] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_QuyetDinhNhanSu_ChucDanh_ChucDanhMoiId] FOREIGN KEY ([ChucDanhMoiId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_QuyetDinhNhanSu_ChucVu_ChucVuId] FOREIGN KEY ([ChucVuId]) REFERENCES [ChucVu] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_QuyetDinhNhanSu_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_QuyetDinhNhanSu_PhuLucHopDong_PhuLucHopDongId] FOREIGN KEY ([PhuLucHopDongId]) REFERENCES [PhuLucHopDong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [HoSoHuongCheDo] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [LoaiCheDo] int NOT NULL,
        [TuNgay] date NOT NULL,
        [DenNgay] date NOT NULL,
        [SoNgay] decimal(18,2) NOT NULL,
        [DonTuId] int NULL,
        [SoSeriChungNhan] nvarchar(50) NULL,
        [HoSoKeKhaiId] int NULL,
        [SoTienDeNghi] decimal(18,2) NULL,
        [SoTienDuocDuyet] decimal(18,2) NULL,
        [NgayNhanTien] date NULL,
        [DaChiTraNLD] bit NOT NULL,
        [GhiChu] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HoSoHuongCheDo] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HoSoHuongCheDo_SoTien] CHECK (([SoTienDeNghi] IS NULL OR [SoTienDeNghi] >= 0) AND ([SoTienDuocDuyet] IS NULL OR [SoTienDuocDuyet] >= 0)),
        CONSTRAINT [CK_HoSoHuongCheDo_ThoiGian] CHECK ([DenNgay] >= [TuNgay] AND [SoNgay] >= 0),
        CONSTRAINT [FK_HoSoHuongCheDo_DonTu_DonTuId] FOREIGN KEY ([DonTuId]) REFERENCES [DonTu] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoHuongCheDo_HoSoKeKhai_HoSoKeKhaiId] FOREIGN KEY ([HoSoKeKhaiId]) REFERENCES [HoSoKeKhai] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoHuongCheDo_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [QuyetToanThueChiTiet] (
        [Id] int NOT NULL IDENTITY,
        [HoSoKeKhaiId] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [BangKe] int NOT NULL,
        [TongTNCT] decimal(18,2) NOT NULL,
        [TongMienThue] decimal(18,2) NOT NULL,
        [SoThangGiamTruBanThan] int NOT NULL,
        [SoNPT] int NOT NULL,
        [TongGiamTruGiaCanh] decimal(18,2) NOT NULL,
        [TongBaoHiem] decimal(18,2) NOT NULL,
        [ThuNhapTinhThue] decimal(18,2) NOT NULL,
        [ThuePhaiNop] decimal(18,2) NOT NULL,
        [ThueDaKhauTru] decimal(18,2) NOT NULL,
        [ChenhLech] decimal(18,2) NOT NULL,
        [XuLyTaiKyLuongId] int NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_QuyetToanThueChiTiet] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_QuyetToanThueChiTiet_SoThang] CHECK ([SoThangGiamTruBanThan] >= 0 AND [SoThangGiamTruBanThan] <= 12 AND [SoNPT] >= 0),
        CONSTRAINT [CK_QuyetToanThueChiTiet_SoTien] CHECK ([TongTNCT] >= 0 AND [TongMienThue] >= 0 AND [TongGiamTruGiaCanh] >= 0 AND [TongBaoHiem] >= 0 AND [ThuNhapTinhThue] >= 0 AND [ThuePhaiNop] >= 0 AND [ThueDaKhauTru] >= 0),
        CONSTRAINT [FK_QuyetToanThueChiTiet_HoSoKeKhai_HoSoKeKhaiId] FOREIGN KEY ([HoSoKeKhaiId]) REFERENCES [HoSoKeKhai] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_QuyetToanThueChiTiet_KyLuong_XuLyTaiKyLuongId] FOREIGN KEY ([XuLyTaiKyLuongId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_QuyetToanThueChiTiet_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [BienDongBaoHiem] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [PhuongAn] int NOT NULL,
        [TuThang] date NOT NULL,
        [DenThang] date NULL,
        [LuongDongCu] decimal(18,2) NULL,
        [LuongDongMoi] decimal(18,2) NULL,
        [ChucDanhMoi] nvarchar(200) NULL,
        [QuyetDinhId] int NULL,
        [HopDongId] int NULL,
        [PhuLucHopDongId] int NULL,
        [DonTuId] int NULL,
        [HoSoKeKhaiId] int NULL,
        [TrangThai] int NOT NULL,
        [GhiChu] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BienDongBaoHiem] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BienDongBaoHiem_DenThang] CHECK ([DenThang] IS NULL OR [DenThang] >= [TuThang]),
        CONSTRAINT [CK_BienDongBaoHiem_Luong] CHECK (([LuongDongCu] IS NULL OR [LuongDongCu] >= 0) AND ([LuongDongMoi] IS NULL OR [LuongDongMoi] >= 0)),
        CONSTRAINT [FK_BienDongBaoHiem_DonTu_DonTuId] FOREIGN KEY ([DonTuId]) REFERENCES [DonTu] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BienDongBaoHiem_HoSoKeKhai_HoSoKeKhaiId] FOREIGN KEY ([HoSoKeKhaiId]) REFERENCES [HoSoKeKhai] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BienDongBaoHiem_HopDong_HopDongId] FOREIGN KEY ([HopDongId]) REFERENCES [HopDong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BienDongBaoHiem_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BienDongBaoHiem_PhuLucHopDong_PhuLucHopDongId] FOREIGN KEY ([PhuLucHopDongId]) REFERENCES [PhuLucHopDong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BienDongBaoHiem_QuyetDinhNhanSu_QuyetDinhId] FOREIGN KEY ([QuyetDinhId]) REFERENCES [QuyetDinhNhanSu] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [BoNhiemChucVu] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [ChucVuId] int NOT NULL,
        [BoPhanId] int NOT NULL,
        [TuNgay] date NOT NULL,
        [DenNgay] date NULL,
        [LaKiemNhiem] bit NOT NULL,
        [QuyetDinhBoNhiemId] int NOT NULL,
        [QuyetDinhMienNhiemId] int NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BoNhiemChucVu] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BoNhiemChucVu_NhiemKy] CHECK ([DenNgay] IS NULL OR [DenNgay] >= [TuNgay]),
        CONSTRAINT [FK_BoNhiemChucVu_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BoNhiemChucVu_ChucVu_ChucVuId] FOREIGN KEY ([ChucVuId]) REFERENCES [ChucVu] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BoNhiemChucVu_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BoNhiemChucVu_QuyetDinhNhanSu_QuyetDinhBoNhiemId] FOREIGN KEY ([QuyetDinhBoNhiemId]) REFERENCES [QuyetDinhNhanSu] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BoNhiemChucVu_QuyetDinhNhanSu_QuyetDinhMienNhiemId] FOREIGN KEY ([QuyetDinhMienNhiemId]) REFERENCES [QuyetDinhNhanSu] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE TABLE [QuyetDinhPhuCap] (
        [Id] int NOT NULL IDENTITY,
        [QuyetDinhId] int NOT NULL,
        [LoaiPhuCapId] int NOT NULL,
        [SoTienMoi] decimal(18,2) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_QuyetDinhPhuCap] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_QuyetDinhPhuCap_SoTien] CHECK ([SoTienMoi] >= 0),
        CONSTRAINT [FK_QuyetDinhPhuCap_LoaiPhuCap_LoaiPhuCapId] FOREIGN KEY ([LoaiPhuCapId]) REFERENCES [LoaiPhuCap] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_QuyetDinhPhuCap_QuyetDinhNhanSu_QuyetDinhId] FOREIGN KEY ([QuyetDinhId]) REFERENCES [QuyetDinhNhanSu] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CapQuanLy', N'DaXoa', N'DangHoatDong', N'LoaiPhuCapId', N'Ma', N'MucPhuCapMacDinh', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'VaiTroGoiYId') AND [object_id] = OBJECT_ID(N'[ChucVu]'))
        SET IDENTITY_INSERT [ChucVu] ON;
    EXEC(N'INSERT INTO [ChucVu] ([Id], [CapQuanLy], [DaXoa], [DangHoatDong], [LoaiPhuCapId], [Ma], [MucPhuCapMacDinh], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [VaiTroGoiYId])
    VALUES (1, 1, CAST(0 AS bit), CAST(1 AS bit), NULL, N''TONG_QUAN_LY'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tổng quản lý'', 5),
    (2, 2, CAST(0 AS bit), CAST(1 AS bit), NULL, N''TRUONG_BO_PHAN'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trưởng bộ phận'', 3),
    (3, 3, CAST(0 AS bit), CAST(1 AS bit), NULL, N''PHO_BO_PHAN'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phó bộ phận'', NULL),
    (4, 4, CAST(0 AS bit), CAST(1 AS bit), NULL, N''TRUONG_CA'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trưởng ca'', NULL),
    (5, 4, CAST(0 AS bit), CAST(1 AS bit), NULL, N''GIAM_SAT'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Giám sát'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CapQuanLy', N'DaXoa', N'DangHoatDong', N'LoaiPhuCapId', N'Ma', N'MucPhuCapMacDinh', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'VaiTroGoiYId') AND [object_id] = OBJECT_ID(N'[ChucVu]'))
        SET IDENTITY_INSERT [ChucVu] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] ON;
    EXEC(N'INSERT INTO [Quyen] ([Id], [CoPhamVi], [Ma], [PhanHe], [Ten])
    VALUES (38, CAST(1 AS bit), N''QUYET_DINH.XEM'', N''Quyết định'', N''Xem quyết định nhân sự, nhiệm kỳ chức vụ''),
    (39, CAST(0 AS bit), N''QUYET_DINH.QUAN_LY'', N''Quyết định'', N''Lập, áp dụng, hủy quyết định nhân sự''),
    (40, CAST(0 AS bit), N''QUYET_DINH.KY'', N''Quyết định'', N''Ký/duyệt quyết định nhân sự''),
    (41, CAST(1 AS bit), N''BAO_HIEM.XEM'', N''Bảo hiểm'', N''Xem biến động, danh sách đóng, hồ sơ BHXH''),
    (42, CAST(0 AS bit), N''BAO_HIEM.QUAN_LY'', N''Bảo hiểm'', N''Quản lý biến động, hồ sơ kê khai, chế độ BHXH''),
    (43, CAST(1 AS bit), N''THUE.XEM'', N''Thuế'', N''Xem tờ khai, quyết toán, chứng từ thuế TNCN''),
    (44, CAST(0 AS bit), N''THUE.QUAN_LY'', N''Thuế'', N''Lập tờ khai, quyết toán, phát hành chứng từ thuế'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] ON;
    EXEC(N'INSERT INTO [VaiTroQuyen] ([Id], [DaXoa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [PhamVi], [QuyenId], [VaiTroId])
    VALUES (106, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 38, 1),
    (107, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 38, 2),
    (108, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 38, 3),
    (109, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 38, 5),
    (110, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 38, 6),
    (111, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 39, 2),
    (112, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 40, 5),
    (113, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 41, 2),
    (114, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 41, 4),
    (115, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 41, 5),
    (116, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 41, 6),
    (117, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 42, 2),
    (118, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 43, 2),
    (119, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 43, 4),
    (120, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 43, 5),
    (121, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 43, 6),
    (122, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 44, 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_PhuLucHopDong_QuyetDinhId] ON [PhuLucHopDong] ([QuyetDinhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NhanVien_MaSoBHXH] ON [NhanVien] ([MaSoBHXH]) WHERE [MaSoBHXH] IS NOT NULL AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_NguoiPhuThuoc_HoSoKeKhaiId] ON [NguoiPhuThuoc] ([HoSoKeKhaiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_LichSuCongTac_QuyetDinhId] ON [LichSuCongTac] ([QuyetDinhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BangDongBaoHiem_KyLuongId] ON [BangDongBaoHiem] ([KyLuongId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BangDongBaoHiemChiTiet_BangDongBaoHiemId_NhanVienId] ON [BangDongBaoHiemChiTiet] ([BangDongBaoHiemId], [NhanVienId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BangDongBaoHiemChiTiet_NhanVienId] ON [BangDongBaoHiemChiTiet] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BienDongBaoHiem_DonTuId] ON [BienDongBaoHiem] ([DonTuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BienDongBaoHiem_HopDongId] ON [BienDongBaoHiem] ([HopDongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BienDongBaoHiem_HoSoKeKhaiId] ON [BienDongBaoHiem] ([HoSoKeKhaiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BienDongBaoHiem_NhanVienId_TuThang] ON [BienDongBaoHiem] ([NhanVienId], [TuThang]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BienDongBaoHiem_PhuLucHopDongId] ON [BienDongBaoHiem] ([PhuLucHopDongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BienDongBaoHiem_QuyetDinhId] ON [BienDongBaoHiem] ([QuyetDinhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BienDongBaoHiem_TrangThai_TuThang] ON [BienDongBaoHiem] ([TrangThai], [TuThang]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BoNhiemChucVu_BoPhanId_ChucVuId_TuNgay] ON [BoNhiemChucVu] ([BoPhanId], [ChucVuId], [TuNgay]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BoNhiemChucVu_ChucVuId] ON [BoNhiemChucVu] ([ChucVuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BoNhiemChucVu_QuyetDinhBoNhiemId] ON [BoNhiemChucVu] ([QuyetDinhBoNhiemId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_BoNhiemChucVu_QuyetDinhMienNhiemId] ON [BoNhiemChucVu] ([QuyetDinhMienNhiemId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_BoNhiemChucVu_MotChucVuChinhDangMo] ON [BoNhiemChucVu] ([NhanVienId]) WHERE [DenNgay] IS NULL AND [LaKiemNhiem] = 0 AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_ChucVu_LoaiPhuCapId] ON [ChucVu] ([LoaiPhuCapId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ChucVu_Ma] ON [ChucVu] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_ChucVu_VaiTroGoiYId] ON [ChucVu] ([VaiTroGoiYId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ChungTuKhauTruThue_KyHieu_SoChungTu] ON [ChungTuKhauTruThue] ([KyHieu], [SoChungTu]) WHERE [KyHieu] IS NOT NULL AND [SoChungTu] IS NOT NULL AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_ChungTuKhauTruThue_NhanVienId_Nam] ON [ChungTuKhauTruThue] ([NhanVienId], [Nam]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_HoSoHuongCheDo_DonTuId] ON [HoSoHuongCheDo] ([DonTuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_HoSoHuongCheDo_HoSoKeKhaiId] ON [HoSoHuongCheDo] ([HoSoKeKhaiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_HoSoHuongCheDo_NhanVienId_TuNgay] ON [HoSoHuongCheDo] ([NhanVienId], [TuNgay]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_HoSoKeKhai_Ky] ON [HoSoKeKhai] ([Loai], [Nam], [Thang], [Quy], [LanBoSung]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HoSoThueNam_NhanVienId_Nam] ON [HoSoThueNam] ([NhanVienId], [Nam]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhNhanSu_BoPhanMoiId] ON [QuyetDinhNhanSu] ([BoPhanMoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhNhanSu_CapBacMoiId] ON [QuyetDinhNhanSu] ([CapBacMoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhNhanSu_ChucDanhMoiId] ON [QuyetDinhNhanSu] ([ChucDanhMoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhNhanSu_ChucVuId] ON [QuyetDinhNhanSu] ([ChucVuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhNhanSu_NhanVienId_NgayHieuLuc] ON [QuyetDinhNhanSu] ([NhanVienId], [NgayHieuLuc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhNhanSu_PhuLucHopDongId] ON [QuyetDinhNhanSu] ([PhuLucHopDongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_QuyetDinhNhanSu_SoQuyetDinh] ON [QuyetDinhNhanSu] ([SoQuyetDinh]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhNhanSu_TrangThai_NgayHieuLuc] ON [QuyetDinhNhanSu] ([TrangThai], [NgayHieuLuc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhPhuCap_LoaiPhuCapId] ON [QuyetDinhPhuCap] ([LoaiPhuCapId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_QuyetDinhPhuCap_QuyetDinhId_LoaiPhuCapId] ON [QuyetDinhPhuCap] ([QuyetDinhId], [LoaiPhuCapId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_QuyetToanThueChiTiet_HoSoKeKhaiId_NhanVienId] ON [QuyetToanThueChiTiet] ([HoSoKeKhaiId], [NhanVienId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetToanThueChiTiet_NhanVienId] ON [QuyetToanThueChiTiet] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    CREATE INDEX [IX_QuyetToanThueChiTiet_XuLyTaiKyLuongId] ON [QuyetToanThueChiTiet] ([XuLyTaiKyLuongId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [LichSuCongTac] ADD CONSTRAINT [FK_LichSuCongTac_QuyetDinhNhanSu_QuyetDinhId] FOREIGN KEY ([QuyetDinhId]) REFERENCES [QuyetDinhNhanSu] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [NguoiPhuThuoc] ADD CONSTRAINT [FK_NguoiPhuThuoc_HoSoKeKhai_HoSoKeKhaiId] FOREIGN KEY ([HoSoKeKhaiId]) REFERENCES [HoSoKeKhai] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD CONSTRAINT [FK_PhuLucHopDong_QuyetDinhNhanSu_QuyetDinhId] FOREIGN KEY ([QuyetDinhId]) REFERENCES [QuyetDinhNhanSu] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217073229_ThemQuyetDinhBaoHiemThue'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217073229_ThemQuyetDinhBaoHiemThue', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [NoiSinhChiTiet] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [NoiSinhTinhThanhId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [QueQuanTinhThanhId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [TenKhongDau] nvarchar(200) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    CREATE TABLE [TinhThanh] (
        [Id] int NOT NULL IDENTITY,
        [Ma] varchar(5) NOT NULL,
        [Ten] nvarchar(100) NOT NULL,
        [LoaiDonVi] int NOT NULL,
        [ConHieuLuc] bit NOT NULL,
        [NgayHetHieuLuc] date NULL,
        [SapNhapVaoId] int NULL,
        [ThuTu] int NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_TinhThanh] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_TinhThanh_KhongTuSapNhap] CHECK ([SapNhapVaoId] IS NULL OR [SapNhapVaoId] <> [Id]),
        CONSTRAINT [CK_TinhThanh_SapNhap] CHECK (([ConHieuLuc] = 1 AND [SapNhapVaoId] IS NULL) OR ([ConHieuLuc] = 0 AND [SapNhapVaoId] IS NOT NULL)),
        CONSTRAINT [FK_TinhThanh_TinhThanh_SapNhapVaoId] FOREIGN KEY ([SapNhapVaoId]) REFERENCES [TinhThanh] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] ON;
    EXEC(N'INSERT INTO [ThamSoHeThong] ([Id], [DaXoa], [GiaTri], [Ma], [MoTa], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao])
    VALUES (1, CAST(0 AS bit), N''pdf,jpg,jpeg,png,docx,xlsx'', N''TEP_DUOI_CHO_PHEP'', N''Đuôi tệp đính kèm được phép (phân tách dấu phẩy)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (2, CAST(0 AS bit), N''10'', N''TEP_DUNG_LUONG_MB'', N''Dung lượng tối đa một tệp đính kèm (MB)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (3, CAST(0 AS bit), N''2'', N''ANH_DAI_DIEN_DUNG_LUONG_MB'', N''Dung lượng tối đa ảnh đại diện (MB)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (4, CAST(0 AS bit), N''30'', N''CHUNG_CHI_CANH_BAO_NGAY'', N''Số ngày trước hạn để cảnh báo chứng chỉ sắp hết hạn'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConHieuLuc', N'DaXoa', N'LoaiDonVi', N'Ma', N'NgayCapNhat', N'NgayHetHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'SapNhapVaoId', N'Ten', N'ThuTu') AND [object_id] = OBJECT_ID(N'[TinhThanh]'))
        SET IDENTITY_INSERT [TinhThanh] ON;
    EXEC(N'INSERT INTO [TinhThanh] ([Id], [ConHieuLuc], [DaXoa], [LoaiDonVi], [Ma], [NgayCapNhat], [NgayHetHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao], [SapNhapVaoId], [Ten], [ThuTu])
    VALUES (1, CAST(1 AS bit), CAST(0 AS bit), 2, ''01'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Hà Nội'', 1),
    (2, CAST(1 AS bit), CAST(0 AS bit), 1, ''04'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Cao Bằng'', 2),
    (3, CAST(1 AS bit), CAST(0 AS bit), 1, ''08'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Tuyên Quang'', 3),
    (4, CAST(1 AS bit), CAST(0 AS bit), 1, ''11'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Điện Biên'', 4),
    (5, CAST(1 AS bit), CAST(0 AS bit), 1, ''12'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Lai Châu'', 5),
    (6, CAST(1 AS bit), CAST(0 AS bit), 1, ''14'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Sơn La'', 6),
    (7, CAST(1 AS bit), CAST(0 AS bit), 1, ''15'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Lào Cai'', 7),
    (8, CAST(1 AS bit), CAST(0 AS bit), 1, ''19'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Thái Nguyên'', 8),
    (9, CAST(1 AS bit), CAST(0 AS bit), 1, ''20'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Lạng Sơn'', 9),
    (10, CAST(1 AS bit), CAST(0 AS bit), 1, ''22'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Quảng Ninh'', 10),
    (11, CAST(1 AS bit), CAST(0 AS bit), 1, ''24'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Bắc Ninh'', 11),
    (12, CAST(1 AS bit), CAST(0 AS bit), 1, ''25'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Phú Thọ'', 12),
    (13, CAST(1 AS bit), CAST(0 AS bit), 2, ''31'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Hải Phòng'', 13),
    (14, CAST(1 AS bit), CAST(0 AS bit), 1, ''33'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Hưng Yên'', 14),
    (15, CAST(1 AS bit), CAST(0 AS bit), 1, ''37'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Ninh Bình'', 15),
    (16, CAST(1 AS bit), CAST(0 AS bit), 1, ''38'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Thanh Hóa'', 16),
    (17, CAST(1 AS bit), CAST(0 AS bit), 1, ''40'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Nghệ An'', 17),
    (18, CAST(1 AS bit), CAST(0 AS bit), 1, ''42'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Hà Tĩnh'', 18),
    (19, CAST(1 AS bit), CAST(0 AS bit), 1, ''44'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Quảng Trị'', 19),
    (20, CAST(1 AS bit), CAST(0 AS bit), 2, ''46'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Huế'', 20),
    (21, CAST(1 AS bit), CAST(0 AS bit), 2, ''48'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Đà Nẵng'', 21),
    (22, CAST(1 AS bit), CAST(0 AS bit), 1, ''51'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Quảng Ngãi'', 22),
    (23, CAST(1 AS bit), CAST(0 AS bit), 1, ''52'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Gia Lai'', 23),
    (24, CAST(1 AS bit), CAST(0 AS bit), 1, ''56'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Khánh Hòa'', 24),
    (25, CAST(1 AS bit), CAST(0 AS bit), 1, ''66'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Đắk Lắk'', 25),
    (26, CAST(1 AS bit), CAST(0 AS bit), 1, ''68'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Lâm Đồng'', 26),
    (27, CAST(1 AS bit), CAST(0 AS bit), 1, ''75'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Đồng Nai'', 27),
    (28, CAST(1 AS bit), CAST(0 AS bit), 2, ''79'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''TP. Hồ Chí Minh'', 28),
    (29, CAST(1 AS bit), CAST(0 AS bit), 1, ''80'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Tây Ninh'', 29),
    (30, CAST(1 AS bit), CAST(0 AS bit), 1, ''82'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Đồng Tháp'', 30),
    (31, CAST(1 AS bit), CAST(0 AS bit), 1, ''86'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Vĩnh Long'', 31),
    (32, CAST(1 AS bit), CAST(0 AS bit), 1, ''91'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''An Giang'', 32),
    (33, CAST(1 AS bit), CAST(0 AS bit), 2, ''92'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Cần Thơ'', 33),
    (34, CAST(1 AS bit), CAST(0 AS bit), 1, ''96'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N''Cà Mau'', 34),
    (35, CAST(0 AS bit), CAST(0 AS bit), 1, ''02'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, N''Hà Giang'', 101),
    (36, CAST(0 AS bit), CAST(0 AS bit), 1, ''15'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 7, N''Yên Bái'', 102),
    (37, CAST(0 AS bit), CAST(0 AS bit), 1, ''06'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 8, N''Bắc Kạn'', 103),
    (38, CAST(0 AS bit), CAST(0 AS bit), 1, ''26'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 12, N''Vĩnh Phúc'', 104),
    (39, CAST(0 AS bit), CAST(0 AS bit), 1, ''17'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 12, N''Hòa Bình'', 105),
    (40, CAST(0 AS bit), CAST(0 AS bit), 1, ''24'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 11, N''Bắc Giang'', 106),
    (41, CAST(0 AS bit), CAST(0 AS bit), 1, ''34'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 14, N''Thái Bình'', 107),
    (42, CAST(0 AS bit), CAST(0 AS bit), 1, ''30'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 13, N''Hải Dương'', 108);
    INSERT INTO [TinhThanh] ([Id], [ConHieuLuc], [DaXoa], [LoaiDonVi], [Ma], [NgayCapNhat], [NgayHetHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao], [SapNhapVaoId], [Ten], [ThuTu])
    VALUES (43, CAST(0 AS bit), CAST(0 AS bit), 1, ''35'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 15, N''Hà Nam'', 109),
    (44, CAST(0 AS bit), CAST(0 AS bit), 1, ''36'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 15, N''Nam Định'', 110),
    (45, CAST(0 AS bit), CAST(0 AS bit), 1, ''44'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 19, N''Quảng Bình'', 111),
    (46, CAST(0 AS bit), CAST(0 AS bit), 1, ''49'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 21, N''Quảng Nam'', 112),
    (47, CAST(0 AS bit), CAST(0 AS bit), 1, ''62'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 22, N''Kon Tum'', 113),
    (48, CAST(0 AS bit), CAST(0 AS bit), 1, ''52'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 23, N''Bình Định'', 114),
    (49, CAST(0 AS bit), CAST(0 AS bit), 1, ''58'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 24, N''Ninh Thuận'', 115),
    (50, CAST(0 AS bit), CAST(0 AS bit), 1, ''67'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 26, N''Đắk Nông'', 116),
    (51, CAST(0 AS bit), CAST(0 AS bit), 1, ''60'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 26, N''Bình Thuận'', 117),
    (52, CAST(0 AS bit), CAST(0 AS bit), 1, ''54'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 25, N''Phú Yên'', 118),
    (53, CAST(0 AS bit), CAST(0 AS bit), 1, ''74'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 28, N''Bình Dương'', 119),
    (54, CAST(0 AS bit), CAST(0 AS bit), 1, ''77'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 28, N''Bà Rịa - Vũng Tàu'', 120),
    (55, CAST(0 AS bit), CAST(0 AS bit), 1, ''70'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 27, N''Bình Phước'', 121),
    (56, CAST(0 AS bit), CAST(0 AS bit), 1, ''80'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 29, N''Long An'', 122),
    (57, CAST(0 AS bit), CAST(0 AS bit), 1, ''94'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 33, N''Sóc Trăng'', 123),
    (58, CAST(0 AS bit), CAST(0 AS bit), 1, ''93'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 33, N''Hậu Giang'', 124),
    (59, CAST(0 AS bit), CAST(0 AS bit), 1, ''83'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 31, N''Bến Tre'', 125),
    (60, CAST(0 AS bit), CAST(0 AS bit), 1, ''84'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 31, N''Trà Vinh'', 126),
    (61, CAST(0 AS bit), CAST(0 AS bit), 1, ''82'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 30, N''Tiền Giang'', 127),
    (62, CAST(0 AS bit), CAST(0 AS bit), 1, ''95'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 34, N''Bạc Liêu'', 128),
    (63, CAST(0 AS bit), CAST(0 AS bit), 1, ''91'', NULL, ''2025-06-30'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 32, N''Kiên Giang'', 129)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConHieuLuc', N'DaXoa', N'LoaiDonVi', N'Ma', N'NgayCapNhat', N'NgayHetHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'SapNhapVaoId', N'Ten', N'ThuTu') AND [object_id] = OBJECT_ID(N'[TinhThanh]'))
        SET IDENTITY_INSERT [TinhThanh] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    CREATE INDEX [IX_NhanVien_NoiSinhTinhThanhId] ON [NhanVien] ([NoiSinhTinhThanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    CREATE INDEX [IX_NhanVien_QueQuanTinhThanhId] ON [NhanVien] ([QueQuanTinhThanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    CREATE INDEX [IX_NhanVien_TenKhongDau] ON [NhanVien] ([TenKhongDau]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    CREATE INDEX [IX_TinhThanh_ConHieuLuc_ThuTu] ON [TinhThanh] ([ConHieuLuc], [ThuTu]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_TinhThanh_Ma] ON [TinhThanh] ([Ma]) WHERE [ConHieuLuc] = 1 AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    CREATE INDEX [IX_TinhThanh_SapNhapVaoId] ON [TinhThanh] ([SapNhapVaoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_TinhThanh_NoiSinhTinhThanhId] FOREIGN KEY ([NoiSinhTinhThanhId]) REFERENCES [TinhThanh] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_TinhThanh_QueQuanTinhThanhId] FOREIGN KEY ([QueQuanTinhThanhId]) REFERENCES [TinhThanh] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041744_ThemTinhThanh'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218041744_ThemTinhThanh', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041852_ThemToChucMacDinh'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BoPhanChaId', N'DaXoa', N'DangHoatDong', N'HuongServiceCharge', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'NhomLaoDongMacDinh', N'Ten', N'TruongBoPhanId', N'VanHanh24x7') AND [object_id] = OBJECT_ID(N'[BoPhan]'))
        SET IDENTITY_INSERT [BoPhan] ON;
    EXEC(N'INSERT INTO [BoPhan] ([Id], [BoPhanChaId], [DaXoa], [DangHoatDong], [HuongServiceCharge], [Ma], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [NhomLaoDongMacDinh], [Ten], [TruongBoPhanId], [VanHanh24x7])
    VALUES (1, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FO'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Tiền sảnh'', NULL, CAST(1 AS bit)),
    (5, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''HK'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Buồng phòng'', NULL, CAST(1 AS bit)),
    (9, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FB'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''F&B Service'', NULL, CAST(1 AS bit)),
    (14, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''BEP'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Bếp'', NULL, CAST(1 AS bit)),
    (19, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''KT'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Kỹ thuật'', NULL, CAST(1 AS bit)),
    (20, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''AN'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''An ninh'', NULL, CAST(1 AS bit)),
    (21, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''SM'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, N''Kinh doanh – Tiếp thị'', NULL, CAST(0 AS bit)),
    (22, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''HCNS'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, N''Hành chính – Nhân sự'', NULL, CAST(0 AS bit)),
    (23, NULL, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''KTOAN'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, N''Kế toán'', NULL, CAST(0 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BoPhanChaId', N'DaXoa', N'DangHoatDong', N'HuongServiceCharge', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'NhomLaoDongMacDinh', N'Ten', N'TruongBoPhanId', N'VanHanh24x7') AND [object_id] = OBJECT_ID(N'[BoPhan]'))
        SET IDENTITY_INSERT [BoPhan] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041852_ThemToChucMacDinh'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Bac', N'DaXoa', N'HeSoDiemSVC', N'LuongToiDa', N'LuongToiThieu', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten') AND [object_id] = OBJECT_ID(N'[CapBac]'))
        SET IDENTITY_INSERT [CapBac] ON;
    EXEC(N'INSERT INTO [CapBac] ([Id], [Bac], [DaXoa], [HeSoDiemSVC], [LuongToiDa], [LuongToiThieu], [Ma], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten])
    VALUES (1, 1, CAST(0 AS bit), 0.0, 0.0, 0.0, N''CB01'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên''),
    (2, 2, CAST(0 AS bit), 0.0, 0.0, 0.0, N''CB02'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên chính / Trưởng nhóm''),
    (3, 3, CAST(0 AS bit), 0.0, 0.0, 0.0, N''CB03'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Giám sát / Trưởng ca''),
    (4, 4, CAST(0 AS bit), 0.0, 0.0, 0.0, N''CB04'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trợ lý quản lý''),
    (5, 5, CAST(0 AS bit), 0.0, 0.0, 0.0, N''CB05'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Quản lý bộ phận''),
    (6, 6, CAST(0 AS bit), 0.0, 0.0, 0.0, N''CB06'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ban điều hành'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Bac', N'DaXoa', N'HeSoDiemSVC', N'LuongToiDa', N'LuongToiThieu', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten') AND [object_id] = OBJECT_ID(N'[CapBac]'))
        SET IDENTITY_INSERT [CapBac] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041852_ThemToChucMacDinh'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BoPhanChaId', N'DaXoa', N'DangHoatDong', N'HuongServiceCharge', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'NhomLaoDongMacDinh', N'Ten', N'TruongBoPhanId', N'VanHanh24x7') AND [object_id] = OBJECT_ID(N'[BoPhan]'))
        SET IDENTITY_INSERT [BoPhan] ON;
    EXEC(N'INSERT INTO [BoPhan] ([Id], [BoPhanChaId], [DaXoa], [DangHoatDong], [HuongServiceCharge], [Ma], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [NhomLaoDongMacDinh], [Ten], [TruongBoPhanId], [VanHanh24x7])
    VALUES (2, 1, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FO-LT'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Lễ tân'', NULL, CAST(1 AS bit)),
    (3, 1, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FO-CON'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Concierge / Hành lý'', NULL, CAST(1 AS bit)),
    (4, 1, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FO-TD'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Tổng đài'', NULL, CAST(1 AS bit)),
    (6, 5, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''HK-BP'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Buồng'', NULL, CAST(1 AS bit)),
    (7, 5, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''HK-GL'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Giặt là'', NULL, CAST(0 AS bit)),
    (8, 5, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''HK-KVC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Khu vực công cộng'', NULL, CAST(0 AS bit)),
    (10, 9, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FB-NH'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Nhà hàng'', NULL, CAST(0 AS bit)),
    (11, 9, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FB-BAR'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Bar'', NULL, CAST(0 AS bit)),
    (12, 9, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FB-RS'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Room Service'', NULL, CAST(1 AS bit)),
    (13, 9, CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''FB-TIEC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Tiệc / Banquet'', NULL, CAST(0 AS bit)),
    (15, 14, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''BEP-NONG'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Bếp nóng'', NULL, CAST(0 AS bit)),
    (16, 14, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''BEP-LANH'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Bếp lạnh'', NULL, CAST(0 AS bit)),
    (17, 14, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''BEP-BANH'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Bếp bánh'', NULL, CAST(0 AS bit)),
    (18, 14, CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N''BEP-STW'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, N''Steward'', NULL, CAST(0 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BoPhanChaId', N'DaXoa', N'DangHoatDong', N'HuongServiceCharge', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'NhomLaoDongMacDinh', N'Ten', N'TruongBoPhanId', N'VanHanh24x7') AND [object_id] = OBJECT_ID(N'[BoPhan]'))
        SET IDENTITY_INSERT [BoPhan] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041852_ThemToChucMacDinh'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BoPhanId', N'DaXoa', N'DangHoatDong', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'TrinhDoYeuCau') AND [object_id] = OBJECT_ID(N'[ChucDanh]'))
        SET IDENTITY_INSERT [ChucDanh] ON;
    EXEC(N'INSERT INTO [ChucDanh] ([Id], [BoPhanId], [DaXoa], [DangHoatDong], [Ma], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [TrinhDoYeuCau])
    VALUES (6, 5, CAST(0 AS bit), CAST(1 AS bit), N''HK-NVB'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên buồng'', 3),
    (7, 5, CAST(0 AS bit), CAST(1 AS bit), N''HK-GS'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Giám sát buồng'', 2),
    (8, 5, CAST(0 AS bit), CAST(1 AS bit), N''HK-GL'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên giặt là'', 3),
    (9, 5, CAST(0 AS bit), CAST(1 AS bit), N''HK-VS'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên vệ sinh công cộng'', 3),
    (10, 9, CAST(0 AS bit), CAST(1 AS bit), N''FB-PV'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên phục vụ'', 3),
    (11, 9, CAST(0 AS bit), CAST(1 AS bit), N''FB-TC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trưởng ca F&B'', 2),
    (12, 9, CAST(0 AS bit), CAST(1 AS bit), N''FB-BAR'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Bartender'', 2),
    (13, 9, CAST(0 AS bit), CAST(1 AS bit), N''FB-RS'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên room service'', 3),
    (14, 9, CAST(0 AS bit), CAST(1 AS bit), N''FB-TIEC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên tiệc'', 3),
    (15, 14, CAST(0 AS bit), CAST(1 AS bit), N''BEP-COM'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Commis'', 2),
    (16, 14, CAST(0 AS bit), CAST(1 AS bit), N''BEP-DEMI'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Demi Chef'', 2),
    (17, 14, CAST(0 AS bit), CAST(1 AS bit), N''BEP-CDP'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chef de Partie'', 2),
    (18, 14, CAST(0 AS bit), CAST(1 AS bit), N''BEP-SOUS'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Sous Chef'', 1),
    (19, 14, CAST(0 AS bit), CAST(1 AS bit), N''BEP-EXE'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Bếp trưởng'', 1),
    (20, 14, CAST(0 AS bit), CAST(1 AS bit), N''BEP-STW'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Steward'', 3),
    (21, 19, CAST(0 AS bit), CAST(1 AS bit), N''KT-KTV'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Kỹ thuật viên'', 2),
    (22, 19, CAST(0 AS bit), CAST(1 AS bit), N''KT-TC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trưởng ca kỹ thuật'', 2),
    (23, 20, CAST(0 AS bit), CAST(1 AS bit), N''AN-NV'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên an ninh'', 3),
    (24, 20, CAST(0 AS bit), CAST(1 AS bit), N''AN-TC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trưởng ca an ninh'', 2),
    (25, 21, CAST(0 AS bit), CAST(1 AS bit), N''SM-NV'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên kinh doanh'', 1),
    (26, 22, CAST(0 AS bit), CAST(1 AS bit), N''HCNS-CV'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chuyên viên nhân sự'', 1),
    (27, 23, CAST(0 AS bit), CAST(1 AS bit), N''KTOAN-KTV'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Kế toán viên'', 1),
    (1, 2, CAST(0 AS bit), CAST(1 AS bit), N''LT-NV'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên lễ tân'', 2),
    (2, 2, CAST(0 AS bit), CAST(1 AS bit), N''LT-TC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trưởng ca lễ tân'', 1),
    (3, 3, CAST(0 AS bit), CAST(1 AS bit), N''CON-HL'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên hành lý'', 3),
    (4, 3, CAST(0 AS bit), CAST(1 AS bit), N''CON-CC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Concierge'', 2),
    (5, 4, CAST(0 AS bit), CAST(1 AS bit), N''TD-NV'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nhân viên tổng đài'', 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BoPhanId', N'DaXoa', N'DangHoatDong', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'TrinhDoYeuCau') AND [object_id] = OBJECT_ID(N'[ChucDanh]'))
        SET IDENTITY_INSERT [ChucDanh] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218041852_ThemToChucMacDinh'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218041852_ThemToChucMacDinh', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    DROP INDEX [IX_QuyetDinhNhanSu_SoQuyetDinh] ON [QuyetDinhNhanSu];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[QuyetDinhNhanSu]') AND [c].[name] = N'SoQuyetDinh');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [QuyetDinhNhanSu] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [QuyetDinhNhanSu] ALTER COLUMN [SoQuyetDinh] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    DECLARE @var5 nvarchar(max);
    SELECT @var5 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[QuyetDinhNhanSu]') AND [c].[name] = N'NgayKy');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [QuyetDinhNhanSu] DROP CONSTRAINT ' + @var5 + ';');
    ALTER TABLE [QuyetDinhNhanSu] ALTER COLUMN [NgayKy] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    ALTER TABLE [QuyetDinhNhanSu] ADD [LoiApDung] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    ALTER TABLE [QuyetDinhNhanSu] ADD [LyDoHuy] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    ALTER TABLE [QuyetDinhNhanSu] ADD [LyDoNghiViecId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    ALTER TABLE [QuyetDinhNhanSu] ADD [NhomLaoDongMoi] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    ALTER TABLE [QuyetDinhNhanSu] ADD [SoTien] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    ALTER TABLE [QuyetDinhNhanSu] ADD [TenFileBanScan] nvarchar(255) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    CREATE INDEX [IX_QuyetDinhNhanSu_LyDoNghiViecId] ON [QuyetDinhNhanSu] ([LyDoNghiViecId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_QuyetDinhNhanSu_SoQuyetDinh] ON [QuyetDinhNhanSu] ([SoQuyetDinh]) WHERE [SoQuyetDinh] IS NOT NULL AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    EXEC(N'ALTER TABLE [QuyetDinhNhanSu] ADD CONSTRAINT [CK_QuyetDinhNhanSu_DaKyCoSo] CHECK ([TrangThai] NOT IN (2, 3) OR ([SoQuyetDinh] IS NOT NULL AND [NgayKy] IS NOT NULL))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    EXEC(N'ALTER TABLE [QuyetDinhNhanSu] ADD CONSTRAINT [CK_QuyetDinhNhanSu_SoTien] CHECK ([SoTien] IS NULL OR [SoTien] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    ALTER TABLE [QuyetDinhNhanSu] ADD CONSTRAINT [FK_QuyetDinhNhanSu_DanhMuc_LyDoNghiViecId] FOREIGN KEY ([LyDoNghiViecId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218095504_BoSungQuyetDinh'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218095504_BoSungQuyetDinh', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [HoSoTuyenDungId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE TABLE [PhieuNhuCauTuyenDung] (
        [Id] int NOT NULL IDENTITY,
        [SoPhieu] varchar(20) NOT NULL,
        [NgayLap] date NOT NULL,
        [NguoiDeXuatId] int NOT NULL,
        [BoPhanId] int NOT NULL,
        [ChucDanhId] int NOT NULL,
        [CapBacId] int NULL,
        [SoLuong] int NOT NULL,
        [SoDaTiepNhan] int NOT NULL,
        [LoaiHinhLamViec] int NOT NULL,
        [NhomLaoDong] int NOT NULL,
        [LyDo] int NOT NULL,
        [NhanVienThayTheId] int NULL,
        [ThoiVuTuNgay] date NULL,
        [ThoiVuDenNgay] date NULL,
        [MoTaCongViec] nvarchar(4000) NOT NULL,
        [TrinhDoToiThieuId] int NULL,
        [YeuCauKinhNghiem] nvarchar(500) NULL,
        [YeuCauNgoaiNgu] nvarchar(500) NULL,
        [YeuCauChungChi] nvarchar(500) NULL,
        [LuongDuKienTu] decimal(18,2) NULL,
        [LuongDuKienDen] decimal(18,2) NULL,
        [NgayCanCo] date NOT NULL,
        [TrangThai] int NOT NULL,
        [NguoiDuyetId] int NULL,
        [NgayDuyet] datetime2 NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PhieuNhuCauTuyenDung] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PhieuNhuCauTuyenDung_Luong] CHECK ([LuongDuKienTu] IS NULL OR [LuongDuKienDen] IS NULL OR [LuongDuKienTu] <= [LuongDuKienDen]),
        CONSTRAINT [CK_PhieuNhuCauTuyenDung_NgayCanCo] CHECK ([NgayCanCo] >= [NgayLap]),
        CONSTRAINT [CK_PhieuNhuCauTuyenDung_SoDaTiepNhan] CHECK ([SoDaTiepNhan] BETWEEN 0 AND [SoLuong]),
        CONSTRAINT [CK_PhieuNhuCauTuyenDung_SoLuong] CHECK ([SoLuong] BETWEEN 1 AND 50),
        CONSTRAINT [CK_PhieuNhuCauTuyenDung_ThoiVu] CHECK ([ThoiVuTuNgay] IS NULL OR [ThoiVuDenNgay] IS NULL OR [ThoiVuDenNgay] >= [ThoiVuTuNgay]),
        CONSTRAINT [FK_PhieuNhuCauTuyenDung_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhieuNhuCauTuyenDung_CapBac_CapBacId] FOREIGN KEY ([CapBacId]) REFERENCES [CapBac] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhieuNhuCauTuyenDung_ChucDanh_ChucDanhId] FOREIGN KEY ([ChucDanhId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhieuNhuCauTuyenDung_DanhMuc_TrinhDoToiThieuId] FOREIGN KEY ([TrinhDoToiThieuId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhieuNhuCauTuyenDung_NguoiDung_NguoiDeXuatId] FOREIGN KEY ([NguoiDeXuatId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhieuNhuCauTuyenDung_NguoiDung_NguoiDuyetId] FOREIGN KEY ([NguoiDuyetId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhieuNhuCauTuyenDung_NhanVien_NhanVienThayTheId] FOREIGN KEY ([NhanVienThayTheId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE TABLE [HoSoTuyenDung] (
        [Id] int NOT NULL IDENTITY,
        [MaHoSo] varchar(10) NOT NULL,
        [PhieuNhuCauTuyenDungId] int NOT NULL,
        [HoSoGocId] int NULL,
        [NgayNop] date NOT NULL,
        [NguonUngTuyenId] int NOT NULL,
        [NguoiGioiThieuId] int NULL,
        [LuongMongMuon] decimal(18,2) NULL,
        [NgayCoTheDiLam] date NULL,
        [DongYXuLyDuLieu] bit NOT NULL,
        [NgayDongY] datetime2 NULL,
        [HoTen] nvarchar(200) NOT NULL,
        [TenKhongDau] nvarchar(200) NOT NULL DEFAULT N'',
        [GioiTinh] int NULL,
        [NgaySinh] date NOT NULL,
        [NoiSinhTinhThanhId] int NULL,
        [NoiSinhChiTiet] nvarchar(200) NULL,
        [QueQuanTinhThanhId] int NULL,
        [QueQuanChiTiet] nvarchar(500) NULL,
        [QuocTichId] int NULL,
        [SoDienThoai] varchar(15) NULL,
        [Email] nvarchar(256) NULL,
        [DiaChiLienHe] nvarchar(500) NULL,
        [TrinhDoHocVanId] int NULL,
        [ChuyenNganh] nvarchar(200) NULL,
        [KinhNghiem] nvarchar(2000) NULL,
        [NgoaiNgu] nvarchar(500) NULL,
        [SoCCCD] nvarchar(12) NULL,
        [NgayCapCCCD] date NULL,
        [NoiCapCCCD] nvarchar(200) NULL,
        [DanTocId] int NULL,
        [TonGiaoId] int NULL,
        [TinhTrangHonNhan] int NULL,
        [DiaChiThuongTru] nvarchar(500) NULL,
        [DiaChiTamTru] nvarchar(500) NULL,
        [MaSoThue] nvarchar(14) NULL,
        [MaSoBHXH] nvarchar(20) NULL,
        [NganHangId] int NULL,
        [ChiNhanhNganHang] nvarchar(200) NULL,
        [SoTaiKhoan] nvarchar(30) NULL,
        [ChuTaiKhoan] nvarchar(200) NULL,
        [LienHeKhanCapTen] nvarchar(200) NULL,
        [LienHeKhanCapSdt] nvarchar(15) NULL,
        [AnhDaiDien] nvarchar(500) NULL,
        [TrangThai] int NOT NULL,
        [LyDoKhongTuyenId] int NULL,
        [GhiChuKetQua] nvarchar(1000) NULL,
        [NgayKetThuc] date NULL,
        [NhanVienId] int NULL,
        [NhanVienCuId] int NULL,
        [QuyetDinhTiepNhanId] int NULL,
        [DaAnDanh] bit NOT NULL,
        [NgayAnDanh] datetime2 NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HoSoTuyenDung] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HoSoTuyenDung_DaTiepNhanCoNhanVien] CHECK ([TrangThai] <> 6 OR [NhanVienId] IS NOT NULL),
        CONSTRAINT [CK_HoSoTuyenDung_DongYXuLyDuLieu] CHECK ([DongYXuLyDuLieu] = 1),
        CONSTRAINT [CK_HoSoTuyenDung_LuongMongMuon] CHECK ([LuongMongMuon] IS NULL OR [LuongMongMuon] >= 0),
        CONSTRAINT [CK_HoSoTuyenDung_LyDoKhongTuyen] CHECK ([TrangThai] = 7 OR [LyDoKhongTuyenId] IS NULL),
        CONSTRAINT [FK_HoSoTuyenDung_DanhMuc_DanTocId] FOREIGN KEY ([DanTocId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_DanhMuc_LyDoKhongTuyenId] FOREIGN KEY ([LyDoKhongTuyenId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_DanhMuc_NganHangId] FOREIGN KEY ([NganHangId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_DanhMuc_NguonUngTuyenId] FOREIGN KEY ([NguonUngTuyenId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_DanhMuc_QuocTichId] FOREIGN KEY ([QuocTichId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_DanhMuc_TonGiaoId] FOREIGN KEY ([TonGiaoId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_DanhMuc_TrinhDoHocVanId] FOREIGN KEY ([TrinhDoHocVanId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_HoSoTuyenDung_HoSoGocId] FOREIGN KEY ([HoSoGocId]) REFERENCES [HoSoTuyenDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_NhanVien_NguoiGioiThieuId] FOREIGN KEY ([NguoiGioiThieuId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_NhanVien_NhanVienCuId] FOREIGN KEY ([NhanVienCuId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_PhieuNhuCauTuyenDung_PhieuNhuCauTuyenDungId] FOREIGN KEY ([PhieuNhuCauTuyenDungId]) REFERENCES [PhieuNhuCauTuyenDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_QuyetDinhNhanSu_QuyetDinhTiepNhanId] FOREIGN KEY ([QuyetDinhTiepNhanId]) REFERENCES [QuyetDinhNhanSu] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_TinhThanh_NoiSinhTinhThanhId] FOREIGN KEY ([NoiSinhTinhThanhId]) REFERENCES [TinhThanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoSoTuyenDung_TinhThanh_QueQuanTinhThanhId] FOREIGN KEY ([QueQuanTinhThanhId]) REFERENCES [TinhThanh] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE TABLE [DeNghiTuyenDung] (
        [Id] int NOT NULL IDENTITY,
        [HoSoTuyenDungId] int NOT NULL,
        [LanDeNghi] int NOT NULL,
        [BoPhanId] int NOT NULL,
        [ChucDanhId] int NOT NULL,
        [CapBacId] int NULL,
        [LoaiHinhLamViec] int NOT NULL,
        [NhomLaoDong] int NOT NULL,
        [LuongThuViec] decimal(18,2) NOT NULL,
        [LuongChinhThuc] decimal(18,2) NOT NULL,
        [SoNgayThuViec] int NOT NULL,
        [NgayVaoLamDuKien] date NOT NULL,
        [HanPhanHoi] date NOT NULL,
        [CanDuyet] bit NOT NULL,
        [LyDoCanDuyet] nvarchar(500) NULL,
        [TrangThai] int NOT NULL,
        [NguoiDuyetId] int NULL,
        [NgayDuyet] datetime2 NULL,
        [NgayPhanHoi] datetime2 NULL,
        [GhiChu] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DeNghiTuyenDung] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DeNghiTuyenDung_LanDeNghi] CHECK ([LanDeNghi] >= 1),
        CONSTRAINT [CK_DeNghiTuyenDung_Luong] CHECK ([LuongThuViec] >= 0 AND [LuongChinhThuc] >= 0 AND [LuongThuViec] <= [LuongChinhThuc]),
        CONSTRAINT [CK_DeNghiTuyenDung_SoNgayThuViec] CHECK ([SoNgayThuViec] BETWEEN 0 AND 60),
        CONSTRAINT [FK_DeNghiTuyenDung_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeNghiTuyenDung_CapBac_CapBacId] FOREIGN KEY ([CapBacId]) REFERENCES [CapBac] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeNghiTuyenDung_ChucDanh_ChucDanhId] FOREIGN KEY ([ChucDanhId]) REFERENCES [ChucDanh] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeNghiTuyenDung_HoSoTuyenDung_HoSoTuyenDungId] FOREIGN KEY ([HoSoTuyenDungId]) REFERENCES [HoSoTuyenDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DeNghiTuyenDung_NguoiDung_NguoiDuyetId] FOREIGN KEY ([NguoiDuyetId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE TABLE [HoSoTuyenDungChungChi] (
        [Id] int NOT NULL IDENTITY,
        [HoSoTuyenDungId] int NOT NULL,
        [Loai] int NOT NULL,
        [Ten] nvarchar(200) NOT NULL,
        [SoHieu] nvarchar(100) NULL,
        [NoiCap] nvarchar(200) NULL,
        [NgayCap] date NOT NULL,
        [NgayHetHan] date NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HoSoTuyenDungChungChi] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HoSoTuyenDungChungChi_NgayHetHan] CHECK ([NgayHetHan] IS NULL OR [NgayHetHan] >= [NgayCap]),
        CONSTRAINT [FK_HoSoTuyenDungChungChi_HoSoTuyenDung_HoSoTuyenDungId] FOREIGN KEY ([HoSoTuyenDungId]) REFERENCES [HoSoTuyenDung] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE TABLE [HoSoTuyenDungTep] (
        [Id] int NOT NULL IDENTITY,
        [HoSoTuyenDungId] int NOT NULL,
        [Loai] int NOT NULL,
        [TenFile] nvarchar(255) NOT NULL,
        [DuongDan] nvarchar(500) NOT NULL,
        [KieuNoiDung] nvarchar(100) NULL,
        [KichThuoc] bigint NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HoSoTuyenDungTep] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_HoSoTuyenDungTep_KichThuoc] CHECK ([KichThuoc] >= 0),
        CONSTRAINT [FK_HoSoTuyenDungTep_HoSoTuyenDung_HoSoTuyenDungId] FOREIGN KEY ([HoSoTuyenDungId]) REFERENCES [HoSoTuyenDung] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE TABLE [PhongVanUngVien] (
        [Id] int NOT NULL IDENTITY,
        [HoSoTuyenDungId] int NOT NULL,
        [Vong] int NOT NULL,
        [ThoiGian] datetime2 NOT NULL,
        [HinhThuc] int NOT NULL,
        [DiaDiem] nvarchar(300) NULL,
        [NguoiPhongVanId] int NOT NULL,
        [TrangThai] int NOT NULL,
        [KetQua] int NULL,
        [DiemTrungBinh] decimal(5,2) NULL,
        [NhanXet] nvarchar(2000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PhongVanUngVien] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PhongVanUngVien_DiemTrungBinh] CHECK ([DiemTrungBinh] IS NULL OR [DiemTrungBinh] BETWEEN 1 AND 5),
        CONSTRAINT [CK_PhongVanUngVien_Vong] CHECK ([Vong] >= 1),
        CONSTRAINT [FK_PhongVanUngVien_HoSoTuyenDung_HoSoTuyenDungId] FOREIGN KEY ([HoSoTuyenDungId]) REFERENCES [HoSoTuyenDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhongVanUngVien_NhanVien_NguoiPhongVanId] FOREIGN KEY ([NguoiPhongVanId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE TABLE [LichSuXuLyTuyenDung] (
        [Id] int NOT NULL IDENTITY,
        [PhieuNhuCauTuyenDungId] int NULL,
        [HoSoTuyenDungId] int NULL,
        [DeNghiTuyenDungId] int NULL,
        [HanhDong] int NOT NULL,
        [TrangThaiTruoc] int NULL,
        [TrangThaiSau] int NOT NULL,
        [NguoiThucHienId] int NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [YKien] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LichSuXuLyTuyenDung] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LichSuXuLyTuyenDung_MotDoiTuong] CHECK ((CASE WHEN [PhieuNhuCauTuyenDungId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [HoSoTuyenDungId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [DeNghiTuyenDungId] IS NULL THEN 0 ELSE 1 END) = 1),
        CONSTRAINT [FK_LichSuXuLyTuyenDung_DeNghiTuyenDung_DeNghiTuyenDungId] FOREIGN KEY ([DeNghiTuyenDungId]) REFERENCES [DeNghiTuyenDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuXuLyTuyenDung_HoSoTuyenDung_HoSoTuyenDungId] FOREIGN KEY ([HoSoTuyenDungId]) REFERENCES [HoSoTuyenDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuXuLyTuyenDung_NguoiDung_NguoiThucHienId] FOREIGN KEY ([NguoiThucHienId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuXuLyTuyenDung_PhieuNhuCauTuyenDung_PhieuNhuCauTuyenDungId] FOREIGN KEY ([PhieuNhuCauTuyenDungId]) REFERENCES [PhieuNhuCauTuyenDung] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE TABLE [PhongVanDanhGia] (
        [Id] int NOT NULL IDENTITY,
        [PhongVanUngVienId] int NOT NULL,
        [TieuChiId] int NOT NULL,
        [Diem] int NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PhongVanDanhGia] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PhongVanDanhGia_Diem] CHECK ([Diem] BETWEEN 1 AND 5),
        CONSTRAINT [FK_PhongVanDanhGia_DanhMuc_TieuChiId] FOREIGN KEY ([TieuChiId]) REFERENCES [DanhMuc] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhongVanDanhGia_PhongVanUngVien_PhongVanUngVienId] FOREIGN KEY ([PhongVanUngVienId]) REFERENCES [PhongVanUngVien] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ChoPhepThem', N'DaXoa', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten') AND [object_id] = OBJECT_ID(N'[LoaiDanhMuc]'))
        SET IDENTITY_INSERT [LoaiDanhMuc] ON;
    EXEC(N'INSERT INTO [LoaiDanhMuc] ([Id], [ChoPhepThem], [DaXoa], [Ma], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten])
    VALUES (8, CAST(1 AS bit), CAST(0 AS bit), N''NGUON_TUYEN_DUNG'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Nguồn tuyển dụng''),
    (9, CAST(1 AS bit), CAST(0 AS bit), N''LY_DO_KHONG_TUYEN'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lý do không tuyển''),
    (10, CAST(1 AS bit), CAST(0 AS bit), N''TIEU_CHI_PHONG_VAN'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tiêu chí phỏng vấn'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ChoPhepThem', N'DaXoa', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten') AND [object_id] = OBJECT_ID(N'[LoaiDanhMuc]'))
        SET IDENTITY_INSERT [LoaiDanhMuc] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] ON;
    EXEC(N'INSERT INTO [Quyen] ([Id], [CoPhamVi], [Ma], [PhanHe], [Ten])
    VALUES (45, CAST(1 AS bit), N''TUYEN_DUNG.XEM'', N''Tuyển dụng'', N''Xem phiếu nhu cầu, hồ sơ tuyển dụng''),
    (46, CAST(1 AS bit), N''TUYEN_DUNG.DE_XUAT'', N''Tuyển dụng'', N''Lập, gửi phiếu nhu cầu tuyển dụng''),
    (47, CAST(0 AS bit), N''TUYEN_DUNG.QUAN_LY'', N''Tuyển dụng'', N''Thẩm định phiếu; quản lý hồ sơ, phỏng vấn, đề nghị, tiếp nhận''),
    (48, CAST(0 AS bit), N''TUYEN_DUNG.DUYET'', N''Tuyển dụng'', N''Duyệt phiếu nhu cầu, đề nghị lương vượt khung'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] ON;
    EXEC(N'INSERT INTO [ThamSoHeThong] ([Id], [DaXoa], [GiaTri], [Ma], [MoTa], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao])
    VALUES (5, CAST(0 AS bit), N''12'', N''TUYEN_DUNG_THOI_HAN_LUU_THANG'', N''Số tháng lưu hồ sơ không trúng tuyển trước khi ẩn danh'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'DangHoatDong', N'LoaiDanhMucId', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'TenVietTat', N'ThuTu') AND [object_id] = OBJECT_ID(N'[DanhMuc]'))
        SET IDENTITY_INSERT [DanhMuc] ON;
    EXEC(N'INSERT INTO [DanhMuc] ([Id], [DaXoa], [DangHoatDong], [LoaiDanhMucId], [Ma], [MoTa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [TenVietTat], [ThuTu])
    VALUES (8001, CAST(0 AS bit), CAST(1 AS bit), 8, N''WEBSITE'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Website khách sạn'', NULL, 1),
    (8002, CAST(0 AS bit), CAST(1 AS bit), 8, N''TRANG_TUYEN_DUNG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trang tuyển dụng trực tuyến'', NULL, 2),
    (8003, CAST(0 AS bit), CAST(1 AS bit), 8, N''MANG_XA_HOI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Mạng xã hội'', NULL, 3),
    (8004, CAST(0 AS bit), CAST(1 AS bit), 8, N''GIOI_THIEU_NOI_BO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Giới thiệu nội bộ'', NULL, 4),
    (8005, CAST(0 AS bit), CAST(1 AS bit), 8, N''TRUONG_DAO_TAO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trường đào tạo / thực tập'', NULL, 5),
    (8006, CAST(0 AS bit), CAST(1 AS bit), 8, N''TRUNG_TAM_VIEC_LAM'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Trung tâm dịch vụ việc làm'', NULL, 6),
    (8007, CAST(0 AS bit), CAST(1 AS bit), 8, N''CUNG_UNG_NHAN_SU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Công ty cung ứng nhân sự'', NULL, 7),
    (8008, CAST(0 AS bit), CAST(1 AS bit), 8, N''TU_DEN'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ứng viên tự đến'', NULL, 8),
    (8009, CAST(0 AS bit), CAST(1 AS bit), 8, N''KHAC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khác'', NULL, 9),
    (9001, CAST(0 AS bit), CAST(1 AS bit), 9, N''KHONG_DAT_CHUYEN_MON'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Không đạt chuyên môn'', NULL, 1),
    (9002, CAST(0 AS bit), CAST(1 AS bit), 9, N''KHONG_DAT_NGOAI_NGU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Không đạt ngoại ngữ'', NULL, 2),
    (9003, CAST(0 AS bit), CAST(1 AS bit), 9, N''KHONG_PHU_HOP_THAI_DO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Không phù hợp thái độ / văn hóa'', NULL, 3),
    (9004, CAST(0 AS bit), CAST(1 AS bit), 9, N''LUONG_KHONG_PHU_HOP'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Lương không phù hợp'', NULL, 4),
    (9005, CAST(0 AS bit), CAST(1 AS bit), 9, N''KHONG_DEN_PHONG_VAN'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Không đến phỏng vấn'', NULL, 5),
    (9006, CAST(0 AS bit), CAST(1 AS bit), 9, N''TU_CHOI_DE_NGHI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Từ chối đề nghị'', NULL, 6),
    (9007, CAST(0 AS bit), CAST(1 AS bit), 9, N''RUT_HO_SO'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ứng viên rút hồ sơ'', NULL, 7),
    (9008, CAST(0 AS bit), CAST(1 AS bit), 9, N''KHONG_DAT_SUC_KHOE'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Không đạt sức khỏe'', NULL, 8),
    (9009, CAST(0 AS bit), CAST(1 AS bit), 9, N''DU_CHI_TIEU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Đã đủ chỉ tiêu'', NULL, 9),
    (9010, CAST(0 AS bit), CAST(1 AS bit), 9, N''KHAC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Khác'', NULL, 10),
    (9011, CAST(0 AS bit), CAST(1 AS bit), 9, N''KHONG_DEN_NHAN_VIEC'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Không đến nhận việc'', NULL, 11),
    (10001, CAST(0 AS bit), CAST(1 AS bit), 10, N''CHUYEN_MON'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Chuyên môn / tay nghề'', NULL, 1),
    (10002, CAST(0 AS bit), CAST(1 AS bit), 10, N''GIAO_TIEP'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Giao tiếp & thái độ phục vụ'', NULL, 2),
    (10003, CAST(0 AS bit), CAST(1 AS bit), 10, N''NGOAI_NGU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Ngoại ngữ'', NULL, 3),
    (10004, CAST(0 AS bit), CAST(1 AS bit), 10, N''KINH_NGHIEM'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Kinh nghiệm'', NULL, 4),
    (10005, CAST(0 AS bit), CAST(1 AS bit), 10, N''TAC_PHONG'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Tác phong & ngoại hình'', NULL, 5),
    (10006, CAST(0 AS bit), CAST(1 AS bit), 10, N''VAN_HOA'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phù hợp văn hóa khách sạn'', NULL, 6)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'DangHoatDong', N'LoaiDanhMucId', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'TenVietTat', N'ThuTu') AND [object_id] = OBJECT_ID(N'[DanhMuc]'))
        SET IDENTITY_INSERT [DanhMuc] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] ON;
    EXEC(N'INSERT INTO [VaiTroQuyen] ([Id], [DaXoa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [PhamVi], [QuyenId], [VaiTroId])
    VALUES (123, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 45, 2),
    (124, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 45, 3),
    (125, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 45, 5),
    (126, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 46, 2),
    (127, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2, 46, 3),
    (128, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 47, 2),
    (129, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 48, 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_NhanVien_HoSoTuyenDungId] ON [NhanVien] ([HoSoTuyenDungId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_DeNghiTuyenDung_BoPhanId] ON [DeNghiTuyenDung] ([BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_DeNghiTuyenDung_CapBacId] ON [DeNghiTuyenDung] ([CapBacId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_DeNghiTuyenDung_ChucDanhId] ON [DeNghiTuyenDung] ([ChucDanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DeNghiTuyenDung_HoSoTuyenDungId_LanDeNghi] ON [DeNghiTuyenDung] ([HoSoTuyenDungId], [LanDeNghi]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_DeNghiTuyenDung_NguoiDuyetId] ON [DeNghiTuyenDung] ([NguoiDuyetId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_DeNghiTuyenDung_MotDeNghiDangMo] ON [DeNghiTuyenDung] ([HoSoTuyenDungId]) WHERE [TrangThai] IN (1, 2, 3) AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_DanTocId] ON [HoSoTuyenDung] ([DanTocId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_Email] ON [HoSoTuyenDung] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_HoSoGocId] ON [HoSoTuyenDung] ([HoSoGocId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_LyDoKhongTuyenId] ON [HoSoTuyenDung] ([LyDoKhongTuyenId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HoSoTuyenDung_MaHoSo] ON [HoSoTuyenDung] ([MaHoSo]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_NganHangId] ON [HoSoTuyenDung] ([NganHangId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_NguoiGioiThieuId] ON [HoSoTuyenDung] ([NguoiGioiThieuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_NguonUngTuyenId] ON [HoSoTuyenDung] ([NguonUngTuyenId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_NhanVienCuId] ON [HoSoTuyenDung] ([NhanVienCuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_NhanVienId] ON [HoSoTuyenDung] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_NoiSinhTinhThanhId] ON [HoSoTuyenDung] ([NoiSinhTinhThanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_PhieuNhuCauTuyenDungId_TrangThai] ON [HoSoTuyenDung] ([PhieuNhuCauTuyenDungId], [TrangThai]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_QueQuanTinhThanhId] ON [HoSoTuyenDung] ([QueQuanTinhThanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_QuocTichId] ON [HoSoTuyenDung] ([QuocTichId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_QuyetDinhTiepNhanId] ON [HoSoTuyenDung] ([QuyetDinhTiepNhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_SoCCCD] ON [HoSoTuyenDung] ([SoCCCD]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_SoDienThoai] ON [HoSoTuyenDung] ([SoDienThoai]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_TenKhongDau] ON [HoSoTuyenDung] ([TenKhongDau]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_TonGiaoId] ON [HoSoTuyenDung] ([TonGiaoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_TrangThai_DaAnDanh_NgayKetThuc] ON [HoSoTuyenDung] ([TrangThai], [DaAnDanh], [NgayKetThuc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDung_TrinhDoHocVanId] ON [HoSoTuyenDung] ([TrinhDoHocVanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDungChungChi_HoSoTuyenDungId] ON [HoSoTuyenDungChungChi] ([HoSoTuyenDungId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDungTep_DuongDan] ON [HoSoTuyenDungTep] ([DuongDan]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_HoSoTuyenDungTep_HoSoTuyenDungId] ON [HoSoTuyenDungTep] ([HoSoTuyenDungId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_LichSuXuLyTuyenDung_DeNghiTuyenDungId_ThoiDiem] ON [LichSuXuLyTuyenDung] ([DeNghiTuyenDungId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_LichSuXuLyTuyenDung_HoSoTuyenDungId_ThoiDiem] ON [LichSuXuLyTuyenDung] ([HoSoTuyenDungId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_LichSuXuLyTuyenDung_NguoiThucHienId] ON [LichSuXuLyTuyenDung] ([NguoiThucHienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_LichSuXuLyTuyenDung_PhieuNhuCauTuyenDungId_ThoiDiem] ON [LichSuXuLyTuyenDung] ([PhieuNhuCauTuyenDungId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhieuNhuCauTuyenDung_BoPhanId_NgayLap] ON [PhieuNhuCauTuyenDung] ([BoPhanId], [NgayLap]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhieuNhuCauTuyenDung_CapBacId] ON [PhieuNhuCauTuyenDung] ([CapBacId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhieuNhuCauTuyenDung_ChucDanhId] ON [PhieuNhuCauTuyenDung] ([ChucDanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhieuNhuCauTuyenDung_NguoiDeXuatId] ON [PhieuNhuCauTuyenDung] ([NguoiDeXuatId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhieuNhuCauTuyenDung_NguoiDuyetId] ON [PhieuNhuCauTuyenDung] ([NguoiDuyetId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhieuNhuCauTuyenDung_NhanVienThayTheId] ON [PhieuNhuCauTuyenDung] ([NhanVienThayTheId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PhieuNhuCauTuyenDung_SoPhieu] ON [PhieuNhuCauTuyenDung] ([SoPhieu]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhieuNhuCauTuyenDung_TrangThai_BoPhanId] ON [PhieuNhuCauTuyenDung] ([TrangThai], [BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhieuNhuCauTuyenDung_TrinhDoToiThieuId] ON [PhieuNhuCauTuyenDung] ([TrinhDoToiThieuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PhongVanDanhGia_PhongVanUngVienId_TieuChiId] ON [PhongVanDanhGia] ([PhongVanUngVienId], [TieuChiId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhongVanDanhGia_TieuChiId] ON [PhongVanDanhGia] ([TieuChiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PhongVanUngVien_HoSoTuyenDungId_Vong_NguoiPhongVanId] ON [PhongVanUngVien] ([HoSoTuyenDungId], [Vong], [NguoiPhongVanId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    CREATE INDEX [IX_PhongVanUngVien_NguoiPhongVanId_ThoiGian] ON [PhongVanUngVien] ([NguoiPhongVanId], [ThoiGian]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    ALTER TABLE [NhanVien] ADD CONSTRAINT [FK_NhanVien_HoSoTuyenDung_HoSoTuyenDungId] FOREIGN KEY ([HoSoTuyenDungId]) REFERENCES [HoSoTuyenDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    EXEC(N'CREATE VIEW vw_TienDoTuyenDung AS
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
             p.SoLuong, p.SoDaTiepNhan, p.NgayLap, p.NgayDuyet, p.NgayCanCo')
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221015819_ThemTuyenDung'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261221015819_ThemTuyenDung', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221070039_ThemViewKpiNhanSu'
)
BEGIN
    EXEC(N'CREATE VIEW vw_KpiNhanSu AS
    SELECT nv.BoPhanId, bp.BoPhanChaId, bp.Ten AS TenBoPhan,
           nv.TrangThai, nv.NhomLaoDong, COUNT(*) AS SoNhanVien
    FROM NhanVien nv
    JOIN BoPhan bp ON bp.Id = nv.BoPhanId
    WHERE nv.DaXoa = 0
    GROUP BY nv.BoPhanId, bp.BoPhanChaId, bp.Ten, nv.TrangThai, nv.NhomLaoDong')
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221070039_ThemViewKpiNhanSu'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261221070039_ThemViewKpiNhanSu', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    CREATE TABLE [LuongToiThieuVung] (
        [Id] int NOT NULL IDENTITY,
        [Vung] int NOT NULL,
        [MucThang] decimal(18,2) NOT NULL,
        [MucGio] decimal(18,2) NOT NULL,
        [NgayHieuLuc] date NOT NULL,
        [CanCu] nvarchar(200) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LuongToiThieuVung] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LuongToiThieuVung_Muc] CHECK ([MucThang] > 0 AND [MucGio] > 0),
        CONSTRAINT [CK_LuongToiThieuVung_Vung] CHECK ([Vung] BETWEEN 1 AND 4)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    CREATE TABLE [NguoiKyDaiDien] (
        [Id] int NOT NULL IDENTITY,
        [HoTen] nvarchar(150) NOT NULL,
        [ChucVu] nvarchar(150) NOT NULL,
        [NhanVienId] int NULL,
        [LaDaiDienPhapLuat] bit NOT NULL,
        [SoGiayUyQuyen] nvarchar(100) NULL,
        [NgayUyQuyen] date NULL,
        [HieuLucTu] date NOT NULL,
        [HieuLucDen] date NULL,
        [LaMacDinh] bit NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_NguoiKyDaiDien] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_NguoiKyDaiDien_HieuLuc] CHECK ([HieuLucDen] IS NULL OR [HieuLucDen] >= [HieuLucTu]),
        CONSTRAINT [CK_NguoiKyDaiDien_UyQuyen] CHECK ([LaDaiDienPhapLuat] = 1 OR [SoGiayUyQuyen] IS NOT NULL),
        CONSTRAINT [FK_NguoiKyDaiDien_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    CREATE TABLE [ThongTinDonVi] (
        [Id] int NOT NULL,
        [TenPhapNhan] nvarchar(300) NOT NULL,
        [TenVietTat] nvarchar(100) NULL,
        [MaSoThue] nvarchar(20) NULL,
        [DiaChi] nvarchar(500) NULL,
        [DienThoai] nvarchar(30) NULL,
        [Email] nvarchar(150) NULL,
        [SoTaiKhoan] nvarchar(30) NULL,
        [NganHang] nvarchar(200) NULL,
        [Vung] int NOT NULL,
        [DiaDiemLamViecMacDinh] nvarchar(300) NULL,
        [ThoiGioLamViecMacDinh] nvarchar(300) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ThongTinDonVi] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ThongTinDonVi_MotDong] CHECK ([Id] = 1)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CachTinh', N'ChiuThue', N'DaXoa', N'DangHoatDong', N'Ma', N'MucMienThue', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'TinhBaoHiem') AND [object_id] = OBJECT_ID(N'[LoaiPhuCap]'))
        SET IDENTITY_INSERT [LoaiPhuCap] ON;
    EXEC(N'INSERT INTO [LoaiPhuCap] ([Id], [CachTinh], [ChiuThue], [DaXoa], [DangHoatDong], [Ma], [MucMienThue], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [Ten], [TinhBaoHiem])
    VALUES (1, 2, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''AN_CA'', 730000.0, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp ăn ca'', CAST(0 AS bit)),
    (2, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''XANG_XE'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp xăng xe'', CAST(0 AS bit)),
    (3, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''DIEN_THOAI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp điện thoại'', CAST(0 AS bit)),
    (4, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''TRACH_NHIEM'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp trách nhiệm'', CAST(1 AS bit)),
    (5, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''DOC_HAI'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp độc hại'', CAST(1 AS bit)),
    (6, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''NGOAI_NGU'', NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', N''Phụ cấp ngoại ngữ'', CAST(0 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CachTinh', N'ChiuThue', N'DaXoa', N'DangHoatDong', N'Ma', N'MucMienThue', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Ten', N'TinhBaoHiem') AND [object_id] = OBJECT_ID(N'[LoaiPhuCap]'))
        SET IDENTITY_INSERT [LoaiPhuCap] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCu', N'DaXoa', N'MucGio', N'MucThang', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Vung') AND [object_id] = OBJECT_ID(N'[LuongToiThieuVung]'))
        SET IDENTITY_INSERT [LuongToiThieuVung] ON;
    EXEC(N'INSERT INTO [LuongToiThieuVung] ([Id], [CanCu], [DaXoa], [MucGio], [MucThang], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao], [Vung])
    VALUES (1, N''Nghị định 74/2024/NĐ-CP'', CAST(0 AS bit), 23800.0, 4960000.0, NULL, ''2024-07-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1),
    (2, N''Nghị định 74/2024/NĐ-CP'', CAST(0 AS bit), 21200.0, 4410000.0, NULL, ''2024-07-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2),
    (3, N''Nghị định 74/2024/NĐ-CP'', CAST(0 AS bit), 18600.0, 3860000.0, NULL, ''2024-07-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3),
    (4, N''Nghị định 74/2024/NĐ-CP'', CAST(0 AS bit), 16600.0, 3450000.0, NULL, ''2024-07-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 4),
    (5, N''Nghị định 293/2025/NĐ-CP'', CAST(0 AS bit), 25500.0, 5310000.0, NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1),
    (6, N''Nghị định 293/2025/NĐ-CP'', CAST(0 AS bit), 22700.0, 4730000.0, NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 2),
    (7, N''Nghị định 293/2025/NĐ-CP'', CAST(0 AS bit), 20000.0, 4140000.0, NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3),
    (8, N''Nghị định 293/2025/NĐ-CP'', CAST(0 AS bit), 17800.0, 3700000.0, NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCu', N'DaXoa', N'MucGio', N'MucThang', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'Vung') AND [object_id] = OBJECT_ID(N'[LuongToiThieuVung]'))
        SET IDENTITY_INSERT [LuongToiThieuVung] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] ON;
    EXEC(N'INSERT INTO [Quyen] ([Id], [CoPhamVi], [Ma], [PhanHe], [Ten])
    VALUES (49, CAST(0 AS bit), N''HOP_DONG.DUYET'', N''Hợp đồng'', N''Duyệt / trả lại hợp đồng, phụ lục''),
    (50, CAST(0 AS bit), N''MAU_VAN_BAN.QUAN_LY'', N''Hợp đồng'', N''Quản lý mẫu văn bản, người ký đại diện''),
    (51, CAST(1 AS bit), N''HOP_DONG.XEM_LUONG'', N''Hợp đồng'', N''Xem lương, phụ cấp trong hợp đồng'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] ON;
    EXEC(N'INSERT INTO [ThamSoHeThong] ([Id], [DaXoa], [GiaTri], [Ma], [MoTa], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao])
    VALUES (6, CAST(0 AS bit), N''30'', N''HD_CANH_BAO_HET_HAN_NGAY'', N''Số ngày trước hạn để cảnh báo hợp đồng / thử việc sắp hết hạn'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (7, CAST(0 AS bit), N''2'', N''HD_XDTH_SO_LAN_TOI_DA'', N''Số hợp đồng xác định thời hạn liên tiếp tối đa'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (8, CAST(0 AS bit), N''36'', N''HD_XDTH_THOI_HAN_TOI_DA_THANG'', N''Thời hạn tối đa hợp đồng xác định thời hạn (tháng)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (9, CAST(0 AS bit), N''85'', N''HD_TY_LE_LUONG_THU_VIEC'', N''Lương thử việc tối thiểu (% lương chính thức)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (10, CAST(0 AS bit), N''false'', N''HD_THU_VIEC_DONG_BH'', N''Hợp đồng thử việc riêng có đóng BHXH (true/false)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (11, CAST(0 AS bit), N''HD-{yyyy}-{00000}'', N''HD_DINH_DANG_SO'', N''Mẫu số hợp đồng'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (12, CAST(0 AS bit), N''{SoHD}/PL-{00}'', N''HD_DINH_DANG_SO_PHU_LUC'', N''Mẫu số phụ lục hợp đồng'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'DiaChi', N'DiaDiemLamViecMacDinh', N'DienThoai', N'Email', N'MaSoThue', N'NganHang', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'SoTaiKhoan', N'TenPhapNhan', N'TenVietTat', N'ThoiGioLamViecMacDinh', N'Vung') AND [object_id] = OBJECT_ID(N'[ThongTinDonVi]'))
        SET IDENTITY_INSERT [ThongTinDonVi] ON;
    EXEC(N'INSERT INTO [ThongTinDonVi] ([Id], [DaXoa], [DiaChi], [DiaDiemLamViecMacDinh], [DienThoai], [Email], [MaSoThue], [NganHang], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [SoTaiKhoan], [TenPhapNhan], [TenVietTat], [ThoiGioLamViecMacDinh], [Vung])
    VALUES (1, CAST(0 AS bit), NULL, NULL, NULL, NULL, NULL, NULL, NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, N'''', NULL, NULL, 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'DiaChi', N'DiaDiemLamViecMacDinh', N'DienThoai', N'Email', N'MaSoThue', N'NganHang', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'SoTaiKhoan', N'TenPhapNhan', N'TenVietTat', N'ThoiGioLamViecMacDinh', N'Vung') AND [object_id] = OBJECT_ID(N'[ThongTinDonVi]'))
        SET IDENTITY_INSERT [ThongTinDonVi] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] ON;
    EXEC(N'INSERT INTO [VaiTroQuyen] ([Id], [DaXoa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [PhamVi], [QuyenId], [VaiTroId])
    VALUES (130, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 49, 5),
    (131, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 50, 1),
    (132, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 50, 2),
    (133, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 51, 1),
    (134, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 51, 2),
    (135, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 51, 4),
    (136, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 51, 5),
    (137, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1, 51, 6)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LuongToiThieuVung_Vung_NgayHieuLuc] ON [LuongToiThieuVung] ([Vung], [NgayHieuLuc]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    CREATE INDEX [IX_NguoiKyDaiDien_NhanVienId] ON [NguoiKyDaiDien] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_NguoiKyDaiDien_MacDinh] ON [NguoiKyDaiDien] ([LaMacDinh]) WHERE [LaMacDinh] = 1 AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221161506_ThemNenTangHopDong'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261221161506_ThemNenTangHopDong', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [DiaDiemLamViec] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [HoSoTuyenDungId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [LuongChinhThucDuKien] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [LuongHieuQua] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [LyDoChamDutLoai] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [LyDoHuy] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [LyDoTraLai] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [NgayDuyet] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [NguoiDuyetId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [NguonTao] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [QuyetDinhChamDutId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD [ThoiGioLamViec] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE TABLE [LichSuXuLyHopDong] (
        [Id] int NOT NULL IDENTITY,
        [HopDongId] int NULL,
        [PhuLucHopDongId] int NULL,
        [HanhDong] int NOT NULL,
        [TuTrangThai] int NULL,
        [DenTrangThai] int NOT NULL,
        [NguoiThucHienId] int NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [YKien] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LichSuXuLyHopDong] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LichSuXuLyHopDong_MotDoiTuong] CHECK ((CASE WHEN [HopDongId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [PhuLucHopDongId] IS NULL THEN 0 ELSE 1 END) = 1),
        CONSTRAINT [FK_LichSuXuLyHopDong_HopDong_HopDongId] FOREIGN KEY ([HopDongId]) REFERENCES [HopDong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuXuLyHopDong_NguoiDung_NguoiThucHienId] FOREIGN KEY ([NguoiThucHienId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuXuLyHopDong_PhuLucHopDong_PhuLucHopDongId] FOREIGN KEY ([PhuLucHopDongId]) REFERENCES [PhuLucHopDong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE INDEX [IX_HopDong_HoSoTuyenDungId] ON [HopDong] ([HoSoTuyenDungId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE INDEX [IX_HopDong_NguoiDuyetId] ON [HopDong] ([NguoiDuyetId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE INDEX [IX_HopDong_NhanVien_NgayHieuLuc] ON [HopDong] ([NhanVienId], [NgayHieuLuc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE INDEX [IX_HopDong_QuyetDinhChamDutId] ON [HopDong] ([QuyetDinhChamDutId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE INDEX [IX_HopDong_TrangThai_NgayHetHan] ON [HopDong] ([TrangThai], [NgayHetHan]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    EXEC(N'ALTER TABLE [HopDong] ADD CONSTRAINT [CK_HopDong_LuongHieuQua] CHECK ([LuongHieuQua] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    EXEC(N'ALTER TABLE [HopDong] ADD CONSTRAINT [CK_HopDong_ThuViec] CHECK ([Loai] <> 1 OR [LuongChinhThucDuKien] IS NOT NULL)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE INDEX [IX_LichSuXuLyHopDong_HopDongId_ThoiDiem] ON [LichSuXuLyHopDong] ([HopDongId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE INDEX [IX_LichSuXuLyHopDong_NguoiThucHienId] ON [LichSuXuLyHopDong] ([NguoiThucHienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    CREATE INDEX [IX_LichSuXuLyHopDong_PhuLucHopDongId_ThoiDiem] ON [LichSuXuLyHopDong] ([PhuLucHopDongId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD CONSTRAINT [FK_HopDong_HoSoTuyenDung_HoSoTuyenDungId] FOREIGN KEY ([HoSoTuyenDungId]) REFERENCES [HoSoTuyenDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD CONSTRAINT [FK_HopDong_NguoiDung_NguoiDuyetId] FOREIGN KEY ([NguoiDuyetId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    ALTER TABLE [HopDong] ADD CONSTRAINT [FK_HopDong_QuyetDinhNhanSu_QuyetDinhChamDutId] FOREIGN KEY ([QuyetDinhChamDutId]) REFERENCES [QuyetDinhNhanSu] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223024623_MoRongVongDoiHopDong'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223024623_MoRongVongDoiHopDong', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [HopDongPhuCap] DROP CONSTRAINT [CK_HopDongPhuCap_SoTien];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [HopDong] DROP CONSTRAINT [CK_HopDong_ThuViec];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC sp_rename N'[ThongTinDonVi].[ThoiGioLamViecMacDinh]', N'ThoiGioLamViecXoayCa', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [ThongTinDonVi] ADD [ThoiGioLamViecBo] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [LoaiPhuCap] ADD [CoSoTinh] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [LoaiPhuCap] ADD [DonViTinh] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    DECLARE @var6 nvarchar(max);
    SELECT @var6 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HopDongPhuCap]') AND [c].[name] = N'SoTien');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [HopDongPhuCap] DROP CONSTRAINT ' + @var6 + ';');
    ALTER TABLE [HopDongPhuCap] ALTER COLUMN [SoTien] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [HopDongPhuCap] ADD [TyLe] decimal(9,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [HopDong] ADD [LuongCoBanChinhThuc] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [HopDong] ADD [LuongHieuQuaChinhThuc] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [HopDong] ADD [NhomLaoDong] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    ALTER TABLE [HopDong] ADD [TyLeLuongThuViec] decimal(5,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [LoaiPhuCap] SET [CoSoTinh] = NULL, [DonViTinh] = 1
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [LoaiPhuCap] SET [CoSoTinh] = NULL, [DonViTinh] = 1
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [LoaiPhuCap] SET [CoSoTinh] = NULL, [DonViTinh] = 1
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [LoaiPhuCap] SET [CoSoTinh] = NULL, [DonViTinh] = 1
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [LoaiPhuCap] SET [CoSoTinh] = NULL, [DonViTinh] = 1
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [LoaiPhuCap] SET [CoSoTinh] = NULL, [DonViTinh] = 1
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [ThongTinDonVi] SET [ThoiGioLamViecBo] = NULL
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [ThongTinDonVi] SET [ThoiGioLamViecBo] = [ThoiGioLamViecXoayCa];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [HopDong] SET [NhomLaoDong] = (SELECT [n].[NhomLaoDong] FROM [NhanVien] AS [n] WHERE [n].[Id] = [HopDong].[NhanVienId]);');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'UPDATE [HopDong]
    SET [LuongCoBanChinhThuc] = [LuongChinhThucDuKien],
        [LuongHieuQuaChinhThuc] = 0,
        [TyLeLuongThuViec] = CASE
            WHEN [LuongChinhThucDuKien] <= 0
                 OR ([LuongCoBan] + [LuongHieuQua]) >= [LuongChinhThucDuKien] THEN 100
            WHEN ([LuongCoBan] + [LuongHieuQua]) <= 0 THEN 0.01
            ELSE ROUND(([LuongCoBan] + [LuongHieuQua]) * 100.0 / [LuongChinhThucDuKien], 2) END
    WHERE [Loai] = 1 AND [LuongChinhThucDuKien] IS NOT NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'ALTER TABLE [LoaiPhuCap] ADD CONSTRAINT [CK_LoaiPhuCap_CoSoTinh] CHECK (([DonViTinh] = 2 AND [CoSoTinh] IS NOT NULL) OR ([DonViTinh] = 1 AND [CoSoTinh] IS NULL))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'ALTER TABLE [HopDongPhuCap] ADD CONSTRAINT [CK_HopDongPhuCap_MotGiaTri] CHECK (([SoTien] IS NULL AND [TyLe] IS NOT NULL) OR ([SoTien] IS NOT NULL AND [TyLe] IS NULL))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'ALTER TABLE [HopDongPhuCap] ADD CONSTRAINT [CK_HopDongPhuCap_SoTien] CHECK ([SoTien] IS NULL OR [SoTien] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'ALTER TABLE [HopDongPhuCap] ADD CONSTRAINT [CK_HopDongPhuCap_TyLe] CHECK ([TyLe] IS NULL OR [TyLe] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'ALTER TABLE [HopDong] ADD CONSTRAINT [CK_HopDong_ThuViec] CHECK ([Loai] <> 1 OR ([LuongChinhThucDuKien] IS NOT NULL AND [LuongCoBanChinhThuc] IS NOT NULL AND [TyLeLuongThuViec] IS NOT NULL))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    EXEC(N'ALTER TABLE [HopDong] ADD CONSTRAINT [CK_HopDong_TyLeLuongThuViec] CHECK ([TyLeLuongThuViec] IS NULL OR ([TyLeLuongThuViec] > 0 AND [TyLeLuongThuViec] <= 100))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223042051_BoSungNhomLaoDongVaDonViPhuCap', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    ALTER TABLE [HopDong] ADD [LichSuInDaKyId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    ALTER TABLE [HopDong] ADD [NgayXacNhanKy] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    ALTER TABLE [HopDong] ADD [NguoiKyDaiDienId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    CREATE TABLE [MauVanBan] (
        [Id] int NOT NULL IDENTITY,
        [Ten] nvarchar(200) NOT NULL,
        [LoaiVanBan] int NOT NULL DEFAULT 1,
        [LoaiHopDong] int NULL,
        [LaMacDinh] bit NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [PhienBanHienTai] int NOT NULL,
        [GhiChu] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MauVanBan] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_MauVanBan_LoaiHopDong] CHECK ([LoaiVanBan] = 1 OR [LoaiHopDong] IS NULL),
        CONSTRAINT [CK_MauVanBan_PhienBan] CHECK ([PhienBanHienTai] >= 1)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    CREATE TABLE [MauVanBanPhienBan] (
        [Id] int NOT NULL IDENTITY,
        [MauVanBanId] int NOT NULL,
        [PhienBan] int NOT NULL,
        [TenFile] nvarchar(255) NOT NULL,
        [DuongDan] nvarchar(500) NOT NULL,
        [KichThuoc] bigint NOT NULL,
        [BamSha256] varchar(64) NOT NULL,
        [DanhSachTruong] nvarchar(max) NOT NULL,
        [GhiChuThayDoi] nvarchar(1000) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MauVanBanPhienBan] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MauVanBanPhienBan_MauVanBan_MauVanBanId] FOREIGN KEY ([MauVanBanId]) REFERENCES [MauVanBan] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    CREATE TABLE [LichSuInVanBan] (
        [Id] int NOT NULL IDENTITY,
        [HopDongId] int NULL,
        [PhuLucHopDongId] int NULL,
        [MauVanBanPhienBanId] int NOT NULL,
        [NguoiKyDaiDienId] int NOT NULL,
        [LanIn] int NOT NULL,
        [MaTraCuu] char(8) NOT NULL,
        [DinhDang] int NOT NULL DEFAULT 1,
        [TenFile] nvarchar(255) NOT NULL,
        [DuongDan] nvarchar(500) NOT NULL,
        [KichThuoc] bigint NOT NULL,
        [BamSha256] varchar(64) NOT NULL,
        [DuLieuTron] nvarchar(max) NOT NULL,
        [ConHieuLuc] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LichSuInVanBan] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LichSuInVanBan_LanIn] CHECK ([LanIn] >= 1),
        CONSTRAINT [CK_LichSuInVanBan_MotDoiTuong] CHECK ((CASE WHEN [HopDongId] IS NULL THEN 0 ELSE 1 END + CASE WHEN [PhuLucHopDongId] IS NULL THEN 0 ELSE 1 END) = 1),
        CONSTRAINT [FK_LichSuInVanBan_HopDong_HopDongId] FOREIGN KEY ([HopDongId]) REFERENCES [HopDong] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuInVanBan_MauVanBanPhienBan_MauVanBanPhienBanId] FOREIGN KEY ([MauVanBanPhienBanId]) REFERENCES [MauVanBanPhienBan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuInVanBan_NguoiKyDaiDien_NguoiKyDaiDienId] FOREIGN KEY ([NguoiKyDaiDienId]) REFERENCES [NguoiKyDaiDien] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuInVanBan_PhuLucHopDong_PhuLucHopDongId] FOREIGN KEY ([PhuLucHopDongId]) REFERENCES [PhuLucHopDong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    CREATE INDEX [IX_HopDong_LichSuInDaKyId] ON [HopDong] ([LichSuInDaKyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    CREATE INDEX [IX_HopDong_NguoiKyDaiDienId] ON [HopDong] ([NguoiKyDaiDienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LichSuInVanBan_MaTraCuu] ON [LichSuInVanBan] ([MaTraCuu]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    CREATE INDEX [IX_LichSuInVanBan_MauVanBanPhienBanId] ON [LichSuInVanBan] ([MauVanBanPhienBanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    CREATE INDEX [IX_LichSuInVanBan_NguoiKyDaiDienId] ON [LichSuInVanBan] ([NguoiKyDaiDienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_LichSuInVanBan_HopDong_LanIn] ON [LichSuInVanBan] ([HopDongId], [LanIn]) WHERE [HopDongId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_LichSuInVanBan_PhuLuc_LanIn] ON [LichSuInVanBan] ([PhuLucHopDongId], [LanIn]) WHERE [PhuLucHopDongId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_MauVanBan_MacDinh] ON [MauVanBan] ([LoaiVanBan], [LoaiHopDong]) WHERE [LaMacDinh] = 1 AND [LoaiHopDong] IS NOT NULL AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_MauVanBan_MacDinhMoiLoai] ON [MauVanBan] ([LoaiVanBan]) WHERE [LaMacDinh] = 1 AND [LoaiHopDong] IS NULL AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_MauVanBanPhienBan_MauVanBanId_PhienBan] ON [MauVanBanPhienBan] ([MauVanBanId], [PhienBan]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    ALTER TABLE [HopDong] ADD CONSTRAINT [FK_HopDong_LichSuInVanBan_LichSuInDaKyId] FOREIGN KEY ([LichSuInDaKyId]) REFERENCES [LichSuInVanBan] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    ALTER TABLE [HopDong] ADD CONSTRAINT [FK_HopDong_NguoiKyDaiDien_NguoiKyDaiDienId] FOREIGN KEY ([NguoiKyDaiDienId]) REFERENCES [NguoiKyDaiDien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223070250_ThemMauVanBanVaInTrinhKy'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223070250_ThemMauVanBanVaInTrinhKy', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [QuyetDinhPhuCap] DROP CONSTRAINT [CK_QuyetDinhPhuCap_SoTien];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    DROP INDEX [IX_PhuLucHopDong_HopDongId_NgayHieuLuc] ON [PhuLucHopDong];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] DROP CONSTRAINT [CK_PhuLucHopDong_Luong];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [HopDongPhuCap] DROP CONSTRAINT [CK_HopDongPhuCap_TyLe];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    DECLARE @var7 nvarchar(max);
    SELECT @var7 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[QuyetDinhPhuCap]') AND [c].[name] = N'SoTienMoi');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [QuyetDinhPhuCap] DROP CONSTRAINT ' + @var7 + ';');
    ALTER TABLE [QuyetDinhPhuCap] ALTER COLUMN [SoTienMoi] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [QuyetDinhPhuCap] ADD [TyLeMoi] decimal(9,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [QuyetDinhNhanSu] ADD [LuongHieuQuaMoi] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    DECLARE @var8 nvarchar(max);
    SELECT @var8 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PhuLucHopDong]') AND [c].[name] = N'NoiDung');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [PhuLucHopDong] DROP CONSTRAINT ' + @var8 + ';');
    ALTER TABLE [PhuLucHopDong] ALTER COLUMN [NoiDung] nvarchar(4000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [LichSuInDaKyId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [LuongHieuQuaMoi] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [LyDoHuy] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [LyDoTraLai] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [NgayDuyet] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [NgayXacNhanKy] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [NguoiDuyetId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [NguoiKyDaiDienId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [NguonTao] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [SoThuTu] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD [TrangThai] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    CREATE TABLE [PhuLucPhuCapDeXuat] (
        [Id] int NOT NULL IDENTITY,
        [PhuLucHopDongId] int NOT NULL,
        [LoaiPhuCapId] int NOT NULL,
        [SoTienMoi] decimal(18,2) NULL,
        [TyLeMoi] decimal(9,4) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PhuLucPhuCapDeXuat] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PhuLucPhuCapDeXuat_GiaTri] CHECK (([SoTienMoi] IS NULL OR [SoTienMoi] >= 0) AND ([TyLeMoi] IS NULL OR [TyLeMoi] >= 0)),
        CONSTRAINT [CK_PhuLucPhuCapDeXuat_MotGiaTri] CHECK (([SoTienMoi] IS NULL AND [TyLeMoi] IS NOT NULL) OR ([SoTienMoi] IS NOT NULL AND [TyLeMoi] IS NULL)),
        CONSTRAINT [FK_PhuLucPhuCapDeXuat_LoaiPhuCap_LoaiPhuCapId] FOREIGN KEY ([LoaiPhuCapId]) REFERENCES [LoaiPhuCap] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PhuLucPhuCapDeXuat_PhuLucHopDong_PhuLucHopDongId] FOREIGN KEY ([PhuLucHopDongId]) REFERENCES [PhuLucHopDong] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    EXEC(N'ALTER TABLE [QuyetDinhPhuCap] ADD CONSTRAINT [CK_QuyetDinhPhuCap_MotGiaTri] CHECK (([SoTienMoi] IS NULL AND [TyLeMoi] IS NOT NULL) OR ([SoTienMoi] IS NOT NULL AND [TyLeMoi] IS NULL))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    EXEC(N'ALTER TABLE [QuyetDinhPhuCap] ADD CONSTRAINT [CK_QuyetDinhPhuCap_SoTien] CHECK (([SoTienMoi] IS NULL OR [SoTienMoi] >= 0) AND ([TyLeMoi] IS NULL OR [TyLeMoi] >= 0))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    CREATE INDEX [IX_PhuLucHopDong_LichSuInDaKyId] ON [PhuLucHopDong] ([LichSuInDaKyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    CREATE INDEX [IX_PhuLucHopDong_NguoiDuyetId] ON [PhuLucHopDong] ([NguoiDuyetId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    CREATE INDEX [IX_PhuLucHopDong_NguoiKyDaiDienId] ON [PhuLucHopDong] ([NguoiKyDaiDienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_PhuLuc_HopDong_NgayHieuLuc] ON [PhuLucHopDong] ([HopDongId], [NgayHieuLuc]) WHERE [TrangThai] <> 8 AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    CREATE UNIQUE INDEX [UX_PhuLuc_HopDong_SoThuTu] ON [PhuLucHopDong] ([HopDongId], [SoThuTu]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    EXEC(N'ALTER TABLE [PhuLucHopDong] ADD CONSTRAINT [CK_PhuLucHopDong_Luong] CHECK (([LuongCoBanMoi] IS NULL OR [LuongCoBanMoi] >= 0) AND ([LuongDongBaoHiemMoi] IS NULL OR [LuongDongBaoHiemMoi] >= 0) AND ([LuongHieuQuaMoi] IS NULL OR [LuongHieuQuaMoi] >= 0))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    EXEC(N'ALTER TABLE [HopDongPhuCap] ADD CONSTRAINT [CK_HopDongPhuCap_TyLe] CHECK ([TyLe] IS NULL OR [TyLe] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    CREATE INDEX [IX_PhuLucPhuCapDeXuat_LoaiPhuCapId] ON [PhuLucPhuCapDeXuat] ([LoaiPhuCapId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PhuLucPhuCapDeXuat_PhuLucHopDongId_LoaiPhuCapId] ON [PhuLucPhuCapDeXuat] ([PhuLucHopDongId], [LoaiPhuCapId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD CONSTRAINT [FK_PhuLucHopDong_LichSuInVanBan_LichSuInDaKyId] FOREIGN KEY ([LichSuInDaKyId]) REFERENCES [LichSuInVanBan] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD CONSTRAINT [FK_PhuLucHopDong_NguoiDung_NguoiDuyetId] FOREIGN KEY ([NguoiDuyetId]) REFERENCES [NguoiDung] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    ALTER TABLE [PhuLucHopDong] ADD CONSTRAINT [FK_PhuLucHopDong_NguoiKyDaiDien_NguoiKyDaiDienId] FOREIGN KEY ([NguoiKyDaiDienId]) REFERENCES [NguoiKyDaiDien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    EXEC(N'CREATE VIEW vw_LuongApDung AS
    SELECT h.NhanVienId, d.HopDongId, d.PhuLucHopDongId, d.TuNgay,
           (SELECT MIN(p2.NgayHieuLuc) FROM PhuLucHopDong p2
            WHERE p2.HopDongId = d.HopDongId AND p2.TrangThai = 2 AND p2.DaXoa = 0
              AND (p2.NgayHieuLuc > d.TuNgay OR (d.PhuLucHopDongId IS NULL AND p2.NgayHieuLuc = d.TuNgay))) AS TuNgayKeTiep,
           COALESCE(h.NgayChamDut, h.NgayHetHan) AS NgayKetThucHopDong,
           COALESCE((SELECT p3.LuongCoBanMoi FROM PhuLucHopDong p3
              WHERE p3.HopDongId = d.HopDongId AND p3.TrangThai = 2 AND p3.DaXoa = 0 AND p3.LuongCoBanMoi IS NOT NULL
                AND p3.NgayHieuLuc = (SELECT MAX(p4.NgayHieuLuc) FROM PhuLucHopDong p4
                                      WHERE p4.HopDongId = d.HopDongId AND p4.TrangThai = 2 AND p4.DaXoa = 0 AND p4.LuongCoBanMoi IS NOT NULL
                                        AND p4.NgayHieuLuc <= d.TuNgay)), h.LuongCoBan) AS LuongCoBan,
           COALESCE((SELECT p3.LuongHieuQuaMoi FROM PhuLucHopDong p3
              WHERE p3.HopDongId = d.HopDongId AND p3.TrangThai = 2 AND p3.DaXoa = 0 AND p3.LuongHieuQuaMoi IS NOT NULL
                AND p3.NgayHieuLuc = (SELECT MAX(p4.NgayHieuLuc) FROM PhuLucHopDong p4
                                      WHERE p4.HopDongId = d.HopDongId AND p4.TrangThai = 2 AND p4.DaXoa = 0 AND p4.LuongHieuQuaMoi IS NOT NULL
                                        AND p4.NgayHieuLuc <= d.TuNgay)), h.LuongHieuQua) AS LuongHieuQua,
           COALESCE((SELECT p3.LuongDongBaoHiemMoi FROM PhuLucHopDong p3
              WHERE p3.HopDongId = d.HopDongId AND p3.TrangThai = 2 AND p3.DaXoa = 0 AND p3.LuongDongBaoHiemMoi IS NOT NULL
                AND p3.NgayHieuLuc = (SELECT MAX(p4.NgayHieuLuc) FROM PhuLucHopDong p4
                                      WHERE p4.HopDongId = d.HopDongId AND p4.TrangThai = 2 AND p4.DaXoa = 0 AND p4.LuongDongBaoHiemMoi IS NOT NULL
                                        AND p4.NgayHieuLuc <= d.TuNgay)), h.LuongDongBaoHiem) AS LuongDongBaoHiem,
           COALESCE((SELECT p3.ChucDanhMoiId FROM PhuLucHopDong p3
              WHERE p3.HopDongId = d.HopDongId AND p3.TrangThai = 2 AND p3.DaXoa = 0 AND p3.ChucDanhMoiId IS NOT NULL
                AND p3.NgayHieuLuc = (SELECT MAX(p4.NgayHieuLuc) FROM PhuLucHopDong p4
                                      WHERE p4.HopDongId = d.HopDongId AND p4.TrangThai = 2 AND p4.DaXoa = 0 AND p4.ChucDanhMoiId IS NOT NULL
                                        AND p4.NgayHieuLuc <= d.TuNgay)), h.ChucDanhId) AS ChucDanhId,
           h.HinhThucTraLuong
    FROM (SELECT hd.Id AS HopDongId, NULL AS PhuLucHopDongId, hd.NgayHieuLuc AS TuNgay
          FROM HopDong hd WHERE hd.DaXoa = 0 AND hd.TrangThai IN (2, 3, 4)
          UNION ALL
          SELECT pl.HopDongId, pl.Id, pl.NgayHieuLuc
          FROM PhuLucHopDong pl WHERE pl.DaXoa = 0 AND pl.TrangThai = 2) d
    JOIN HopDong h ON h.Id = d.HopDongId
    WHERE h.DaXoa = 0 AND h.TrangThai IN (2, 3, 4)')
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223080242_MoRongPhuLucHopDong'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223080242_MoRongPhuLucHopDong', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    ALTER TABLE [NhanVien] ADD [SoNgayPhepNamRieng] tinyint NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    ALTER TABLE [NgayLe] ADD [Loai] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    ALTER TABLE [ChucDanh] ADD [SoNgayPhepNamCoBan] tinyint NOT NULL DEFAULT CAST(12 AS tinyint);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    CREATE TABLE [LoaiNghiPhep] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(30) NOT NULL,
        [Ten] nvarchar(100) NOT NULL,
        [Nhom] int NOT NULL,
        [TraLuong] int NOT NULL,
        [QuyTru] int NULL,
        [DonViToiThieu] int NOT NULL,
        [GioiHanNgay] decimal(5,1) NULL,
        [CachDemNgay] int NOT NULL,
        [CanGiayTo] bit NOT NULL,
        [NguongCap2Ngay] decimal(5,1) NULL,
        [ThuTu] int NOT NULL,
        [DangSuDung] bit NOT NULL DEFAULT CAST(1 AS bit),
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LoaiNghiPhep] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LoaiNghiPhep_DonViGio] CHECK ([DonViToiThieu] <> 3 OR [QuyTru] = 2),
        CONSTRAINT [CK_LoaiNghiPhep_QuyTru] CHECK ([QuyTru] IS NULL OR [Nhom] IN (1, 2)),
        CONSTRAINT [CK_LoaiNghiPhep_SoNgay] CHECK (([GioiHanNgay] IS NULL OR [GioiHanNgay] > 0) AND ([NguongCap2Ngay] IS NULL OR [NguongCap2Ngay] > 0))
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    CREATE TABLE [NgayNghiTuanKhaiBao] (
        [Id] int NOT NULL IDENTITY,
        [NhanVienId] int NOT NULL,
        [Ngay] date NOT NULL,
        [LaNgayNghi] bit NOT NULL,
        [GhiChu] nvarchar(200) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_NgayNghiTuanKhaiBao] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_NgayNghiTuanKhaiBao_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 14;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 15;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 16;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 17;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 18;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 19;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 20;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 21;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 22;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 23;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 24;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 25;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 26;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'UPDATE [ChucDanh] SET [SoNgayPhepNamCoBan] = CAST(12 AS tinyint)
    WHERE [Id] = 27;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CachDemNgay', N'CanGiayTo', N'DaXoa', N'DangSuDung', N'DonViToiThieu', N'GioiHanNgay', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'NguongCap2Ngay', N'Nhom', N'QuyTru', N'Ten', N'ThuTu', N'TraLuong') AND [object_id] = OBJECT_ID(N'[LoaiNghiPhep]'))
        SET IDENTITY_INSERT [LoaiNghiPhep] ON;
    EXEC(N'INSERT INTO [LoaiNghiPhep] ([Id], [CachDemNgay], [CanGiayTo], [DaXoa], [DangSuDung], [DonViToiThieu], [GioiHanNgay], [Ma], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [NguongCap2Ngay], [Nhom], [QuyTru], [Ten], [ThuTu], [TraLuong])
    VALUES (1, 1, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), 1, NULL, N''PHEP_NAM'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 5.0, 1, 1, N''Nghỉ phép năm'', 10, 1),
    (2, 1, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), 3, NULL, N''NGHI_BU'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 2, 2, N''Nghỉ bù'', 20, 1),
    (3, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), 2, 3.0, N''KET_HON'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 4, NULL, N''Nghỉ kết hôn'', 30, 1),
    (4, 1, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), 2, 1.0, N''CON_KET_HON'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 4, NULL, N''Con kết hôn'', 40, 1),
    (5, 1, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), 2, 3.0, N''TU_TUAT'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 4, NULL, N''Nghỉ tang (tứ thân phụ mẫu, vợ/chồng, con)'', 50, 1),
    (6, 1, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), 2, 1.0, N''VIEC_RIENG_KHONG_LUONG'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 7, NULL, N''Việc riêng không lương (người thân mất, anh chị em kết hôn)'', 60, 3),
    (7, 1, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), 1, NULL, N''KHONG_LUONG'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 5.0, 7, NULL, N''Nghỉ không lương'', 70, 3),
    (8, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), 1, NULL, N''OM_DAU'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 5, NULL, N''Nghỉ ốm đau'', 80, 2),
    (9, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), 1, NULL, N''CON_OM'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 5, NULL, N''Nghỉ chăm con ốm'', 90, 2),
    (10, 2, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), 2, NULL, N''THAI_SAN_SINH_CON'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 6, NULL, N''Thai sản – sinh con'', 100, 2),
    (11, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), 2, NULL, N''THAI_SAN_KHAC'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 6, NULL, N''Thai sản – khám thai, sảy thai, biện pháp tránh thai'', 110, 2),
    (12, 1, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), 2, NULL, N''TNLD_BNN'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 5, NULL, N''Tai nạn lao động, bệnh nghề nghiệp'', 120, 2),
    (13, 1, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), 2, NULL, N''NGHI_LE'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', NULL, 3, NULL, N''Nghỉ lễ, Tết'', 130, 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CachDemNgay', N'CanGiayTo', N'DaXoa', N'DangSuDung', N'DonViToiThieu', N'GioiHanNgay', N'Ma', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'NguongCap2Ngay', N'Nhom', N'QuyTru', N'Ten', N'ThuTu', N'TraLuong') AND [object_id] = OBJECT_ID(N'[LoaiNghiPhep]'))
        SET IDENTITY_INSERT [LoaiNghiPhep] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] ON;
    EXEC(N'INSERT INTO [Quyen] ([Id], [CoPhamVi], [Ma], [PhanHe], [Ten])
    VALUES (52, CAST(0 AS bit), N''PHEP.QUAN_LY'', N''Đơn từ'', N''Cấu hình loại nghỉ, ngày lễ, định mức; điều chỉnh số dư nghỉ'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CoPhamVi', N'Ma', N'PhanHe', N'Ten') AND [object_id] = OBJECT_ID(N'[Quyen]'))
        SET IDENTITY_INSERT [Quyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] ON;
    EXEC(N'INSERT INTO [ThamSoHeThong] ([Id], [DaXoa], [GiaTri], [Ma], [MoTa], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao])
    VALUES (13, CAST(0 AS bit), N''5'', N''PHEP_THAM_NIEN_SO_NAM'', N''Số năm thâm niên để được cộng thêm 1 ngày phép năm'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (14, CAST(0 AS bit), N''03-31'', N''PHEP_TON_HAN'', N''Hạn dùng phép tồn năm trước (tháng-ngày của năm sau)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (15, CAST(0 AS bit), N''0.5'', N''PHEP_THANG_DU_DIEU_KIEN_TY_LE'', N''Tỷ lệ ngày làm + nghỉ hưởng lương tối thiểu để tháng được tính phép'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (16, CAST(0 AS bit), N''3'', N''NGHI_BU_HAN_THANG'', N''Hạn sử dụng giờ nghỉ bù (tháng)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (17, CAST(0 AS bit), N''1'', N''NGHI_BU_HE_SO_QUY_DOI'', N''Số giờ nghỉ bù quy đổi cho mỗi giờ OT'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (18, CAST(0 AS bit), N''8'', N''NGHI_BU_LE_TRUNG_GIO'', N''Số giờ nghỉ bù khi ngày lễ trùng ngày nghỉ tuần (Xoay ca)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (19, CAST(0 AS bit), N''30'', N''NGHI_BU_SAP_HET_HAN_NGAY'', N''Số ngày trước hạn để cảnh báo nghỉ bù sắp hết hạn'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (20, CAST(0 AS bit), N''8'', N''OT_GIO_CHUAN_NGAY'', N''Số giờ chuẩn một ngày làm việc của lịch quy ước'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (21, CAST(0 AS bit), N''40'', N''OT_TRAN_THANG'', N''Trần giờ làm thêm một tháng'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (22, CAST(0 AS bit), N''200'', N''OT_TRAN_NAM'', N''Trần giờ làm thêm một năm'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (23, CAST(0 AS bit), N''0.5'', N''OT_TRAN_NGAY_TY_LE'', N''Trần giờ làm thêm một ngày (tỷ lệ giờ chuẩn)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (24, CAST(0 AS bit), N''12'', N''OT_TRAN_NGAY_GIO'', N''Tổng giờ làm tối đa một ngày (chuẩn + thêm)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (25, CAST(0 AS bit), N''0.8'', N''OT_CANH_BAO_TY_LE'', N''Tỷ lệ trần để cảnh báo và chuyển duyệt cấp 2'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (26, CAST(0 AS bit), N''1.5'', N''OT_HE_SO_NGAY_THUONG'', N''Hệ số làm thêm ngày thường'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (27, CAST(0 AS bit), N''2'', N''OT_HE_SO_NGHI_TUAN'', N''Hệ số làm thêm ngày nghỉ tuần'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (28, CAST(0 AS bit), N''3'', N''OT_HE_SO_LE'', N''Hệ số làm thêm ngày lễ, Tết'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (29, CAST(0 AS bit), N''0.3'', N''OT_PHU_TROI_DEM'', N''Phụ trội làm việc ban đêm'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (30, CAST(0 AS bit), N''0.2'', N''OT_PHU_TROI_DEM_OT'', N''Phụ trội làm thêm ban đêm (× hệ số ngày)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (31, CAST(0 AS bit), N''22:00'', N''OT_DEM_TU'', N''Giờ bắt đầu khung đêm'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (32, CAST(0 AS bit), N''06:00'', N''OT_DEM_DEN'', N''Giờ kết thúc khung đêm'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (33, CAST(0 AS bit), N''3'', N''OT_PHIEU_SAU_SO_NGAY'', N''Số ngày tối đa được lập phiếu OT sau sự kiện'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (34, CAST(0 AS bit), N''true'', N''OT_LE_TRONG_CA_TINH_TRAN'', N''Giờ làm ngày lễ trong ca có tính vào trần OT (true/false)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (35, CAST(0 AS bit), N''180'', N''DON_NGHI_TOI_DA_NGAY'', N''Độ dài tối đa một đơn nghỉ (ngày lịch)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (36, CAST(0 AS bit), N''14'', N''BH_NGUONG_TAM_DUNG_NGAY'', N''Số ngày nghỉ không lương / ốm trong tháng để báo tạm dừng BHXH'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (37, CAST(0 AS bit), N''0.3'', N''LICH_NGHI_CANH_BAO_TY_LE'', N''Lịch nghỉ phép: tỷ lệ NV bộ phận nghỉ cùng ngày để cảnh báo'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] ON;
    EXEC(N'INSERT INTO [VaiTroQuyen] ([Id], [DaXoa], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [PhamVi], [QuyenId], [VaiTroId])
    VALUES (140, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 18, 2),
    (138, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 52, 1),
    (139, CAST(0 AS bit), NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 3, 52, 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'PhamVi', N'QuyenId', N'VaiTroId') AND [object_id] = OBJECT_ID(N'[VaiTroQuyen]'))
        SET IDENTITY_INSERT [VaiTroQuyen] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'ALTER TABLE [NhanVien] ADD CONSTRAINT [CK_NhanVien_SoNgayPhepNamRieng] CHECK ([SoNgayPhepNamRieng] IS NULL OR [SoNgayPhepNamRieng] BETWEEN 12 AND 16)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'ALTER TABLE [ChucDanh] ADD CONSTRAINT [CK_ChucDanh_SoNgayPhepNamCoBan] CHECK ([SoNgayPhepNamCoBan] BETWEEN 12 AND 16)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LoaiNghiPhep_Ma] ON [LoaiNghiPhep] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NgayNghiTuanKhaiBao_NhanVienId_Ngay] ON [NgayNghiTuanKhaiBao] ([NhanVienId], [Ngay]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224021946_ThemNenTangNghiPhep'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261224021946_ThemNenTangNghiPhep', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    ALTER TABLE [SoDuNghi] ADD [MaNguon] nvarchar(60) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    CREATE TABLE [KyPhepNam] (
        [Id] int NOT NULL IDENTITY,
        [Nam] int NOT NULL,
        [TrangThai] int NOT NULL DEFAULT 1,
        [HanTon] date NOT NULL,
        [ThoiDiemChotNam] datetime2 NULL,
        [NguoiChotNamId] int NULL,
        [ThoiDiemChotTon] datetime2 NULL,
        [NguoiChotTonId] int NULL,
        [KyLuongQuyDoiId] int NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_KyPhepNam] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_KyPhepNam_KyLuong] CHECK ([TrangThai] <> 3 OR [KyLuongQuyDoiId] IS NOT NULL),
        CONSTRAINT [CK_KyPhepNam_Nam] CHECK ([Nam] BETWEEN 2000 AND 2100),
        CONSTRAINT [FK_KyPhepNam_KyLuong_KyLuongQuyDoiId] FOREIGN KEY ([KyLuongQuyDoiId]) REFERENCES [KyLuong] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    CREATE TABLE [KyPhepNamNhanVien] (
        [Id] int NOT NULL IDENTITY,
        [KyPhepNamId] int NOT NULL,
        [NhanVienId] int NOT NULL,
        [DinhMuc] decimal(5,1) NOT NULL,
        [DaCap] decimal(5,1) NOT NULL,
        [DaDung] decimal(5,1) NOT NULL,
        [TonChuyen] decimal(5,1) NOT NULL,
        [TonDaDung] decimal(5,1) NULL,
        [TonQuyDoiTien] decimal(5,1) NULL,
        [GioBuQuyDoi] decimal(6,2) NOT NULL,
        [GioBuDaDung] decimal(6,2) NOT NULL,
        [GioBuChuyenTien] decimal(6,2) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_KyPhepNamNhanVien] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_KyPhepNamNhanVien_KyPhepNam_KyPhepNamId] FOREIGN KEY ([KyPhepNamId]) REFERENCES [KyPhepNam] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_KyPhepNamNhanVien_NhanVien_NhanVienId] FOREIGN KEY ([NhanVienId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_SoDuNghi_NhanVienId_MaNguon] ON [SoDuNghi] ([NhanVienId], [MaNguon]) WHERE [MaNguon] IS NOT NULL AND [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    CREATE INDEX [IX_KyPhepNam_KyLuongQuyDoiId] ON [KyPhepNam] ([KyLuongQuyDoiId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_KyPhepNam_Nam] ON [KyPhepNam] ([Nam]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_KyPhepNamNhanVien_KyPhepNamId_NhanVienId] ON [KyPhepNamNhanVien] ([KyPhepNamId], [NhanVienId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    CREATE INDEX [IX_KyPhepNamNhanVien_NhanVienId] ON [KyPhepNamNhanVien] ([NhanVienId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224040437_ThemKhoaNguonSoDuNghi'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261224040437_ThemKhoaNguonSoDuNghi', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    ALTER TABLE [DonTu] ADD [BuoiBatDau] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    ALTER TABLE [DonTu] ADD [BuoiKetThuc] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    ALTER TABLE [DonTu] ADD [LoaiNghiPhepId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    ALTER TABLE [DonTu] ADD [NguoiLapId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    ALTER TABLE [DonTu] ADD [TaiLieuId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    CREATE TABLE [DonNghiPhepNgay] (
        [Id] int NOT NULL IDENTITY,
        [DonTuId] int NOT NULL,
        [Ngay] date NOT NULL,
        [Buoi] int NOT NULL,
        [SoNgay] decimal(3,1) NOT NULL,
        [SoGio] decimal(5,2) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DonNghiPhepNgay] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DonNghiPhepNgay_SoLuong] CHECK ([SoNgay] > 0 AND [SoNgay] <= 1 AND ([SoGio] IS NULL OR [SoGio] >= 0)),
        CONSTRAINT [FK_DonNghiPhepNgay_DonTu_DonTuId] FOREIGN KEY ([DonTuId]) REFERENCES [DonTu] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    CREATE INDEX [IX_DonTu_LoaiNghiPhepId] ON [DonTu] ([LoaiNghiPhepId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    CREATE INDEX [IX_DonTu_NguoiLapId] ON [DonTu] ([NguoiLapId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    CREATE INDEX [IX_DonTu_TaiLieuId] ON [DonTu] ([TaiLieuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DonNghiPhepNgay_DonTuId_Ngay] ON [DonNghiPhepNgay] ([DonTuId], [Ngay]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    CREATE INDEX [IX_DonNghiPhepNgay_Ngay] ON [DonNghiPhepNgay] ([Ngay]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    ALTER TABLE [DonTu] ADD CONSTRAINT [FK_DonTu_LoaiNghiPhep_LoaiNghiPhepId] FOREIGN KEY ([LoaiNghiPhepId]) REFERENCES [LoaiNghiPhep] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    ALTER TABLE [DonTu] ADD CONSTRAINT [FK_DonTu_NhanVien_NguoiLapId] FOREIGN KEY ([NguoiLapId]) REFERENCES [NhanVien] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    ALTER TABLE [DonTu] ADD CONSTRAINT [FK_DonTu_TaiLieu_TaiLieuId] FOREIGN KEY ([TaiLieuId]) REFERENCES [TaiLieu] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224141449_MoRongDonNghiPhep'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261224141449_MoRongDonNghiPhep', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    ALTER TABLE [DonTu] ADD [DaXacNhanGio] bit NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    ALTER TABLE [DonTu] ADD [GioCongNhan] decimal(5,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    ALTER TABLE [DonTu] ADD [LaLamLeTrongCa] bit NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    ALTER TABLE [DonTu] ADD [NguoiXacNhanId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    ALTER TABLE [DonTu] ADD [ThoiDiemBatDauThucTe] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    ALTER TABLE [DonTu] ADD [ThoiDiemKetThucThucTe] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    ALTER TABLE [DonTu] ADD [ThoiDiemXacNhan] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    CREATE TABLE [PhieuOTPhanDoan] (
        [Id] int NOT NULL IDENTITY,
        [DonTuId] int NOT NULL,
        [TuLuc] datetime2 NOT NULL,
        [DenLuc] datetime2 NOT NULL,
        [NgayLich] date NOT NULL,
        [LoaiNgay] int NOT NULL,
        [LaDem] bit NOT NULL,
        [SoGio] decimal(5,2) NOT NULL,
        [HeSo] decimal(5,2) NOT NULL,
        [LaTheoGioCongNhan] bit NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PhieuOTPhanDoan] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PhieuOTPhanDoan_SoGio] CHECK ([SoGio] > 0),
        CONSTRAINT [CK_PhieuOTPhanDoan_ThoiGian] CHECK ([DenLuc] > [TuLuc]),
        CONSTRAINT [FK_PhieuOTPhanDoan_DonTu_DonTuId] FOREIGN KEY ([DonTuId]) REFERENCES [DonTu] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    EXEC(N'ALTER TABLE [DonTu] ADD CONSTRAINT [CK_DonTu_GioCongNhan] CHECK ([GioCongNhan] IS NULL OR [GioCongNhan] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    EXEC(N'ALTER TABLE [DonTu] ADD CONSTRAINT [CK_DonTu_ThoiGianOTThucTe] CHECK ([ThoiDiemKetThucThucTe] IS NULL OR [ThoiDiemKetThucThucTe] > [ThoiDiemBatDauThucTe])');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    CREATE INDEX [IX_PhieuOTPhanDoan_DonTuId] ON [PhieuOTPhanDoan] ([DonTuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    CREATE INDEX [IX_PhieuOTPhanDoan_NgayLich_LoaiNgay] ON [PhieuOTPhanDoan] ([NgayLich], [LoaiNgay]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225034716_ThemPhanDoanOT'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261225034716_ThemPhanDoanOT', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [NgayCong] DROP CONSTRAINT [CK_NgayCong_SoKhongAm];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    DROP INDEX [IX_LichLamViec_KipId] ON [LichLamViec];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [BangCong] DROP CONSTRAINT [CK_BangCong_SoKhongAm];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [XacNhanBangCongBoPhan] ADD [GhiChu] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [NgayCong] ADD [GioOTCongNhan] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [NgayCong] ADD [MaCanhBao] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [NgayCong] ADD [SoCongNghi] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [NgayCong] ADD [ThoiDiemTinh] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [LogChamCong] ADD [NgayGhiNhan] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [LichLamViec] ADD [DaThayDoiSauCongBo] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [LichLamViec] ADD [Nguon] int NOT NULL DEFAULT 3;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [LichLamViec] ADD [ThoiDiemCongBo] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [BangCong] ADD [BoPhanId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [BangCong] ADD [GioOTPhatSinhChuaPhieu] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [BangCong] ADD [SoNgayThieuCham] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [BangCong] ADD [ThoiDiemTongHop] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BoPhanId', N'DaXoa', N'DangHoatDong', N'DungSaiDiMuonPhut', N'DungSaiVeSomPhut', N'LaCaNghi', N'Ma', N'MauHienThi', N'NgayCapNhat', N'NgayTao', N'NghiGiuaCaTinhCong', N'NguoiCapNhat', N'NguoiTao', N'PhutNghiGiuaCa', N'SoCongQuyDoi', N'Ten') AND [object_id] = OBJECT_ID(N'[Ca]'))
        SET IDENTITY_INSERT [Ca] ON;
    EXEC(N'INSERT INTO [Ca] ([Id], [BoPhanId], [DaXoa], [DangHoatDong], [DungSaiDiMuonPhut], [DungSaiVeSomPhut], [LaCaNghi], [Ma], [MauHienThi], [NgayCapNhat], [NgayTao], [NghiGiuaCaTinhCong], [NguoiCapNhat], [NguoiTao], [PhutNghiGiuaCa], [SoCongQuyDoi], [Ten])
    VALUES (1, NULL, CAST(0 AS bit), CAST(1 AS bit), 5, 5, CAST(0 AS bit), N''HC'', N''#0067C0'', NULL, ''2026-12-17T00:00:00.0000000Z'', CAST(0 AS bit), NULL, N''seed'', 60, 1.0, N''Hành chính''),
    (2, NULL, CAST(0 AS bit), CAST(1 AS bit), 0, 0, CAST(1 AS bit), N''OFF'', N''#8A8886'', NULL, ''2026-12-17T00:00:00.0000000Z'', CAST(0 AS bit), NULL, N''seed'', 0, 0.0, N''Nghỉ'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BoPhanId', N'DaXoa', N'DangHoatDong', N'DungSaiDiMuonPhut', N'DungSaiVeSomPhut', N'LaCaNghi', N'Ma', N'MauHienThi', N'NgayCapNhat', N'NgayTao', N'NghiGiuaCaTinhCong', N'NguoiCapNhat', N'NguoiTao', N'PhutNghiGiuaCa', N'SoCongQuyDoi', N'Ten') AND [object_id] = OBJECT_ID(N'[Ca]'))
        SET IDENTITY_INSERT [Ca] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] ON;
    EXEC(N'INSERT INTO [ThamSoHeThong] ([Id], [DaXoa], [GiaTri], [Ma], [MoTa], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao])
    VALUES (38, CAST(0 AS bit), N''120'', N''CC_VAO_TRUOC_PHUT'', N''Cửa sổ ghép log vào: số phút trước giờ bắt đầu ca'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (39, CAST(0 AS bit), N''240'', N''CC_VAO_SAU_PHUT'', N''Cửa sổ ghép log vào: số phút sau giờ bắt đầu ca'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (40, CAST(0 AS bit), N''240'', N''CC_RA_TRUOC_PHUT'', N''Cửa sổ ghép log ra: số phút trước giờ kết thúc ca'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (41, CAST(0 AS bit), N''360'', N''CC_RA_SAU_PHUT'', N''Cửa sổ ghép log ra: số phút sau giờ kết thúc ca'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (42, CAST(0 AS bit), N''true'', N''CC_TRU_TOAN_BO_KHI_VUOT_DUNG_SAI'', N''Muộn / sớm vượt dung sai tính toàn bộ số phút (true/false)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (43, CAST(0 AS bit), N''15'', N''CC_OT_PHAT_SINH_TOI_THIEU_PHUT'', N''Ngưỡng phút OT phát sinh tối thiểu để hiển thị'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (44, CAST(0 AS bit), N''3'', N''CC_GIAI_TRINH_HAN_NGAY'', N''Hạn gửi giải trình chấm công (ngày)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (45, CAST(0 AS bit), N''10000'', N''CC_IMPORT_TOI_DA_DONG'', N''Số dòng tối đa một tệp import chấm công'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (46, CAST(0 AS bit), N''62'', N''LICH_SINH_TOI_DA_NGAY'', N''Khoảng ngày tối đa khi sinh / xem lưới lịch'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (47, CAST(0 AS bit), N''12'', N''LICH_NGHI_GIUA_CA_TOI_THIEU_GIO'', N''Số giờ nghỉ tối thiểu giữa hai ca liên tiếp'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (48, CAST(0 AS bit), N''24'', N''LICH_NGHI_TUAN_TOI_THIEU_GIO'', N''Số giờ nghỉ liên tục tối thiểu trong tuần'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (49, CAST(0 AS bit), N''HC'', N''LICH_HC_MA_CA'', N''Mã ca hành chính dùng cho lịch nhóm BO'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (50, CAST(0 AS bit), N''20'', N''LICH_HC_NGAY_SINH'', N''Ngày trong tháng job sinh lịch hành chính cho tháng sau'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (51, CAST(0 AS bit), N''2'', N''BANG_CONG_HAN_XAC_NHAN_NGAY'', N''Ngày trong tháng sau làm hạn TBP xác nhận bảng công'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaId', N'DaXoa', N'GioBatDau', N'GioKetThuc', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'ThuTu') AND [object_id] = OBJECT_ID(N'[CaDoanGio]'))
        SET IDENTITY_INSERT [CaDoanGio] ON;
    EXEC(N'INSERT INTO [CaDoanGio] ([Id], [CaId], [DaXoa], [GioBatDau], [GioKetThuc], [NgayCapNhat], [NgayTao], [NguoiCapNhat], [NguoiTao], [ThuTu])
    VALUES (1, 1, CAST(0 AS bit), ''08:00:00'', ''17:00:00'', NULL, ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaId', N'DaXoa', N'GioBatDau', N'GioKetThuc', N'NgayCapNhat', N'NgayTao', N'NguoiCapNhat', N'NguoiTao', N'ThuTu') AND [object_id] = OBJECT_ID(N'[CaDoanGio]'))
        SET IDENTITY_INSERT [CaDoanGio] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    EXEC(N'ALTER TABLE [NgayCong] ADD CONSTRAINT [CK_NgayCong_SoKhongAm] CHECK ([PhutDiMuon] >= 0 AND [PhutVeSom] >= 0 AND [GioLamThucTe] >= 0 AND [GioDem] >= 0 AND [GioOTPhatSinh] >= 0 AND [SoCong] >= 0 AND [SoCongNghi] >= 0 AND [GioOTCongNhan] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_LogChamCong_NhanVienId_NgayGhiNhan_Nguon] ON [LogChamCong] ([NhanVienId], [NgayGhiNhan], [Nguon]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    CREATE INDEX [IX_LichLamViec_KipId_Ngay] ON [LichLamViec] ([KipId], [Ngay]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    CREATE INDEX [IX_BangCong_BoPhanId] ON [BangCong] ([BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    CREATE INDEX [IX_BangCong_KyLuongId_BoPhanId] ON [BangCong] ([KyLuongId], [BoPhanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    EXEC(N'ALTER TABLE [BangCong] ADD CONSTRAINT [CK_BangCong_SoKhongAm] CHECK ([CongChuan] >= 0 AND [CongThucTe] >= 0 AND [TongPhutDiMuon] >= 0 AND [TongPhutVeSom] >= 0 AND [GioOT150] >= 0 AND [GioOT200] >= 0 AND [GioOT300] >= 0 AND [GioOTDem] >= 0 AND [GioOTPhatSinhChuaPhieu] >= 0 AND [SoNgayThieuCham] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    ALTER TABLE [BangCong] ADD CONSTRAINT [FK_BangCong_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261225095813_MoRongCaChamCong'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261225095813_MoRongCaChamCong', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226105516_CaHanhChinhCoDinh'
)
BEGIN
    ALTER TABLE [Ca] ADD [LaCaHanhChinh] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226105516_CaHanhChinhCoDinh'
)
BEGIN
    EXEC(N'UPDATE [Ca] SET [LaCaHanhChinh] = CAST(1 AS bit)
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226105516_CaHanhChinhCoDinh'
)
BEGIN
    EXEC(N'UPDATE [Ca] SET [LaCaHanhChinh] = CAST(0 AS bit)
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226105516_CaHanhChinhCoDinh'
)
BEGIN
    EXEC(N'ALTER TABLE [Ca] ADD CONSTRAINT [CK_Ca_HanhChinhKhongNghi] CHECK (NOT ([LaCaNghi] = 1 AND [LaCaHanhChinh] = 1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226105516_CaHanhChinhCoDinh'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226105516_CaHanhChinhCoDinh', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    DROP INDEX [IX_DinhBien_BoPhanId_CaId_LoaiNgay] ON [DinhBien];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    ALTER TABLE [DinhBien] ADD [MuaKinhDoanhId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE TABLE [DinhMucNangSuat] (
        [Id] int NOT NULL IDENTITY,
        [BoPhanId] int NOT NULL,
        [ChiSoDan] int NOT NULL,
        [NangSuatMoiNguoiCa] decimal(9,2) NOT NULL,
        [HieuLucTu] date NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DinhMucNangSuat] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DinhMucNangSuat_NangSuat] CHECK ([NangSuatMoiNguoiCa] > 0),
        CONSTRAINT [FK_DinhMucNangSuat_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE TABLE [KeHoachCongSuat] (
        [Id] int NOT NULL IDENTITY,
        [Ngay] date NOT NULL,
        [SoPhongBan] int NOT NULL,
        [SoPhongTra] int NULL,
        [SoKhach] int NULL,
        [SoSuatAn] int NULL,
        [LaThucTe] bit NOT NULL,
        [Nguon] int NOT NULL DEFAULT 1,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_KeHoachCongSuat] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_KeHoachCongSuat_SoKhongAm] CHECK ([SoPhongBan] >= 0 AND ([SoPhongTra] IS NULL OR [SoPhongTra] >= 0) AND ([SoKhach] IS NULL OR [SoKhach] >= 0) AND ([SoSuatAn] IS NULL OR [SoSuatAn] >= 0))
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE TABLE [MuaKinhDoanh] (
        [Id] int NOT NULL IDENTITY,
        [Ma] nvarchar(20) NOT NULL,
        [Ten] nvarchar(100) NOT NULL,
        [TuNgay] date NOT NULL,
        [DenNgay] date NOT NULL,
        [UuTien] int NOT NULL,
        [LapHangNam] bit NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [MauHienThi] nvarchar(7) NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MuaKinhDoanh] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_MuaKinhDoanh_Khoang] CHECK ([LapHangNam] = 1 OR [TuNgay] <= [DenNgay])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE TABLE [DinhMucNangSuatCa] (
        [Id] int NOT NULL IDENTITY,
        [DinhMucNangSuatId] int NOT NULL,
        [CaId] int NOT NULL,
        [TyLePhanBo] decimal(5,2) NOT NULL,
        [SanToiThieu] int NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DinhMucNangSuatCa] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DinhMucNangSuatCa_GiaTri] CHECK ([TyLePhanBo] >= 0 AND [TyLePhanBo] <= 100 AND [SanToiThieu] >= 0),
        CONSTRAINT [FK_DinhMucNangSuatCa_Ca_CaId] FOREIGN KEY ([CaId]) REFERENCES [Ca] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DinhMucNangSuatCa_DinhMucNangSuat_DinhMucNangSuatId] FOREIGN KEY ([DinhMucNangSuatId]) REFERENCES [DinhMucNangSuat] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE TABLE [LichSuApDungDinhBien] (
        [Id] int NOT NULL IDENTITY,
        [BoPhanId] int NOT NULL,
        [MuaKinhDoanhId] int NULL,
        [NguoiApDungId] nvarchar(450) NOT NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [NoiDungJson] nvarchar(max) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NguoiTao] nvarchar(256) NULL,
        [NgayCapNhat] datetime2 NULL,
        [NguoiCapNhat] nvarchar(256) NULL,
        [DaXoa] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_LichSuApDungDinhBien] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LichSuApDungDinhBien_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LichSuApDungDinhBien_MuaKinhDoanh_MuaKinhDoanhId] FOREIGN KEY ([MuaKinhDoanhId]) REFERENCES [MuaKinhDoanh] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] ON;
    EXEC(N'INSERT INTO [ThamSoHeThong] ([Id], [DaXoa], [GiaTri], [Ma], [MoTa], [NgayCapNhat], [NgayHieuLuc], [NgayTao], [NguoiCapNhat], [NguoiTao])
    VALUES (52, CAST(0 AS bit), N''80'', N''DINH_BIEN_PHAN_VI'', N''Phân vị dùng khi đề xuất định biên mùa (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (53, CAST(0 AS bit), N''10'', N''DINH_BIEN_NGUONG_THIEU_NS'', N''Tỉ lệ thiếu khả năng nhân sự để cảnh báo (%)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (54, CAST(0 AS bit), N''8'', N''HIEU_CHINH_SO_TUAN'', N''Số tuần gần nhất dùng hiệu chỉnh định mức năng suất'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed''),
    (55, CAST(0 AS bit), N''5'', N''PHAN_CA_TU_DONG_GIOI_HAN_GIAY'', N''Giới hạn thời gian chạy phân ca tự động (giây)'', NULL, ''2026-01-01'', ''2026-12-17T00:00:00.0000000Z'', NULL, N''seed'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DaXoa', N'GiaTri', N'Ma', N'MoTa', N'NgayCapNhat', N'NgayHieuLuc', N'NgayTao', N'NguoiCapNhat', N'NguoiTao') AND [object_id] = OBJECT_ID(N'[ThamSoHeThong]'))
        SET IDENTITY_INSERT [ThamSoHeThong] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DinhBien_BoPhanId_CaId_LoaiNgay_MuaKinhDoanhId] ON [DinhBien] ([BoPhanId], [CaId], [LoaiNgay], [MuaKinhDoanhId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE INDEX [IX_DinhBien_MuaKinhDoanhId] ON [DinhBien] ([MuaKinhDoanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DinhMucNangSuat_BoPhanId_HieuLucTu] ON [DinhMucNangSuat] ([BoPhanId], [HieuLucTu]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE INDEX [IX_DinhMucNangSuatCa_CaId] ON [DinhMucNangSuatCa] ([CaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_DinhMucNangSuatCa_DinhMucNangSuatId_CaId] ON [DinhMucNangSuatCa] ([DinhMucNangSuatId], [CaId]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_KeHoachCongSuat_Ngay_LaThucTe] ON [KeHoachCongSuat] ([Ngay], [LaThucTe]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE INDEX [IX_LichSuApDungDinhBien_BoPhanId_ThoiDiem] ON [LichSuApDungDinhBien] ([BoPhanId], [ThoiDiem]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    CREATE INDEX [IX_LichSuApDungDinhBien_MuaKinhDoanhId] ON [LichSuApDungDinhBien] ([MuaKinhDoanhId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_MuaKinhDoanh_Ma] ON [MuaKinhDoanh] ([Ma]) WHERE [DaXoa] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    ALTER TABLE [DinhBien] ADD CONSTRAINT [FK_DinhBien_MuaKinhDoanh_MuaKinhDoanhId] FOREIGN KEY ([MuaKinhDoanhId]) REFERENCES [MuaKinhDoanh] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226113826_DinhBienTheoMua'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226113826_DinhBienTheoMua', N'10.0.16');
END;

COMMIT;
GO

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

