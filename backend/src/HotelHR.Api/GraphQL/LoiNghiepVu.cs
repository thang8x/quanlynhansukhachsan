using HotelHR.Application.Common;

namespace HotelHR.Api.GraphQL;

/// <summary>Lỗi nghiệp vụ trả về trong trường <c>loi</c> của payload mutation (không phải lỗi hệ thống).</summary>
public sealed class LoiNghiepVu(string ma, string message, IReadOnlyList<string>? chiTiet = null)
{
    /// <summary>Mã lỗi ổn định để frontend xử lý (vd. DANG_NHAP_THAT_BAI).</summary>
    public string Ma { get; } = ma;

    /// <summary>Thông điệp tiếng Việt hiển thị cho người dùng.</summary>
    public string Message { get; } = message;

    /// <summary>Dữ liệu kèm mã (vd. mã trường thiếu khi in – 3C, Q-IN-03); null khi lỗi không có.</summary>
    public IReadOnlyList<string>? ChiTiet { get; } = chiTiet;

    public static LoiNghiepVu CreateErrorFrom(LoiNghiepVuException ex) => new(ex.Ma, ex.Message, ex.ChiTiet);
}
