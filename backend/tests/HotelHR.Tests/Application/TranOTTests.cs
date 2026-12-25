using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B4D.2 – kiểm trần OT thuần (02 §5.3): ngày, tháng, năm, cảnh báo cấp 2, làm lễ trong ca.</summary>
public class TranOTTests
{
    private static readonly ThamSoTranOT Ts = ThamSoTranOT.MacDinh;
    private static readonly DateOnly Ngay = new(2027, 3, 10);

    private static DoanOT Doan(DateOnly ngay, decimal gio, LoaiOT loai = LoaiOT.NgayThuong) =>
        new(ngay.ToDateTime(new TimeOnly(18, 0)), ngay.ToDateTime(new TimeOnly(18, 0)).AddHours((double)gio), ngay, loai,
            false, gio, 1.5m);

    /// <summary>Giờ đã có rải đều các ngày đầu tháng 3 (mỗi ngày ≤ 4h).</summary>
    private static List<GioOTDaCo> DaCo(decimal tong, int thang = 3)
    {
        var ds = new List<GioOTDaCo>();
        for (var i = 1; tong > 0; i++)
        {
            var g = Math.Min(4m, tong);
            ds.Add(new GioOTDaCo(new DateOnly(2027, thang, i), LoaiOT.NgayThuong, g, false));
            tong -= g;
        }
        return ds;
    }

    [Fact]
    public void TC_OT_11_da_38h_thang_them_3h_vuot_tran_thang()
    {
        var kq = TranOT.Kiem(DaCo(38), [Doan(Ngay.AddDays(15), 3)], false, _ => 8m, Ts);
        Assert.Equal("OT_VUOT_TRAN_THANG", kq.MaLoi);
        Assert.Equal(41m, kq.Tran.GioThang);
    }

    [Fact]
    public void TC_OT_12_da_30h_them_3h_canh_bao_can_cap_2()
    {
        var kq = TranOT.Kiem(DaCo(30), [Doan(Ngay.AddDays(15), 3)], false, _ => 8m, Ts);
        Assert.Null(kq.MaLoi);
        Assert.True(kq.CanDuyetCap2);
    }

    [Fact]
    public void Duoi_nguong_canh_bao_khong_can_cap_2()
    {
        var kq = TranOT.Kiem(DaCo(20), [Doan(Ngay.AddDays(15), 3)], false, _ => 8m, Ts);
        Assert.Equal((null, false), (kq.MaLoi, kq.CanDuyetCap2));
    }

    [Fact]
    public void TC_OT_13_BO_thu_Tu_5h_vuot_trang_ngay()
    {
        var kq = TranOT.Kiem([], [Doan(Ngay, 5)], false, _ => 8m, Ts);
        Assert.Equal("OT_VUOT_TRAN_NGAY", kq.MaLoi);
        Assert.Equal(new GioOTNgayDto(Ngay, 5m, 4m), Assert.Single(kq.Tran.GioNgay));
    }

    [Fact]
    public void Tran_ngay_cong_ca_phieu_khac_cung_ngay()
    {
        var kq = TranOT.Kiem([new GioOTDaCo(Ngay, LoaiOT.NgayThuong, 3, false)], [Doan(Ngay, 2)], false, _ => 8m, Ts);
        Assert.Equal("OT_VUOT_TRAN_NGAY", kq.MaLoi);
    }

    [Fact]
    public void Vuot_tran_nam()
    {
        var daCo = Enumerable.Range(1, 6).SelectMany(t => DaCo(34, t)).ToList(); // 204h trong 6 tháng
        var kq = TranOT.Kiem(daCo, [Doan(new DateOnly(2027, 7, 10), 2)], false, _ => 8m, Ts);
        Assert.Equal("OT_VUOT_TRAN_NAM", kq.MaLoi);
    }

    [Fact]
    public void TC_OT_19_lam_le_trong_ca_khong_tinh_tran_thang_khi_tham_so_false()
    {
        var le = new DateOnly(2027, 4, 30);
        var ts = Ts with { LeTrongCaTinhTran = false };
        var kq = TranOT.Kiem(DaCo(38, 4), [Doan(le, 8, LoaiOT.NgayLe)], true, _ => 0m, ts);
        Assert.Null(kq.MaLoi);
        Assert.Equal(38m, kq.Tran.GioThang);
        Assert.Equal("OT_VUOT_TRAN_THANG", TranOT.Kiem(DaCo(38, 4), [Doan(le, 8, LoaiOT.NgayLe)], true, _ => 0m, Ts).MaLoi);
    }

    [Fact]
    public void Lam_le_trong_ca_khong_ap_50_phan_tram_van_12h()
    {
        var le = new DateOnly(2027, 4, 30);
        Assert.Null(TranOT.Kiem([], [Doan(le, 8, LoaiOT.NgayLe)], true, _ => 8m, Ts).MaLoi);
        Assert.Equal("OT_VUOT_TRAN_NGAY", TranOT.Kiem([], [Doan(le, 13, LoaiOT.NgayLe)], true, _ => 8m, Ts).MaLoi);
    }

    [Fact]
    public void Ngay_nghi_tuan_tran_12h()
    {
        Assert.Null(TranOT.Kiem([], [Doan(Ngay, 12, LoaiOT.NgayNghiTuan)], false, _ => 0m, Ts).MaLoi);
    }
}
