using HotelHR.Domain.Enums;

namespace HotelHR.Infrastructure.Data.Seed.DuLieuMau;

/// <summary>
/// Ngày lễ mẫu (D4F.1) – lễ dương lịch theo BLLĐ 2019 Điều 112 cho mọi năm, lễ âm lịch (Tết, Giỗ Tổ) tra sẵn 2026–2028.
/// Chỉ dùng cho dữ liệu demo / E2E; HR vẫn phải kiểm lại theo thông báo hằng năm của Nhà nước.
/// </summary>
internal static class NgayLeMau
{
    public static IEnumerable<(DateOnly Ngay, string Ten, LoaiNgayLe Loai)> CuaNam(int nam)
    {
        yield return (new DateOnly(nam, 1, 1), "Tết Dương lịch", LoaiNgayLe.TheoLuat);
        yield return (new DateOnly(nam, 4, 30), "Ngày Chiến thắng", LoaiNgayLe.TheoLuat);
        yield return (new DateOnly(nam, 5, 1), "Quốc tế Lao động", LoaiNgayLe.TheoLuat);
        yield return (new DateOnly(nam, 9, 2), "Quốc khánh", LoaiNgayLe.TheoLuat);
        foreach (var x in AmLich(nam)) yield return x;
    }

    private static IEnumerable<(DateOnly, string, LoaiNgayLe)> AmLich(int nam)
    {
        var (tet, gioTo, quocKhanhKem) = nam switch
        {
            2026 => (new DateOnly(2026, 2, 16), new DateOnly(2026, 4, 26), new DateOnly(2026, 9, 1)),
            2027 => (new DateOnly(2027, 2, 5), new DateOnly(2027, 4, 16), new DateOnly(2027, 9, 3)),
            2028 => (new DateOnly(2028, 1, 25), new DateOnly(2028, 4, 4), new DateOnly(2028, 9, 1)),
            _ => (default(DateOnly), default(DateOnly), default(DateOnly)),
        };
        if (tet == default) yield break;
        for (var i = 0; i < 5; i++) yield return (tet.AddDays(i), "Tết Âm lịch", LoaiNgayLe.TheoLuat);
        yield return (gioTo, "Giỗ Tổ Hùng Vương", LoaiNgayLe.TheoLuat);
        if (gioTo.DayOfWeek == DayOfWeek.Sunday) yield return (gioTo.AddDays(1), "Nghỉ bù Giỗ Tổ Hùng Vương", LoaiNgayLe.NghiBuLe);
        yield return (quocKhanhKem, "Quốc khánh (ngày liền kề)", LoaiNgayLe.TheoLuat);
    }
}
