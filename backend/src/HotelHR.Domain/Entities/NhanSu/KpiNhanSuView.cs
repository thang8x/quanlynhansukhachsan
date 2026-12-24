using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Dòng tổng hợp nhân sự theo bộ phận, trạng thái và nhóm lao động từ <c>vw_KpiNhanSu</c>.</summary>
public class KpiNhanSuView
{
    public int BoPhanId { get; set; }
    public int? BoPhanChaId { get; set; }
    public string TenBoPhan { get; set; } = string.Empty;
    public TrangThaiNhanVien TrangThai { get; set; }
    public NhomLaoDong NhomLaoDong { get; set; }
    public int SoNhanVien { get; set; }
}
