namespace HotelHR.Domain.Entities;

/// <summary>Nhật ký đăng nhập (chỉ ghi thêm, không sửa/xóa) – phục vụ giám sát bảo mật.</summary>
public class NhatKyDangNhap
{
    public long Id { get; set; }
    /// <summary>Null khi tên đăng nhập không tồn tại.</summary>
    public int? NguoiDungId { get; set; }
    public required string TenDangNhap { get; set; }
    /// <summary>Thời điểm (UTC).</summary>
    public DateTime ThoiDiem { get; set; }
    public bool ThanhCong { get; set; }
    /// <summary>Mã lỗi: DANG_NHAP_THAT_BAI, TAI_KHOAN_BI_KHOA…</summary>
    public string? LyDoThatBai { get; set; }
    public string? DiaChiIP { get; set; }
    public string? UserAgent { get; set; }
}
