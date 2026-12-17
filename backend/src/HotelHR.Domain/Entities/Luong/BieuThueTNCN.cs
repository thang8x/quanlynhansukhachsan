using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Biểu thuế TNCN lũy tiến theo ngày hiệu lực (PRD §1.4). Thuế suất dạng phần trăm (5.00 = 5%).</summary>
public class BieuThueTNCN : BaseEntity
{
    public DateOnly NgayHieuLuc { get; set; }
    public int Bac { get; set; }
    public decimal ThuNhapTu { get; set; }
    /// <summary>Null = bậc cao nhất (không giới hạn trên).</summary>
    public decimal? ThuNhapDen { get; set; }
    public decimal ThueSuat { get; set; }
}
