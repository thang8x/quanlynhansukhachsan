namespace HotelHR.Domain.Enums;

/// <summary>
/// Trạng thái hồ sơ tuyển dụng (module-2/02 §8.2). Giá trị dùng trong CHECK (<c>KhongTuyen = 7</c>, <c>DaTiepNhan = 6</c>)
/// và <c>vw_TienDoTuyenDung</c> – không đánh số lại.
/// </summary>
public enum TrangThaiHoSoTuyenDung
{
    Moi = 1,
    SangLoc = 2,
    PhongVan = 3,
    DeNghi = 4,
    NhanViec = 5,
    DaTiepNhan = 6,
    KhongTuyen = 7,
}
