using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Hồ sơ đề nghị hưởng chế độ ốm đau/thai sản/dưỡng sức (danh sách 01B-HSB) và theo dõi chi trả (PRD §7.5).</summary>
public class HoSoHuongCheDo : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public LoaiCheDoBH LoaiCheDo { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    public decimal SoNgay { get; set; }

    /// <summary>Đơn nghỉ đã duyệt tương ứng.</summary>
    public int? DonTuId { get; set; }
    public DonTu? DonTu { get; set; }
    public string? SoSeriChungNhan { get; set; }

    public int? HoSoKeKhaiId { get; set; }
    public HoSoKeKhai? HoSoKeKhai { get; set; }

    public decimal? SoTienDeNghi { get; set; }
    public decimal? SoTienDuocDuyet { get; set; }
    public DateOnly? NgayNhanTien { get; set; }
    public bool DaChiTraNLD { get; set; }
    public string? GhiChu { get; set; }
}
