using HotelHR.Application.Services.CaLich;

namespace HotelHR.Tests.Application;

/// <summary>B5A.2 – giờ của ca (module-5/02 §2): đặt đoạn lên trục, giờ chuẩn, giờ đêm, kiểm hợp lệ.</summary>
public class GioCaTests
{
    private static readonly DateOnly Ngay = new(2027, 1, 5);
    private static readonly TimeOnly DemTu = new(22, 0);
    private static readonly TimeOnly DemDen = new(6, 0);

    private static TimeOnly G(int h, int m = 0) => new(h, m);

    private static CaDuLieu Ca(params (TimeOnly Tu, TimeOnly Den)[] doan) =>
        CaCo(doan, nghi: 0, tinhCong: true, cong: 1m);

    private static CaDuLieu CaCo((TimeOnly Tu, TimeOnly Den)[] doan, int nghi, bool tinhCong, decimal cong) =>
        new(false, [.. doan.Select((d, i) => new DoanGioCa(i + 1, d.Tu, d.Den))], nghi, tinhCong, cong);

    private static readonly CaDuLieu S = Ca((G(6), G(14)));
    private static readonly CaDuLieu C = Ca((G(14), G(22)));
    private static readonly CaDuLieu D = Ca((G(22), G(6)));
    private static readonly CaDuLieu GayBep = Ca((G(6), G(10)), (G(17), G(21)));
    private static readonly CaDuLieu HC = CaCo([(G(8), G(17))], nghi: 60, tinhCong: false, cong: 1m);
    private static readonly CaDuLieu OFF = new(true, [], 0, false, 0m);

    [Fact]
    public void Ca_sang_dat_trong_ngay()
    {
        var k = GioCa.Tinh(S, Ngay);
        Assert.Equal(Ngay.ToDateTime(G(6)), k.BatDau);
        Assert.Equal(Ngay.ToDateTime(G(14)), k.KetThuc);
        Assert.False(k.QuaNuaDem);
    }

    [Fact]
    public void Ca_dem_ket_thuc_ngay_hom_sau_va_thuoc_ngay_bat_dau()
    {
        var k = GioCa.Tinh(D, Ngay);
        Assert.Equal(Ngay.ToDateTime(G(22)), k.BatDau);
        Assert.Equal(Ngay.AddDays(1).ToDateTime(G(6)), k.KetThuc);
        Assert.True(k.QuaNuaDem);
        Assert.Equal(Ngay, k.Ngay);
    }

    [Fact]
    public void Ca_ket_thuc_dung_nua_dem_khong_tinh_qua_dem()
    {
        var k = GioCa.Tinh(Ca((G(16), G(0))), Ngay);
        Assert.Equal(Ngay.AddDays(1).ToDateTime(G(0)), k.KetThuc);
        Assert.False(k.QuaNuaDem);
    }

    [Fact]
    public void Ca_gay_hai_doan_trong_ngay()
    {
        var k = GioCa.Tinh(GayBep, Ngay);
        Assert.Equal(2, k.Doan.Count);
        Assert.Equal(Ngay.ToDateTime(G(6)), k.BatDau);
        Assert.Equal(Ngay.ToDateTime(G(21)), k.KetThuc);
    }

    [Fact]
    public void Doan_hai_sau_nua_dem_duoc_day_sang_hom_sau()
    {
        var k = GioCa.Tinh(Ca((G(20), G(23)), (G(1), G(5))), Ngay);
        Assert.Equal(Ngay.AddDays(1).ToDateTime(G(1)), k.Doan[1].Tu);
        Assert.Equal(Ngay.AddDays(1).ToDateTime(G(5)), k.KetThuc);
    }

    [Fact]
    public void Ca_nghi_khong_co_khoang()
    {
        var k = GioCa.Tinh(OFF, Ngay);
        Assert.Empty(k.Doan);
        Assert.Null(k.BatDau);
        Assert.Equal(0m, GioCa.GioChuan(OFF));
    }

    [Theory]
    [MemberData(nameof(GioChuanMau))]
    public void Gio_chuan_theo_ca(string ten, CaDuLieu ca, decimal mongDoi)
    {
        Assert.Equal(mongDoi, GioCa.GioChuan(ca));
        Assert.NotNull(ten);
    }

