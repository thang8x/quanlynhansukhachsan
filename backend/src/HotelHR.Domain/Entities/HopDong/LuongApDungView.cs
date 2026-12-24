using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Một đoạn mức lương không đổi – view <c>vw_LuongApDung</c> (module-3/03 §5, v0.9). Đoạn bắt đầu tại ngày hiệu lực
/// HĐ (<see cref="PhuLucHopDongId"/> null) hoặc phụ lục hiệu lực; kết thúc trước <see cref="TuNgayKeTiep"/> (exclusive)
/// và không quá <see cref="NgayKetThucHopDong"/>. Service tính <c>DenNgay</c>.
/// </summary>
public class LuongApDungView
{
    public int NhanVienId { get; set; }
    public int HopDongId { get; set; }
    public int? PhuLucHopDongId { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly? TuNgayKeTiep { get; set; }
    /// <summary>Ngày chấm dứt, nếu không thì ngày hết hạn HĐ; null = HĐ không thời hạn còn hiệu lực.</summary>
    public DateOnly? NgayKetThucHopDong { get; set; }
    public decimal LuongCoBan { get; set; }
    public decimal LuongHieuQua { get; set; }
    public decimal LuongDongBaoHiem { get; set; }
    public int ChucDanhId { get; set; }
    public HinhThucTraLuong HinhThucTraLuong { get; set; }
}
