using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>File đính kèm hồ sơ nhân viên (CV, bằng cấp, giấy khám sức khỏe…).</summary>
public class TaiLieu : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public LoaiTaiLieu Loai { get; set; }
    public required string TenFile { get; set; }
    /// <summary>Đường dẫn lưu trữ (local/blob), không lưu nội dung file trong DB.</summary>
    public required string DuongDan { get; set; }
    public string? KieuNoiDung { get; set; }
    public long KichThuoc { get; set; }
    public string? MoTa { get; set; }
}
