using HotelHR.Application.Common;

namespace HotelHR.Api.GraphQL;

/// <summary>Lỗi nghiệp vụ trả về trong trường <c>loi</c> của payload mutation (không phải lỗi hệ thống).</summary>
public sealed class LoiNghiepVu(string ma, string message)
{
    /// <summary>Mã lỗi ổn định để frontend xử lý (vd. DANG_NHAP_THAT_BAI).</summary>
    public string Ma { get; } = ma;

    /// <summary>Thông điệp tiếng Việt hiển thị cho người dùng.</summary>
    public string Message { get; } = message;

    public static LoiNghiepVu CreateErrorFrom(LoiNghiepVuException ex) => new(ex.Ma, ex.Message);
}
