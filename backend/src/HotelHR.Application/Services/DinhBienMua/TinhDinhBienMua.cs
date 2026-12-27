using HotelHR.Application.Services.CaLich;

namespace HotelHR.Application.Services.DinhBienMua;

/// <summary>Hàm thuần đợt 5F (M5-AN-05 §4): mùa chồng ngày, đề xuất ngày, phân vị, trung vị, hồi quy tuyến tính.</summary>
public static class TinhDinhBienMua
{
    /// <summary>Năm nhuận tham chiếu để so hai mùa lặp hằng năm (đủ 29/02).</summary>
    private static readonly DateOnly NamThamChieu = new(2028, 1, 1);

    /// <summary>Hai mùa có ngày chung (BR-MUA-01) – dùng cho kiểm cùng ưu tiên (E8060).</summary>
    public static bool ChongNhau(MuaTra a, MuaTra b)
    {
        if (!a.LapHangNam && !b.LapHangNam) return a.TuNgay <= b.DenNgay && b.TuNgay <= a.DenNgay;
        if (!a.LapHangNam) return CoNgayChung(a, b);
        if (!b.LapHangNam) return CoNgayChung(b, a);
        for (var d = NamThamChieu; d.Year == NamThamChieu.Year; d = d.AddDays(1))
            if (a.Chua(d) && b.Chua(d)) return true;
        return false;
    }

    private static bool CoNgayChung(MuaTra rieng, MuaTra lap)
    {
        for (var d = rieng.TuNgay; d <= rieng.DenNgay && d.DayNumber - rieng.TuNgay.DayNumber < 366; d = d.AddDays(1))
            if (lap.Chua(d)) return true;
        return false;
    }

    /// <summary>BR-DX-01: max(sàn, ⌈chỉ số × tỉ lệ% ÷ năng suất⌉).</summary>
    public static int DeXuatNgay(int chiSo, decimal tyLePhanTram, decimal nangSuat, int san)
    {
        if (nangSuat <= 0) return san;
        var can = (int)Math.Ceiling(chiSo * tyLePhanTram / 100m / nangSuat);
        return Math.Max(san, can);
    }

    /// <summary>Phân vị p (0–100) theo nội suy tuyến tính giữa hai hạng gần nhất, làm tròn lên số người (BR-DX-02).</summary>
    public static int PhanVi(IReadOnlyList<int> giaTri, int p)
    {
        if (giaTri.Count == 0) return 0;
        var ds = giaTri.OrderBy(x => x).ToList();
        var viTri = (ds.Count - 1) * Math.Clamp(p, 0, 100) / 100m;
        var duoi = (int)Math.Floor(viTri);
        var tren = Math.Min(duoi + 1, ds.Count - 1);
        var v = ds[duoi] + (ds[tren] - ds[duoi]) * (viTri - duoi);
        return (int)Math.Ceiling(v - 0.0000001m);
    }

    public static decimal? TrungVi(IReadOnlyList<decimal> giaTri)
    {
        if (giaTri.Count == 0) return null;
        var ds = giaTri.OrderBy(x => x).ToList();
        var giua = ds.Count / 2;
        return ds.Count % 2 == 1 ? ds[giua] : (ds[giua - 1] + ds[giua]) / 2m;
    }

    /// <summary>Hồi quy tuyến tính bình phương nhỏ nhất y = a + b·x; null khi &lt; 2 điểm hoặc x không đổi.</summary>
    public static (decimal A, decimal B, decimal R2)? HoiQuy(IReadOnlyList<(decimal X, decimal Y)> diem)
    {
        if (diem.Count < 2) return null;
        var tbX = diem.Average(d => d.X);
        var tbY = diem.Average(d => d.Y);
        var sxx = diem.Sum(d => (d.X - tbX) * (d.X - tbX));
        if (sxx == 0) return null;
        var sxy = diem.Sum(d => (d.X - tbX) * (d.Y - tbY));
        var b = sxy / sxx;
        var a = tbY - b * tbX;
        var syy = diem.Sum(d => (d.Y - tbY) * (d.Y - tbY));
        var ssr = diem.Sum(d => { var e = d.Y - (a + b * d.X); return e * e; });
        var r2 = syy == 0 ? 1m : 1m - ssr / syy;
        return (Math.Round(a, 4), Math.Round(b, 4), Math.Round(r2, 4));
    }
}
