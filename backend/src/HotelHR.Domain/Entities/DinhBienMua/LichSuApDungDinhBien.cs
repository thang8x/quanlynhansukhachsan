using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Nhật ký áp dụng định biên đề xuất (BR-DX-03): ai, khi nào, nội dung ô đã ghi (JSON).</summary>
public class LichSuApDungDinhBien : BaseEntity
{
    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;
    public int? MuaKinhDoanhId { get; set; }
    public MuaKinhDoanh? MuaKinhDoanh { get; set; }
    public required string NguoiApDungId { get; set; }
    public DateTime ThoiDiem { get; set; }
    public required string NoiDungJson { get; set; }
}
