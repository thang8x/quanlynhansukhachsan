namespace HotelHR.Domain.Enums;

/// <summary>Hành động ghi vào lịch sử duyệt đơn.</summary>
public enum HanhDongDuyet
{
    Gui = 1,
    Duyet = 2,
    TuChoi = 3,
    Huy = 4,
    /// <summary>Đổi thời gian đơn chưa duyệt (module-4/02 §4.4a).</summary>
    DoiThoiGian = 5,
    /// <summary>Rút ngắn đơn đã duyệt.</summary>
    RutNgan = 6,
    /// <summary>Bổ sung giấy tờ cho đơn.</summary>
    BoSungGiayTo = 7,
    /// <summary>Xác nhận giờ OT thực tế (module-4/02 §5.4 bước 3).</summary>
    XacNhanGio = 8,
    /// <summary>Đổi hình thức bù của phiếu OT sang nghỉ bù (FR-NB-01, đợt 4E).</summary>
    DoiNghiBu = 9,
    /// <summary>Người nhận đồng ý đơn đổi / nhường ca (module-5/02 §5).</summary>
    DongY = 10,
}
