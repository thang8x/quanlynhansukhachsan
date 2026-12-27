using System.Diagnostics;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

/// <summary>
/// Bộ giải phân ca tự động (M5-AN-06 §5, BR-TD-01..06): tham lam theo độ khó (đêm &gt; cuối tuần / lễ &gt; còn lại) + hoán đổi cục bộ
/// cân bằng ca đêm / cuối tuần. Ràng buộc cứng kiểm nhanh ở đây, rồi chạy lại <see cref="RangBuocLich.Kiem"/> trên kết quả làm lưới
/// an toàn: ô còn ⛔ bị bỏ (không bao giờ ghi vi phạm cứng). Hàm thuần, tất định.
/// </summary>
public static class PhanCaTuDong
{
    private const int PhatNgayThu7 = 1000;
    private const int PhatCaDem = 10;
    private const int PhatCuoiTuan = 5;
    private const int PhatDoiCa = 2;
    private const int ThuongNen = 3;
    private const int PhatNenNghi = 4;
    private const int SoVongCaiThien = 20;

    public static KetQuaGiaiPhanCa Giai(DauVaoPhanCaTuDong v)
    {
        var dongHo = Stopwatch.StartNew();
        var d = v.DuLieu;
        var g = new TrangThaiGiai(v);
        var ngays = Enumerable.Range(0, v.DenNgay.DayNumber - v.TuNgay.DayNumber + 1).Select(i => v.TuNgay.AddDays(i)).ToList();

        // Nhu cầu định biên theo ngày × ca (theo mùa – BR-MUA-02), chỉ ca làm của bộ phận.
        var can = new Dictionary<(DateOnly, int), int>();
        foreach (var ngay in ngays)
            foreach (var (_, caId, n) in d.DinhBien.TheoNgay(ngay, d.NgayLe, v.BoPhanId))
                if (g.CaLam.Contains(caId)) can[(ngay, caId)] = n;

        var cho = can.Select(x => (Ngay: x.Key.Item1, CaId: x.Key.Item2, Thieu: x.Value - g.Dem(x.Key.Item1, x.Key.Item2)))
            .Where(x => x.Thieu > 0)
            .OrderByDescending(x => g.LaDem(x.CaId, x.Ngay)).ThenByDescending(x => g.LaCuoiTuanLe(x.Ngay))
            .ThenBy(x => x.Ngay).ThenBy(x => x.CaId).ToList();
        foreach (var (ngay, caId, thieu) in cho)
            for (var k = 0; k < thieu; k++)
            {
                var chon = v.NhanVien.Select((n, i) => (n.Id, i)).Where(x => g.HopLe(x.Id, ngay, caId))
                    .Select(x => (x.Id, Diem: g.DiemPhat(x.Id, ngay, caId), x.i)).OrderBy(x => x.Diem).ThenBy(x => x.i).FirstOrDefault();
                if (chon == default) break;
                g.Gan(chon.Id, ngay, caId);
            }

        // Ngày còn trống của NV ⇒ OFF (trong thời gian làm việc, ngoài ô khóa).
        foreach (var n in v.NhanVien)
            foreach (var ngay in ngays.Where(x => g.TrongThoiGian(n.Id, x) && !g.CoO(n.Id, x) && !v.Khoa.Contains((n.Id, x))))
                g.Gan(n.Id, ngay, v.CaOff);

        for (var vong = 0; vong < SoVongCaiThien && dongHo.ElapsedMilliseconds < v.GioiHanMiliGiay; vong++)
            if (!g.CaiThien(ngays)) break;

        // Lưới an toàn: bỏ ô còn vi phạm cứng; cảnh báo còn lại trả về (trừ RB-09 – báo riêng ở ô thiếu).
        // Kiểm theo từng NV (mọi RB trừ RB-09 chỉ phụ thuộc lịch của chính NV) – tránh O(n²) trên cả bộ phận.
        var viPham = g.KetQua.GroupBy(x => x.Key.Item1)
            .SelectMany(nhom => RangBuocLich.Kiem(d, [.. nhom.Select(x => new OLichDuKien(x.Key.Item1, x.Key.Item2, x.Value))]))
            .Where(x => x.Ma != MaRangBuoc.DinhBien).ToList();
        foreach (var vp in viPham.Where(x => x.Muc == MucRangBuoc.Chan && x.NhanVienId is not null && x.Ngay is not null))
            g.Bo(vp.NhanVienId!.Value, vp.Ngay!.Value);

        var thieuDs = can.Select(x => new ThieuDinhBienDto(x.Key.Item1, x.Key.Item2, x.Value, g.Dem(x.Key.Item1, x.Key.Item2)))
            .Where(x => x.Co < x.Can).OrderBy(x => x.Ngay).ThenBy(x => x.CaId).ToList();
        var tong = can.Values.Sum();
        var lap = can.Sum(x => Math.Min(x.Value, g.Dem(x.Key.Item1, x.Key.Item2)));
        return new KetQuaGiaiPhanCa(
            g.KetQua, thieuDs, tong == 0 ? 100m : Math.Round(lap * 100m / tong, 1),
            [.. v.NhanVien.Select(n => g.CongBang(n.Id))],
            [.. viPham.Where(x => x.Muc == MucRangBuoc.CanhBao && g.KetQua.ContainsKey((x.NhanVienId ?? 0, x.Ngay ?? default)))]);
    }

