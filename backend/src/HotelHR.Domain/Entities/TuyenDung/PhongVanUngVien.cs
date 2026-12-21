using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Một lịch phỏng vấn = (hồ sơ, vòng, người phỏng vấn) (FR-TD-07).</summary>
public class PhongVanUngVien : BaseEntity
{
    public int HoSoTuyenDungId { get; set; }
    public HoSoTuyenDung HoSoTuyenDung { get; set; } = null!;

    public int Vong { get; set; }
    /// <summary>UTC.</summary>
    public DateTime ThoiGian { get; set; }
    public HinhThucPhongVan HinhThuc { get; set; }
    public string? DiaDiem { get; set; }
    public int NguoiPhongVanId { get; set; }
    public NhanVien NguoiPhongVan { get; set; } = null!;

    public TrangThaiPhongVan TrangThai { get; set; } = TrangThaiPhongVan.DaLenLich;
    public KetQuaPhongVan? KetQua { get; set; }
    public decimal? DiemTrungBinh { get; set; }
    /// <summary>Xóa khi ẩn danh (giữ điểm).</summary>
    public string? NhanXet { get; set; }

    public ICollection<PhongVanDanhGia> DanhGia { get; set; } = [];
}
