using System.Linq.Expressions;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<NguoiDung, VaiTro, int>(options), IAppDbContext
{
    public DbSet<ThamSoHeThong> ThamSoHeThong => Set<ThamSoHeThong>();
    public DbSet<AuditLog> AuditLog => Set<AuditLog>();
    public DbSet<RefreshToken> RefreshToken => Set<RefreshToken>();

    // Tổ chức & nhân sự (PRD §3)
    public DbSet<BoPhan> BoPhan => Set<BoPhan>();
    public DbSet<ChucDanh> ChucDanh => Set<ChucDanh>();
    public DbSet<CapBac> CapBac => Set<CapBac>();
    public DbSet<NhanVien> NhanVien => Set<NhanVien>();
    public DbSet<NguoiPhuThuoc> NguoiPhuThuoc => Set<NguoiPhuThuoc>();
    public DbSet<ChungChi> ChungChi => Set<ChungChi>();
    public DbSet<TaiLieu> TaiLieu => Set<TaiLieu>();
    public DbSet<LichSuCongTac> LichSuCongTac => Set<LichSuCongTac>();

    // Hợp đồng (PRD §4)
    public DbSet<LoaiPhuCap> LoaiPhuCap => Set<LoaiPhuCap>();
    public DbSet<HopDong> HopDong => Set<HopDong>();
    public DbSet<PhuLucHopDong> PhuLucHopDong => Set<PhuLucHopDong>();
    public DbSet<HopDongPhuCap> HopDongPhuCap => Set<HopDongPhuCap>();
    public DbSet<PhuLucPhuCapDeXuat> PhuLucPhuCapDeXuat => Set<PhuLucPhuCapDeXuat>();
    public DbSet<LichSuXuLyHopDong> LichSuXuLyHopDong => Set<LichSuXuLyHopDong>();
    public DbSet<ThongTinDonVi> ThongTinDonVi => Set<ThongTinDonVi>();
    public DbSet<LuongToiThieuVung> LuongToiThieuVung => Set<LuongToiThieuVung>();
    public DbSet<NguoiKyDaiDien> NguoiKyDaiDien => Set<NguoiKyDaiDien>();
    public DbSet<MauVanBan> MauVanBan => Set<MauVanBan>();
    public DbSet<MauVanBanPhienBan> MauVanBanPhienBan => Set<MauVanBanPhienBan>();
    public DbSet<LichSuInVanBan> LichSuInVanBan => Set<LichSuInVanBan>();

    // Ca, lịch & chấm công (PRD §5)
    public DbSet<Ca> Ca => Set<Ca>();
    public DbSet<CaDoanGio> CaDoanGio => Set<CaDoanGio>();
    public DbSet<MauXoayVong> MauXoayVong => Set<MauXoayVong>();
    public DbSet<MauXoayVongChiTiet> MauXoayVongChiTiet => Set<MauXoayVongChiTiet>();
    public DbSet<Kip> Kip => Set<Kip>();
    public DbSet<NgayLe> NgayLe => Set<NgayLe>();
    public DbSet<NgayNghiTuanKhaiBao> NgayNghiTuanKhaiBao => Set<NgayNghiTuanKhaiBao>();
    public DbSet<DinhBien> DinhBien => Set<DinhBien>();
    public DbSet<MuaKinhDoanh> MuaKinhDoanh => Set<MuaKinhDoanh>();
    public DbSet<KeHoachCongSuat> KeHoachCongSuat => Set<KeHoachCongSuat>();
    public DbSet<DinhMucNangSuat> DinhMucNangSuat => Set<DinhMucNangSuat>();
    public DbSet<DinhMucNangSuatCa> DinhMucNangSuatCa => Set<DinhMucNangSuatCa>();
    public DbSet<LichSuApDungDinhBien> LichSuApDungDinhBien => Set<LichSuApDungDinhBien>();
    public DbSet<LichLamViec> LichLamViec => Set<LichLamViec>();
    public DbSet<LichSuImportChamCong> LichSuImportChamCong => Set<LichSuImportChamCong>();
    public DbSet<LogChamCong> LogChamCong => Set<LogChamCong>();
    public DbSet<NgayCong> NgayCong => Set<NgayCong>();

    // Đơn từ, nghỉ & OT (PRD §6) – DonTu TPH
    public DbSet<LoaiNghiPhep> LoaiNghiPhep => Set<LoaiNghiPhep>();
    public DbSet<DonTu> DonTu => Set<DonTu>();
    public DbSet<DonNghiPhep> DonNghiPhep => Set<DonNghiPhep>();
    public DbSet<DonNghiPhepNgay> DonNghiPhepNgay => Set<DonNghiPhepNgay>();
    public DbSet<PhieuOTPhanDoan> PhieuOTPhanDoan => Set<PhieuOTPhanDoan>();
    public DbSet<PhieuOT> PhieuOT => Set<PhieuOT>();
    public DbSet<DonDoiCa> DonDoiCa => Set<DonDoiCa>();
    public DbSet<DonGiaiTrinhChamCong> DonGiaiTrinhChamCong => Set<DonGiaiTrinhChamCong>();
    public DbSet<LichSuDuyet> LichSuDuyet => Set<LichSuDuyet>();
    public DbSet<SoDuNghi> SoDuNghi => Set<SoDuNghi>();
    public DbSet<KyPhepNam> KyPhepNam => Set<KyPhepNam>();
    public DbSet<KyPhepNamNhanVien> KyPhepNamNhanVien => Set<KyPhepNamNhanVien>();

    // Lương (PRD §7)
    public DbSet<KyLuong> KyLuong => Set<KyLuong>();
    public DbSet<XacNhanBangCongBoPhan> XacNhanBangCongBoPhan => Set<XacNhanBangCongBoPhan>();
    public DbSet<BangCong> BangCong => Set<BangCong>();
    public DbSet<KhoanLuong> KhoanLuong => Set<KhoanLuong>();
    public DbSet<BienDongLuong> BienDongLuong => Set<BienDongLuong>();
    public DbSet<BangLuong> BangLuong => Set<BangLuong>();
    public DbSet<BangLuongChiTiet> BangLuongChiTiet => Set<BangLuongChiTiet>();
    public DbSet<KhoanLuongDong> KhoanLuongDong => Set<KhoanLuongDong>();
    public DbSet<LichSuBangLuong> LichSuBangLuong => Set<LichSuBangLuong>();
    public DbSet<BieuThueTNCN> BieuThueTNCN => Set<BieuThueTNCN>();
    public DbSet<HeSoHieuQuaThang> HeSoHieuQuaThang => Set<HeSoHieuQuaThang>();

    // Danh mục dùng chung, phân quyền & tài khoản (PRD §2.4, §3.5)
    public DbSet<LoaiDanhMuc> LoaiDanhMuc => Set<LoaiDanhMuc>();
    public DbSet<DanhMuc> DanhMuc => Set<DanhMuc>();
    public DbSet<TinhThanh> TinhThanh => Set<TinhThanh>();
    public DbSet<Quyen> Quyen => Set<Quyen>();
    public DbSet<VaiTroQuyen> VaiTroQuyen => Set<VaiTroQuyen>();
    public DbSet<NhatKyDangNhap> NhatKyDangNhap => Set<NhatKyDangNhap>();

    // Quyết định nhân sự, bảo hiểm, thuế, hồ sơ kê khai (PRD §3.6, §7.5–§7.7)
    public DbSet<ChucVu> ChucVu => Set<ChucVu>();
    public DbSet<QuyetDinhNhanSu> QuyetDinhNhanSu => Set<QuyetDinhNhanSu>();
    public DbSet<QuyetDinhPhuCap> QuyetDinhPhuCap => Set<QuyetDinhPhuCap>();
    public DbSet<BoNhiemChucVu> BoNhiemChucVu => Set<BoNhiemChucVu>();
    public DbSet<HoSoKeKhai> HoSoKeKhai => Set<HoSoKeKhai>();
    public DbSet<BienDongBaoHiem> BienDongBaoHiem => Set<BienDongBaoHiem>();
    public DbSet<BangDongBaoHiem> BangDongBaoHiem => Set<BangDongBaoHiem>();
    public DbSet<BangDongBaoHiemChiTiet> BangDongBaoHiemChiTiet => Set<BangDongBaoHiemChiTiet>();
    public DbSet<HoSoHuongCheDo> HoSoHuongCheDo => Set<HoSoHuongCheDo>();
    public DbSet<HoSoThueNam> HoSoThueNam => Set<HoSoThueNam>();
    public DbSet<QuyetToanThueChiTiet> QuyetToanThueChiTiet => Set<QuyetToanThueChiTiet>();
    public DbSet<ChungTuKhauTruThue> ChungTuKhauTruThue => Set<ChungTuKhauTruThue>();

    // Tuyển dụng (PRD §3.7, module-2/03 §3.3)
    public DbSet<PhieuNhuCauTuyenDung> PhieuNhuCauTuyenDung => Set<PhieuNhuCauTuyenDung>();
    public DbSet<HoSoTuyenDung> HoSoTuyenDung => Set<HoSoTuyenDung>();
    public DbSet<HoSoTuyenDungChungChi> HoSoTuyenDungChungChi => Set<HoSoTuyenDungChungChi>();
    public DbSet<HoSoTuyenDungTep> HoSoTuyenDungTep => Set<HoSoTuyenDungTep>();
    public DbSet<PhongVanUngVien> PhongVanUngVien => Set<PhongVanUngVien>();
    public DbSet<PhongVanDanhGia> PhongVanDanhGia => Set<PhongVanDanhGia>();
    public DbSet<DeNghiTuyenDung> DeNghiTuyenDung => Set<DeNghiTuyenDung>();
    public DbSet<LichSuXuLyTuyenDung> LichSuXuLyTuyenDung => Set<LichSuXuLyTuyenDung>();
    public DbSet<KpiNhanSuView> KpiNhanSu => Set<KpiNhanSuView>();
    public DbSet<TienDoTuyenDungView> TienDoTuyenDung => Set<TienDoTuyenDungView>();
    public DbSet<LuongApDungView> LuongApDung => Set<LuongApDungView>();

    public void DatRowVersionGoc(BaseEntity entity, byte[] rowVersion)
    {
        var entry = Entry(entity);
        if (entry.Metadata.FindProperty(nameof(BaseEntity.RowVersion)) is null) return; // SQLite: cột bị Ignore
        entry.Property(nameof(BaseEntity.RowVersion)).OriginalValue = rowVersion;
    }

    public Task<T> TrongTransactionAsync<T>(Func<CancellationToken, Task<T>> thaoTac, CancellationToken ct = default) =>
        Database.CreateExecutionStrategy().ExecuteAsync(async c =>
        {
            ChangeTracker.Clear(); // lần chạy lại sau lỗi tạm thời bắt đầu từ trạng thái sạch
            await using var tx = await Database.BeginTransactionAsync(c);
            var ketQua = await thaoTac(c);
            await tx.CommitAsync(c);
            return ketQua;
        }, ct);

    public async Task KhoaUngDungAsync(string taiNguyen, CancellationToken ct = default)
    {
        if (!Database.IsSqlServer()) return;
        if (Database.CurrentTransaction is null)
            throw new InvalidOperationException("KhoaUngDungAsync phải chạy trong transaction (TrongTransactionAsync).");
        await Database.ExecuteSqlInterpolatedAsync(
            $"EXEC sp_getapplock @Resource = {taiNguyen}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000", ct);
    }

    public async Task<bool> ThuKhoaUngDungAsync(string taiNguyen, int choToiDaMs, CancellationToken ct = default)
    {
        if (!Database.IsSqlServer()) return true;
        if (Database.CurrentTransaction is null)
            throw new InvalidOperationException("ThuKhoaUngDungAsync phải chạy trong transaction (TrongTransactionAsync).");
        var ketQua = await Database.SqlQuery<int>($"""
            DECLARE @r int;
            EXEC @r = sp_getapplock @Resource = {taiNguyen}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = {choToiDaMs};
            SELECT @r AS [Value]
            """).ToListAsync(ct);
        return ketQua.Count > 0 && ketQua[0] >= 0;
    }

    public bool LaLoiTrungKhoa(DbUpdateException ex) => ex.InnerException switch
    {
        Microsoft.Data.SqlClient.SqlException sql => sql.Number is 2601 or 2627,
        // SQLite (test): SqliteException mã 19 – không tham chiếu gói Sqlite ở đây, nhận diện qua thông điệp.
        { } inner => inner.Message.Contains("UNIQUE constraint failed", StringComparison.Ordinal),
        _ => false,
    };

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        // Tiền tệ & số lượng: decimal(18,2) toàn hệ thống (PRD §8).
        builder.Properties<decimal>().HavePrecision(18, 2);

        // SQLite (test) lưu decimal dạng TEXT ⇒ CHECK / so sánh thành so sánh chuỗi ("9500000" > "10000000").
        // Lưu REAL để ràng buộc số học (vd. CK lương, điểm 1–5) chạy giống SQL Server. Không ảnh hưởng SQL Server.
        if (!Database.IsSqlServer())
            builder.Properties<decimal>().HaveConversion<double>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        var laSqlServer = Database.IsSqlServer();
        foreach (var entityType in builder.Model.GetEntityTypes().Where(t => t.BaseType is null))
        {
            var clr = entityType.ClrType;

            if (typeof(BaseEntity).IsAssignableFrom(clr))
            {
                var e = builder.Entity(clr);
                e.Property(nameof(BaseEntity.NguoiTao)).HasMaxLength(256);
                e.Property(nameof(BaseEntity.NguoiCapNhat)).HasMaxLength(256);

                // rowversion chỉ được SQL Server tự sinh; provider khác (SQLite trong test) bỏ qua concurrency token.
                if (laSqlServer)
                    e.Property(nameof(BaseEntity.RowVersion)).IsRowVersion();
                else
                    e.Ignore(nameof(BaseEntity.RowVersion));
            }

            if (typeof(ISoftDelete).IsAssignableFrom(clr))
            {
                // Global filter: e => !e.DaXoa
                var p = Expression.Parameter(clr, "e");
                var body = Expression.Not(Expression.Property(p, nameof(ISoftDelete.DaXoa)));
                builder.Entity(clr).HasQueryFilter(Expression.Lambda(body, p));
            }
        }
    }
}