    /// <summary>Trạng thái làm việc của bộ giải: lịch hiện hành (ô khóa + ô đã gán) và bộ đếm công bằng.</summary>
    private sealed class TrangThaiGiai
    {
        private readonly DauVaoPhanCaTuDong v;
        private readonly DuLieuRangBuoc d;
        private readonly Dictionary<(int, DateOnly), int> lich;
        private readonly Dictionary<(int, DateOnly), int> gan = [];
        private readonly Dictionary<int, NhanVienPhanCa> nv;
        private readonly ILookup<int, (int NhanVienId, DateOnly Tu, DateOnly? Den)> hopDong;
        private readonly Dictionary<(int, DateOnly), KhoangCa> gioCache = [];
        private readonly Dictionary<int, (int Dem, int CuoiTuan, decimal Gio)> boDem = [];
        public HashSet<int> CaLam { get; }
        public IReadOnlyDictionary<(int, DateOnly), int> KetQua => gan;

        public TrangThaiGiai(DauVaoPhanCaTuDong v)
        {
            this.v = v;
            d = v.DuLieu;
            CaLam = [.. v.CaLam];
            nv = v.NhanVien.ToDictionary(n => n.Id);
            hopDong = d.HopDong.ToLookup(h => h.NhanVienId);
            lich = d.Lich.ToDictionary(x => x.Key, x => x.Value.CaId);
            // Ô không khóa trong khoảng được tính lại từ đầu (BR-TD-01).
            foreach (var n in v.NhanVien)
                for (var ngay = v.TuNgay; ngay <= v.DenNgay; ngay = ngay.AddDays(1))
                    if (!v.Khoa.Contains((n.Id, ngay))) lich.Remove((n.Id, ngay));
            foreach (var n in v.NhanVien) boDem[n.Id] = (0, 0, 0);
            foreach (var k in lich.Keys.Where(k => boDem.ContainsKey(k.Item1) && k.Item2 >= v.TuNgay && k.Item2 <= v.DenNgay).ToList())
                Cong(k.Item1, k.Item2, lich[k], 1);
        }

        /// <summary>Cập nhật bộ đếm công bằng khi thêm (+1) / bỏ (−1) một ô trong khoảng.</summary>
        private void Cong(int nvId, DateOnly ngay, int caId, int dau)
        {
            if (!LaCaLam(caId) || !boDem.TryGetValue(nvId, out var x)) return;
            boDem[nvId] = (x.Dem + (LaDem(caId, ngay) ? dau : 0), x.CuoiTuan + (LaCuoiTuanLe(ngay) ? dau : 0),
                x.Gio + dau * GioCa.GioChuan(d.Ca[caId].DuLieu));
        }

        private KhoangCa Gio(int caId, DateOnly ngay)
        {
            if (!gioCache.TryGetValue((caId, ngay), out var k)) gioCache[(caId, ngay)] = k = GioCa.Tinh(d.Ca[caId].DuLieu, ngay);
            return k;
        }

        private bool LaCaLam(int caId) => d.Ca.TryGetValue(caId, out var c) && !c.LaCaNghi;
        public bool LaDem(int caId, DateOnly ngay) => LaCaLam(caId) && Gio(caId, ngay).QuaNuaDem;
        public bool LaCuoiTuanLe(DateOnly ngay) => ngay.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || d.NgayLe.Contains(ngay);
        public bool CoO(int nvId, DateOnly ngay) => lich.ContainsKey((nvId, ngay));
        public int Dem(DateOnly ngay, int caId) => v.NhanVien.Count(n => lich.TryGetValue((n.Id, ngay), out var c) && c == caId);

        public bool TrongThoiGian(int nvId, DateOnly ngay) =>
            nv.TryGetValue(nvId, out var n) && ngay >= n.NgayVaoLam && (n.NgayNghiViec is not DateOnly nghi || ngay <= nghi)
            && (d.KyDaChot.Count == 0 || !d.KyDaChot.Any(k => k.Tu <= ngay && ngay <= k.Den));

        /// <summary>Ràng buộc cứng cho ô trống: RB-03/04/05/10/12 + RB-01/02 với ca hai ngày kề.</summary>
        public bool HopLe(int nvId, DateOnly ngay, int caId)
        {
            if (CoO(nvId, ngay) || v.Khoa.Contains((nvId, ngay)) || !TrongThoiGian(nvId, ngay)) return false;
            if (d.NghiCoDon.ContainsKey((nvId, ngay))) return false;
            if (!hopDong[nvId].Any(h => h.Tu <= ngay && (h.Den is not DateOnly den || den >= ngay))) return false;
            var ca = d.Ca[caId];
            if (RangBuocLich.SaiNhom(NhomLaoDong.XoayCa, ca, d.NgayLe.Contains(ngay))) return false;
            var nay = Gio(caId, ngay);
            foreach (var lech in new[] { -1, 1 })
            {
                var ke = ngay.AddDays(lech);
                if (!lich.TryGetValue((nvId, ke), out var caKe) || !LaCaLam(caKe)) continue;
                var khac = Gio(caKe, ke);
                var (truoc, sau) = lech < 0 ? (khac, nay) : (nay, khac);
                if (truoc.KetThuc > sau.BatDau) return false;
                if ((decimal)(sau.BatDau!.Value - truoc.KetThuc!.Value).TotalHours < d.ThamSo.NghiGiuaCaToiThieuGio) return false;
            }
            return true;
        }

