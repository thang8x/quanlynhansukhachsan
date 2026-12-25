namespace HotelHR.Domain.Enums;

/// <summary>Loại tài liệu đính kèm hồ sơ nhân viên. Chỉ nối cuối.</summary>
public enum LoaiTaiLieu
{
    CV = 1,
    BangCap = 2,
    GiayKhamSucKhoe = 3,
    GiayToTuyThan = 4,
    QuyetDinh = 5,
    Khac = 6,
    /// <summary>Bản scan hợp đồng đã ký (module-3/03 §2).</summary>
    HopDongDaKy = 7,
    /// <summary>Bản scan phụ lục đã ký.</summary>
    PhuLucDaKy = 8,
    /// <summary>Giấy tờ đơn nghỉ: giấy ốm, đăng ký kết hôn, khai sinh (module-4/03 §7).</summary>
    GiayToNghi = 9,
}
