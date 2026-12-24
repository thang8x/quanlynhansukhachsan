using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Hồ sơ nhân viên (PRD §3.3). Không xóa cứng khi đã có dữ liệu công/lương.</summary>
public class NhanVien : BaseEntity
{
    // Định danh
    /// <summary>Mã tự sinh dạng NV000123 (sinh ở tầng Application).</summary>
    public required string MaNhanVien { get; set; }
    public required string HoTen { get; set; }
    /// <summary>Họ tên bỏ dấu, chữ thường – tìm kiếm không dấu (D8). Service cập nhật mỗi khi lưu HoTen.</summary>
    public string TenKhongDau { get; set; } = string.Empty;
    public GioiTinh GioiTinh { get; set; }
    public DateOnly NgaySinh { get; set; }
    public string? AnhDaiDien { get; set; }

    // Nhân thân – FK tới DanhMuc (service kiểm tra đúng loại: DAN_TOC, TON_GIAO, QUOC_TICH, TRINH_DO_HOC_VAN)
    public int? DanTocId { get; set; }
    public DanhMuc? DanToc { get; set; }
    public int? TonGiaoId { get; set; }
    public DanhMuc? TonGiao { get; set; }
    /// <summary>Mặc định Việt Nam (gán ở service khi tạo).</summary>
    public int? QuocTichId { get; set; }
    public DanhMuc? QuocTich { get; set; }
    public int? TrinhDoHocVanId { get; set; }
    public DanhMuc? TrinhDoHocVan { get; set; }
    public TinhTrangHonNhan? TinhTrangHonNhan { get; set; }
    /// <summary>Chi tiết quê quán (xã/huyện…); tỉnh/thành ở <see cref="QueQuanTinhThanhId"/>.</summary>
    public string? QueQuan { get; set; }
    /// <summary>Tỉnh/thành quê quán – được chọn cả tên cũ trước sắp xếp 2025 (PRD §3.5).</summary>
    public int? QueQuanTinhThanhId { get; set; }
    public TinhThanh? QueQuanTinhThanh { get; set; }
    /// <summary>Tỉnh/thành nơi sinh – được chọn cả tên cũ (PRD §3.3, §11.2 #12).</summary>
    public int? NoiSinhTinhThanhId { get; set; }
    public TinhThanh? NoiSinhTinhThanh { get; set; }
    /// <summary>Xã/phường, hoặc quốc gia/thành phố nếu sinh ở nước ngoài.</summary>
    public string? NoiSinhChiTiet { get; set; }

    // Giấy tờ
    public string? SoCCCD { get; set; }
    public DateOnly? NgayCapCCCD { get; set; }
    public string? NoiCapCCCD { get; set; }
    public string? MaSoThue { get; set; }

    // Bảo hiểm xã hội & thuế (PRD §7.5, §7.6)
    /// <summary>Mã số BHXH (10 số).</summary>
    public string? MaSoBHXH { get; set; }
    /// <summary>Nơi đăng ký khám chữa bệnh ban đầu.</summary>
    public string? NoiKCBMa { get; set; }
    public string? NoiKCBTen { get; set; }
    public DateOnly? NgayThamGiaBHXH { get; set; }
    public TrangThaiBaoHiem TrangThaiBaoHiem { get; set; } = TrangThaiBaoHiem.ChuaThamGia;
    /// <summary>Cư trú → biểu lũy tiến; không cư trú → thuế suất toàn phần.</summary>
    public TinhTrangCuTru TinhTrangCuTru { get; set; } = TinhTrangCuTru.CuTru;
    /// <summary>Đoàn viên công đoàn – áp dụng đoàn phí nếu bật cấu hình.</summary>
    public bool LaDoanVienCongDoan { get; set; }

    // Liên hệ
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? DiaChiThuongTru { get; set; }
    public string? DiaChiTamTru { get; set; }
    public string? LienHeKhanCapTen { get; set; }
    public string? LienHeKhanCapSdt { get; set; }

    // Ngân hàng
    /// <summary>FK tới DanhMuc loại NGAN_HANG (Ma = mã ngân hàng dùng cho file chi trả).</summary>
    public int? NganHangId { get; set; }
    public DanhMuc? NganHang { get; set; }
    public string? ChiNhanhNganHang { get; set; }
    public string? SoTaiKhoan { get; set; }
    public string? ChuTaiKhoan { get; set; }

    // Công việc
    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;
    public int ChucDanhId { get; set; }
    public ChucDanh ChucDanh { get; set; } = null!;
    public int? CapBacId { get; set; }
    public CapBac? CapBac { get; set; }
    public int? QuanLyTrucTiepId { get; set; }
    public NhanVien? QuanLyTrucTiep { get; set; }
    /// <summary>Kíp xoay vòng hiện tại (chỉ nhóm Xoay ca).</summary>
    public int? KipId { get; set; }
    public Kip? Kip { get; set; }

    public DateOnly NgayVaoLam { get; set; }
    public LoaiHinhLamViec LoaiHinhLamViec { get; set; } = LoaiHinhLamViec.ToanThoiGian;
    public NhomLaoDong NhomLaoDong { get; set; }
    public TrangThaiNhanVien TrangThai { get; set; } = TrangThaiNhanVien.ThuViec;

    // Nghỉ việc
    public DateOnly? NgayNghiViec { get; set; }
    /// <summary>Ghi đè số ngày phép năm cơ bản của chức danh (12–16); null = theo chức danh.</summary>
    public byte? SoNgayPhepNamRieng { get; set; }
    /// <summary>FK tới DanhMuc loại LY_DO_NGHI_VIEC – thống kê tỷ lệ nghỉ việc theo lý do.</summary>
    public int? LyDoNghiViecId { get; set; }
    public DanhMuc? LyDoNghiViec { get; set; }
    public string? GhiChuNghiViec { get; set; }

    // Nguồn tuyển dụng (PRD §3.3, FR-TD-11) – hồ sơ tuyển dụng gần nhất; null = tạo trực tiếp (BR-09)
    public int? HoSoTuyenDungId { get; set; }
    public HoSoTuyenDung? HoSoTuyenDung { get; set; }

    public ICollection<NguoiPhuThuoc> NguoiPhuThuoc { get; set; } = [];
    public ICollection<ChungChi> ChungChi { get; set; } = [];
    public ICollection<TaiLieu> TaiLieu { get; set; } = [];
    public ICollection<LichSuCongTac> LichSuCongTac { get; set; } = [];
    public ICollection<HopDong> HopDong { get; set; } = [];
}
