using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Hồ sơ/báo cáo nộp cơ quan nhà nước (BHXH, thuế, lao động) – khung chung (PRD §7.7).
/// Đã nộp thì bất biến; sửa bằng hồ sơ bổ sung (<see cref="LanBoSung"/> &gt; 0).
/// </summary>
public class HoSoKeKhai : BaseEntity
{
    public LoaiHoSoKeKhai Loai { get; set; }
    public int Nam { get; set; }
    public int? Thang { get; set; }
    public int? Quy { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    /// <summary>0 = hồ sơ chính thức; 1, 2… = bổ sung.</summary>
    public int LanBoSung { get; set; }

    public TrangThaiHoSoKeKhai TrangThai { get; set; } = TrangThaiHoSoKeKhai.Nhap;
    public DateOnly? NgayNop { get; set; }
    public string? MaTiepNhan { get; set; }
    public string? KetQua { get; set; }
    public string? DuongDanFileNop { get; set; }
    public string? DuongDanFileKetQua { get; set; }
    /// <summary>JSON số liệu tổng hợp tại thời điểm chốt (chỉ tiêu tờ khai, tổng hợp báo cáo).</summary>
    public string? SoLieuTongHop { get; set; }
}
