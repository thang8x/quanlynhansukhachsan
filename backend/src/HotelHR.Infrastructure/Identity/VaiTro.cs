using HotelHR.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace HotelHR.Infrastructure.Identity;

/// <summary>
/// Vai trò (bảng VaiTro). 6 vai trò hệ thống có Id cố định 1–6 (<see cref="Data.Seed.VaiTroMacDinh"/>);
/// vai trò tự tạo có Id tự tăng. Quyền của vai trò nằm ở bảng VaiTroQuyen.
/// </summary>
public class VaiTro : IdentityRole<int>
{
    public string TenHienThi { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    /// <summary>Vai trò hệ thống: không xóa, không đổi tên mã.</summary>
    public bool LaHeThong { get; set; }
    public int ThuTu { get; set; }
    /// <summary>Nhóm giao diện của vai trò (PRD §2.1); người nhiều vai trò lấy nhóm cao nhất.</summary>
    public NhomGiaoDien NhomGiaoDien { get; set; } = NhomGiaoDien.NhanVien;
}
