namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Cấu hình job ẩn danh hồ sơ tuyển dụng (02 §8.6) – section <c>TuyenDung</c> trong appsettings.</summary>
public sealed class TuyenDungOptions
{
    public const string Section = "TuyenDung";

    public bool BatAnDanhTuDong { get; set; } = true;

    /// <summary>Giờ chạy hằng ngày theo <see cref="MuiGio"/>, dạng HH:mm.</summary>
    public string GioAnDanh { get; set; } = "01:00";

    public string MuiGio { get; set; } = "Asia/Ho_Chi_Minh";
}
