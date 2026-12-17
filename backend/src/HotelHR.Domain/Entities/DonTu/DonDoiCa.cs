namespace HotelHR.Domain.Entities;

/// <summary>Đơn đổi/nhả ca (PRD §5.4): A đề nghị → B đồng ý → TBP duyệt.</summary>
public class DonDoiCa : DonTu
{
    /// <summary>Ca của người gửi.</summary>
    public int LichLamViecId { get; set; }
    public LichLamViec LichLamViec { get; set; } = null!;

    /// <summary>Người nhận ca / đổi ca.</summary>
    public int? NhanVienNhanId { get; set; }
    public NhanVien? NhanVienNhan { get; set; }

    /// <summary>Ca của người nhận để đổi lại; null = nhả ca.</summary>
    public int? LichLamViecDoiId { get; set; }
    public LichLamViec? LichLamViecDoi { get; set; }

    /// <summary>Thời điểm người nhận đồng ý (UTC).</summary>
    public DateTime? ThoiDiemNguoiNhanDongY { get; set; }
}
