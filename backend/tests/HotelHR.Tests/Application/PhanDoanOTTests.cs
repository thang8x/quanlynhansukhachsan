using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>
/// B4D.2 – engine phân đoạn OT (02 §5.2) với 8 tình huống phân tích §9.5 (phương án A, L = 40.000 ₫/giờ)
/// và các mốc biên. Tuần 08/03/2027: T2 08 … CN 14; ngày lễ 01/01/2027, 30/04/2027.
/// </summary>
public class PhanDoanOTTests
{
    private static readonly HashSet<DateOnly> Le = [new(2027, 1, 1), new(2027, 4, 30)];
    private static readonly HeSoOT Hs = HeSoOT.MacDinh;

    /// <summary>Lịch BO: T7 / CN nghỉ tuần; Xoay ca: chỉ ngày trong <paramref name="off"/> nghỉ tuần.</summary>
    private static Func<DateOnly, LoaiOT> Lich(bool bo = true, params DateOnly[] off) => d =>
        Le.Contains(d) ? LoaiOT.NgayLe
        : bo ? d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? LoaiOT.NgayNghiTuan : LoaiOT.NgayThuong
        : off.Contains(d) ? LoaiOT.NgayNghiTuan : LoaiOT.NgayThuong;

    private static DateTime T(int thang, int ngay, int gio, int phut = 0) => new(2027, thang, ngay, gio, phut, 0);

    private static IReadOnlyList<DoanOT> Tinh(DateTime tu, DateTime den, Func<DateOnly, LoaiOT> lich,
        params DateOnly[] coBanNgay) => PhanDoanOT.Tinh(tu, den, lich, coBanNgay.ToHashSet(), Hs);

    private static decimal QuyDoi(IReadOnlyList<DoanOT> ds) => PhanDoanOT.Tong(ds).GioQuyDoi;

    [Fact]
    public void TC_OT_01_BO_thu_Ba_18_21_la_3h_150()
    {
        var ds = Tinh(T(3, 9, 18), T(3, 9, 21), Lich());
        var d = Assert.Single(ds);
        Assert.Equal((LoaiOT.NgayThuong, false, 3m, 1.5m), (d.LoaiNgay, d.LaDem, d.SoGio, d.HeSo));
        Assert.Equal(4.5m, QuyDoi(ds));
    }

    [Fact]
    public void TC_OT_02_BO_thu_Bay_08_12_la_4h_nghi_tuan_200()
    {
        var d = Assert.Single(Tinh(T(3, 13, 8), T(3, 13, 12), Lich()));
        Assert.Equal((LoaiOT.NgayNghiTuan, 4m, 2m), (d.LoaiNgay, d.SoGio, d.HeSo));
        Assert.Equal(8m, d.GioQuyDoi);
    }

    [Fact]
    public void TC_OT_03_Xoay_ca_22_24_ngay_thuong_khong_OT_ban_ngay_la_200()
    {
        var ds = Tinh(T(3, 9, 22), T(3, 10, 0), Lich(bo: false));
        var d = Assert.Single(ds);
        Assert.Equal((true, 2m, 2m), (d.LaDem, d.SoGio, d.HeSo));
        Assert.Equal(4m, QuyDoi(ds));
    }

    [Fact]
    public void TC_OT_04_BO_thu_Tu_19_23_la_3h_150_va_1h_dem_210()
    {
        var ds = Tinh(T(3, 10, 19), T(3, 10, 23), Lich());
        Assert.Equal([(false, 3m, 1.5m), (true, 1m, 2.1m)], ds.Select(d => (d.LaDem, d.SoGio, d.HeSo)));
        Assert.Equal(6.6m, QuyDoi(ds));
    }

    [Fact]
    public void TC_OT_05_Xoay_ca_OFF_thu_Sau_ca_dem_sang_ngay_lam_viec_la_270_va_200()
    {
        var ds = Tinh(T(3, 12, 22), T(3, 13, 6), Lich(bo: false, off: new DateOnly(2027, 3, 12)));
        Assert.Equal([(new DateOnly(2027, 3, 12), LoaiOT.NgayNghiTuan, 2m, 2.7m), (new DateOnly(2027, 3, 13), LoaiOT.NgayThuong, 6m, 2m)],
            ds.Select(d => (d.NgayLich, d.LoaiNgay, d.SoGio, d.HeSo)));
        Assert.Equal(17.4m, QuyDoi(ds));
    }

    [Fact]
    public void TC_OT_06_Xoay_ca_00_06_Tet_duong_lich_la_6h_le_dem_390()
    {
        var ds = Tinh(T(1, 1, 0), T(1, 1, 6), Lich(bo: false));
        var d = Assert.Single(ds);
        Assert.Equal((LoaiOT.NgayLe, true, 6m, 3.9m), (d.LoaiNgay, d.LaDem, d.SoGio, d.HeSo));
        Assert.Equal(23.4m, QuyDoi(ds));
    }

    [Fact]
    public void TC_OT_06b_Ca_31_12_den_01_01_cat_tai_nua_dem_sang_ngay_le()
    {
        var ds = PhanDoanOT.Tinh(new DateTime(2026, 12, 31, 22, 0, 0), T(1, 1, 6), Lich(bo: false), new HashSet<DateOnly>(), Hs);
        Assert.Equal([(LoaiOT.NgayThuong, 2m, 2m), (LoaiOT.NgayLe, 6m, 3.9m)], ds.Select(d => (d.LoaiNgay, d.SoGio, d.HeSo)));
    }

