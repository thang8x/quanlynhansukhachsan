using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Phiếu OT (PRD §6.4–6.5): TBP tạo hoặc NV đăng ký; chỉ phiếu đã duyệt mới được tính OT.</summary>
public class PhieuOT : DonTu
{
    /// <summary>Ngày của OT (ngày bắt đầu nếu qua đêm) – dùng phân loại ngày thường/nghỉ tuần/lễ.</summary>
    public DateOnly NgayOT { get; set; }
    /// <summary>Thời điểm bắt đầu/kết thúc (UTC) – khoảng đã duyệt; xử lý đúng OT qua nửa đêm.</summary>
    public DateTime ThoiDiemBatDau { get; set; }
    public DateTime ThoiDiemKetThuc { get; set; }
    /// <summary>Tổng giờ theo bộ phân đoạn hiện hành (khoảng duyệt hoặc giờ công nhận).</summary>
    public decimal SoGio { get; set; }
    /// <summary>Số giờ rơi vào 22:00–06:00.</summary>
    public decimal SoGioDem { get; set; }
    /// <summary>Loại của đoạn có nhiều giờ nhất (lọc nhanh).</summary>
    public LoaiOT LoaiOT { get; set; }
    public HinhThucBuOT HinhThucBu { get; set; } = HinhThucBuOT.TraTien;

    /// <summary>Giờ thực tế khi TBP / HR xác nhận (UTC, module-4/03 §3.4).</summary>
    public DateTime? ThoiDiemBatDauThucTe { get; set; }
    public DateTime? ThoiDiemKetThucThucTe { get; set; }
    public decimal? GioCongNhan { get; set; }
    public bool DaXacNhanGio { get; set; }
    public int? NguoiXacNhanId { get; set; }
    public DateTime? ThoiDiemXacNhan { get; set; }
    /// <summary>NV Xoay ca làm ngày lễ trong ca được phân – không áp trần ngày 50% (02 §5.3).</summary>
    public bool LaLamLeTrongCa { get; set; }

    public ICollection<PhieuOTPhanDoan> PhanDoan { get; set; } = [];
}
