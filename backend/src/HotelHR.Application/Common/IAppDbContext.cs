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
    DbSet<ChungChi> ChungChi { get; }
    DbSet<LichSuCongTac> LichSuCongTac { get; }
    DbSet<QuyetDinhNhanSu> QuyetDinhNhanSu { get; }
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
    /// <summary>View <c>vw_TienDoTuyenDung</c> (chỉ đọc).</summary>
    DbSet<TienDoTuyenDungView> TienDoTuyenDung { get; }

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

    /// <summary>Lỗi lưu do vi phạm unique index / khóa chính (SQL Server 2601/2627, SQLite UNIQUE).</summary>
    bool LaLoiTrungKhoa(DbUpdateException ex);
}
