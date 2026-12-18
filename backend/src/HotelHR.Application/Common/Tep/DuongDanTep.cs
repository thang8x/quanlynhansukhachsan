namespace HotelHR.Application.Common.Tep;

/// <summary>URL tải tệp qua endpoint có kiểm quyền <c>GET /tep/{loai}/{id}</c> (D5).</summary>
public static class DuongDanTep
{
    public const string AnhDaiDienLoai = "anh-dai-dien";

    public static string Tep(string loai, int id) => $"/tep/{loai}/{id}";
    public static string AnhDaiDien(int nhanVienId) => Tep(AnhDaiDienLoai, nhanVienId);
}
