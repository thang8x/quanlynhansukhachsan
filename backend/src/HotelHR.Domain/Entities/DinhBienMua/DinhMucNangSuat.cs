using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Định mức năng suất bộ phận theo ngày hiệu lực (BR-MUA-04): chỉ số dẫn, đơn vị / người / ca, tỉ lệ & sàn từng ca.</summary>
public class DinhMucNangSuat : BaseEntity
{
    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;
    public ChiSoDan ChiSoDan { get; set; } = ChiSoDan.PhongBan;
    public decimal NangSuatMoiNguoiCa { get; set; }
    public DateOnly HieuLucTu { get; set; }
    public string? GhiChu { get; set; }

    public ICollection<DinhMucNangSuatCa> Ca { get; set; } = [];
}

/// <summary>Tỉ lệ phân bổ khối lượng ngày vào một ca (%) và sàn tối thiểu của ca.</summary>
public class DinhMucNangSuatCa : BaseEntity
{
    public int DinhMucNangSuatId { get; set; }
    public DinhMucNangSuat DinhMucNangSuat { get; set; } = null!;
    public int CaId { get; set; }
    public Ca Ca { get; set; } = null!;
    public decimal TyLePhanBo { get; set; }
    public int SanToiThieu { get; set; }
}
