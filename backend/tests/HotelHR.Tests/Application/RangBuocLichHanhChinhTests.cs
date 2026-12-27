using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>D-M5-16 – RB-12 (E8044) và RB-13 (W8043): ca hành chính cố định (analyze M5-AN-04, 07 TC-HC-01…05).</summary>
public class RangBuocLichHanhChinhTests
{
    private const int Nv = 1;
    private const int Bp = 10;
    private const int Hc = 1, Off = 2, Sang = 3;
    private static readonly DateOnly T2 = new(2027, 1, 4); // thứ Hai

    private static TimeOnly G(int h) => new(h, 0);

    private static CaRangBuoc Ca(int id, bool hanhChinh, params (TimeOnly, TimeOnly)[] doan) =>
        new(id, null, doan.Length == 0, new CaDuLieu(doan.Length == 0,
            [.. doan.Select((x, i) => new DoanGioCa(i + 1, x.Item1, x.Item2))], 0, true, doan.Length == 0 ? 0 : 1), hanhChinh);

    private static DuLieuRangBuoc DuLieu(NhomLaoDong nhom, Dictionary<(int, DateOnly), OLichCo>? lich = null,
        HashSet<DateOnly>? ngayLe = null) => new(
        new Dictionary<int, NhanVienRangBuoc> { [Nv] = new(Nv, Bp, new DateOnly(2024, 1, 1), null, nhom) },
        new Dictionary<int, CaRangBuoc>
        {
            [Hc] = Ca(Hc, true, (G(8), G(17))), [Off] = Ca(Off, false), [Sang] = Ca(Sang, false, (G(6), G(14))),
        },
        lich ?? [], new Dictionary<(int, DateOnly), BuoiNghi>(), [(Nv, new DateOnly(2024, 1, 1), (DateOnly?)null)],
        new Dictionary<int, DateOnly>(),
        new Dictionary<(int, int, int), decimal>(), BangDinhBien.Rong, ngayLe ?? [], [], new ThamSoRangBuoc(12, 24, 40));

    private static IEnumerable<string> Kiem(DuLieuRangBuoc d, int lech, int ca) =>
        RangBuocLich.Kiem(d, [new OLichDuKien(Nv, T2.AddDays(lech), ca)]).Select(x => x.MaThongBao);

    [Fact]
    public void TC_HC_01_BO_chi_nhan_HC_hoac_OFF()
    {
        Assert.DoesNotContain("E8044", Kiem(DuLieu(NhomLaoDong.BO), 0, Hc));
        Assert.DoesNotContain("E8044", Kiem(DuLieu(NhomLaoDong.BO), 0, Off));
        Assert.Contains("E8044", Kiem(DuLieu(NhomLaoDong.BO), 0, Sang));
    }

    [Fact]
    public void TC_HC_02_nhan_vien_xoay_ca_khong_nhan_ca_HC()
    {
        Assert.Contains("E8044", Kiem(DuLieu(NhomLaoDong.XoayCa), 0, Hc));
        Assert.DoesNotContain("E8044", Kiem(DuLieu(NhomLaoDong.XoayCa), 0, Sang));
    }

    [Fact]
    public void TC_HC_03_BO_ngay_le_chi_nhan_OFF()
    {
        var le = new HashSet<DateOnly> { T2 };
        Assert.Contains("E8044", Kiem(DuLieu(NhomLaoDong.BO, ngayLe: le), 0, Hc));
        Assert.DoesNotContain("E8044", Kiem(DuLieu(NhomLaoDong.BO, ngayLe: le), 0, Off));
    }

    [Fact]
    public void TC_HC_04_BO_qua_5_ngay_HC_trong_tuan_canh_bao()
    {
        var lich = Enumerable.Range(0, 5).ToDictionary(i => (Nv, T2.AddDays(i)), _ => new OLichCo(Hc, null));
        Assert.DoesNotContain("W8043", Kiem(DuLieu(NhomLaoDong.BO, lich), 5, Off));
        var v = RangBuocLich.Kiem(DuLieu(NhomLaoDong.BO, lich), [new OLichDuKien(Nv, T2.AddDays(5), Hc)]);
        var rb = Assert.Single(v, x => x.MaThongBao == "W8043");
        Assert.Equal(MucRangBuoc.CanhBao, rb.Muc);
    }

    [Fact]
    public void SaiNhom_theo_bang_quyet_dinh()
    {
        var hc = Ca(Hc, true, (G(8), G(17)));
        var off = Ca(Off, false);
        Assert.False(RangBuocLich.SaiNhom(NhomLaoDong.BO, hc, false));
        Assert.True(RangBuocLich.SaiNhom(NhomLaoDong.BO, hc, true));
        Assert.False(RangBuocLich.SaiNhom(NhomLaoDong.BO, off, true));
        Assert.True(RangBuocLich.SaiNhom(NhomLaoDong.XoayCa, hc, false));
        Assert.False(RangBuocLich.SaiNhom(NhomLaoDong.XoayCa, off, false));
    }
}
