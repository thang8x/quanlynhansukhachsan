using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Dòng lương của một nhân viên. Lưu snapshot dữ liệu đầu vào (HĐ, bộ phận, STK, tham số) để tái hiện kết quả (PRD §7.1–7.2).
/// </summary>
public class BangLuongChiTiet : BaseEntity
{
    public int BangLuongId { get; set; }
    public BangLuong BangLuong { get; set; } = null!;

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public int HopDongId { get; set; }
    public HopDong HopDong { get; set; } = null!;

    // Snapshot đầu vào
    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;
    public int ChucDanhId { get; set; }
    public ChucDanh ChucDanh { get; set; } = null!;
    public NhomLaoDong NhomLaoDong { get; set; }
    public HinhThucTraLuong HinhThucTraLuong { get; set; }
    public decimal LuongCoBan { get; set; }
    public decimal LuongDongBaoHiem { get; set; }
    public decimal NgayCongChuan { get; set; }
    public decimal DonGiaNgay { get; set; }
    public decimal DonGiaGio { get; set; }
    public int SoNguoiPhuThuoc { get; set; }
    public string? NganHang { get; set; }
    public string? SoTaiKhoan { get; set; }

    // Kết quả
    public decimal TongThuNhap { get; set; }
    public decimal ThuNhapChiuThue { get; set; }
    public decimal ThuNhapTinhThue { get; set; }
    public decimal KhauTruBaoHiem { get; set; }
    public decimal ThueTNCN { get; set; }
    public decimal ThucLinh { get; set; }

    /// <summary>JSON tham số áp dụng (tỷ lệ BH, trần, giảm trừ, biểu thuế, hệ số OT…).</summary>
    public string? ThamSoSnapshot { get; set; }

    public ICollection<KhoanLuongDong> KhoanLuongDong { get; set; } = [];
}
