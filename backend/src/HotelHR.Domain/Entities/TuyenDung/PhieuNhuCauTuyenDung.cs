using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Phiếu nhu cầu tuyển dụng (PRD §3.7.2, FR-TD-01…04). Số phiếu <c>YCTD-&lt;năm&gt;-NNNN</c>.</summary>
public class PhieuNhuCauTuyenDung : BaseEntity
{
    public required string SoPhieu { get; set; }
    public DateOnly NgayLap { get; set; }
    /// <summary>Người dùng lập phiếu (FK NguoiDung – khai báo ở Infrastructure).</summary>
    public int NguoiDeXuatId { get; set; }

    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;
    public int ChucDanhId { get; set; }
    public ChucDanh ChucDanh { get; set; } = null!;
    public int? CapBacId { get; set; }
    public CapBac? CapBac { get; set; }

    public int SoLuong { get; set; }
    /// <summary>Chỉ đổi trong transaction tiếp nhận / hủy tiếp nhận.</summary>
    public int SoDaTiepNhan { get; set; }
    public LoaiHinhLamViec LoaiHinhLamViec { get; set; }
    public NhomLaoDong NhomLaoDong { get; set; }
    public LyDoTuyenDung LyDo { get; set; }
    public int? NhanVienThayTheId { get; set; }
    public NhanVien? NhanVienThayThe { get; set; }
    public DateOnly? ThoiVuTuNgay { get; set; }
    public DateOnly? ThoiVuDenNgay { get; set; }

    public required string MoTaCongViec { get; set; }
    /// <summary>FK DanhMuc loại TRINH_DO_HOC_VAN.</summary>
    public int? TrinhDoToiThieuId { get; set; }
    public DanhMuc? TrinhDoToiThieu { get; set; }
    public string? YeuCauKinhNghiem { get; set; }
    public string? YeuCauNgoaiNgu { get; set; }
    public string? YeuCauChungChi { get; set; }
    public decimal? LuongDuKienTu { get; set; }
    public decimal? LuongDuKienDen { get; set; }
    public DateOnly NgayCanCo { get; set; }

    public TrangThaiPhieuNhuCau TrangThai { get; set; } = TrangThaiPhieuNhuCau.Nhap;
    public int? NguoiDuyetId { get; set; }
    public DateTime? NgayDuyet { get; set; }

    public ICollection<HoSoTuyenDung> HoSo { get; set; } = [];
}
