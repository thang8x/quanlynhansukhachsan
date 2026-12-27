using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B5B.2 – ràng buộc lịch RB-01…RB-11 (module-5/02 §3.5, 07 TC-LICH-05…12).</summary>
public class RangBuocLichTests
{
    private const int Nv = 1;
    private const int Bp = 10;
    private const int S = 1, C = 2, D = 3, Off = 9, CaBep = 5, Som = 6;
    private static readonly DateOnly T2 = new(2027, 1, 4); // thứ Hai

    private static TimeOnly G(int h) => new(h, 0);
    private static CaRangBuoc Ca(int id, int? bp, params (TimeOnly, TimeOnly)[] doan) =>
        new(id, bp, doan.Length == 0, new CaDuLieu(doan.Length == 0,
            [.. doan.Select((x, i) => new DoanGioCa(i + 1, x.Item1, x.Item2))], 0, true, doan.Length == 0 ? 0 : 1));

    private static DuLieuRangBuoc DuLieu(
        Dictionary<(int, DateOnly), OLichCo>? lich = null, Dictionary<(int, DateOnly), BuoiNghi>? nghi = null,
        bool coHopDong = true, DateOnly? vaoLam = null, Dictionary<(int, int, LoaiNgay), int>? dinhBien = null,
        IReadOnlyList<(DateOnly, DateOnly)>? kyChot = null, decimal gioOT = 0, DateOnly? chungChiHetHan = null) => new(
        new Dictionary<int, NhanVienRangBuoc> { [Nv] = new(Nv, Bp, vaoLam ?? new DateOnly(2024, 1, 1), null) },
        new Dictionary<int, CaRangBuoc>
        {
            [S] = Ca(S, null, (G(6), G(14))), [C] = Ca(C, null, (G(14), G(22))), [D] = Ca(D, null, (G(22), G(6))),
            [Off] = Ca(Off, null), [CaBep] = Ca(CaBep, 99, (G(6), G(14))), [Som] = Ca(Som, null, (G(4), G(12))),
        },
        lich ?? [], nghi ?? [],
        coHopDong ? [(Nv, new DateOnly(2024, 1, 1), (DateOnly?)null)] : [],
        chungChiHetHan is DateOnly h ? new Dictionary<int, DateOnly> { [Nv] = h } : [],
        new Dictionary<(int, int, int), decimal> { [(Nv, 2027, 1)] = gioOT },
        new BangDinhBien((dinhBien ?? []).ToDictionary(k => (k.Key.Item1, k.Key.Item2, k.Key.Item3, (int?)null), k => k.Value), []),
        new HashSet<DateOnly>(), kyChot ?? [], new ThamSoRangBuoc(12, 24, 40));

    private static Dictionary<(int, DateOnly), OLichCo> Lich(params (int Lech, int Ca)[] o) =>
        o.ToDictionary(x => (Nv, T2.AddDays(x.Lech)), x => new OLichCo(x.Ca, null));

    private static IReadOnlyList<ViPhamRangBuoc> Kiem(DuLieuRangBuoc d, int lech, int? ca) =>
        RangBuocLich.Kiem(d, [new OLichDuKien(Nv, T2.AddDays(lech), ca)]);

    private static IEnumerable<string> Ma(IReadOnlyList<ViPhamRangBuoc> v) => v.Select(x => x.MaThongBao);

    [Fact]
    public void Ca_hop_le_khong_vi_pham() => Assert.Empty(Kiem(DuLieu(Lich((-1, S))), 0, S));

    [Fact]
    public void TC_LICH_05_ca_sang_sau_ca_dem_nghi_0_gio() =>
        Assert.Contains("E8031", Ma(Kiem(DuLieu(Lich((-1, D))), 0, S)));

    [Fact]
    public void TC_LICH_06_ca_sang_sau_ca_chieu_nghi_8_gio()
    {
        var v = Kiem(DuLieu(Lich((-1, C))), 0, S);
        var rb = Assert.Single(v, x => x.MaThongBao == "E8031");
        Assert.Equal("8", rb.ChiTiet![1]);
    }

