using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Chức danh gắn với bộ phận (PRD §3.2).</summary>
public class ChucDanh : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }

    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;

    /// <summary>Quyết định thời hạn thử việc tối đa (PRD §4.1).</summary>
    public TrinhDoYeuCau TrinhDoYeuCau { get; set; } = TrinhDoYeuCau.PhoThong;
    public bool DangHoatDong { get; set; } = true;
    /// <summary>Số ngày phép năm cơ bản (12–16, BLLĐ Đ.113) – module-4/03 §3.8.</summary>
    public byte SoNgayPhepNamCoBan { get; set; } = 12;
}
