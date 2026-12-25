using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Sổ cái số dư nghỉ dạng bút toán (PRD §6.6). Số dư = Σ <see cref="SoLuong"/> theo quỹ.
/// Phép năm: đơn vị ngày; nghỉ bù: đơn vị giờ.
/// </summary>
public class SoDuNghi : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public LoaiQuyNghi LoaiQuy { get; set; }
    public LoaiButToanNghi LoaiButToan { get; set; }
    /// <summary>Dương = cộng quỹ, âm = trừ quỹ.</summary>
    public decimal SoLuong { get; set; }

    /// <summary>Năm của quỹ phép (phép năm); null với nghỉ bù.</summary>
    public int? NamPhep { get; set; }
    public DateOnly NgayHieuLuc { get; set; }
    /// <summary>Hạn dùng: phép tồn đến 31/03 năm sau; nghỉ bù theo tham số (vd. 3 tháng).</summary>
    public DateOnly? NgayHetHan { get; set; }

    /// <summary>Đơn nguồn (đơn nghỉ hoặc phiếu OT quy đổi).</summary>
    public int? DonTuId { get; set; }
    public DonTu? DonTu { get; set; }

    /// <summary>Bút toán gốc được hoàn/đảo (vd. hoàn tạm giữ).</summary>
    public int? ButToanGocId { get; set; }
    public SoDuNghi? ButToanGoc { get; set; }

    /// <summary>Khóa chống trùng của bút toán sinh tự động (job, nhập đầu kỳ, chốt) – module-4/02 §3.1.</summary>
    public string? MaNguon { get; set; }
    public string? GhiChu { get; set; }
}
