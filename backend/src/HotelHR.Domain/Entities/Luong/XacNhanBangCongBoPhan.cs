using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>TBP xác nhận bảng công bộ phận trong kỳ (PRD §5.6 bước 2).</summary>
public class XacNhanBangCongBoPhan : BaseEntity
{
    public int KyLuongId { get; set; }
    public KyLuong KyLuong { get; set; } = null!;

    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;

    /// <summary>Tài khoản xác nhận (FK tới AspNetUsers).</summary>
    public int NguoiXacNhanId { get; set; }
    /// <summary>Thời điểm xác nhận (UTC).</summary>
    public DateTime ThoiDiem { get; set; }

    public string? GhiChu { get; set; }
}
