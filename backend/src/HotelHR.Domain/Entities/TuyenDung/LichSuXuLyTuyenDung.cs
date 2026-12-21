using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Nhật ký chuyển trạng thái phiếu / hồ sơ / đề nghị tuyển dụng (BR-20) – đúng một trong ba FK khác NULL.
/// <see cref="TrangThaiTruoc"/>/<see cref="TrangThaiSau"/> là giá trị int của enum trạng thái tương ứng.
/// </summary>
public class LichSuXuLyTuyenDung : BaseEntity
{
    public int? PhieuNhuCauTuyenDungId { get; set; }
    public PhieuNhuCauTuyenDung? PhieuNhuCauTuyenDung { get; set; }
    public int? HoSoTuyenDungId { get; set; }
    public HoSoTuyenDung? HoSoTuyenDung { get; set; }
    public int? DeNghiTuyenDungId { get; set; }
    public DeNghiTuyenDung? DeNghiTuyenDung { get; set; }

    public HanhDongTuyenDung HanhDong { get; set; }
    public int? TrangThaiTruoc { get; set; }
    public int TrangThaiSau { get; set; }
    /// <summary>Null = job hệ thống.</summary>
    public int? NguoiThucHienId { get; set; }
    public DateTime ThoiDiem { get; set; }
    public string? YKien { get; set; }
}
