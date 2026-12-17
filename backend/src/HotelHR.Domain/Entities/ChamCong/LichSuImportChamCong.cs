using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Lịch sử mỗi lần import file chấm công (người import = NguoiTao, thời điểm = NgayTao) (PRD §5.5).</summary>
public class LichSuImportChamCong : BaseEntity
{
    public required string TenFile { get; set; }
    public int SoDongHopLe { get; set; }
    public int SoDongLoi { get; set; }
    /// <summary>JSON danh sách dòng lỗi: số dòng, mã lỗi, thông điệp.</summary>
    public string? ChiTietLoi { get; set; }
}
