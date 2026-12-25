using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Đơn nghỉ (PRD §6.1, module-4/03 §3.4). Nghỉ bù tính theo giờ (<see cref="SoGio"/>), các loại khác theo ngày.
/// <see cref="LoaiNghi"/> = nhóm của <see cref="LoaiNghiPhep"/> (phi chuẩn hóa để lọc).
/// </summary>
public class DonNghiPhep : DonTu
{
    /// <summary>Bắt buộc với đơn tạo từ 4C (cột nullable do TPH).</summary>
    public int? LoaiNghiPhepId { get; set; }
    public LoaiNghiPhep? LoaiNghiPhep { get; set; }
    public LoaiNghi LoaiNghi { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    public BuoiNghi BuoiBatDau { get; set; } = BuoiNghi.CaNgay;
    public BuoiNghi BuoiKetThuc { get; set; } = BuoiNghi.CaNgay;
    public decimal SoNgay { get; set; }
    public decimal? SoGio { get; set; }

    /// <summary>Từng ngày được tính (bỏ ngày lễ / nghỉ tuần trừ loại đếm ngày lịch).</summary>
    public ICollection<DonNghiPhepNgay> Ngay { get; set; } = [];
}
