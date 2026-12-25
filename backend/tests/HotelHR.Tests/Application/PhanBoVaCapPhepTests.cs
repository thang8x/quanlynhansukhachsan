using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Application.Services.NghiPhep.SoDu;

namespace HotelHR.Tests.Application;

/// <summary>B4B.2 / B4B.3 – logic thuần: định mức, kế hoạch cấp (TC-PN-01..04), phân bổ tồn trước, nghỉ bù FIFO.</summary>
public class PhanBoVaCapPhepTests
{
    private static readonly DateOnly HanTon2026 = new(2027, 3, 31);
    private static DateOnly Han(int nam) => new(nam + 1, 3, 31);
    private static decimal Tong(IEnumerable<ButToanCapDuKien> ds) => ds.Sum(x => x.SoLuong);

    [Fact]
    public void TC_PN_01_du_12_thang_cap_du_ngay_01_01()
    {
        var kh = KeHoachCapPhep.LapKeHoach(new DateOnly(2020, 5, 4), 12, 2027, new DateOnly(2027, 1, 1), true);
        var bt = Assert.Single(kh);
        Assert.Equal("CAP:2027", bt.MaNguon);
        Assert.Equal(12m, bt.SoLuong);
        Assert.Equal(new DateOnly(2027, 1, 1), bt.NgayHieuLuc);
    }

    [Theory]
    [InlineData("2021-03-15", 2026, 13)] // mốc 5 năm tháng 3 ⇒ 12 + 9/12 = 12,75 ⇒ 13 (TC-PN-02)
    [InlineData("2021-03-15", 2027, 13)] // năm sau: đủ 1 mốc từ đầu năm
    [InlineData("2021-11-20", 2026, 12)] // mốc tháng 11 ⇒ 12 + 1/12 ⇒ 12
    [InlineData("2021-01-01", 2026, 13)] // mốc đúng 01/01 ⇒ tính trọn
    [InlineData("2015-06-01", 2026, 14)] // 11 năm ⇒ 2 mốc
    public void Dinh_muc_co_tham_nien(string vaoLam, int nam, int ketQua) =>
        Assert.Equal(ketQua, KeHoachCapPhep.DinhMucNam(12, DateOnly.Parse(vaoLam), nam, 5));

    [Fact]
    public void TC_PN_03_vao_15_07_tich_luy_6_ngay_nam_dau()
    {
        var v = new DateOnly(2026, 7, 15);
        var kh = KeHoachCapPhep.LapKeHoach(v, 12, 2026, new DateOnly(2027, 1, 1), thangVaoLamDuDieuKien: true);
        Assert.Equal(6, kh.Count);
        Assert.Equal("TL:2026-07", kh[0].MaNguon);
        Assert.Equal(new DateOnly(2026, 8, 1), kh[0].NgayHieuLuc);
        Assert.Equal(6m, Tong(kh));
    }

    [Fact]
    public void TC_PN_04_thang_vao_lam_khong_du_dieu_kien_khong_cap()
    {
        var kh = KeHoachCapPhep.LapKeHoach(new DateOnly(2026, 7, 25), 12, 2026, new DateOnly(2027, 1, 1), false);
        Assert.DoesNotContain(kh, x => x.MaNguon == "TL:2026-07");
        Assert.Equal(5m, Tong(kh));
    }

    [Fact]
    public void Tich_luy_chi_ghi_thang_da_qua()
    {
        var kh = KeHoachCapPhep.LapKeHoach(new DateOnly(2026, 7, 15), 12, 2026, new DateOnly(2026, 10, 3), true);
        Assert.Equal(["TL:2026-07", "TL:2026-08", "TL:2026-09"], kh.Select(x => x.MaNguon));
    }

    [Fact]
    public void Nam_thu_hai_tich_luy_den_D12_roi_cap_phan_con_lai_va_lam_tron()
    {
        // Vào 15/07/2026, cơ bản 13: T1–T7/2027 tích lũy 1,08; từ 15/07/2027 cấp 13 × 5/12 = 5,42; tổng 12,98 ⇒ làm tròn +0,02.
        var v = new DateOnly(2026, 7, 15);
        var giuaNam = KeHoachCapPhep.LapKeHoach(v, 13, 2027, new DateOnly(2027, 7, 15), true);
        Assert.Equal(6, giuaNam.Count(x => x.MaNguon.StartsWith("TL:", StringComparison.Ordinal)));
        Assert.Contains(giuaNam, x => x.MaNguon == "CAP:2027" && x.SoLuong == 5.42m && x.NgayHieuLuc == new DateOnly(2027, 7, 15));

        var cuoiNam = KeHoachCapPhep.LapKeHoach(v, 13, 2027, new DateOnly(2028, 1, 1), true);
        Assert.Contains(cuoiNam, x => x.MaNguon == "TRON:2027" && x.SoLuong == 0.02m);
        Assert.Equal(13m, Tong(cuoiNam));
    }

