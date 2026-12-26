using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Log chấm công dạng chung (mã NV, thời điểm UTC, nguồn) – thêm nguồn máy chấm công không đổi engine (PRD §5.5).</summary>
public class LogChamCong : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    /// <summary>Thời điểm quét (UTC).</summary>
    public DateTime ThoiDiem { get; set; }
    public NguonChamCong Nguon { get; set; }

    public int? LichSuImportId { get; set; }
    public LichSuImportChamCong? LichSuImport { get; set; }

    public string? MaThietBi { get; set; }
    /// <summary>Bắt buộc khi nhập tay (kiểm tra ở service).</summary>
    public string? LyDo { get; set; }

    /// <summary>Ngày nghiệp vụ của log import / nhập tay / giải trình (ghi đè import theo NV + ngày). Null với log máy.</summary>
    public DateOnly? NgayGhiNhan { get; set; }
}
