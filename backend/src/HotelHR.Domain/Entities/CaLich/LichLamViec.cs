using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Phân ca: một nhân viên – một ngày – một ca (unique NhanVienId + Ngay) (PRD §5.4).</summary>
public class LichLamViec : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    /// <summary>Ngày bắt đầu ca (ca qua đêm thuộc ngày bắt đầu).</summary>
    public DateOnly Ngay { get; set; }

    public int CaId { get; set; }
    public Ca Ca { get; set; } = null!;

    public TrangThaiLich TrangThai { get; set; } = TrangThaiLich.Nhap;

    /// <summary>Kíp sinh ra dòng lịch này (null = phân tay / lịch hành chính).</summary>
    public int? KipId { get; set; }
    public Kip? Kip { get; set; }

    /// <summary>Điều động tạm thời: bộ phận nhận (null = bộ phận của nhân viên).</summary>
    public int? BoPhanLamViecId { get; set; }
    public BoPhan? BoPhanLamViec { get; set; }

    public string? GhiChu { get; set; }

    /// <summary>Nguồn tạo dòng lịch (module-5/03 §3.3).</summary>
    public NguonLich Nguon { get; set; } = NguonLich.PhanTay;

    /// <summary>Thời điểm công bố gần nhất (UTC).</summary>
    public DateTime? ThoiDiemCongBo { get; set; }

    /// <summary>Đã sửa / đổi ca sau khi công bố.</summary>
    public bool DaThayDoiSauCongBo { get; set; }

    public NgayCong? NgayCong { get; set; }
}
