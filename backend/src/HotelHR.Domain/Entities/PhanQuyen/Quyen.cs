namespace HotelHR.Domain.Entities;

/// <summary>
/// Quyền hệ thống – dữ liệu tham chiếu seed từ <see cref="Common.DanhSachQuyen"/>, không tạo/sửa trên UI.
/// </summary>
public class Quyen
{
    /// <summary>Id cố định (không tự tăng).</summary>
    public int Id { get; set; }
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    public required string PhanHe { get; set; }
    /// <summary>Quyền có phân biệt phạm vi Cá nhân / Bộ phận / Toàn khách sạn.</summary>
    public bool CoPhamVi { get; set; }
}
