using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Bảng lương của kỳ (một bảng/kỳ). Nháp tính lại tùy ý; đã khóa thì bất biến (PRD §7.1).</summary>
public class BangLuong : BaseEntity
{
    public int KyLuongId { get; set; }
    public KyLuong KyLuong { get; set; } = null!;

    public TrangThaiBangLuong TrangThai { get; set; } = TrangThaiBangLuong.Nhap;
    /// <summary>Các thời điểm (UTC).</summary>
    public DateTime? ThoiDiemTinh { get; set; }
    /// <summary>Tài khoản GM duyệt (FK tới AspNetUsers).</summary>
    public int? NguoiDuyetId { get; set; }
    public DateTime? ThoiDiemDuyet { get; set; }
    public DateTime? ThoiDiemKhoa { get; set; }
    public decimal TongThucLinh { get; set; }

    public ICollection<BangLuongChiTiet> ChiTiet { get; set; } = [];
}
