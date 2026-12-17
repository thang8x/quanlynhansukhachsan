using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Vết từng bước của luồng duyệt đơn (PRD §6.3).</summary>
public class LichSuDuyet : BaseEntity
{
    public int DonTuId { get; set; }
    public DonTu DonTu { get; set; } = null!;

    public HanhDongDuyet HanhDong { get; set; }
    public TrangThaiDon? TrangThaiTruoc { get; set; }
    public TrangThaiDon TrangThaiSau { get; set; }

    /// <summary>Tài khoản thực hiện (FK tới AspNetUsers, cấu hình ở Infrastructure).</summary>
    public int NguoiThucHienId { get; set; }
    /// <summary>Thời điểm (UTC).</summary>
    public DateTime ThoiDiem { get; set; }
    public string? GhiChu { get; set; }
}
