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
    /// <summary>Số tiền hay tỷ lệ %; không đổi được khi loại đã dùng trong HĐ (Q9).</summary>
    public DonViTinhPhuCap DonViTinh { get; set; } = DonViTinhPhuCap.SoTien;
    /// <summary>Cơ sở tính khi <see cref="DonViTinh"/> = TyLe; null với số tiền.</summary>
    public CoSoTinhPhuCap? CoSoTinh { get; set; }
    /// <summary>Mức miễn thuế TNCN/tháng (vd. tiền ăn giữa ca); null = không có mức miễn.</summary>
    public decimal? MucMienThue { get; set; }
    public bool DangHoatDong { get; set; } = true;
}
