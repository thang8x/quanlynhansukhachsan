using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Cấp bậc: khung lương tham chiếu và hệ số điểm service charge (PRD §3.2).</summary>
public class CapBac : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    /// <summary>Level 1..N.</summary>
    public int Bac { get; set; }
    public decimal LuongToiThieu { get; set; }
    public decimal LuongToiDa { get; set; }
    public decimal HeSoDiemSVC { get; set; }
}