    [Fact]
    public void RB_01_chong_ca_voi_ngay_ke_tiep() =>
        Assert.Contains("E8030", Ma(Kiem(DuLieu(Lich((1, Som))), 0, D)));

    [Fact]
    public void TC_LICH_07_trung_nghi_phep_ca_ngay_va_nua_ngay()
    {
        Assert.Contains("E8032", Ma(Kiem(DuLieu(nghi: new() { [(Nv, T2)] = BuoiNghi.CaNgay }), 0, S)));
        var nua = Kiem(DuLieu(nghi: new() { [(Nv, T2)] = BuoiNghi.Sang }), 0, S);
        Assert.Contains(nua, x => x.MaThongBao == "W8032" && x.Muc == MucRangBuoc.CanhBao);
    }

    [Fact]
    public void TC_LICH_08_ngoai_thoi_gian_lam_viec_va_khong_hop_dong()
    {
        Assert.Contains("E8033", Ma(Kiem(DuLieu(vaoLam: T2.AddDays(1)), 0, S)));
        Assert.Contains("E8034", Ma(Kiem(DuLieu(coHopDong: false), 0, S)));
    }

    [Fact]
    public void Ca_nghi_khong_kiem_hop_dong_hay_nghi_phep() =>
        Assert.Empty(Kiem(DuLieu(coHopDong: false, nghi: new() { [(Nv, T2)] = BuoiNghi.CaNgay }), 0, Off));

    [Fact]
    public void TC_LICH_09_bay_ngay_lien_tiep_khong_co_24h_nghi()
    {
        var lich = Lich([.. Enumerable.Range(0, 6).Select(i => (i, S))]);
        Assert.Contains("W8036", Ma(Kiem(DuLieu(lich), 6, S)));
        Assert.DoesNotContain("W8036", Ma(Kiem(DuLieu(lich), 6, Off)));
    }

    [Fact]
    public void TC_LICH_10_thieu_dinh_bien()
    {
        var v = Kiem(DuLieu(dinhBien: new() { [(Bp, S, LoaiNgay.NgayThuong)] = 3 }), 0, S);
        var rb = Assert.Single(v, x => x.MaThongBao == "W8038" && x.Ngay == T2);
        Assert.Null(rb.NhanVienId);
        Assert.Equal(["1", "3"], rb.ChiTiet!);
    }

    [Fact]
    public void TC_LICH_11_ky_da_chot_chan_ca_xoa_o()
    {
        var d = DuLieu(kyChot: [(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 31))]);
        Assert.Contains("E7005", Ma(Kiem(d, 0, S)));
        Assert.Contains("E7005", Ma(Kiem(d, 0, null)));
    }

    [Fact]
    public void TC_LICH_12_ca_cua_bo_phan_khac() => Assert.Contains("E8039", Ma(Kiem(DuLieu(), 0, CaBep)));

    [Fact]
    public void RB_06_08_chung_chi_het_han_va_vuot_tran_OT()
    {
        Assert.Contains("W8035", Ma(Kiem(DuLieu(chungChiHetHan: T2.AddDays(-1)), 0, S)));
        Assert.Contains("W8037", Ma(Kiem(DuLieu(gioOT: 40), 0, S)));
        Assert.DoesNotContain("W8037", Ma(Kiem(DuLieu(gioOT: 39), 0, S)));
    }

    [Fact]
    public void Kiem_toan_bo_khoang_bao_moi_o_co_ca()
    {
        var v = RangBuocLich.Kiem(DuLieu(Lich((0, D), (1, S)), coHopDong: false), [], (T2, T2.AddDays(1)));
        Assert.Contains(v, x => x.MaThongBao == "E8031" && x.Ngay == T2.AddDays(1));
        Assert.Equal(2, v.Count(x => x.MaThongBao == "E8034"));
    }
}
