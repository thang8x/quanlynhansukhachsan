using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Danh mục phụ cấp: ăn ca, xăng xe, điện thoại, trách nhiệm… (PRD §4.2).</summary>
public class LoaiPhuCap : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    public bool ChiuThue { get; set; }
    public bool TinhBaoHiem { get; set; }
    public CachTinhPhuCap CachTinh { get; set; } = CachTinhPhuCap.TheoThang;
    /// <summary>Mức miễn thuế TNCN/tháng (vd. tiền ăn giữa ca); null = không có mức miễn.</summary>
    public decimal? MucMienThue { get; set; }
    public bool DangHoatDong { get; set; } = true;
}
