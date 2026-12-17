using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Phiếu OT (PRD §6.4–6.5): TBP tạo hoặc NV đăng ký; chỉ phiếu đã duyệt mới được tính OT.</summary>
public class PhieuOT : DonTu
{
    /// <summary>Ngày của OT (ngày bắt đầu nếu qua đêm) – dùng phân loại ngày thường/nghỉ tuần/lễ.</summary>
    public DateOnly NgayOT { get; set; }
    /// <summary>Thời điểm bắt đầu/kết thúc (UTC) – xử lý đúng OT qua nửa đêm.</summary>
    public DateTime ThoiDiemBatDau { get; set; }
    public DateTime ThoiDiemKetThuc { get; set; }
    public decimal SoGio { get; set; }
    /// <summary>Số giờ rơi vào 22:00–06:00.</summary>
    public decimal SoGioDem { get; set; }
    public LoaiOT LoaiOT { get; set; }
    public HinhThucBuOT HinhThucBu { get; set; } = HinhThucBuOT.TraTien;
}
