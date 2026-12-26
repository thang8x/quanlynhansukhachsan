namespace HotelHR.Application.Services.CaLich;

/// <summary>Cấu hình job ca &amp; chấm công hằng ngày (module-5/02 §10).</summary>
public sealed class CaChamCongOptions
{
    public const string Section = "CaChamCong";

    public bool BatJobTuDong { get; set; } = true;

    /// <summary>Giờ chạy hằng ngày theo <see cref="MuiGio"/> (HH:mm) – sau job nghỉ phép 00:45.</summary>
    public string GioChayJob { get; set; } = "01:15";

    public string MuiGio { get; set; } = "Asia/Ho_Chi_Minh";
}
