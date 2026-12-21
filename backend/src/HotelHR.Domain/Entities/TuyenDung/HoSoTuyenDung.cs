using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Hồ sơ tuyển dụng (ứng viên) gắn một phiếu nhu cầu (PRD §3.7.3, FR-TD-05…15). Mã <c>UV000123</c>.
/// Nhóm <i>nhận việc</i> chỉ HR xem/sửa (D4) và được sao chép sang <see cref="NhanVien"/> khi tiếp nhận.
/// </summary>
public class HoSoTuyenDung : BaseEntity
{
    // Ứng tuyển
    public required string MaHoSo { get; set; }
    public int PhieuNhuCauTuyenDungId { get; set; }
    public PhieuNhuCauTuyenDung PhieuNhuCauTuyenDung { get; set; } = null!;
    /// <summary>Hồ sơ gốc khi sao chép sang phiếu khác (FR-TD-14).</summary>
    public int? HoSoGocId { get; set; }
    public HoSoTuyenDung? HoSoGoc { get; set; }
    public DateOnly NgayNop { get; set; }
    /// <summary>FK DanhMuc loại NGUON_TUYEN_DUNG.</summary>
    public int NguonUngTuyenId { get; set; }
    public DanhMuc NguonUngTuyen { get; set; } = null!;
    public int? NguoiGioiThieuId { get; set; }
    public NhanVien? NguoiGioiThieu { get; set; }
    public decimal? LuongMongMuon { get; set; }
    public DateOnly? NgayCoTheDiLam { get; set; }
    public bool DongYXuLyDuLieu { get; set; }
    public DateTime? NgayDongY { get; set; }

    // Cá nhân ban đầu
    public required string HoTen { get; set; }
    public string TenKhongDau { get; set; } = string.Empty;
    public GioiTinh? GioiTinh { get; set; }
    public DateOnly NgaySinh { get; set; }
    public int? NoiSinhTinhThanhId { get; set; }
    public TinhThanh? NoiSinhTinhThanh { get; set; }
    public string? NoiSinhChiTiet { get; set; }
    public int? QueQuanTinhThanhId { get; set; }
    public TinhThanh? QueQuanTinhThanh { get; set; }
    public string? QueQuanChiTiet { get; set; }
    public int? QuocTichId { get; set; }
    public DanhMuc? QuocTich { get; set; }
    /// <summary>Null sau ẩn danh hóa (BR-26).</summary>
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? DiaChiLienHe { get; set; }
    public int? TrinhDoHocVanId { get; set; }
    public DanhMuc? TrinhDoHocVan { get; set; }
    public string? ChuyenNganh { get; set; }
    public string? KinhNghiem { get; set; }
    public string? NgoaiNgu { get; set; }

    // Nhận việc (bổ sung sau khi ứng viên đồng ý đề nghị)
    public string? SoCCCD { get; set; }
    public DateOnly? NgayCapCCCD { get; set; }
    public string? NoiCapCCCD { get; set; }
    public int? DanTocId { get; set; }
    public DanhMuc? DanToc { get; set; }
    public int? TonGiaoId { get; set; }
    public DanhMuc? TonGiao { get; set; }
    public TinhTrangHonNhan? TinhTrangHonNhan { get; set; }
    public string? DiaChiThuongTru { get; set; }
    public string? DiaChiTamTru { get; set; }
    public string? MaSoThue { get; set; }
    public string? MaSoBHXH { get; set; }
    public int? NganHangId { get; set; }
    public DanhMuc? NganHang { get; set; }
    public string? ChiNhanhNganHang { get; set; }
    public string? SoTaiKhoan { get; set; }
    public string? ChuTaiKhoan { get; set; }
    public string? LienHeKhanCapTen { get; set; }
    public string? LienHeKhanCapSdt { get; set; }
    public string? AnhDaiDien { get; set; }

    // Kết quả
    public TrangThaiHoSoTuyenDung TrangThai { get; set; } = TrangThaiHoSoTuyenDung.Moi;
    /// <summary>FK DanhMuc loại LY_DO_KHONG_TUYEN – chỉ khi <see cref="TrangThaiHoSoTuyenDung.KhongTuyen"/>.</summary>
    public int? LyDoKhongTuyenId { get; set; }
    public DanhMuc? LyDoKhongTuyen { get; set; }
    public string? GhiChuKetQua { get; set; }
    /// <summary>Ngày kết thúc (không tuyển / tiếp nhận) – mốc tính hạn ẩn danh.</summary>
    public DateOnly? NgayKetThuc { get; set; }
    public int? NhanVienId { get; set; }
    public NhanVien? NhanVien { get; set; }
    /// <summary>Gợi ý tái tuyển: NV đã nghỉ có cùng CCCD (BR-22).</summary>
    public int? NhanVienCuId { get; set; }
    public NhanVien? NhanVienCu { get; set; }
    public int? QuyetDinhTiepNhanId { get; set; }
    public QuyetDinhNhanSu? QuyetDinhTiepNhan { get; set; }
    public bool DaAnDanh { get; set; }
    public DateTime? NgayAnDanh { get; set; }

    public ICollection<HoSoTuyenDungChungChi> ChungChi { get; set; } = [];
    public ICollection<HoSoTuyenDungTep> Tep { get; set; } = [];
    public ICollection<PhongVanUngVien> PhongVan { get; set; } = [];
    public ICollection<DeNghiTuyenDung> DeNghi { get; set; } = [];
}
