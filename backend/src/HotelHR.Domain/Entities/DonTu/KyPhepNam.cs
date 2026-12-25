using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Kỳ phép năm (module-4/03 §3.9, v0.13): trạng thái chốt năm / chốt tồn và kỳ lương nhận khoản quy đổi.
/// Chỉ là trạng thái + ảnh chụp; số dư luôn tính từ sổ cái <see cref="SoDuNghi"/>.
/// </summary>
public class KyPhepNam : BaseEntity
{
    public int Nam { get; set; }
    public TrangThaiKyPhep TrangThai { get; set; } = TrangThaiKyPhep.Mo;
    /// <summary>Hạn dùng phép tồn của năm này (thuộc năm sau).</summary>
    public DateOnly HanTon { get; set; }
    public DateTime? ThoiDiemChotNam { get; set; }
    public int? NguoiChotNamId { get; set; }
    public DateTime? ThoiDiemChotTon { get; set; }
    public int? NguoiChotTonId { get; set; }
    public int? KyLuongQuyDoiId { get; set; }
    public KyLuong? KyLuongQuyDoi { get; set; }
    /// <summary>Lý do mở lại gần nhất.</summary>
    public string? GhiChu { get; set; }
    public ICollection<KyPhepNamNhanVien> NhanVien { get; set; } = [];
}

/// <summary>Ảnh chụp số liệu phép / nghỉ bù của một NV trong kỳ phép năm (module-4/03 §3.10).</summary>
public class KyPhepNamNhanVien : BaseEntity
{
    public int KyPhepNamId { get; set; }
    public KyPhepNam KyPhepNam { get; set; } = null!;
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;
    public decimal DinhMuc { get; set; }
    public decimal DaCap { get; set; }
    public decimal DaDung { get; set; }
    public decimal TonChuyen { get; set; }
    public decimal? TonDaDung { get; set; }
    public decimal? TonQuyDoiTien { get; set; }
    public decimal GioBuQuyDoi { get; set; }
    public decimal GioBuDaDung { get; set; }
    public decimal GioBuChuyenTien { get; set; }
}
