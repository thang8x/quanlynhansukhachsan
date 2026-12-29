namespace HotelHR.Domain.Enums;

/// <summary>Hình thức chi service charge (CR-M6-01, tham số <c>SVC_HINH_THUC_CHI_TRA</c>).</summary>
public enum HinhThucChiSVC
{
    /// <summary>Gộp vào thực lĩnh kỳ lương.</summary>
    GopKyLuong = 1,
    /// <summary>Tách thành khoản chi riêng (thuế vẫn tính trong bảng lương).</summary>
    ChiRieng = 2,
}
