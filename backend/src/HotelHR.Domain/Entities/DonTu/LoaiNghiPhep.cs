using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Danh mục loại nghỉ cấu hình được (module-4/03 §3.1). <see cref="Nhom"/> dùng enum <see cref="LoaiNghi"/> có sẵn
/// để lọc / báo cáo; <see cref="Ma"/> bất biến sau khi tạo.
/// </summary>
public class LoaiNghiPhep : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    public LoaiNghi Nhom { get; set; }
    public TraLuongNghi TraLuong { get; set; }
    /// <summary>Quỹ bị trừ; null = không trừ quỹ. Chỉ nhóm PhepNam / NghiBu.</summary>
    public LoaiQuyNghi? QuyTru { get; set; }
    public DonViNghi DonViToiThieu { get; set; } = DonViNghi.Ngay;
    /// <summary>Giới hạn ngày / sự kiện; null = không giới hạn.</summary>
    public decimal? GioiHanNgay { get; set; }
    public CachDemNgayNghi CachDemNgay { get; set; } = CachDemNgayNghi.NgayLamViec;
    public bool CanGiayTo { get; set; }
    /// <summary>Đơn dài hơn ngưỡng ⇒ duyệt cấp 2; null = không.</summary>
    public decimal? NguongCap2Ngay { get; set; }
    public int ThuTu { get; set; }
    public bool DangSuDung { get; set; } = true;
}
