using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Bảng công tháng của một nhân viên (PRD §5.6) – đầu vào tính lương.</summary>
public class BangCong : BaseEntity
{
    public int KyLuongId { get; set; }
    public KyLuong KyLuong { get; set; } = null!;

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    /// <summary>Snapshot nhóm lao động (quyết định công chuẩn).</summary>
    public NhomLaoDong NhomLaoDong { get; set; }
    public TrangThaiBangCong TrangThai { get; set; } = TrangThaiBangCong.Nhap;

    public decimal CongChuan { get; set; }
    public decimal CongThucTe { get; set; }
    public decimal CongPhepNam { get; set; }
    public decimal CongNghiBu { get; set; }
    public decimal CongNghiLe { get; set; }
    public decimal CongViecRiengCoLuong { get; set; }
    public decimal CongKhongLuong { get; set; }
    public decimal CongOmDauThaiSan { get; set; }
    public decimal CongVangKhongPhep { get; set; }

    public int TongPhutDiMuon { get; set; }
    public int TongPhutVeSom { get; set; }

    public decimal GioLamThucTe { get; set; }
    public decimal GioDem { get; set; }
    public decimal GioOT150 { get; set; }
    public decimal GioOT200 { get; set; }
    public decimal GioOT300 { get; set; }
    public decimal GioOTDem { get; set; }

    /// <summary>Giờ có mặt ngoài ca chưa có phiếu OT (chỉ hiển thị).</summary>
    public decimal GioOTPhatSinhChuaPhieu { get; set; }

    public int SoNgayThieuCham { get; set; }

    /// <summary>Bộ phận tính bảng công (cuối kỳ).</summary>
    public int? BoPhanId { get; set; }
    public BoPhan? BoPhan { get; set; }

    public DateTime? ThoiDiemTongHop { get; set; }
}
