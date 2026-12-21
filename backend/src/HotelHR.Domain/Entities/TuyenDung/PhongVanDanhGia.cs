using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Điểm 1–5 cho một tiêu chí (DanhMuc loại TIEU_CHI_PHONG_VAN) của một lịch phỏng vấn.</summary>
public class PhongVanDanhGia : BaseEntity
{
    public int PhongVanUngVienId { get; set; }
    public PhongVanUngVien PhongVanUngVien { get; set; } = null!;

    public int TieuChiId { get; set; }
    public DanhMuc TieuChi { get; set; } = null!;
    public int Diem { get; set; }
    public string? GhiChu { get; set; }
}
