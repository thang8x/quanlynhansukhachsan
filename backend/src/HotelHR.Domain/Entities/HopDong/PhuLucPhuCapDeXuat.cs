using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Phụ cấp đề xuất của phụ lục (module-3/03 §3.3) – chỉ chuyển thành <see cref="HopDongPhuCap"/> khi phụ lục hiệu lực,
/// để không lẫn vào lương áp dụng. Đúng một trong <see cref="SoTienMoi"/> / <see cref="TyLeMoi"/>; 0 = bỏ phụ cấp.
/// </summary>
public class PhuLucPhuCapDeXuat : BaseEntity
{
    public int PhuLucHopDongId { get; set; }
    public PhuLucHopDong PhuLucHopDong { get; set; } = null!;

    public int LoaiPhuCapId { get; set; }
    public LoaiPhuCap LoaiPhuCap { get; set; } = null!;

    public decimal? SoTienMoi { get; set; }
    public decimal? TyLeMoi { get; set; }
}
