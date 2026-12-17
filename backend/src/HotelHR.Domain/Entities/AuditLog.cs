using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;


/// <summary>Nhật ký thay đổi dữ liệu (ai, khi nào, giá trị cũ/mới) – PRD §10.</summary>
public class AuditLog
{
    public long Id { get; set; }
    public DateTime ThoiDiem { get; set; }
    public string? NguoiThucHien { get; set; }
    public required string TenBang { get; set; }
    public required string KhoaChinh { get; set; }
    public HanhDongAudit HanhDong { get; set; }
    public string? GiaTriCu { get; set; }
    public string? GiaTriMoi { get; set; }
}
