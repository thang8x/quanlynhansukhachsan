using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Common;

/// <summary>
/// Truy cập dữ liệu cho service nghiệp vụ (tầng Application). Cài đặt: <c>AppDbContext</c> (Infrastructure).
/// Chỉ mở các bảng service cần – thêm DbSet khi lát cắt mới dùng tới.
/// </summary>
public interface IAppDbContext
{
    DbSet<ThamSoHeThong> ThamSoHeThong { get; }
    DbSet<BoPhan> BoPhan { get; }
    DbSet<ChucDanh> ChucDanh { get; }
    DbSet<CapBac> CapBac { get; }
    DbSet<ChucVu> ChucVu { get; }
    DbSet<NhanVien> NhanVien { get; }
    DbSet<TaiLieu> TaiLieu { get; }
    DbSet<NguoiPhuThuoc> NguoiPhuThuoc { get; }
    DbSet<HoSoThueNam> HoSoThueNam { get; }
    DbSet<ChungChi> ChungChi { get; }
    DbSet<LichSuCongTac> LichSuCongTac { get; }
    DbSet<QuyetDinhNhanSu> QuyetDinhNhanSu { get; }
    DbSet<QuyetDinhPhuCap> QuyetDinhPhuCap { get; }
    DbSet<BoNhiemChucVu> BoNhiemChucVu { get; }
    DbSet<AuditLog> AuditLog { get; }
    DbSet<LoaiDanhMuc> LoaiDanhMuc { get; }
    DbSet<DanhMuc> DanhMuc { get; }
    DbSet<TinhThanh> TinhThanh { get; }
    DbSet<PhieuNhuCauTuyenDung> PhieuNhuCauTuyenDung { get; }
    DbSet<HoSoTuyenDung> HoSoTuyenDung { get; }
    DbSet<HoSoTuyenDungChungChi> HoSoTuyenDungChungChi { get; }
    DbSet<HoSoTuyenDungTep> HoSoTuyenDungTep { get; }
    DbSet<PhongVanUngVien> PhongVanUngVien { get; }
    DbSet<PhongVanDanhGia> PhongVanDanhGia { get; }
    DbSet<DeNghiTuyenDung> DeNghiTuyenDung { get; }
    DbSet<LichSuXuLyTuyenDung> LichSuXuLyTuyenDung { get; }
    DbSet<LoaiPhuCap> LoaiPhuCap { get; }
    DbSet<HopDong> HopDong { get; }
    DbSet<HopDongPhuCap> HopDongPhuCap { get; }
    DbSet<PhuLucHopDong> PhuLucHopDong { get; }
    DbSet<PhuLucPhuCapDeXuat> PhuLucPhuCapDeXuat { get; }
    DbSet<LichSuXuLyHopDong> LichSuXuLyHopDong { get; }
    DbSet<BienDongBaoHiem> BienDongBaoHiem { get; }
    DbSet<ThongTinDonVi> ThongTinDonVi { get; }
    DbSet<LuongToiThieuVung> LuongToiThieuVung { get; }
    DbSet<NguoiKyDaiDien> NguoiKyDaiDien { get; }
    DbSet<MauVanBan> MauVanBan { get; }
    DbSet<MauVanBanPhienBan> MauVanBanPhienBan { get; }
    DbSet<LichSuInVanBan> LichSuInVanBan { get; }
    DbSet<NgayLe> NgayLe { get; }
    DbSet<KyLuong> KyLuong { get; }
    DbSet<KhoanLuong> KhoanLuong { get; }
    DbSet<BienDongLuong> BienDongLuong { get; }
    DbSet<BangLuong> BangLuong { get; }
    DbSet<BangLuongChiTiet> BangLuongChiTiet { get; }
    DbSet<KhoanLuongDong> KhoanLuongDong { get; }
    DbSet<LichSuBangLuong> LichSuBangLuong { get; }
    DbSet<BieuThueTNCN> BieuThueTNCN { get; }
    DbSet<HeSoHieuQuaThang> HeSoHieuQuaThang { get; }

