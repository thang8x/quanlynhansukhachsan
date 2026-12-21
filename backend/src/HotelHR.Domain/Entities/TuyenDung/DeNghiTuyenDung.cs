using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Đề nghị tuyển dụng (offer) gửi ứng viên (FR-TD-08…10). Mỗi hồ sơ tối đa một đề nghị đang mở.</summary>
public class DeNghiTuyenDung : BaseEntity
{
    public int HoSoTuyenDungId { get; set; }
    public HoSoTuyenDung HoSoTuyenDung { get; set; } = null!;
    public int LanDeNghi { get; set; }

    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;
    public int ChucDanhId { get; set; }
    public ChucDanh ChucDanh { get; set; } = null!;
    public int? CapBacId { get; set; }
    public CapBac? CapBac { get; set; }
    public LoaiHinhLamViec LoaiHinhLamViec { get; set; }
    public NhomLaoDong NhomLaoDong { get; set; }

    public decimal LuongThuViec { get; set; }
    public decimal LuongChinhThuc { get; set; }
    public int SoNgayThuViec { get; set; }
    public DateOnly NgayVaoLamDuKien { get; set; }
    public DateOnly HanPhanHoi { get; set; }

    /// <summary>Tính khi gửi (BR-23): lương chính thức ngoài khung cấp bậc hoặc vượt lương dự kiến của phiếu.</summary>
    public bool CanDuyet { get; set; }
    public string? LyDoCanDuyet { get; set; }
    public TrangThaiDeNghi TrangThai { get; set; } = TrangThaiDeNghi.Nhap;
    public int? NguoiDuyetId { get; set; }
    public DateTime? NgayDuyet { get; set; }
    public DateTime? NgayPhanHoi { get; set; }
    public string? GhiChu { get; set; }
}
