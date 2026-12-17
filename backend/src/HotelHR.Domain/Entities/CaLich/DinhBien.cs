using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Định biên: số người tối thiểu theo bộ phận × ca × loại ngày (PRD §5.3).</summary>
public class DinhBien : BaseEntity
{
    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;

    public int CaId { get; set; }
    public Ca Ca { get; set; } = null!;

    public LoaiNgay LoaiNgay { get; set; }
    public int SoNguoiToiThieu { get; set; }
}
