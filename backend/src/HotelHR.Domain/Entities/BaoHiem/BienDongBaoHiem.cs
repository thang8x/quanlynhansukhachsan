using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Sổ biến động BHXH (tăng/giảm/điều chỉnh/tạm dừng) – mỗi dòng là một dòng của danh sách biến động (D02-LT) (PRD §7.5).
/// Tự sinh từ sự kiện nghiệp vụ (HĐ, quyết định, phụ lục, đơn nghỉ), HR rà soát rồi đưa vào hồ sơ kê khai.
/// </summary>
public class BienDongBaoHiem : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public PhuongAnBaoHiem PhuongAn { get; set; }
    /// <summary>Tháng bắt đầu áp dụng (ngày 01 của tháng).</summary>
    public DateOnly TuThang { get; set; }
    public DateOnly? DenThang { get; set; }
    public decimal? LuongDongCu { get; set; }
    public decimal? LuongDongMoi { get; set; }
    public string? ChucDanhMoi { get; set; }

    // Nguồn phát sinh
    public int? QuyetDinhId { get; set; }
    public QuyetDinhNhanSu? QuyetDinh { get; set; }
    public int? HopDongId { get; set; }
    public HopDong? HopDong { get; set; }
    public int? PhuLucHopDongId { get; set; }
    public PhuLucHopDong? PhuLucHopDong { get; set; }
    public int? DonTuId { get; set; }
    public DonTu? DonTu { get; set; }

    public int? HoSoKeKhaiId { get; set; }
    public HoSoKeKhai? HoSoKeKhai { get; set; }
    public TrangThaiBienDongBH TrangThai { get; set; } = TrangThaiBienDongBH.ChoKeKhai;
    public string? GhiChu { get; set; }
}
