namespace HotelHR.Application.Common;

/// <summary>Thông tin kỹ thuật của request hiện tại, phục vụ nhật ký đăng nhập/audit (null khi chạy nền).</summary>
public interface IThongTinYeuCau
{
    string? DiaChiIP { get; }
    string? UserAgent { get; }
}
