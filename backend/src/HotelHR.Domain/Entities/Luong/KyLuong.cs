using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Kỳ lương = tháng dương lịch, trùng kỳ chốt công (PRD §5.6, §7.1).</summary>
public class KyLuong : BaseEntity
{
    public int Nam { get; set; }
    public int Thang { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }

    public TrangThaiKyLuong TrangThai { get; set; } = TrangThaiKyLuong.Mo;
    /// <summary>Hạn TBP xác nhận bảng công (mặc định ngày 2 tháng sau – cấu hình).</summary>
    public DateOnly? HanXacNhanCong { get; set; }
    /// <summary>Thời điểm HR chốt công (UTC).</summary>
    public DateTime? ThoiDiemChotCong { get; set; }
    /// <summary>Quỹ service charge của tháng để phân bổ.</summary>
    public decimal QuyServiceCharge { get; set; }
}
