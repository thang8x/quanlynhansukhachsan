namespace HotelHR.Application.Common;

/// <summary>Ngày nghiệp vụ theo giờ địa phương của server (khách sạn một múi giờ).</summary>
public static class NgayGio
{
    public static DateOnly HomNay(this TimeProvider time) => DateOnly.FromDateTime(time.GetLocalNow().DateTime);

    /// <summary>Giờ địa phương (Unspecified) ⇒ UTC.</summary>
    public static DateTime SangUtc(this TimeProvider time, DateTime diaPhuong) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(diaPhuong, DateTimeKind.Unspecified), time.LocalTimeZone);

    /// <summary>UTC ⇒ giờ địa phương (Unspecified).</summary>
    public static DateTime SangDiaPhuong(this TimeProvider time, DateTime utc) => DateTime.SpecifyKind(
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), time.LocalTimeZone), DateTimeKind.Unspecified);
}
