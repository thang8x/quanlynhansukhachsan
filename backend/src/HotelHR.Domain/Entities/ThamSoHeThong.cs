using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Tham số cấu hình dạng key–value có ngày hiệu lực (tỷ lệ BH, giảm trừ gia cảnh, trần OT...).
/// Giá trị áp dụng cho ngày D là bản ghi cùng <see cref="Ma"/> có <see cref="NgayHieuLuc"/> lớn nhất ≤ D.
/// </summary>
public class ThamSoHeThong : BaseEntity
{
    public required string Ma { get; set; }
    public required string GiaTri { get; set; }
    public DateOnly NgayHieuLuc { get; set; }
    public string? MoTa { get; set; }
}
