using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Tệp đính kèm hồ sơ ứng viên (CV…). Khi tiếp nhận, <see cref="TaiLieu"/> trỏ cùng <see cref="DuongDan"/>.</summary>
public class HoSoTuyenDungTep : BaseEntity
{
    public int HoSoTuyenDungId { get; set; }
    public HoSoTuyenDung HoSoTuyenDung { get; set; } = null!;

    public LoaiTaiLieu Loai { get; set; }
    public required string TenFile { get; set; }
    public required string DuongDan { get; set; }
    public string? KieuNoiDung { get; set; }
    public long KichThuoc { get; set; }
}
