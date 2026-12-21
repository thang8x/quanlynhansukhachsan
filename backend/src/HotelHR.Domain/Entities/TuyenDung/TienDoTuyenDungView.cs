using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Dòng của view <c>vw_TienDoTuyenDung</c> (keyless, chỉ đọc) – tiến độ phiếu + phễu hồ sơ (FR-TD-16).</summary>
public class TienDoTuyenDungView
{
    public int PhieuNhuCauTuyenDungId { get; set; }
    public string SoPhieu { get; set; } = string.Empty;
    public int BoPhanId { get; set; }
    public string TenBoPhan { get; set; } = string.Empty;
    public int ChucDanhId { get; set; }
    public string TenChucDanh { get; set; } = string.Empty;
    public TrangThaiPhieuNhuCau TrangThai { get; set; }
    public int SoLuong { get; set; }
    public int SoDaTiepNhan { get; set; }
    public DateOnly NgayLap { get; set; }
    public DateTime? NgayDuyet { get; set; }
    public DateOnly NgayCanCo { get; set; }
    public int SoMoi { get; set; }
    public int SoSangLoc { get; set; }
    public int SoPhongVan { get; set; }
    public int SoDeNghi { get; set; }
    public int SoNhanViec { get; set; }
    public int SoKhongTuyen { get; set; }
}