    public static TheoryData<string, CaDuLieu, decimal> GioChuanMau() => new()
    {
        { "S", S, 8m },
        { "D", D, 8m },
        { "G", GayBep, 8m },
        { "HC nghỉ không tính công", HC, 8m },
        { "HC nghỉ tính công", CaCo([(G(8), G(17))], 60, true, 1m), 9m },
        { "Ca 4h", Ca((G(8), G(12))), 4m },
        { "Ca 7h45", Ca((G(6), G(13, 45))), 7.75m },
    };

    [Theory]
    [MemberData(nameof(GioDemMau))]
    public void Gio_dem_theo_khung_22_den_6(string ten, CaDuLieu ca, decimal mongDoi)
    {
        Assert.Equal(mongDoi, GioCa.GioDem(ca, DemTu, DemDen));
        Assert.NotNull(ten);
    }

    public static TheoryData<string, CaDuLieu, decimal> GioDemMau() => new()
    {
        { "S", S, 0m },
        { "C", C, 0m },
        { "D", D, 8m },
        { "Sáng sớm 04–12", Ca((G(4), G(12))), 2m },
        { "Tối 18–02", Ca((G(18), G(2))), 4m },
        { "Gãy 20–23 + 01–05", Ca((G(20), G(23)), (G(1), G(5))), 5m },
    };

    [Fact]
    public void Ca_hop_le_khong_co_loi()
    {
        Assert.Null(GioCa.KiemTra(S));
        Assert.Null(GioCa.KiemTra(D));
        Assert.Null(GioCa.KiemTra(GayBep));
        Assert.Null(GioCa.KiemTra(OFF));
    }

    [Fact]
    public void Doan_chong_nhau_la_E8002()
    {
        Assert.Equal(MaLoiCaLich.DoanGioChongNhau, GioCa.KiemTra(Ca((G(6), G(10)), (G(9), G(12)))));
        Assert.Equal(MaLoiCaLich.DoanGioChongNhau, GioCa.KiemTra(Ca((G(9), G(12)), (G(6), G(10)))));
    }

    [Fact]
    public void Qua_hai_doan_la_E8002()
    {
        Assert.Equal(MaLoiCaLich.DoanGioChongNhau,
            GioCa.KiemTra(Ca((G(6), G(8)), (G(9), G(10)), (G(11), G(12)))));
    }

    [Fact]
    public void Ca_dai_hon_24_gio_bi_chan_vi_hai_doan_chong_tren_dong_ho()
    {
        // 06:00 → 07:00 hôm sau = 25 giờ: với ≤ 2 đoạn, mọi ca > 24h đều chồng trên vòng 24h ⇒ E8002 (E8003 là chốt phòng thủ).
        Assert.Equal(MaLoiCaLich.DoanGioChongNhau, GioCa.KiemTra(Ca((G(6), G(18)), (G(20), G(7)))));
        Assert.Null(GioCa.KiemTra(Ca((G(6), G(18)), (G(20), G(5)))));
    }

    [Fact]
    public void Ca_nghi_co_doan_va_ca_lam_khong_doan_la_E8008()
    {
        Assert.Equal(MaLoiCaLich.CaNghiCoDoanGio, GioCa.KiemTra(OFF with { DoanGio = [new DoanGioCa(1, G(8), G(9))] }));
        Assert.Equal(MaLoiCaLich.CaNghiCoDoanGio, GioCa.KiemTra(S with { DoanGio = [] }));
    }

    [Fact]
    public void Tinh_ca_khong_hop_le_nem_loi()
    {
        Assert.Throws<InvalidOperationException>(() => GioCa.Tinh(Ca((G(6), G(10)), (G(9), G(12))), Ngay));
    }

    [Fact]
    public void Lech_cong_quy_doi_W8001()
    {
        Assert.False(GioCa.LechCongQuyDoi(S));
        Assert.True(GioCa.LechCongQuyDoi(CaCo([(G(8), G(17))], 60, true, 1m))); // 9h nhưng 1 công
        Assert.False(GioCa.LechCongQuyDoi(Ca((G(8), G(12))) with { SoCongQuyDoi = 0.5m }));
        Assert.False(GioCa.LechCongQuyDoi(OFF));
    }
}
