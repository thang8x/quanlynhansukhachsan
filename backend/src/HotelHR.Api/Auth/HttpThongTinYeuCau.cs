using HotelHR.Application.Common;

namespace HotelHR.Api.Auth;

/// <summary>
/// IP và User-Agent của request hiện tại. Khi chạy sau reverse proxy, IP thật được khôi phục bởi
/// <c>UseForwardedHeaders</c> (chỉ tin các proxy khai báo trong <c>ReverseProxy:KnownProxies</c>).
/// </summary>
public sealed class HttpThongTinYeuCau(IHttpContextAccessor accessor) : IThongTinYeuCau
{
    public string? DiaChiIP => accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? UserAgent =>
        accessor.HttpContext?.Request.Headers.UserAgent is { Count: > 0 } ua ? ua.ToString() : null;
}
