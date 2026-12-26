using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>
/// Engine ngày công – hàm thuần (module-5/02 §4): ghép log vào / ra theo cửa sổ, phút muộn / sớm theo dung sai,
/// giờ làm / đêm / OT phát sinh, trạng thái và số công. Trả <c>null</c> khi chưa tính được (ngày chưa tới, đang
/// trong ca) hoặc dòng không sinh ngày công (ca nghỉ không rơi vào ngày lễ).
/// </summary>
public static class TinhNgayCong
{
    private static readonly TimeSpan MotPhut = TimeSpan.FromMinutes(1);

    public static KetQuaNgayCong? Tinh(DauVaoNgayCong v, ThamSoChamCong t)
    {
        var khoang = GioCa.Tinh(v.Ca, v.Ngay);
        if (khoang.BatDau is not { } b || khoang.KetThuc is not { } e)
            return v.LaNgayLe ? NghiLe(v) : null;
        if (v.BayGio < e.AddMinutes(t.RaSauPhut)) return null;

        var nuaNgay = v.Nghi is { Buoi: not BuoiNghi.CaNgay };
        var giua = b + (e - b) / 2;
        var b2 = v.Nghi?.Buoi == BuoiNghi.Sang ? giua : b;
        var e2 = v.Nghi?.Buoi == BuoiNghi.Chieu ? giua : e;

        var log = BoTrung(v.Log);
        var (vao, ra) = GhepLog(log, b2, e2, t);
        var muon = vao is { } x ? TruDungSai(SoPhut(b2, x), v.DungSaiDiMuonPhut, t) : 0;
        var som = ra is { } y ? TruDungSai(SoPhut(y, e2), v.DungSaiVeSomPhut, t) : 0;
        var (gioLam, gioDem) = vao is { } vv && ra is { } rr ? GioLam(v.Ca, khoang, b, e, vv, rr, b2, e2, t) : (0m, 0m);
        var otPhatSinh = OTPhatSinh(b, e, vao, ra, t);

        var trangThai = (vao, ra) switch
        {
            (null, null) => TrangThaiNgayCong.VangKhongPhep,
            (null, _) or (_, null) => TrangThaiNgayCong.ThieuCham,
            _ when muon > 0 => TrangThaiNgayCong.DiMuon,
            _ when som > 0 => TrangThaiNgayCong.VeSom,
            _ => TrangThaiNgayCong.DuCong,
        };
        var du = vao is not null && ra is not null;
        var q = v.Ca.SoCongQuyDoi;
        decimal soCong, soCongNghi;
        var canhBao = new List<string>();

        if (v.LaNgayLe)
        {
            soCong = 0m;
            soCongNghi = 1m;
            if (du && v.GioOTCongNhan < GioCa.GioChuan(v.Ca)) canhBao.Add(MaCanhBaoNgayCong.LamLeChuaPhieu);
        }
        else if (v.Nghi is { Buoi: BuoiNghi.CaNgay } nghi)
        {
            return new KetQuaNgayCong(vao, ra, 0, 0, gioLam, gioDem, otPhatSinh, 0m, q,
                nghi.Nhom == LoaiNghi.NghiBu ? TrangThaiNgayCong.NghiBu : TrangThaiNgayCong.NghiPhep, v.GioOTCongNhan, []);
        }
        else if (nuaNgay)
        {
            soCong = du ? LamTron(q * 0.5m) : 0m;
            soCongNghi = LamTron(q * 0.5m);
        }
        else
        {
            soCong = du ? q : 0m;
            soCongNghi = 0m;
        }
        return new KetQuaNgayCong(vao, ra, muon, som, gioLam, gioDem, otPhatSinh, soCong, soCongNghi, trangThai,
            v.GioOTCongNhan, canhBao);
    }

    /// <summary>Ca nghỉ / không có ca rơi vào ngày lễ ⇒ <c>NghiLe</c>, công lễ 1 (log không xét).</summary>
    private static KetQuaNgayCong NghiLe(DauVaoNgayCong v) =>
        new(null, null, 0, 0, 0m, 0m, 0m, 0m, 1m, TrangThaiNgayCong.NghiLe, v.GioOTCongNhan, []);

    /// <summary>Sắp xếp, bỏ log trùng trong ±1 phút (02 §11).</summary>
    public static List<DateTime> BoTrung(IReadOnlyList<DateTime> log)
    {
        var kq = new List<DateTime>(log.Count);
        foreach (var l in log.Order())
            if (kq.Count == 0 || l - kq[^1] > MotPhut) kq.Add(l);
        return kq;
    }

