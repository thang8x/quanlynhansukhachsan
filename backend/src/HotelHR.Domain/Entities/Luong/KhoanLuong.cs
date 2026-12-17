using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Danh mục khoản thu nhập/khấu trừ động (PRD §7.3).</summary>
public class KhoanLuong : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    public LoaiKhoanLuong Loai { get; set; }
    public bool ChiuThue { get; set; }
    public bool TinhBaoHiem { get; set; }
    public CachTinhKhoanLuong CachTinh { get; set; } = CachTinhKhoanLuong.NhapTay;
    public string? CongThuc { get; set; }
    public int ThuTuHienThi { get; set; }
    /// <summary>Khoản do engine tính (lương thời gian, OT, BH, TNCN…) – không cho xóa/sửa cách tính.</summary>
    public bool LaHeThong { get; set; }
    public bool DangHoatDong { get; set; } = true;
}
