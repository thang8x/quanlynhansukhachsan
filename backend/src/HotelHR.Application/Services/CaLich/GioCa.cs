namespace HotelHR.Application.Services.CaLich;

/// <summary>Một đoạn giờ khai báo của ca (giờ địa phương, kết thúc ≤ bắt đầu ⇒ qua nửa đêm).</summary>
public sealed record DoanGioCa(int ThuTu, TimeOnly GioBatDau, TimeOnly GioKetThuc);

/// <summary>Dữ liệu ca cần cho tính toán thuần (không phụ thuộc EF).</summary>
public sealed record CaDuLieu(
    bool LaCaNghi, IReadOnlyList<DoanGioCa> DoanGio, int PhutNghiGiuaCa, bool NghiGiuaCaTinhCong, decimal SoCongQuyDoi);

/// <summary>Một đoạn đã đặt lên trục thời gian thực (giờ địa phương).</summary>
public sealed record KhoangDoan(DateTime Tu, DateTime Den);

/// <summary>Khoảng thực của ca trong một ngày: B = đầu đoạn 1, E = cuối đoạn cuối (null với ca nghỉ).</summary>
public sealed record KhoangCa(DateOnly Ngay, IReadOnlyList<KhoangDoan> Doan)
{
    public DateTime? BatDau => Doan.Count > 0 ? Doan[0].Tu : null;
    public DateTime? KetThuc => Doan.Count > 0 ? Doan[^1].Den : null;
    public bool QuaNuaDem => KetThuc is { } e && DateOnly.FromDateTime(e) > Ngay && e.TimeOfDay > TimeSpan.Zero;
}

/// <summary>
/// Hàm thuần về giờ của ca (module-5/02 §2): đặt đoạn lên trục thời gian theo ngày, giờ chuẩn, giờ đêm, kiểm hợp lệ.
/// Ca qua đêm thuộc ngày bắt đầu; đoạn 2 luôn nằm sau đoạn 1.
/// </summary>
public static class GioCa
{
    public const int SoDoanToiDa = 2;
    private const decimal NguongLechCong = 0.1m;
    private static readonly TimeSpan MotNgay = TimeSpan.FromDays(1);

    /// <summary>Trả mã lỗi (E8002 / E8003 / E8008) nếu ca không hợp lệ, null nếu hợp lệ.</summary>
    public static string? KiemTra(CaDuLieu ca)
    {
        if (ca.LaCaNghi) return ca.DoanGio.Count == 0 ? null : MaLoiCaLich.CaNghiCoDoanGio;
        if (ca.DoanGio.Count == 0) return MaLoiCaLich.CaNghiCoDoanGio;
        if (ca.DoanGio.Count > SoDoanToiDa) return MaLoiCaLich.DoanGioChongNhau;
        var ds = SapXep(ca.DoanGio);
        if (ds.Any(d => d.GioBatDau == d.GioKetThuc)) return MaLoiCaLich.DoanGioChongNhau;
        if (ds.Count == 2 && ChongTrenDongHo(ds[0], ds[1])) return MaLoiCaLich.DoanGioChongNhau;
        var k = DatLenTruc(ds, new DateOnly(2000, 1, 1));
        return k[^1].Den - k[0].Tu > MotNgay ? MaLoiCaLich.CaVuot24Gio : null;
    }

    /// <summary>Đặt các đoạn của ca lên trục thời gian của ngày <paramref name="ngay"/>. Ca không hợp lệ ⇒ ném lỗi.</summary>
    public static KhoangCa Tinh(CaDuLieu ca, DateOnly ngay)
    {
        if (KiemTra(ca) is { } loi)
            throw new InvalidOperationException($"Ca không hợp lệ ({loi}).");
        return ca.LaCaNghi ? new KhoangCa(ngay, []) : new KhoangCa(ngay, DatLenTruc(SapXep(ca.DoanGio), ngay));
    }

