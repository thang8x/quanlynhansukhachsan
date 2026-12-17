namespace HotelHR.Domain.Common;

/// <summary>Tên vai trò dùng cho phân quyền (PRD §2).</summary>
public static class VaiTroHeThong
{
    public const string Admin = "Admin";
    public const string HR = "HR";
    public const string TruongBoPhan = "TruongBoPhan";
    public const string KeToan = "KeToan";
    public const string GM = "GM";
    public const string NhanVien = "NhanVien";

    public static readonly IReadOnlyList<string> TatCa = [Admin, HR, TruongBoPhan, KeToan, GM, NhanVien];
}
