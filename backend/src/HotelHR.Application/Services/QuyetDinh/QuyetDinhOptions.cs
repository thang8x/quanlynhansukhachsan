namespace HotelHR.Application.Services.QuyetDinh;

/// <summary>Cấu hình job áp dụng QĐ tự động (02 §7.2) – section <c>QuyetDinh</c> trong appsettings.</summary>
public sealed class QuyetDinhOptions
{
    public const string Section = "QuyetDinh";

    public bool BatApDungTuDong { get; set; } = true;

    /// <summary>Giờ chạy hằng ngày theo <see cref="MuiGio"/>, dạng HH:mm.</summary>
    public string GioApDungTuDong { get; set; } = "00:15";

    /// <summary>Id múi giờ IANA (Windows .NET 6+ hỗ trợ).</summary>
    public string MuiGio { get; set; } = "Asia/Ho_Chi_Minh";
}
