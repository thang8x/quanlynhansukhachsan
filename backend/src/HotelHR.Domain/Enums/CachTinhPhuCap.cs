namespace HotelHR.Domain.Enums;

/// <summary>
/// Kỳ / căn cứ chi trả phụ cấp (analyze/dieu-chinh-lap-hop-dong §3.3): khoán tháng, theo ngày công, theo giờ,
/// theo quý (mặc định chi vào tháng cuối quý – Q8). Số thực trả tính ở bảng lương (M5).
/// </summary>
public enum CachTinhPhuCap
{
    TheoThang = 1,
    TheoNgayCong = 2,
    TheoGio = 3,
    TheoQuy = 4,
}
