using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Mức phụ cấp mới theo quyết định; SoTienMoi = 0 nghĩa là cắt phụ cấp (vd. miễn nhiệm).</summary>
public class QuyetDinhPhuCap : BaseEntity
{
    public int QuyetDinhId { get; set; }
    public QuyetDinhNhanSu QuyetDinh { get; set; } = null!;

    public int LoaiPhuCapId { get; set; }
    public LoaiPhuCap LoaiPhuCap { get; set; } = null!;

    public decimal SoTienMoi { get; set; }
}
