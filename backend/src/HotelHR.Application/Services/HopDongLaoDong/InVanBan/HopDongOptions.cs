namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>Cấu hình job hợp đồng hằng ngày (02 §9) – section <c>HopDong</c> trong appsettings.</summary>
public sealed class HopDongOptions
{
    public const string Section = "HopDong";

    public bool BatKichHoatTuDong { get; set; } = true;

    /// <summary>Giờ chạy hằng ngày theo <see cref="MuiGio"/> (HH:mm) – sau job áp dụng QĐ 00:15.</summary>
    public string GioKichHoatTuDong { get; set; } = "00:30";

    public string MuiGio { get; set; } = "Asia/Ho_Chi_Minh";
}