    // Ca & chấm công (Module 5)
    DbSet<Ca> Ca { get; }
    DbSet<CaDoanGio> CaDoanGio { get; }
    DbSet<MauXoayVong> MauXoayVong { get; }
    DbSet<MauXoayVongChiTiet> MauXoayVongChiTiet { get; }
    DbSet<Kip> Kip { get; }
    DbSet<DinhBien> DinhBien { get; }
    DbSet<MuaKinhDoanh> MuaKinhDoanh { get; }
    DbSet<KeHoachCongSuat> KeHoachCongSuat { get; }
    DbSet<DinhMucNangSuat> DinhMucNangSuat { get; }
    DbSet<DinhMucNangSuatCa> DinhMucNangSuatCa { get; }
    DbSet<LichSuApDungDinhBien> LichSuApDungDinhBien { get; }
    DbSet<LichLamViec> LichLamViec { get; }
    DbSet<LogChamCong> LogChamCong { get; }
    DbSet<LichSuImportChamCong> LichSuImportChamCong { get; }
    DbSet<NgayCong> NgayCong { get; }
    DbSet<BangCong> BangCong { get; }
    DbSet<XacNhanBangCongBoPhan> XacNhanBangCongBoPhan { get; }
    DbSet<DonDoiCa> DonDoiCa { get; }
    DbSet<DonGiaiTrinhChamCong> DonGiaiTrinhChamCong { get; }
    DbSet<LoaiNghiPhep> LoaiNghiPhep { get; }
    DbSet<NgayNghiTuanKhaiBao> NgayNghiTuanKhaiBao { get; }
    DbSet<DonTu> DonTu { get; }
    DbSet<DonNghiPhep> DonNghiPhep { get; }
    DbSet<DonNghiPhepNgay> DonNghiPhepNgay { get; }
    DbSet<PhieuOT> PhieuOT { get; }
    DbSet<PhieuOTPhanDoan> PhieuOTPhanDoan { get; }
    DbSet<LichSuDuyet> LichSuDuyet { get; }
    DbSet<SoDuNghi> SoDuNghi { get; }
    DbSet<KyPhepNam> KyPhepNam { get; }
    DbSet<KyPhepNamNhanVien> KyPhepNamNhanVien { get; }
    /// <summary>View <c>vw_KpiNhanSu</c> (chỉ đọc).</summary>
    DbSet<KpiNhanSuView> KpiNhanSu { get; }
    /// <summary>View <c>vw_TienDoTuyenDung</c> (chỉ đọc).</summary>
    DbSet<TienDoTuyenDungView> TienDoTuyenDung { get; }
    /// <summary>View <c>vw_LuongApDung</c> (chỉ đọc) – đoạn lương áp dụng theo HĐ + phụ lục.</summary>
    DbSet<LuongApDungView> LuongApDung { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Chạy <paramref name="thaoTac"/> trong một transaction tường minh qua execution strategy của provider
    /// (SQL Server bật <c>EnableRetryOnFailure</c> không cho mở transaction trực tiếp). Lỗi ⇒ rollback toàn bộ.
    /// Thao tác phải tự đọc lại dữ liệu cần dùng vì có thể bị chạy lại khi lỗi tạm thời.
    /// </summary>
    Task<T> TrongTransactionAsync<T>(Func<CancellationToken, Task<T>> thaoTac, CancellationToken ct = default);

    /// <summary>
    /// Gán RowVersion client gửi lên làm giá trị gốc để EF kiểm tra đồng thời khi lưu
    /// (lệch ⇒ <see cref="DbUpdateConcurrencyException"/>). Provider không có rowversion (SQLite trong test) ⇒ bỏ qua.
    /// </summary>
    void DatRowVersionGoc(BaseEntity entity, byte[] rowVersion);

    /// <summary>
    /// Khóa độc quyền theo tên trong transaction hiện tại (SQL Server <c>sp_getapplock</c>, nhả khi commit / rollback) –
    /// tuần tự hóa ghi sổ số dư theo NV (module-4/02 §3.2). Provider khác (SQLite test) ⇒ không làm gì.
    /// </summary>
    Task KhoaUngDungAsync(string taiNguyen, CancellationToken ct = default);

    /// <summary>
    /// Như <see cref="KhoaUngDungAsync"/> nhưng chờ tối đa <paramref name="choToiDaMs"/> và trả <c>false</c> khi không lấy được
    /// (mã trả về &lt; 0 của <c>sp_getapplock</c>) – dùng cho W9001 <c>DANG_TINH_LUONG</c>. SQLite ⇒ luôn <c>true</c>.
    /// </summary>
    Task<bool> ThuKhoaUngDungAsync(string taiNguyen, int choToiDaMs, CancellationToken ct = default);

    /// <summary>Lỗi lưu do vi phạm unique index / khóa chính (SQL Server 2601/2627, SQLite UNIQUE).</summary>
    bool LaLoiTrungKhoa(DbUpdateException ex);
}
