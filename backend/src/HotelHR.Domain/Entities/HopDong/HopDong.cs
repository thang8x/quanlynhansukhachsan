using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Hợp đồng lao động (PRD §4). Mỗi nhân viên tối đa một HĐ trạng thái <see cref="TrangThaiHopDong.HieuLuc"/>
/// (unique filtered index). Lương áp dụng ngày D = HĐ + phụ lục mới nhất có hiệu lực ≤ D.
/// </summary>
public class HopDong : BaseEntity
{
    public required string SoHopDong { get; set; }

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public LoaiHopDong Loai { get; set; }
    public DateOnly NgayKy { get; set; }
    public DateOnly NgayHieuLuc { get; set; }
    /// <summary>Bắt buộc trừ HĐ không xác định thời hạn.</summary>
    public DateOnly? NgayHetHan { get; set; }

    public int ChucDanhId { get; set; }
    public ChucDanh ChucDanh { get; set; } = null!;
    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;

    /// <summary>Nhóm lao động ghi trên HĐ (BO / Xoay ca – chụp khi lập, mặc định theo hồ sơ NV).</summary>
    public NhomLaoDong NhomLaoDong { get; set; } = NhomLaoDong.BO;

    public HinhThucTraLuong HinhThucTraLuong { get; set; } = HinhThucTraLuong.TheoThang;
    /// <summary>Lương tháng (TheoThang) hoặc đơn giá giờ (TheoGio).</summary>
    public decimal LuongCoBan { get; set; }
    /// <summary>
    /// Lương hiệu quả – mức chuẩn ứng với hệ số hiệu quả 1.0 (BR-45); tiền thực nhận = mức chuẩn × hệ số tháng (M5).
    /// Lương thỏa thuận = <see cref="LuongCoBan"/> + <see cref="LuongHieuQua"/> (tính, không lưu).
    /// </summary>
    public decimal LuongHieuQua { get; set; }
    /// <summary>Lương đóng BH (≥ lương tối thiểu vùng – kiểm tra ở service theo ngày hiệu lực); không gồm lương hiệu quả.</summary>
    public decimal LuongDongBaoHiem { get; set; }
    /// <summary>HĐ thử việc: lương thỏa thuận chính thức dự kiến = CB + HQ chính thức (tự tính) – in mẫu thử việc.</summary>
    public decimal? LuongChinhThucDuKien { get; set; }
    /// <summary>HĐ thử việc: lương cơ bản / hiệu quả chính thức dự kiến (nhập); <see cref="LuongCoBan"/>, <see cref="LuongHieuQua"/> = chính thức × <see cref="TyLeLuongThuViec"/> (tự tính, làm tròn 2 số lẻ).</summary>
    public decimal? LuongCoBanChinhThuc { get; set; }
    public decimal? LuongHieuQuaChinhThuc { get; set; }
    /// <summary>% lương thử việc so với chính thức – ≥ tham số HD_TY_LE_LUONG_THU_VIEC (BLLĐ Điều 26), ≤ 100.</summary>
    public decimal? TyLeLuongThuViec { get; set; }

    public string? DiaDiemLamViec { get; set; }
    public string? ThoiGioLamViec { get; set; }

    public TrangThaiHopDong TrangThai { get; set; } = TrangThaiHopDong.Nhap;
    public NguonTaoHopDong NguonTao { get; set; } = NguonTaoHopDong.ThuCong;

    /// <summary>Hồ sơ ứng viên sinh HĐ (khi <see cref="NguonTao"/> = TuyenDung – 3D).</summary>
    public int? HoSoTuyenDungId { get; set; }
    public HoSoTuyenDung? HoSoTuyenDung { get; set; }

    /// <summary>Người / thời điểm GM duyệt (UTC); xóa khi thu hồi về nháp.</summary>
    public int? NguoiDuyetId { get; set; }
    public DateTime? NgayDuyet { get; set; }
    /// <summary>Lý do trả lại gần nhất – xóa khi trình lại.</summary>
    public string? LyDoTraLai { get; set; }
    public string? LyDoHuy { get; set; }

    /// <summary>HĐ liền trước – dùng đếm số lần ký HĐ xác định thời hạn liên tiếp (PRD §4.4).</summary>
    public int? HopDongTruocId { get; set; }
    public HopDong? HopDongTruoc { get; set; }

    public DateOnly? NgayChamDut { get; set; }
    public string? LyDoChamDut { get; set; }
    public LyDoChamDutHopDong? LyDoChamDutLoai { get; set; }
    /// <summary>QĐ thôi việc làm chấm dứt HĐ (BR-43).</summary>
    public int? QuyetDinhChamDutId { get; set; }
    public QuyetDinhNhanSu? QuyetDinhChamDut { get; set; }
    public string? GhiChu { get; set; }

    /// <summary>Người ký đại diện trên bản đã ký – lấy từ lần in được xác nhận (3C, Q-IN-05).</summary>
    public int? NguoiKyDaiDienId { get; set; }
    public NguoiKyDaiDien? NguoiKyDaiDien { get; set; }
    /// <summary>Lần in được hai bên ký (3C).</summary>
    public int? LichSuInDaKyId { get; set; }
    public LichSuInVanBan? LichSuInDaKy { get; set; }
    /// <summary>Thời điểm HR xác nhận đã ký (UTC). Ngày ký thực tế ghi vào <see cref="NgayKy"/>.</summary>
    public DateTime? NgayXacNhanKy { get; set; }

    public ICollection<PhuLucHopDong> PhuLuc { get; set; } = [];
    public ICollection<HopDongPhuCap> PhuCap { get; set; } = [];
}