    [Fact]
    public void TC_OT_07_Xoay_ca_06_14_ngay_30_4_la_8h_le_300()
    {
        var ds = Tinh(T(4, 30, 6), T(4, 30, 14), Lich(bo: false));
        var d = Assert.Single(ds);
        Assert.Equal((LoaiOT.NgayLe, false, 8m, 3m), (d.LoaiNgay, d.LaDem, d.SoGio, d.HeSo));
        Assert.Equal(24m, QuyDoi(ds));
    }

    [Fact]
    public void TC_OT_08_BO_thu_Tu_18_23_vuot_trang_ngay()
    {
        var ds = Tinh(T(3, 10, 18), T(3, 10, 23), Lich());
        var kq = TranOT.Kiem([], ds, false, _ => 8m, ThamSoTranOT.MacDinh);
        Assert.Equal(5m, ds.Sum(d => d.SoGio));
        Assert.Equal("OT_VUOT_TRAN_NGAY", kq.MaLoi);
    }

    [Fact]
    public void TC_OT_09_21_23_ngay_thuong_doan_ban_ngay_cua_chinh_phieu_lam_dem_210()
    {
        var ds = Tinh(T(3, 9, 21), T(3, 9, 23), Lich());
        Assert.Equal([1.5m, 2.1m], ds.Select(d => d.HeSo));
    }

    [Fact]
    public void Co_OT_ban_ngay_tu_phieu_khac_lam_dem_210()
    {
        var d = Assert.Single(Tinh(T(3, 9, 22), T(3, 10, 0), Lich(), new DateOnly(2027, 3, 9)));
        Assert.Equal(2.1m, d.HeSo);
    }

    [Fact]
    public void Ngay_le_dem_va_nghi_tuan_dem_khong_phu_thuoc_OT_ban_ngay()
    {
        Assert.Equal(3.9m, PhanDoanOT.HeSo(LoaiOT.NgayLe, true, false, Hs));
        Assert.Equal(2.7m, PhanDoanOT.HeSo(LoaiOT.NgayNghiTuan, true, true, Hs));
    }

    [Fact]
    public void Bat_dau_dung_22h_toan_bo_la_dem()
    {
        var d = Assert.Single(Tinh(T(3, 9, 22), T(3, 9, 23), Lich()));
        Assert.True(d.LaDem);
    }

    [Fact]
    public void Ket_thuc_dung_22h_khong_co_doan_dem()
    {
        var d = Assert.Single(Tinh(T(3, 9, 18), T(3, 9, 22), Lich()));
        Assert.False(d.LaDem);
        Assert.Equal(4m, d.SoGio);
    }

    [Fact]
    public void Qua_06h_cat_thanh_dem_va_ngay()
    {
        var ds = Tinh(T(3, 9, 4), T(3, 9, 8), Lich());
        Assert.Equal([(true, 2m), (false, 2m)], ds.Select(d => (d.LaDem, d.SoGio)));
        Assert.Equal(2.1m, ds[0].HeSo); // 06–08 cùng phiếu là OT ban ngày của ngày 09/03
    }

    [Fact]
    public void Qua_nua_dem_cung_loai_van_tach_theo_ngay_lich()
    {
        var ds = Tinh(T(3, 9, 23), T(3, 10, 1), Lich());
        Assert.Equal([new DateOnly(2027, 3, 9), new DateOnly(2027, 3, 10)], ds.Select(d => d.NgayLich));
        Assert.All(ds, d => Assert.True(d.LaDem));
    }

    [Fact]
    public void Phieu_12h_qua_dem_dung_tong_va_gio_dem()
    {
        var ds = Tinh(T(3, 9, 18), T(3, 10, 6), Lich());
        var tong = PhanDoanOT.Tong(ds);
        Assert.Equal((12m, 8m), (tong.SoGio, tong.SoGioDem));
        Assert.Equal(3, ds.Count);
    }

    [Fact]
    public void Phut_le_lam_tron_hai_chu_so()
    {
        var d = Assert.Single(Tinh(T(3, 9, 18), T(3, 9, 18, 20), Lich()));
        Assert.Equal(0.33m, d.SoGio);
    }

    [Fact]
    public void Khoang_rong_hoac_nguoc_tra_rong()
    {
        Assert.Empty(Tinh(T(3, 9, 18), T(3, 9, 18), Lich()));
        Assert.Empty(Tinh(T(3, 9, 18), T(3, 9, 17), Lich()));
    }

    [Fact]
    public void Loai_OT_cua_phieu_la_loai_nhieu_gio_nhat()
    {
        var ds = Tinh(T(3, 12, 22), T(3, 13, 6), Lich(bo: false, off: new DateOnly(2027, 3, 12)));
        Assert.Equal(LoaiOT.NgayThuong, PhanDoanOT.Tong(ds).LoaiOT);
    }

    [Fact]
    public void Khung_dem_theo_tham_so()
    {
        var hs = Hs with { DemTu = new TimeOnly(21, 0), DemDen = new TimeOnly(5, 0) };
        var ds = PhanDoanOT.Tinh(T(3, 9, 20), T(3, 9, 22), Lich(), new HashSet<DateOnly>(), hs);
        Assert.Equal([false, true], ds.Select(d => d.LaDem));
    }

    [Fact]
    public void BO_thu_Bay_13h_vuot_trang_ngay()
    {
        var ds = Tinh(T(3, 13, 8), T(3, 13, 21), Lich());
        Assert.Equal("OT_VUOT_TRAN_NGAY", TranOT.Kiem([], ds, false, _ => 0m, ThamSoTranOT.MacDinh).MaLoi);
    }
}
