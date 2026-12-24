using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Khai báo ngày nghỉ tuần / ngày làm việc cho NV nhóm Xoay ca khi chưa có lịch phân ca (module-4/03 §3.3).
/// Ghi đè quy ước mặc định (CN nghỉ) trong lịch quy ước.
/// </summary>
public class NgayNghiTuanKhaiBao : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;
    public DateOnly Ngay { get; set; }
    /// <summary>true = nghỉ tuần; false = làm việc.</summary>
    public bool LaNgayNghi { get; set; }
    public string? GhiChu { get; set; }
}
