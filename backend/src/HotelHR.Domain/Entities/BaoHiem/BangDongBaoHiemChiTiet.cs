using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Phân rã số đóng theo quỹ của một nhân viên trong kỳ (phần NLĐ + phần DN + công đoàn).</summary>
public class BangDongBaoHiemChiTiet : BaseEntity
{
    public int BangDongBaoHiemId { get; set; }
    public BangDongBaoHiem BangDongBaoHiem { get; set; } = null!;

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public decimal LuongDongBH { get; set; }

    // Phần người lao động
    public decimal BhxhNLD { get; set; }
    public decimal BhytNLD { get; set; }
    public decimal BhtnNLD { get; set; }
    public decimal DoanPhiNLD { get; set; }

    // Phần doanh nghiệp
    public decimal HuuTriDN { get; set; }
    public decimal OmDauThaiSanDN { get; set; }
    public decimal TnldBnnDN { get; set; }
    public decimal BhytDN { get; set; }
    public decimal BhtnDN { get; set; }
    public decimal KpcdDN { get; set; }

    /// <summary>Truy thu (+) / thoái thu (−) trong kỳ.</summary>
    public decimal DieuChinh { get; set; }
    /// <summary>JSON tỷ lệ áp dụng (dạng phần trăm), trần đóng.</summary>
    public string? TyLeSnapshot { get; set; }
}
