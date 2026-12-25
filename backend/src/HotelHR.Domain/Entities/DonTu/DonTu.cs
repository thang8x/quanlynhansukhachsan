using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Đơn từ chung cho mọi luồng duyệt (PRD §6.3) – ánh xạ TPH vào một bảng, cột phân biệt <see cref="Loai"/>.
/// Lớp con: <see cref="DonNghiPhep"/>, <see cref="PhieuOT"/>, <see cref="DonDoiCa"/>, <see cref="DonGiaiTrinhChamCong"/>.
/// </summary>
public abstract class DonTu : BaseEntity
{
    /// <summary>Cột phân biệt TPH – EF tự gán theo lớp con.</summary>
    public LoaiDon Loai { get; set; }

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public TrangThaiDon TrangThai { get; set; } = TrangThaiDon.ChoDuyet;
    /// <summary>Thời điểm gửi (UTC).</summary>
    public DateTime NgayGui { get; set; }
    public string? LyDo { get; set; }
    /// <summary>Vượt hạn mức (OT &gt; 40h/tháng, nghỉ &gt; 5 ngày…) ⇒ cần GM/HR duyệt cấp 2.</summary>
    public bool CanDuyetCap2 { get; set; }

    /// <summary>Người lập (đơn hộ / phiếu TBP lập); null = NV tự gửi (module-4/03 §3.4).</summary>
    public int? NguoiLapId { get; set; }
    public NhanVien? NguoiLap { get; set; }
    /// <summary>Giấy tờ kèm đơn (một tệp).</summary>
    public int? TaiLieuId { get; set; }
    public TaiLieu? TaiLieu { get; set; }

    public ICollection<LichSuDuyet> LichSuDuyet { get; set; } = [];
}
