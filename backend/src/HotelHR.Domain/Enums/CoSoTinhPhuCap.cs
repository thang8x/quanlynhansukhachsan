namespace HotelHR.Domain.Enums;

/// <summary>Khoản lương làm cơ sở cho phụ cấp tính theo tỷ lệ % (Q7 – chọn theo từng loại phụ cấp).</summary>
public enum CoSoTinhPhuCap
{
    LuongCoBan = 1,
    /// <summary>Lương thỏa thuận = lương cơ bản + lương hiệu quả.</summary>
    LuongThoaThuan = 2,
    LuongDongBaoHiem = 3,
}
