using System.Diagnostics;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B5F.2 – bộ giải phân ca tự động (M5-AN-06 §9 TC-TD-01..08).</summary>
public class PhanCaTuDongTests
{
    private const int Bp = 10;
    private const int S = 1, C = 2, D = 3, Off = 9;
    private static readonly DateOnly Tu = new(2027, 3, 1); // thứ Hai
    private static readonly DateOnly Den = new(2027, 3, 31);

    private static TimeOnly G(int h) => new(h, 0);
    private static CaRangBuoc Ca(int id, params (TimeOnly, TimeOnly)[] doan) =>
        new(id, null, doan.Length == 0, new CaDuLieu(doan.Length == 0,
            [.. doan.Select((x, i) => new DoanGioCa(i + 1, x.Item1, x.Item2))], 0, true, doan.Length == 0 ? 0 : 1));

    private static (DauVaoPhanCaTuDong DauVao, DuLieuRangBuoc DuLieu) Tao(int soNv, int s = 2, int c = 2, int d = 1,
        Dictionary<(int, DateOnly), OLichCo>? lich = null, Dictionary<(int, DateOnly), BuoiNghi>? nghi = null,
        HashSet<(int, DateOnly)>? khoa = null)
    {
        var nv = Enumerable.Range(1, soNv).Select(i => new NhanVienPhanCa(i, $"NV{i:D3}", new DateOnly(2024, 1, 1), null)).ToList();
        var dinhBien = new Dictionary<(int, int, LoaiNgay, int?), int>();
        foreach (var loai in new[] { LoaiNgay.NgayThuong, LoaiNgay.CuoiTuan, LoaiNgay.NgayLe })
            (dinhBien[(Bp, S, loai, null)], dinhBien[(Bp, C, loai, null)], dinhBien[(Bp, D, loai, null)]) = (s, c, d);
        var duLieu = new DuLieuRangBuoc(
            nv.ToDictionary(n => n.Id, n => new NhanVienRangBuoc(n.Id, Bp, n.NgayVaoLam, null)),
            new Dictionary<int, CaRangBuoc> { [S] = Ca(S, (G(6), G(14))), [C] = Ca(C, (G(14), G(22))), [D] = Ca(D, (G(22), G(6))), [Off] = Ca(Off) },
            lich ?? [], nghi ?? [], [.. nv.Select(n => (n.Id, new DateOnly(2024, 1, 1), (DateOnly?)null))],
            new Dictionary<int, DateOnly>(), new Dictionary<(int, int, int), decimal>(),
            new BangDinhBien(dinhBien, []), new HashSet<DateOnly>(), [], new ThamSoRangBuoc(12, 24, 40));
        return (new DauVaoPhanCaTuDong(Bp, Tu, Den, nv, [S, C, D], Off, duLieu, khoa ?? [], new Dictionary<(int, DateOnly), int>(), 5000), duLieu);
    }

    private static IReadOnlyList<ViPhamRangBuoc> Chan(DuLieuRangBuoc d, KetQuaGiaiPhanCa kq) =>
        [.. RangBuocLich.Kiem(d, [.. kq.O.Select(x => new OLichDuKien(x.Key.NhanVienId, x.Key.Ngay, x.Value))]).Where(v => v.Muc == MucRangBuoc.Chan)];

    [Fact]
    public void TC_TD_01_du_nguoi_lap_du_va_moi_tuan_co_ngay_nghi()
    {
        var (v, d) = Tao(10);
        var kq = PhanCaTuDong.Giai(v);
        Assert.Equal(100m, kq.TyLeLapDinhBien);
        Assert.Empty(kq.Thieu);
        Assert.Empty(Chan(d, kq));
        Assert.Equal(10 * 31, kq.O.Count); // mọi ô của NV đều có ca hoặc OFF
        for (var nv = 1; nv <= 10; nv++)
            for (var tuan = Tu; tuan.AddDays(6) <= Den; tuan = tuan.AddDays(7))
                Assert.Contains(Enumerable.Range(0, 7), i => kq.O[(nv, tuan.AddDays(i))] == Off);
    }

    [Fact]
    public void TC_TD_02_thieu_nguoi_bao_o_thieu_khong_vi_pham_cung()
    {
        var (v, d) = Tao(3);
        var kq = PhanCaTuDong.Giai(v);
        Assert.NotEmpty(kq.Thieu);
        Assert.True(kq.TyLeLapDinhBien < 100m);
        Assert.Empty(Chan(d, kq));
        Assert.All(kq.Thieu, t => Assert.True(t.Co < t.Can));
    }

    [Fact]
    public void TC_TD_03_04_05_nghi_phep_nghi_giua_ca_va_o_khoa()
    {
        var ngayNghi = Tu.AddDays(2);
        var oKhoa = Tu.AddDays(5);
        var (v, d) = Tao(10,
            lich: new() { [(1, Tu.AddDays(-1))] = new OLichCo(D, null), [(2, oKhoa)] = new OLichCo(C, null) },
            nghi: new() { [(3, ngayNghi)] = BuoiNghi.CaNgay },
            khoa: [(2, oKhoa)]);
        var kq = PhanCaTuDong.Giai(v);
        Assert.Equal(Off, kq.O[(3, ngayNghi)]);
        Assert.NotEqual(S, kq.O[(1, Tu)]);          // D hôm trước kết thúc 06:00 ⇒ không S (RB-02)
        Assert.False(kq.O.ContainsKey((2, oKhoa)));  // ô khóa giữ nguyên
        Assert.Empty(Chan(d, kq));
    }

    [Fact]
    public void TC_TD_06_tat_dinh()
    {
        var a = PhanCaTuDong.Giai(Tao(12).DauVao);
        var b = PhanCaTuDong.Giai(Tao(12).DauVao);
        Assert.Equal(a.O.OrderBy(x => x.Key).ToList(), b.O.OrderBy(x => x.Key).ToList());
    }

    [Fact]
    public void TC_TD_07_cong_bang_ca_dem()
    {
        var kq = PhanCaTuDong.Giai(Tao(10).DauVao);
        var dem = kq.CongBang.Select(x => x.SoCaDem).ToList();
        Assert.True(dem.Max() - dem.Min() <= 1, string.Join(",", dem));
        var cuoiTuan = kq.CongBang.Select(x => x.SoNgayCuoiTuan).ToList();
        Assert.True(cuoiTuan.Max() - cuoiTuan.Min() <= 2, string.Join(",", cuoiTuan));
    }

    [Fact]
    public void TC_TD_08_100_nhan_vien_31_ngay_duoi_5_giay()
    {
        var (v, d) = Tao(100, 20, 20, 10);
        var dongHo = Stopwatch.StartNew();
        var kq = PhanCaTuDong.Giai(v);
        dongHo.Stop();
        Assert.True(dongHo.ElapsedMilliseconds < 5000, $"{dongHo.ElapsedMilliseconds} ms");
        Assert.Equal(100m, kq.TyLeLapDinhBien);
        Assert.Empty(Chan(d, kq));
    }
}
