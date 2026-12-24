using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Phụ lục HĐ: thay đổi lương / phụ cấp / chức danh (chỉ phụ lục từ QĐ) trong thời hạn HĐ, có ngày hiệu lực riêng
/// (PRD §4.3). Trường "…Moi" null = không đổi. Vòng đời như HĐ (module-3/02 §7) – dùng <see cref="TrangThaiHopDong"/>.
/// </summary>
public class PhuLucHopDong : BaseEntity
{
    public int HopDongId { get; set; }
    public HopDong HopDong { get; set; } = null!;

    public required string SoPhuLuc { get; set; }
    /// <summary>Số thứ tự trong HĐ (kể cả phụ lục hủy / xóa) – sinh <see cref="SoPhuLuc"/>.</summary>
    public int SoThuTu { get; set; }
    public DateOnly NgayKy { get; set; }
    public DateOnly NgayHieuLuc { get; set; }

    public TrangThaiHopDong TrangThai { get; set; } = TrangThaiHopDong.Nhap;
    public NguonTaoHopDong NguonTao { get; set; } = NguonTaoHopDong.ThuCong;

    public decimal? LuongCoBanMoi { get; set; }
    /// <summary>Mức chuẩn lương hiệu quả mới (BR-45).</summary>
    public decimal? LuongHieuQuaMoi { get; set; }
    public decimal? LuongDongBaoHiemMoi { get; set; }
    /// <summary>Chỉ phụ lục sinh từ QĐ (Q-3D-07).</summary>
    public int? ChucDanhMoiId { get; set; }
    public ChucDanh? ChucDanhMoi { get; set; }

    /// <summary>Quyết định nhân sự sinh ra phụ lục này (PRD §4.3, §3.6).</summary>
    public int? QuyetDinhId { get; set; }
    public QuyetDinhNhanSu? QuyetDinh { get; set; }

    public string? NoiDung { get; set; }

    public int? NguoiDuyetId { get; set; }
    public DateTime? NgayDuyet { get; set; }
    public string? LyDoTraLai { get; set; }
    public string? LyDoHuy { get; set; }

    public int? NguoiKyDaiDienId { get; set; }
    public NguoiKyDaiDien? NguoiKyDaiDien { get; set; }
    public int? LichSuInDaKyId { get; set; }
    public LichSuInVanBan? LichSuInDaKy { get; set; }
    /// <summary>Thời điểm HR xác nhận đã ký (UTC).</summary>
    public DateTime? NgayXacNhanKy { get; set; }

    public ICollection<PhuLucPhuCapDeXuat> PhuCapDeXuat { get; set; } = [];
}
