namespace HotelHR.Application.Services.NghiPhep;

/// <summary>Cấu hình job nghỉ phép hằng ngày (module-4/02 §9).</summary>
public sealed class NghiPhepOptions
{
    public const string Section = "NghiPhep";

    public bool BatJobTuDong { get; set; } = true;

    /// <summary>Giờ chạy hằng ngày theo <see cref="MuiGio"/> (HH:mm) – sau job HĐ 00:30.</summary>
    public string GioChayJob { get; set; } = "00:45";

    public string MuiGio { get; set; } = "Asia/Ho_Chi_Minh";
}
