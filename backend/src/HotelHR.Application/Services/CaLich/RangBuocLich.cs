using System.Globalization;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

/// <summary>
/// Kiểm ràng buộc lịch RB-01…RB-13 (module-5/02 §3.5) – hàm thuần trên <see cref="DuLieuRangBuoc"/> đã nạp.
/// Thay đổi được chồng lên lịch hiện có; chỉ báo vi phạm của ô cần kiểm (ô thay đổi, hoặc mọi ô trong khoảng khi kiểm toàn bộ).
/// </summary>
public static class RangBuocLich
{
    private const int NgayToiThieuKhongCaThang = 4;
    /// <summary>BO làm 5 ngày / tuần (40h) – quá ⇒ RB-13 W8043.</summary>
    private const int SoNgayHcTuanToiDa = 5;

    /// <param name="thayDoi">Ô thay đổi (rỗng khi chỉ kiểm lịch hiện có).</param>
    /// <param name="khoang">Khi khác null: kiểm mọi ô có ca của các NV trong khoảng (lưới lịch, công bố).</param>
    public static IReadOnlyList<ViPhamRangBuoc> Kiem(DuLieuRangBuoc d, IReadOnlyCollection<OLichDuKien> thayDoi,
        (DateOnly Tu, DateOnly Den)? khoang = null)
    {
        var lich = Chong(d, thayDoi);
        var o = new List<(int Nv, DateOnly Ngay)>();
        if (khoang is { } k)
            o.AddRange(lich.Keys.Where(x => x.Item2 >= k.Tu && x.Item2 <= k.Den && d.NhanVien.ContainsKey(x.Item1)));
        o.AddRange(thayDoi.Select(t => (t.NhanVienId, t.Ngay)));
        var oKiem = o.Distinct().OrderBy(x => x.Nv).ThenBy(x => x.Ngay).ToList();

        var kq = new List<ViPhamRangBuoc>();
        foreach (var (nv, ngay) in oKiem)
        {
            if (thayDoi.Any(t => t.NhanVienId == nv && t.Ngay == ngay) && TrongKyChot(d, ngay))
                kq.Add(new(MaRangBuoc.KyDaChot, MucRangBuoc.Chan, "E7005", nv, ngay, null));
            if (!lich.TryGetValue((nv, ngay), out var dong) || !d.Ca.TryGetValue(dong.CaId, out var ca)) continue;
            KiemO(d, lich, nv, ngay, dong, ca, kq);
        }
        KiemTheoNhom(d, lich, oKiem, kq);
        if (khoang is { } kd) KiemDinhBien(d, lich, kd.Tu, kd.Den, kq);
        else if (thayDoi.Count > 0) KiemDinhBien(d, lich, thayDoi.Min(t => t.Ngay), thayDoi.Max(t => t.Ngay), kq);
        return kq;
    }

    /// <summary>Lịch hiện có chồng thay đổi (CaId null ⇒ xóa ô).</summary>
    public static Dictionary<(int, DateOnly), OLichCo> Chong(DuLieuRangBuoc d, IEnumerable<OLichDuKien> thayDoi)
    {
        var lich = d.Lich.ToDictionary(x => x.Key, x => x.Value);
        foreach (var t in thayDoi)
        {
            if (t.CaId is int caId)
                lich[(t.NhanVienId, t.Ngay)] = new OLichCo(caId, lich.TryGetValue((t.NhanVienId, t.Ngay), out var c) ? c.BoPhanLamViecId : null);
            else lich.Remove((t.NhanVienId, t.Ngay));
        }
        return lich;
    }

