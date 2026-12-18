using System.Globalization;
using System.Text.RegularExpressions;
using HotelHR.Application.Common;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Chuẩn hóa & kiểm tra định dạng trường hồ sơ (SRS §5.1). Lỗi: <c>DU_LIEU_KHONG_HOP_LE</c> nêu tên trường.</summary>
public static partial class DinhDangNhanVien
{
    public const int DoDaiHoTen = 150;
    public const int DoDaiChiTiet = 200;
    public const int DoDaiDiaChi = 500;
    public const int DoDaiEmail = 256;
    public const int DoDaiLyDo = 500;
    public const int DoDaiSoTaiKhoan = 30;
    public const int DoDaiNoiKcbMa = 10;

    /// <summary>Tuổi lao động tối thiểu (BLLĐ 2019 Điều 143) – BR-03.</summary>
    public const int TuoiToiThieu = 15;

    /// <summary>Ngày vào làm không quá hôm nay + N ngày (SRS §5.1).</summary>
    public const int SoNgayVaoLamToiDaTuongLai = 60;

    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    [GeneratedRegex(@"^\d{12}$")] private static partial Regex Cccd();
    [GeneratedRegex(@"^(\d{10}|\d{12})$")] private static partial Regex Mst();
    [GeneratedRegex(@"^\d{10}$")] private static partial Regex Bhxh();
    [GeneratedRegex(@"^(0\d{9,10}|\+84\d{9,10})$")] private static partial Regex SoDienThoaiVn();
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")] private static partial Regex Email();

    /// <summary>"  nguyễn  văn an " → "Nguyễn Văn An".</summary>
    public static string HoTen(string? giaTri)
    {
        var s = KiemTra.BatBuoc(giaTri, "họ tên", DoDaiHoTen);
        return string.Join(' ', s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(t => char.ToUpper(t[0], Vi) + t[1..]));
    }

    public static string? Cccd(string? giaTri) => Khop(giaTri, Cccd(), "Số CCCD phải gồm 12 chữ số.");
    public static string? MaSoThue(string? giaTri) => Khop(giaTri, Mst(), "Mã số thuế phải gồm 10 hoặc 12 chữ số.");
    public static string? MaSoBhxh(string? giaTri) => Khop(giaTri, Bhxh(), "Mã số BHXH phải gồm 10 chữ số.");
    public static string? Email(string? giaTri) =>
        Khop(KiemTra.TuyChon(giaTri, "email", DoDaiEmail), Email(), "Email không đúng định dạng.");

    /// <summary>Bỏ khoảng trắng, dấu chấm, gạch ngang rồi kiểm tra số VN <c>0xxxxxxxxx</c> / <c>+84…</c>.</summary>
    public static string? SoDienThoai(string? giaTri, string tenTruong = "số điện thoại")
    {
        if (string.IsNullOrWhiteSpace(giaTri)) return null;
        var s = new string([.. giaTri.Where(c => !char.IsWhiteSpace(c) && c is not '.' and not '-')]);
        return SoDienThoaiVn().IsMatch(s)
            ? s
            : throw new LoiNghiepVuException(KiemTra.MaLoi, $"{char.ToUpper(tenTruong[0], Vi)}{tenTruong[1..]} không đúng định dạng.");
    }

    /// <summary>Chủ tài khoản mặc định = họ tên không dấu viết hoa (SRS §5.1).</summary>
    public static string ChuTaiKhoanMacDinh(string hoTen) => ChuoiTiengViet.BoDau(hoTen).ToUpperInvariant();

    /// <summary>Tuổi tròn tại ngày <paramref name="ngay"/>.</summary>
    public static int Tuoi(DateOnly ngaySinh, DateOnly ngay)
    {
        var tuoi = ngay.Year - ngaySinh.Year;
        return ngaySinh.AddYears(tuoi) > ngay ? tuoi - 1 : tuoi;
    }

    private static string? Khop(string? giaTri, Regex mau, string thongDiep)
    {
        var s = giaTri?.Trim();
        if (string.IsNullOrEmpty(s)) return null;
        return mau.IsMatch(s) ? s : throw new LoiNghiepVuException(KiemTra.MaLoi, thongDiep);
    }
}
