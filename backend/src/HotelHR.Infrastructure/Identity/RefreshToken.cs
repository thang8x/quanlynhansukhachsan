namespace HotelHR.Infrastructure.Identity;

/// <summary>Refresh token đã phát hành. Chỉ lưu giá trị băm SHA-256, không lưu token gốc.</summary>
public class RefreshToken
{
    public int Id { get; set; }
    public int NguoiDungId { get; set; }
    public NguoiDung NguoiDung { get; set; } = null!;
    public required string TokenHash { get; set; }
    public DateTime TaoLuc { get; set; }
    public DateTime HetHanLuc { get; set; }
    public DateTime? ThuHoiLuc { get; set; }
}
