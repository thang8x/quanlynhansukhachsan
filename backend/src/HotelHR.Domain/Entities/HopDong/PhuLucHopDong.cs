using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Phụ lục HĐ: thay đổi lương/chức danh trong thời hạn HĐ, có ngày hiệu lực riêng (PRD §4.3). Null = không đổi.</summary>
public class PhuLucHopDong : BaseEntity
{
    public int HopDongId { get; set; }
    public HopDong HopDong { get; set; } = null!;

    public required string SoPhuLuc { get; set; }
    public DateOnly NgayKy { get; set; }
    public DateOnly NgayHieuLuc { get; set; }

    public decimal? LuongCoBanMoi { get; set; }
    public decimal? LuongDongBaoHiemMoi { get; set; }
    public int? ChucDanhMoiId { get; set; }
    public ChucDanh? ChucDanhMoi { get; set; }

    /// <summary>Quyết định nhân sự sinh ra phụ lục này (PRD §4.3, §3.6).</summary>
    public int? QuyetDinhId { get; set; }
    public QuyetDinhNhanSu? QuyetDinh { get; set; }

    public string? NoiDung { get; set; }
}
