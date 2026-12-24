using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Nhật ký xử lý hợp đồng / phụ lục (module-3/03 §3.5) – đúng một trong hai FK khác NULL.
/// Lần tạo ghi <see cref="HanhDongHopDong.CapNhat"/> với <see cref="TuTrangThai"/> = null (V-LAP-07).
/// </summary>
public class LichSuXuLyHopDong : BaseEntity
{
    public int? HopDongId { get; set; }
    public HopDong? HopDong { get; set; }
    public int? PhuLucHopDongId { get; set; }
    public PhuLucHopDong? PhuLucHopDong { get; set; }

    public HanhDongHopDong HanhDong { get; set; }
    public TrangThaiHopDong? TuTrangThai { get; set; }
    public TrangThaiHopDong DenTrangThai { get; set; }
    /// <summary>Null = job hệ thống.</summary>
    public int? NguoiThucHienId { get; set; }
    public DateTime ThoiDiem { get; set; }
    public string? YKien { get; set; }
}
