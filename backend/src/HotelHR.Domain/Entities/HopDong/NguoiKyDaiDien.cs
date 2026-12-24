using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Người ký đại diện bên sử dụng lao động (FR-KY-01, D8). Đúng một người mặc định (unique lọc);
/// không phải đại diện theo pháp luật ⇒ bắt buộc giấy ủy quyền (CK).
/// </summary>
public class NguoiKyDaiDien : BaseEntity
{
    public required string HoTen { get; set; }
    public required string ChucVu { get; set; }
    public int? NhanVienId { get; set; }
    public NhanVien? NhanVien { get; set; }
    public bool LaDaiDienPhapLuat { get; set; }
    public string? SoGiayUyQuyen { get; set; }
    public DateOnly? NgayUyQuyen { get; set; }
    public DateOnly HieuLucTu { get; set; }
    public DateOnly? HieuLucDen { get; set; }
    public bool LaMacDinh { get; set; }
    public bool DangHoatDong { get; set; } = true;

    /// <summary>Còn hiệu lực tại ngày (BR-41) – không xét cờ hoạt động.</summary>
    public bool ConHieuLuc(DateOnly ngay) => HieuLucTu <= ngay && (HieuLucDen is null || HieuLucDen >= ngay);
}
