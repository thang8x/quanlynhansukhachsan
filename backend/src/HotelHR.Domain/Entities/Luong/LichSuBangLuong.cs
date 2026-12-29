using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Nhật ký thao tác trên bảng lương – chỉ thêm, không sửa / xóa mềm (module-6/03 §3.5).</summary>
public class LichSuBangLuong
{
    public int Id { get; set; }
    /// <summary>FK cascade – không khai báo navigation (bảng lương có global filter soft delete).</summary>
    public int BangLuongId { get; set; }

    public HanhDongBangLuong HanhDong { get; set; }
    public TrangThaiBangLuong? TuTrangThai { get; set; }
    public TrangThaiBangLuong DenTrangThai { get; set; }
    public int NguoiThucHienId { get; set; }
    /// <summary>UTC.</summary>
    public DateTime ThoiDiem { get; set; }
    public string? GhiChu { get; set; }
    /// <summary>JSON (số NV, tổng thực lĩnh, thời gian tính ms…).</summary>
    public string? ThongTinThem { get; set; }
}