        private int SoNgayLamTuan(int nvId, DateOnly ngay)
        {
            var dau = RangBuocLich.DauTuan(ngay);
            return Enumerable.Range(0, 7).Count(i => lich.TryGetValue((nvId, dau.AddDays(i)), out var c) && LaCaLam(c));
        }

        private (int Dem, int CuoiTuan, decimal Gio) Dem(int nvId) => boDem.GetValueOrDefault(nvId);

        /// <summary>BR-TD-03: ngày làm thứ 7 trong tuần ≫ cân bằng đêm &gt; cuối tuần / lễ &gt; tổng giờ; đổi ca liên tiếp; khớp kíp nền.</summary>
        public decimal DiemPhat(int nvId, DateOnly ngay, int caId)
        {
            var (dem, ct, gio) = Dem(nvId);
            decimal p = SoNgayLamTuan(nvId, ngay) >= 6 ? PhatNgayThu7 : 0;
            if (LaDem(caId, ngay)) p += dem * PhatCaDem;
            if (LaCuoiTuanLe(ngay)) p += ct * PhatCuoiTuan;
            p += gio / 8m;
            if (lich.TryGetValue((nvId, ngay.AddDays(-1)), out var truoc) && LaCaLam(truoc) && truoc != caId) p += PhatDoiCa;
            if (v.CaNen.TryGetValue((nvId, ngay), out var nen)) p += nen == caId ? -ThuongNen : LaCaLam(nen) ? 0 : PhatNenNghi;
            return p;
        }

        public void Gan(int nvId, DateOnly ngay, int caId)
        {
            if (lich.TryGetValue((nvId, ngay), out var cu)) Cong(nvId, ngay, cu, -1);
            lich[(nvId, ngay)] = gan[(nvId, ngay)] = caId;
            Cong(nvId, ngay, caId, 1);
        }

        public void Bo(int nvId, DateOnly ngay)
        {
            if (!gan.Remove((nvId, ngay), out var cu)) return;
            lich.Remove((nvId, ngay));
            Cong(nvId, ngay, cu, -1);
        }

        /// <summary>Một vòng hoán đổi cùng ngày giữa hai ô do bộ giải gán: giảm chênh ca đêm, rồi chênh cuối tuần / lễ.</summary>
        public bool CaiThien(IReadOnlyList<DateOnly> ngays)
        {
            var coDoi = false;
            foreach (var ngay in ngays)
            {
                var o = gan.Where(x => x.Key.Item2 == ngay).Select(x => (Nv: x.Key.Item1, Ca: x.Value)).OrderBy(x => x.Nv).ToList();
                foreach (var a in o.Where(x => LaDem(x.Ca, ngay)))
                    foreach (var b in o.Where(x => !LaDem(x.Ca, ngay) && x.Nv != a.Nv))
                        if (Dem(a.Nv).Dem - Dem(b.Nv).Dem >= 2 && ThuDoi(a.Nv, b.Nv, ngay)) { coDoi = true; break; }
                if (!LaCuoiTuanLe(ngay)) continue;
                o = gan.Where(x => x.Key.Item2 == ngay).Select(x => (Nv: x.Key.Item1, Ca: x.Value)).OrderBy(x => x.Nv).ToList();
                foreach (var a in o.Where(x => LaCaLam(x.Ca)))
                    foreach (var b in o.Where(x => !LaCaLam(x.Ca)))
                        if (Dem(a.Nv).CuoiTuan - Dem(b.Nv).CuoiTuan >= 2 && SoNgayLamTuan(b.Nv, ngay) < 6 && ThuDoi(a.Nv, b.Nv, ngay))
                        { coDoi = true; break; }
            }
            return coDoi;
        }

        private bool ThuDoi(int a, int b, DateOnly ngay)
        {
            if (!gan.TryGetValue((a, ngay), out var caA) || !gan.TryGetValue((b, ngay), out var caB) || caA == caB) return false;
            Bo(a, ngay);
            Bo(b, ngay);
            var ok = (!LaCaLam(caB) || HopLe(a, ngay, caB)) && (!LaCaLam(caA) || HopLe(b, ngay, caA));
            Gan(a, ngay, ok ? caB : caA);
            Gan(b, ngay, ok ? caA : caB);
            return ok;
        }

        public ChiSoCongBangNVDto CongBang(int nvId)
        {
            var (dem, ct, gio) = Dem(nvId);
            return new ChiSoCongBangNVDto(nvId, dem, ct, gio);
        }
    }
}
