using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Bảng lương của kỳ (một bảng/kỳ). Nháp tính lại tùy ý; đã khóa thì bất biến (PRD §7.1).</summary>
public class BangLuong : BaseEntity
{
    public int KyLuongId { get; set; }
    public KyLuong KyLuong { get; set; } = null!;

    public TrangThaiBangLuong TrangThai { get; set; } = TrangThaiBangLuong.Nhap;
    /// <summary>Các thời điểm (UTC).</summary>
    public DateTime? ThoiDiemTinh { get; set; }
    /// <summary>Tài khoản GM duyệt (FK tới AspNetUsers).</summary>
    public int? NguoiDuyetId { get; set; }
    public DateTime? ThoiDiemDuyet { get; set; }
    public DateTime? ThoiDiemKhoa { get; set; }
    public decimal TongThucLinh { get; set; }

    /// <summary>
    /// Đầu vào / cấu hình đổi sau lần tính gần nhất (module-6/02 §2.2) – chặn trình duyệt đến khi tính lại.
    /// Thêm sớm ở đợt 6A vì biến động / cấu hình là nơi bật cờ.
    /// </summary>
    public bool CanTinhLai { get; set; }

    // module-6/03 §3.1 (đợt 6B)
    public int? NguoiTrinhId { get; set; }
    public DateTime? ThoiDiemTrinh { get; set; }
    public int? NguoiKhoaId { get; set; }
    public string? LyDoTraLai { get; set; }
    /// <summary>JSON tham số + biểu thuế dùng chung kỳ (KT-03).</summary>
    public string? ThamSoSnapshot { get; set; }
    public int SoNhanVien { get; set; }
    public decimal TongThuNhap { get; set; }
    public decimal TongBaoHiemNLD { get; set; }
    public decimal TongThueTNCN { get; set; }
    public decimal TongSVCChiRieng { get; set; }
    /// <summary>Snapshot tham số <c>SVC_HINH_THUC_CHI_TRA</c> tại lần tính (CR-M6-01).</summary>
    public HinhThucChiSVC HinhThucChiSVC { get; set; } = HinhThucChiSVC.GopKyLuong;

    public ICollection<BangLuongChiTiet> ChiTiet { get; set; } = [];
}
