using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Mẫu văn bản .docx có trường trộn <c>{{…}}</c> (D4, FR-MAU-01…07). Tối đa một mẫu mặc định cho mỗi
/// (<see cref="LoaiVanBan"/>, <see cref="LoaiHopDong"/>); <see cref="LoaiHopDong"/> null = dùng cho mọi loại HĐ.
/// </summary>
public class MauVanBan : BaseEntity
{
    public required string Ten { get; set; }
    public LoaiVanBan LoaiVanBan { get; set; } = LoaiVanBan.HopDong;
    public LoaiHopDong? LoaiHopDong { get; set; }
    public bool LaMacDinh { get; set; }
    public bool DangHoatDong { get; set; } = true;
    /// <summary>Số phiên bản mới nhất – in luôn dùng phiên bản này (BR-40).</summary>
    public int PhienBanHienTai { get; set; } = 1;
    public string? GhiChu { get; set; }

    public ICollection<MauVanBanPhienBan> PhienBan { get; set; } = [];
}

/// <summary>Một phiên bản tệp của mẫu – bất biến sau khi tải lên (FR-MAU-03); bản in cũ trỏ đúng phiên bản đã dùng.</summary>
public class MauVanBanPhienBan : BaseEntity
{
    public int MauVanBanId { get; set; }
    public MauVanBan MauVanBan { get; set; } = null!;

    public int PhienBan { get; set; }
    public required string TenFile { get; set; }
    /// <summary>Đường dẫn tương đối do <c>ILuuTruTep</c> sinh (tệp đã chuẩn hóa run).</summary>
    public required string DuongDan { get; set; }
    public long KichThuoc { get; set; }
    public required string BamSha256 { get; set; }
    /// <summary>JSON <c>{ "hopLe": [...], "khongNhanDien": [...] }</c> – kết quả kiểm tra khi tải.</summary>
    public required string DanhSachTruong { get; set; }
    public string? GhiChuThayDoi { get; set; }
}

/// <summary>
/// Một lần in trình ký (D6, D7, FR-IN-01…04). Lưu tệp đã sinh + ảnh chụp dữ liệu trộn để đối chiếu;
/// <see cref="ConHieuLuc"/> = false khi HĐ bị thu hồi / hủy.
/// </summary>
public class LichSuInVanBan : BaseEntity
{
    /// <summary>Đúng một trong <see cref="HopDongId"/> / <see cref="PhuLucHopDongId"/> (phụ lục – đợt 3D).</summary>
    public int? HopDongId { get; set; }
    public HopDong? HopDong { get; set; }
    public int? PhuLucHopDongId { get; set; }
    public PhuLucHopDong? PhuLucHopDong { get; set; }

    public int MauVanBanPhienBanId { get; set; }
    public MauVanBanPhienBan MauVanBanPhienBan { get; set; } = null!;
    public int NguoiKyDaiDienId { get; set; }
    public NguoiKyDaiDien NguoiKyDaiDien { get; set; } = null!;

    /// <summary>Số thứ tự lần in trong HĐ (1, 2, …).</summary>
    public int LanIn { get; set; }
    /// <summary>Mã 8 ký tự in ở chân trang – tra ngược bản in.</summary>
    public required string MaTraCuu { get; set; }
    public DinhDangIn DinhDang { get; set; } = DinhDangIn.Docx;
    public required string TenFile { get; set; }
    public required string DuongDan { get; set; }
    public long KichThuoc { get; set; }
    public required string BamSha256 { get; set; }
    /// <summary>JSON dữ liệu đã trộn (chứa dữ liệu cá nhân) – không lộ qua API (Q-IN-07).</summary>
    public required string DuLieuTron { get; set; }
    public bool ConHieuLuc { get; set; } = true;
}
