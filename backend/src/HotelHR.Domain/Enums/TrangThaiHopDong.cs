namespace HotelHR.Domain.Enums;

/// <summary>
/// Trạng thái hợp đồng / phụ lục (PRD §4.2, module-3/02 §2). D1: CHỈ NỐI CUỐI – unique "một HĐ hiệu lực"
/// và CHECK đang dùng số cứng (<c>TrangThai = 2</c>).
/// </summary>
public enum TrangThaiHopDong
{
    Nhap = 1,
    HieuLuc = 2,
    HetHan = 3,
    ChamDut = 4,
    ChoDuyet = 5,
    ChoKy = 6,
    /// <summary>Đã ký, chờ tới ngày hiệu lực (D2).</summary>
    DaKy = 7,
    DaHuy = 8,
}
