using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Kết quả ghép log vào ca cho một dòng lịch (quan hệ 1–1 với <see cref="LichLamViec"/>) (PRD §5.5).
/// NhanVienId/Ngay sao chép từ lịch để tổng hợp bảng công nhanh.
/// </summary>
public class NgayCong : BaseEntity
{
    public int LichLamViecId { get; set; }
    public LichLamViec LichLamViec { get; set; } = null!;

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;
    public DateOnly Ngay { get; set; }

    /// <summary>Giờ vào/ra thực tế (UTC).</summary>
    public DateTime? GioVaoThucTe { get; set; }
    public DateTime? GioRaThucTe { get; set; }

    public int PhutDiMuon { get; set; }
    public int PhutVeSom { get; set; }
    public decimal GioLamThucTe { get; set; }
    public decimal GioDem { get; set; }
    /// <summary>Giờ dư ngoài ca – chỉ hiển thị, chỉ trả khi có phiếu OT đã duyệt.</summary>
    public decimal GioOTPhatSinh { get; set; }
    public decimal SoCong { get; set; }

    public TrangThaiNgayCong TrangThai { get; set; }
    public bool LaNhapTay { get; set; }
    public string? LyDoDieuChinh { get; set; }

    /// <summary>Phần công do nghỉ có đơn / ngày lễ (module-5/02 §4.4).</summary>
    public decimal SoCongNghi { get; set; }

    /// <summary>Tổng giờ phân đoạn OT (M4) đã xác nhận trong cửa sổ ca.</summary>
    public decimal GioOTCongNhan { get; set; }

    /// <summary>Mã cảnh báo W8xxx, phân tách dấu phẩy.</summary>
    public string? MaCanhBao { get; set; }

    /// <summary>Thời điểm tính gần nhất (UTC).</summary>
    public DateTime ThoiDiemTinh { get; set; }
}
