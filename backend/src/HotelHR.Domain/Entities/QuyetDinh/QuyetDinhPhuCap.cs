using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Mức phụ cấp mới theo quyết định (module-3/03 §3.3a). Đúng một trong <see cref="SoTienMoi"/> / <see cref="TyLeMoi"/>
/// theo đơn vị tính của loại; 0 nghĩa là cắt phụ cấp (vd. miễn nhiệm).
/// </summary>
public class QuyetDinhPhuCap : BaseEntity
{
    public int QuyetDinhId { get; set; }
    public QuyetDinhNhanSu QuyetDinh { get; set; } = null!;

    public int LoaiPhuCapId { get; set; }
    public LoaiPhuCap LoaiPhuCap { get; set; } = null!;

    public decimal? SoTienMoi { get; set; }
    /// <summary>% trên cơ sở tính của loại (đợt 3D).</summary>
    public decimal? TyLeMoi { get; set; }
}
