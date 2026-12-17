using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Mức phụ cấp của HĐ theo ngày hiệu lực. Phụ cấp loại X tại ngày D = dòng mới nhất có NgayHieuLuc ≤ D.
/// Phụ lục thay đổi phụ cấp = thêm dòng mới gắn <see cref="PhuLucHopDongId"/>.
/// </summary>
public class HopDongPhuCap : BaseEntity
{
    public int HopDongId { get; set; }
    public HopDong HopDong { get; set; } = null!;

    public int? PhuLucHopDongId { get; set; }
    public PhuLucHopDong? PhuLucHopDong { get; set; }

    public int LoaiPhuCapId { get; set; }
    public LoaiPhuCap LoaiPhuCap { get; set; } = null!;

    public decimal SoTien { get; set; }
    public DateOnly NgayHieuLuc { get; set; }
}
