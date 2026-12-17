using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Đơn nghỉ (PRD §6.1). Nghỉ bù tính theo giờ (<see cref="SoGio"/>), các loại khác theo ngày.</summary>
public class DonNghiPhep : DonTu
{
    public LoaiNghi LoaiNghi { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    public decimal SoNgay { get; set; }
    public decimal? SoGio { get; set; }
}