    private static void KiemO(DuLieuRangBuoc d, Dictionary<(int, DateOnly), OLichCo> lich, int nv, DateOnly ngay,
        OLichCo dong, CaRangBuoc ca, List<ViPhamRangBuoc> kq)
    {
        var thongTin = d.NhanVien.GetValueOrDefault(nv);
        var boPhan = dong.BoPhanLamViecId ?? thongTin?.BoPhanId;
        if (ca.BoPhanId is int bpCa && bpCa != boPhan)
            kq.Add(new(MaRangBuoc.CaKhacBoPhan, MucRangBuoc.Chan, "E8039", nv, ngay, ca.Id));
        if (thongTin is not null && SaiNhom(thongTin.NhomLaoDong, ca, d.NgayLe.Contains(ngay)))
            kq.Add(new(MaRangBuoc.SaiNhomLaoDong, MucRangBuoc.Chan, "E8044", nv, ngay, ca.Id));
        if (ca.LaCaNghi) return;

        if (thongTin is not null && (ngay < thongTin.NgayVaoLam || thongTin.NgayNghiViec is DateOnly n && ngay > n))
            kq.Add(new(MaRangBuoc.NgoaiThoiGianLamViec, MucRangBuoc.Chan, "E8033", nv, ngay, ca.Id));
        if (!d.HopDong.Any(h => h.NhanVienId == nv && h.Tu <= ngay && (h.Den is not DateOnly den || den >= ngay)))
            kq.Add(new(MaRangBuoc.KhongCoHopDong, MucRangBuoc.Chan, "E8034", nv, ngay, ca.Id));
        if (d.NghiCoDon.TryGetValue((nv, ngay), out var buoi))
            kq.Add(buoi == BuoiNghi.CaNgay
                ? new(MaRangBuoc.TrungNghiPhep, MucRangBuoc.Chan, "E8032", nv, ngay, ca.Id)
                : new(MaRangBuoc.TrungNghiPhep, MucRangBuoc.CanhBao, "W8032", nv, ngay, ca.Id));

        var nay = GioCa.Tinh(ca.DuLieu, ngay);
        foreach (var lech in new[] { -1, 1 })
        {
            var ke = ngay.AddDays(lech);
            if (!lich.TryGetValue((nv, ke), out var dk) || !d.Ca.TryGetValue(dk.CaId, out var caKe) || caKe.LaCaNghi) continue;
            var khac = GioCa.Tinh(caKe.DuLieu, ke);
            var (truoc, sau) = lech < 0 ? (khac, nay) : (nay, khac);
            if (truoc.KetThuc > sau.BatDau)
                kq.Add(new(MaRangBuoc.ChongCa, MucRangBuoc.Chan, "E8030", nv, ngay, ca.Id, [Ngay(ke)]));
            else if ((decimal)(sau.BatDau!.Value - truoc.KetThuc!.Value).TotalHours < d.ThamSo.NghiGiuaCaToiThieuGio)
                kq.Add(new(MaRangBuoc.NghiGiuaCa, MucRangBuoc.Chan, "E8031", nv, ngay, ca.Id,
                    [Ngay(ke), ((decimal)(sau.BatDau.Value - truoc.KetThuc.Value).TotalHours).ToString("0.#", CultureInfo.InvariantCulture)]));
        }
    }

    /// <summary>RB-06 (một lần / NV), RB-07 (một lần / NV / tuần ISO, tháng), RB-08 (một lần / NV / tháng).</summary>
    private static void KiemTheoNhom(DuLieuRangBuoc d, Dictionary<(int, DateOnly), OLichCo> lich,
        IReadOnlyList<(int Nv, DateOnly Ngay)> oKiem, List<ViPhamRangBuoc> kq)
    {
        bool LaCaLam((int, DateOnly) k) => lich.TryGetValue(k, out var x) && d.Ca.TryGetValue(x.CaId, out var c) && !c.LaCaNghi;
        bool LaCaHc((int, DateOnly) k) => lich.TryGetValue(k, out var x) && d.Ca.TryGetValue(x.CaId, out var c) && c.LaCaHanhChinh;
        foreach (var nhom in oKiem.Where(x => LaCaLam((x.Nv, x.Ngay))).GroupBy(x => x.Nv))
        {
            var nv = nhom.Key;
            if (d.ChungChiHetHanSomNhat.TryGetValue(nv, out var het) && het < nhom.Max(x => x.Ngay))
                kq.Add(new(MaRangBuoc.ChungChiHetHan, MucRangBuoc.CanhBao, "W8035", nv, nhom.First(x => x.Ngay > het).Ngay, null, [Ngay(het)]));
            var laBo = d.NhanVien.GetValueOrDefault(nv)?.NhomLaoDong == NhomLaoDong.BO;
            foreach (var tuan in nhom.GroupBy(x => DauTuan(x.Ngay)))
            {
                if (KhoangNghiDaiNhat(d, lich, nv, tuan.Key) < (double)d.ThamSo.NghiTuanToiThieuGio)
                    kq.Add(new(MaRangBuoc.NghiTuan, MucRangBuoc.CanhBao, "W8036", nv, tuan.Max(x => x.Ngay), null));
                if (laBo && Enumerable.Range(0, 7).Count(i => LaCaHc((nv, tuan.Key.AddDays(i)))) > SoNgayHcTuanToiDa)
                    kq.Add(new(MaRangBuoc.BoVuotNgayHcTuan, MucRangBuoc.CanhBao, "W8043", nv, tuan.Max(x => x.Ngay), null));
            }
            foreach (var thang in nhom.GroupBy(x => (x.Ngay.Year, x.Ngay.Month)))
            {
                var soNgay = DateTime.DaysInMonth(thang.Key.Year, thang.Key.Month);
                var dau = new DateOnly(thang.Key.Year, thang.Key.Month, 1);
                var co = Enumerable.Range(0, soNgay).Count(i => LaCaLam((nv, dau.AddDays(i))));
                if (soNgay - co < NgayToiThieuKhongCaThang && !kq.Any(v => v.Ma == MaRangBuoc.NghiTuan && v.NhanVienId == nv
                        && v.Ngay is { } vn && vn.Month == thang.Key.Month))
                    kq.Add(new(MaRangBuoc.NghiTuan, MucRangBuoc.CanhBao, "W8036", nv, thang.Max(x => x.Ngay), null));
                if (d.GioOTThang.GetValueOrDefault((nv, thang.Key.Year, thang.Key.Month)) >= d.ThamSo.TranOTThang
                    && d.ThamSo.TranOTThang > 0)
                    kq.Add(new(MaRangBuoc.TranOT, MucRangBuoc.CanhBao, "W8037", nv, thang.Min(x => x.Ngay), null));
            }
        }
    }

