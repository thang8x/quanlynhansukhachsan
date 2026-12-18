namespace HotelHR.Tests.Common;

/// <summary>Cấu hình tài khoản demo giống appsettings.Development.json (dạng key phẳng của IConfiguration).</summary>
public static class TaiKhoanDemo
{
    public const string MatKhau = "Demo@12345";

    public sealed record MucDemo(string TenDangNhap, string VaiTro, bool BatBuocDoiMatKhau = false);

    public static readonly MucDemo[] DanhSach =
    [
        new("hr.demo", "HR"),
        new("tbp.demo", "TruongBoPhan"),
        new("nv.demo", "NhanVien"),
        new("kt.demo", "KeToan"),
        new("gm.demo", "GM"),
        new("moi.demo", "NhanVien", BatBuocDoiMatKhau: true),
    ];

    public static Dictionary<string, string?> CauHinh()
    {
        var cfg = new Dictionary<string, string?>();
        for (var i = 0; i < DanhSach.Length; i++)
        {
            cfg[$"Seed:TaiKhoanMau:{i}:TenDangNhap"] = DanhSach[i].TenDangNhap;
            cfg[$"Seed:TaiKhoanMau:{i}:HoTen"] = $"Demo {DanhSach[i].VaiTro}";
            cfg[$"Seed:TaiKhoanMau:{i}:MatKhau"] = MatKhau;
            cfg[$"Seed:TaiKhoanMau:{i}:VaiTro:0"] = DanhSach[i].VaiTro;
            cfg[$"Seed:TaiKhoanMau:{i}:BatBuocDoiMatKhau"] = DanhSach[i].BatBuocDoiMatKhau.ToString();
        }
        return cfg;
    }
}
