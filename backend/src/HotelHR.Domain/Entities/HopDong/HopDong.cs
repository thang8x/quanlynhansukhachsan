using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Hợp đồng lao động (PRD §4). Mỗi nhân viên tối đa một HĐ trạng thái <see cref="TrangThaiHopDong.HieuLuc"/>
/// (unique filtered index). Lương áp dụng ngày D = HĐ + phụ lục mới nhất có hiệu lực ≤ D.
/// </summary>
public class HopDong : BaseEntity
{
    public required string SoHopDong { get; set; }

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public LoaiHopDong Loai { get; set; }
    public DateOnly NgayKy { get; set; }
    public DateOnly NgayHieuLuc { get; set; }
    /// <summary>Bắt buộc trừ HĐ không xác định thời hạn.</summary>
    public DateOnly? NgayHetHan { get; set; }

    public int ChucDanhId { get; set; }
    public ChucDanh ChucDanh { get; set; } = null!;
    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;

    public HinhThucTraLuong HinhThucTraLuong { get; set; } = HinhThucTraLuong.TheoThang;
    /// <summary>Lương tháng (TheoThang) hoặc đơn giá giờ (TheoGio).</summary>
    public decimal LuongCoBan { get; set; }
    /// <summary>Lương đóng BH (≥ lương tối thiểu vùng – kiểm tra ở service theo ngày hiệu lực).</summary>
    public decimal LuongDongBaoHiem { get; set; }

    public TrangThaiHopDong TrangThai { get; set; } = TrangThaiHopDong.Nhap;

    /// <summary>HĐ liền trước – dùng đếm số lần ký HĐ xác định thời hạn liên tiếp (PRD §4.4).</summary>
    public int? HopDongTruocId { get; set; }
    public HopDong? HopDongTruoc { get; set; }

    public DateOnly? NgayChamDut { get; set; }
    public string? LyDoChamDut { get; set; }
    public string? GhiChu { get; set; }

    public ICollection<PhuLucHopDong> PhuLuc { get; set; } = [];
    public ICollection<HopDongPhuCap> PhuCap { get; set; } = [];
}