    /// <summary>Khoảng trống dài nhất (giờ) giữa các ca làm trong tuần [T2 00:00, T2 sau 00:00).</summary>
    private static double KhoangNghiDaiNhat(DuLieuRangBuoc d, Dictionary<(int, DateOnly), OLichCo> lich, int nv, DateOnly dauTuan)
    {
        var bd = dauTuan.ToDateTime(TimeOnly.MinValue);
        var kt = bd.AddDays(7);
        var doan = new List<(DateTime Tu, DateTime Den)>();
        for (var i = -1; i < 7; i++)
        {
            var ngay = dauTuan.AddDays(i);
            if (lich.TryGetValue((nv, ngay), out var x) && d.Ca.TryGetValue(x.CaId, out var c) && !c.LaCaNghi)
                doan.AddRange(GioCa.Tinh(c.DuLieu, ngay).Doan.Select(k => (k.Tu, k.Den)));
        }
        var moc = bd;
        var dai = 0d;
        foreach (var (tu, den) in doan.Where(k => k.Den > bd && k.Tu < kt).OrderBy(k => k.Tu))
        {
            if (tu > moc) dai = Math.Max(dai, (tu - moc).TotalHours);
            if (den > moc) moc = den;
        }
        return Math.Max(dai, (kt - moc).TotalHours);
    }

    /// <summary>RB-09 theo bộ phận làm việc × ngày × ca (chỉ ca có định biên &gt; 0).</summary>
    private static void KiemDinhBien(DuLieuRangBuoc d, Dictionary<(int, DateOnly), OLichCo> lich, DateOnly tu, DateOnly den,
        List<ViPhamRangBuoc> kq)
    {
        if (d.DinhBien.LaRong) return;
        var dem = lich.Where(x => x.Key.Item2 >= tu && x.Key.Item2 <= den)
            .Select(x => (BoPhan: x.Value.BoPhanLamViecId ?? d.NhanVien.GetValueOrDefault(x.Key.Item1)?.BoPhanId, Ngay: x.Key.Item2, x.Value.CaId))
            .Where(x => x.BoPhan is not null)
            .GroupBy(x => (x.BoPhan!.Value, x.Ngay, x.CaId)).ToDictionary(g => g.Key, g => g.Count());
        for (var ngay = tu; ngay <= den; ngay = ngay.AddDays(1))
        {
            foreach (var (bp, caId, toiThieu) in d.DinhBien.TheoNgay(ngay, d.NgayLe))
            {
                var co = dem.GetValueOrDefault((bp, ngay, caId));
                if (co < toiThieu)
                    kq.Add(new(MaRangBuoc.DinhBien, MucRangBuoc.CanhBao, "W8038", null, ngay, caId,
                        [co.ToString(CultureInfo.InvariantCulture), toiThieu.ToString(CultureInfo.InvariantCulture)]));
            }
        }
    }

    /// <summary>
    /// RB-12 (D-M5-16): BO chỉ nhận ca hành chính hoặc ca nghỉ, ngày lễ chỉ ca nghỉ; NV xoay ca không nhận ca hành chính.
    /// </summary>
    public static bool SaiNhom(NhomLaoDong nhom, CaRangBuoc ca, bool laNgayLe) => nhom switch
    {
        NhomLaoDong.BO => !ca.LaCaNghi && (!ca.LaCaHanhChinh || laNgayLe),
        _ => ca.LaCaHanhChinh,
    };

    private static bool TrongKyChot(DuLieuRangBuoc d, DateOnly ngay) => d.KyDaChot.Any(k => k.Tu <= ngay && ngay <= k.Den);

    public static DateOnly DauTuan(DateOnly ngay) => ngay.AddDays(-(((int)ngay.DayOfWeek + 6) % 7));

    private static string Ngay(DateOnly d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
