namespace HotelHR.Domain.Entities;

/// <summary>Giải trình quên chấm công (PRD §5.5): TBP duyệt ⇒ cập nhật giờ vào/ra của ngày công.</summary>
public class DonGiaiTrinhChamCong : DonTu
{
    public int NgayCongId { get; set; }
    public NgayCong NgayCong { get; set; } = null!;

    /// <summary>Giờ đề nghị (UTC).</summary>
    public DateTime? GioVaoDeNghi { get; set; }
    public DateTime? GioRaDeNghi { get; set; }
}