    /// <summary>02 §4.2: vào = log nhỏ nhất ∈ WV; ra = log lớn nhất ∈ WR và &gt; vào; một log thuộc cả hai ⇒ gán theo mốc gần.</summary>
    public static (DateTime? Vao, DateTime? Ra) GhepLog(List<DateTime> log, DateTime b, DateTime e, ThamSoChamCong t)
    {
        var wv = log.Where(l => l >= b.AddMinutes(-t.VaoTruocPhut) && l <= b.AddMinutes(t.VaoSauPhut)).ToList();
        var wr = log.Where(l => l >= e.AddMinutes(-t.RaTruocPhut) && l <= e.AddMinutes(t.RaSauPhut)).ToList();
        var hop = wv.Union(wr).ToList();
        if (hop.Count == 1 && wv.Count == 1 && wr.Count == 1)
        {
            var l = hop[0];
            return (l - b).Duration() <= (l - e).Duration() ? (l, null) : (null, l);
        }
        DateTime? vao = wv.Count > 0 ? wv.Min() : null;
        var ungVienRa = wr.Where(l => vao is null || l > vao).ToList();
        DateTime? ra = ungVienRa.Count > 0 ? ungVienRa.Max() : null;
        return (vao, ra);
    }

    private static int SoPhut(DateTime tu, DateTime den) => den > tu ? (int)(den - tu).TotalMinutes : 0;

    private static int TruDungSai(int phut, int dungSai, ThamSoChamCong t) =>
        phut <= dungSai ? 0 : t.TruToanBoKhiVuotDungSai ? phut : phut - dungSai;

    /// <summary>
    /// Giờ làm = Σ |[vào, ra] ∩ đoạn ∩ [B', E']| − nghỉ giữa ca không tính công khi khoảng làm phủ trọn quãng nghỉ
    /// (quãng nghỉ đặt giữa ca: [giữa − p/2, giữa + p/2] trên đoạn chứa điểm giữa). Giờ đêm = phần giao khung đêm.
    /// </summary>
    private static (decimal Gio, decimal Dem) GioLam(CaDuLieu ca, KhoangCa k, DateTime b, DateTime e, DateTime vao,
        DateTime ra, DateTime b2, DateTime e2, ThamSoChamCong t)
    {
        var tu = Max(vao, b2);
        var den = Min(ra, e2);
        var lam = k.Doan.Select(d => (Tu: Max(d.Tu, tu), Den: Min(d.Den, den))).Where(x => x.Den > x.Tu).ToList();
        var phut = lam.Sum(x => (x.Den - x.Tu).TotalMinutes);
        if (!ca.NghiGiuaCaTinhCong && ca.PhutNghiGiuaCa > 0)
        {
            var giua = b + (e - b) / 2;
            var nghiTu = giua.AddMinutes(-ca.PhutNghiGiuaCa / 2d);
            var nghiDen = nghiTu.AddMinutes(ca.PhutNghiGiuaCa);
            if (lam.Any(x => x.Tu <= nghiTu && x.Den >= nghiDen)) phut -= ca.PhutNghiGiuaCa;
        }
        var dem = lam.Sum(x => PhutDem(x.Tu, x.Den, t.DemTu, t.DemDen));
        return (Gio(Math.Max(0, phut)), Gio(dem));
    }

    /// <summary>02 §4.3: (B − vào)⁺ + (ra − E)⁺, tổng &lt; ngưỡng ⇒ 0.</summary>
    private static decimal OTPhatSinh(DateTime b, DateTime e, DateTime? vao, DateTime? ra, ThamSoChamCong t)
    {
        var phut = (vao is { } v && v < b ? (b - v).TotalMinutes : 0) + (ra is { } r && r > e ? (r - e).TotalMinutes : 0);
        return phut < t.OTPhatSinhToiThieuPhut ? 0m : Gio(phut);
    }

    private static double PhutDem(DateTime tu, DateTime den, TimeOnly demTu, TimeOnly demDen)
    {
        var phut = 0d;
        for (var ngay = DateOnly.FromDateTime(tu).AddDays(-1); ngay <= DateOnly.FromDateTime(den); ngay = ngay.AddDays(1))
        {
            var a = ngay.ToDateTime(demTu);
            var z = ngay.ToDateTime(demDen);
            if (z <= a) z = z.AddDays(1);
            var g = (Min(den, z) - Max(tu, a)).TotalMinutes;
            if (g > 0) phut += g;
        }
        return phut;
    }

    private static decimal Gio(double phut) => Math.Round((decimal)phut / 60m, 2, MidpointRounding.AwayFromZero);
    private static decimal LamTron(decimal x) => Math.Round(x, 2, MidpointRounding.AwayFromZero);
    private static DateTime Max(DateTime a, DateTime b) => a > b ? a : b;
    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;
}