    /// <summary>Giờ chuẩn = tổng thời lượng đoạn − nghỉ giữa ca không tính công (≥ 0, làm tròn 2 chữ số).</summary>
    public static decimal GioChuan(CaDuLieu ca)
    {
        if (ca.LaCaNghi || ca.DoanGio.Count == 0) return 0m;
        var phut = DatLenTruc(SapXep(ca.DoanGio), new DateOnly(2000, 1, 1)).Sum(d => (d.Den - d.Tu).TotalMinutes);
        if (!ca.NghiGiuaCaTinhCong) phut -= ca.PhutNghiGiuaCa;
        return Math.Round((decimal)Math.Max(0, phut) / 60m, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Số giờ của các đoạn rơi vào khung đêm [<paramref name="demTu"/>, <paramref name="demDen"/>).</summary>
    public static decimal GioDem(CaDuLieu ca, TimeOnly demTu, TimeOnly demDen)
    {
        if (ca.LaCaNghi || ca.DoanGio.Count == 0) return 0m;
        var goc = new DateOnly(2000, 1, 2);
        var doan = DatLenTruc(SapXep(ca.DoanGio), goc);
        var phut = 0d;
        for (var lech = -1; lech <= 2; lech++)
        {
            var ngayDem = goc.AddDays(lech);
            var tu = ngayDem.ToDateTime(demTu);
            var den = ngayDem.ToDateTime(demDen);
            if (den <= tu) den = den.Add(MotNgay);
            phut += doan.Sum(d => GiaoPhut(d.Tu, d.Den, tu, den));
        }
        return Math.Round((decimal)phut / 60m, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>W8001: |số công quy đổi − giờ chuẩn / 8| &gt; 0,1 (bỏ qua ca nghỉ).</summary>
    public static bool LechCongQuyDoi(CaDuLieu ca) =>
        !ca.LaCaNghi && Math.Abs(ca.SoCongQuyDoi - GioChuan(ca) / 8m) > NguongLechCong;

    private static List<DoanGioCa> SapXep(IReadOnlyList<DoanGioCa> ds) => [.. ds.OrderBy(d => d.ThuTu)];

    /// <summary>Đoạn sau bắt đầu ở thời điểm sớm nhất ≥ kết thúc đoạn trước có giờ trùng giờ khai báo.</summary>
    private static List<KhoangDoan> DatLenTruc(IReadOnlyList<DoanGioCa> ds, DateOnly ngay)
    {
        var kq = new List<KhoangDoan>(ds.Count);
        DateTime? truoc = null;
        foreach (var d in ds)
        {
            var tu = (truoc is { } t ? DateOnly.FromDateTime(t) : ngay).ToDateTime(d.GioBatDau);
            if (truoc is { } t2 && tu < t2) tu = tu.Add(MotNgay);
            var den = DateOnly.FromDateTime(tu).ToDateTime(d.GioKetThuc);
            if (den <= tu) den = den.Add(MotNgay);
            kq.Add(new KhoangDoan(tu, den));
            truoc = den;
        }
        return kq;
    }

    /// <summary>Hai đoạn chồng nhau trên vòng đồng hồ 24h (đoạn 2 bắt đầu trong đoạn 1 hoặc bao đầu đoạn 1).</summary>
    private static bool ChongTrenDongHo(DoanGioCa a, DoanGioCa b) =>
        TrongDoan(b.GioBatDau, a) || TrongDoan(a.GioBatDau, b);

    private static bool TrongDoan(TimeOnly t, DoanGioCa d) =>
        d.GioBatDau < d.GioKetThuc
            ? t >= d.GioBatDau && t < d.GioKetThuc
            : t >= d.GioBatDau || t < d.GioKetThuc;

    private static double GiaoPhut(DateTime aTu, DateTime aDen, DateTime bTu, DateTime bDen)
    {
        var tu = aTu > bTu ? aTu : bTu;
        var den = aDen < bDen ? aDen : bDen;
        return den > tu ? (den - tu).TotalMinutes : 0;
    }
}
