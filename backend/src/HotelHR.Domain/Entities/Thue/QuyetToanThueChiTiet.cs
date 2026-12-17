using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Dòng quyết toán thuế TNCN năm của một NV (bảng kê 05-1/05-2 kèm 05/QTT-TNCN) (PRD §7.6).</summary>
public class QuyetToanThueChiTiet : BaseEntity
{
    public int HoSoKeKhaiId { get; set; }
    public HoSoKeKhai HoSoKeKhai { get; set; } = null!;

    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public LoaiBangKeQuyetToan BangKe { get; set; }
    public decimal TongTNCT { get; set; }
    public decimal TongMienThue { get; set; }
    public int SoThangGiamTruBanThan { get; set; }
    public int SoNPT { get; set; }
    public decimal TongGiamTruGiaCanh { get; set; }
    public decimal TongBaoHiem { get; set; }
    public decimal ThuNhapTinhThue { get; set; }
    public decimal ThuePhaiNop { get; set; }
    public decimal ThueDaKhauTru { get; set; }
    /// <summary>Dương = nộp thêm (truy thu), âm = hoàn cho NV.</summary>
    public decimal ChenhLech { get; set; }

    /// <summary>Kỳ lương xử lý chênh lệch (khoản TRUY_THU_THUE / HOAN_THUE).</summary>
    public int? XuLyTaiKyLuongId { get; set; }
    public KyLuong? XuLyTaiKyLuong { get; set; }
}