    [Fact]
    public void D12_dung_ngay_01_thang_cap_ca_thang_do()
    {
        var kh = KeHoachCapPhep.LapKeHoach(new DateOnly(2026, 7, 1), 12, 2027, new DateOnly(2028, 1, 1), true);
        Assert.Equal(6, kh.Count(x => x.MaNguon.StartsWith("TL:", StringComparison.Ordinal)));
        Assert.Contains(kh, x => x.MaNguon == "CAP:2027" && x.SoLuong == 6m);
        Assert.Equal(12m, Tong(kh));
    }

    [Fact]
    public void Chua_den_nam_khong_ghi_gi() =>
        Assert.Empty(KeHoachCapPhep.LapKeHoach(new DateOnly(2020, 1, 1), 12, 2027, new DateOnly(2026, 12, 31), true));

    [Fact]
    public void TC_PN_06_phan_bo_lay_ton_truoc_khi_con_han()
    {
        var kd = new Dictionary<int, decimal> { [2026] = 2m, [2027] = 12m };
        var pb = PhanBoSoDu.PhanBoPhepNam(
            [new(new DateOnly(2027, 3, 30), 1m), new(new DateOnly(2027, 3, 31), 1m), new(new DateOnly(2027, 4, 1), 1m)],
            kd, Han, _ => true);
        Assert.Equal([new PhanBoPhep(2026, 2m, null), new PhanBoPhep(2027, 1m, null)], pb);
    }

    [Fact]
    public void Ton_qua_han_khong_duoc_dung()
    {
        var kd = new Dictionary<int, decimal> { [2026] = 5m, [2027] = 0.5m };
        var ex = Assert.Throws<LoiNghiepVuException>(() =>
            PhanBoSoDu.PhanBoPhepNam([new(new DateOnly(2027, 4, 2), 1m)], kd, Han, _ => true));
        Assert.Equal(MaLoiNghiPhep.SoDuPhepKhongDu, ex.Ma);
        Assert.Equal(["0.5"], ex.ChiTiet);
    }

    [Fact]
    public void Quy_nam_sau_chua_cap_E7023()
    {
        var kd = new Dictionary<int, decimal> { [2026] = 5m };
        var ex = Assert.Throws<LoiNghiepVuException>(() =>
            PhanBoSoDu.PhanBoPhepNam([new(new DateOnly(2027, 5, 4), 1m)], kd, Han, n => n == 2026));
        Assert.Equal(MaLoiNghiPhep.QuyPhepNamSauChuaCap, ex.Ma);
    }

    [Fact]
    public void Nghi_bu_FIFO_theo_han_va_bo_nguon_het_han()
    {
        var nguon = new[]
        {
            new NguonBu(1, new DateOnly(2026, 9, 1), new DateOnly(2026, 12, 1), 8m, null), // hết hạn trước ngày nghỉ
            new NguonBu(2, new DateOnly(2026, 10, 1), new DateOnly(2027, 1, 31), 4m, null),
            new NguonBu(3, new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28), 8m, null),
        };
        var pb = PhanBoSoDu.PhanBoNghiBu(nguon, new DateOnly(2026, 12, 20), 6m);
        Assert.Equal([new PhanBoBu(2, 4m, new DateOnly(2027, 1, 31)), new PhanBoBu(3, 2m, new DateOnly(2027, 2, 28))], pb);

        var ex = Assert.Throws<LoiNghiepVuException>(() => PhanBoSoDu.PhanBoNghiBu(nguon, new DateOnly(2026, 12, 20), 13m));
        Assert.Equal(MaLoiNghiPhep.SoDuNghiBuKhongDu, ex.Ma);
    }

    [Fact]
    public void Tong_kha_dung_gom_ton_con_han() =>
        Assert.Equal(7m, PhanBoSoDu.TongKhaDung(new Dictionary<int, decimal> { [2026] = 3m, [2027] = 4m },
            new DateOnly(2027, 3, 31), _ => HanTon2026));
}
