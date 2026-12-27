using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Kế hoạch / thực tế công suất theo ngày (BR-MUA-03): một dòng kế hoạch và một dòng thực tế mỗi ngày.</summary>
public class KeHoachCongSuat : BaseEntity
{
    public DateOnly Ngay { get; set; }
    public int SoPhongBan { get; set; }
    public int? SoPhongTra { get; set; }
    public int? SoKhach { get; set; }
    public int? SoSuatAn { get; set; }
    /// <summary>true = số thực tế (dùng cho hiệu chỉnh định mức), false = kế hoạch.</summary>
    public bool LaThucTe { get; set; }
    public NguonKeHoachCongSuat Nguon { get; set; } = NguonKeHoachCongSuat.NhapTay;
}
