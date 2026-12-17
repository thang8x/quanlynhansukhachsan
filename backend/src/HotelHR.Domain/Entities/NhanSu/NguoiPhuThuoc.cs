using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Người phụ thuộc dùng để giảm trừ gia cảnh thuế TNCN (PRD §3.3).</summary>
public class NguoiPhuThuoc : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public required string HoTen { get; set; }
    /// <summary>FK tới DanhMuc loại QUAN_HE_GIA_DINH.</summary>
    public int QuanHeId { get; set; }
    public DanhMuc QuanHe { get; set; } = null!;
    public DateOnly? NgaySinh { get; set; }
    public string? MaSoThue { get; set; }
    public string? SoCCCD { get; set; }
    public DateOnly GiamTruTuNgay { get; set; }
    /// <summary>Null = giảm trừ đến nay.</summary>
    public DateOnly? GiamTruDenNgay { get; set; }

    // Đăng ký NPT với cơ quan thuế (07/ĐK-NPT-TNCN)
    public TrangThaiDangKyNPT TrangThaiDangKy { get; set; } = TrangThaiDangKyNPT.ChuaDangKy;
    public DateOnly? NgayDangKy { get; set; }
    public int? HoSoKeKhaiId { get; set; }
    public HoSoKeKhai? HoSoKeKhai { get; set; }
}
