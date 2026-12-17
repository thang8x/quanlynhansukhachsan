namespace HotelHR.Tests.Common;

/// <summary>Cấu hình 3 tài khoản demo giống appsettings.Development.json (dạng key phẳng của IConfiguration).</summary>
public static class TaiKhoanDemo
{
    public const string MatKhau = "Demo@12345";

    public static readonly (string TenDangNhap, string VaiTro)[] DanhSach =
        [("hr.demo", "HR"), ("tbp.demo", "TruongBoPhan"), ("nv.demo", "NhanVien")];

    public static Dictionary<string, string?> CauHinh()
    {
        var cfg = new Dictionary<string, string?>();
        for (var i = 0; i < DanhSach.Length; i++)
        {
            cfg[$"Seed:TaiKhoanMau:{i}:TenDangNhap"] = DanhSach[i].TenDangNhap;
            cfg[$"Seed:TaiKhoanMau:{i}:HoTen"] = $"Demo {DanhSach[i].VaiTro}";
            cfg[$"Seed:TaiKhoanMau:{i}:MatKhau"] = MatKhau;
            cfg[$"Seed:TaiKhoanMau:{i}:VaiTro:0"] = DanhSach[i].VaiTro;
        }
        return cfg;
    }
}
