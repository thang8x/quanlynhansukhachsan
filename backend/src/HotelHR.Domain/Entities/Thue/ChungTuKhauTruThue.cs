using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Chứng từ khấu trừ thuế TNCN (điện tử) cấp cho NV (PRD §7.6).</summary>
public class ChungTuKhauTruThue : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public int Nam { get; set; }
    public int TuThang { get; set; }
    public int DenThang { get; set; }
    public string? MauSo { get; set; }
    public string? KyHieu { get; set; }
    /// <summary>Cấp khi phát hành.</summary>
    public string? SoChungTu { get; set; }
    public DateOnly NgayLap { get; set; }
    public decimal TongTNCT { get; set; }
    public decimal SoThueDaKhauTru { get; set; }
    public TrangThaiChungTu TrangThai { get; set; } = TrangThaiChungTu.Nhap;
}
