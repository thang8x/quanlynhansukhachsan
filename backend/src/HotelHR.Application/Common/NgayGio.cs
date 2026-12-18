namespace HotelHR.Application.Common;

/// <summary>Ngày nghiệp vụ theo giờ địa phương của server (khách sạn một múi giờ).</summary>
public static class NgayGio
{
    public static DateOnly HomNay(this TimeProvider time) => DateOnly.FromDateTime(time.GetLocalNow().DateTime);
}
