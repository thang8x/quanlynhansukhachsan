using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Quyết định nhân sự – chứng từ gốc của thay đổi công tác/chức vụ/lương (PRD §3.6).
/// Khi áp dụng: ghi LichSuCongTac, mở/đóng BoNhiemChucVu, sinh phụ lục HĐ + phụ cấp, sinh biến động BHXH.
/// Trường "…Moi" null = không thay đổi.
/// </summary>
public class QuyetDinhNhanSu : BaseEntity
{
    /// <summary>Null khi còn nháp (sinh từ tiện ích điều chuyển / nghỉ việc) – bắt buộc khi ký.</summary>
    public string? SoQuyetDinh { get; set; }
    public LoaiQuyetDinh Loai { get; set; }

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public DateOnly? NgayKy { get; set; }
    /// <summary>Thôi việc: cũng là ngày nghỉ việc ghi vào hồ sơ NV.</summary>
    public DateOnly NgayHieuLuc { get; set; }
    /// <summary>Bổ nhiệm có thời hạn.</summary>
    public DateOnly? NgayHetHieuLuc { get; set; }
    public string? NguoiKy { get; set; }
    public string? ChucVuNguoiKy { get; set; }
    public TrangThaiQuyetDinh TrangThai { get; set; } = TrangThaiQuyetDinh.Nhap;
    public string? NoiDung { get; set; }

    // Giá trị mới
    public int? BoPhanMoiId { get; set; }
    public BoPhan? BoPhanMoi { get; set; }
    public int? ChucDanhMoiId { get; set; }
    public ChucDanh? ChucDanhMoi { get; set; }
    public int? CapBacMoiId { get; set; }
    public CapBac? CapBacMoi { get; set; }
    /// <summary>Chức vụ được bổ nhiệm/miễn nhiệm.</summary>
    public int? ChucVuId { get; set; }
    public ChucVu? ChucVu { get; set; }
    public bool LaKiemNhiem { get; set; }
    public NhomLaoDong? NhomLaoDongMoi { get; set; }
    /// <summary>Thôi việc – danh mục LY_DO_NGHI_VIEC.</summary>
    public int? LyDoNghiViecId { get; set; }
    public DanhMuc? LyDoNghiViec { get; set; }
    /// <summary>Khen thưởng / kỷ luật – chỉ lưu hồ sơ (M5 mới đưa vào lương).</summary>
    public decimal? SoTien { get; set; }
    public decimal? LuongCoBanMoi { get; set; }
    /// <summary>Mức chuẩn lương hiệu quả mới (BR-45, đợt 3D).</summary>
    public decimal? LuongHieuQuaMoi { get; set; }
    public decimal? LuongDongBaoHiemMoi { get; set; }

    // Kết quả áp dụng
    public int? PhuLucHopDongId { get; set; }
    public PhuLucHopDong? PhuLucHopDong { get; set; }
    /// <summary>Thời điểm áp dụng (UTC).</summary>
    public DateTime? ThoiDiemApDung { get; set; }
    public string? DuongDanBanScan { get; set; }
    public string? TenFileBanScan { get; set; }
    public string? LyDoHuy { get; set; }
    /// <summary>Lỗi lần áp dụng tự động gần nhất (job) – xóa khi áp dụng thành công.</summary>
    public string? LoiApDung { get; set; }

    public ICollection<QuyetDinhPhuCap> PhuCap { get; set; } = [];
}
