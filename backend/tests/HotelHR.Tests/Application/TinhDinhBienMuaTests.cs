using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.DinhBienMua;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B5F.1 – hàm thuần định biên theo mùa / đề xuất / hiệu chỉnh (M5-AN-05 §8 TC-DB).</summary>
public class TinhDinhBienMuaTests
{
    private static DateOnly D(int y, int m, int d) => new(y, m, d);
    private static readonly HashSet<DateOnly> KhongLe = [];

    [Fact]
    public void Mua_lap_hang_nam_vat_qua_nam_va_mua_rieng_nam()
    {
        var tet = new MuaTra(1, D(2000, 12, 20), D(2000, 1, 10), 1, true);
        Assert.True(tet.Chua(D(2027, 12, 31)));
        Assert.True(tet.Chua(D(2028, 1, 5)));
        Assert.False(tet.Chua(D(2027, 6, 1)));
        var rieng = new MuaTra(2, D(2027, 7, 1), D(2027, 8, 31), 1, false);
        Assert.True(rieng.Chua(D(2027, 7, 15)));
        Assert.False(rieng.Chua(D(2028, 7, 15)));
    }

    [Fact]
    public void TC_DB_03_mua_chong_ngay()
    {
        var he = new MuaTra(1, D(2000, 6, 1), D(2000, 8, 31), 1, true);
        var thang8 = new MuaTra(2, D(2027, 8, 20), D(2027, 9, 10), 1, false);
        var thang10 = new MuaTra(3, D(2027, 10, 1), D(2027, 10, 31), 1, false);
        var dong = new MuaTra(4, D(2000, 12, 1), D(2000, 2, 28), 1, true);
        var tet = new MuaTra(5, D(2000, 1, 20), D(2000, 2, 10), 1, true);
        Assert.True(TinhDinhBienMua.ChongNhau(he, thang8));
        Assert.True(TinhDinhBienMua.ChongNhau(thang8, he));
        Assert.False(TinhDinhBienMua.ChongNhau(he, thang10));
        Assert.True(TinhDinhBienMua.ChongNhau(dong, tet));
        Assert.False(TinhDinhBienMua.ChongNhau(he, dong));
        Assert.False(TinhDinhBienMua.ChongNhau(thang8, thang10));
    }

    [Fact]
    public void TC_DB_01_02_dinh_bien_theo_mua_uu_tien_cao_roi_mac_dinh()
    {
        var cao = new MuaTra(10, D(2000, 6, 1), D(2000, 8, 31), 5, true);
        var thap = new MuaTra(11, D(2000, 7, 1), D(2000, 7, 31), 1, true);
        var bang = new BangDinhBien(new Dictionary<(int, int, LoaiNgay, int?), int>
        {
            [(1, 100, LoaiNgay.NgayThuong, null)] = 2,
            [(1, 100, LoaiNgay.NgayThuong, 10)] = 5,
            [(1, 100, LoaiNgay.NgayThuong, 11)] = 9,
            [(1, 200, LoaiNgay.NgayThuong, null)] = 1,
        }, [thap, cao]);
        var thu2Thang7 = D(2027, 7, 5);
        Assert.Equal(10, bang.MuaIdCuaNgay(thu2Thang7));
        var o = bang.TheoNgay(thu2Thang7, KhongLe).ToList();
        Assert.Contains((1, 100, 5), o);   // mùa ưu tiên cao thắng
        Assert.Contains((1, 200, 1), o);   // mùa chưa có ô ⇒ mặc định
        Assert.Contains((1, 100, 2), bang.TheoNgay(D(2027, 3, 1), KhongLe));
        Assert.Empty(bang.TheoNgay(D(2027, 7, 3), KhongLe)); // thứ Bảy – không có định biên cuối tuần
    }

    [Fact]
    public void TC_DB_04_05_de_xuat_ngay_va_san()
    {
        Assert.Equal(5, TinhDinhBienMua.DeXuatNgay(100, 70m, 14m, 0));
        Assert.Equal(2, TinhDinhBienMua.DeXuatNgay(10, 70m, 14m, 2));
        Assert.Equal(3, TinhDinhBienMua.DeXuatNgay(10, 70m, 0m, 3));
    }

    [Fact]
    public void TC_DB_06_phan_vi_va_trung_vi()
    {
        Assert.Equal(5, TinhDinhBienMua.PhanVi([1, 2, 3, 4, 5], 100));
        Assert.Equal(5, TinhDinhBienMua.PhanVi([1, 2, 3, 4, 5], 80)); // 4.2 ⇒ 5
        Assert.Equal(4, TinhDinhBienMua.PhanVi([4, 4, 4], 80));
        Assert.Equal(0, TinhDinhBienMua.PhanVi([], 80));
        Assert.Equal(2.5m, TinhDinhBienMua.TrungVi([1m, 4m, 2m, 3m]));
        Assert.Null(TinhDinhBienMua.TrungVi([]));
    }

    [Fact]
    public void TC_DB_08_hoi_quy_tuyen_tinh()
    {
        var diem = Enumerable.Range(1, 60).Select(i => ((decimal)(50 + i), 1.5m + 0.08m * (50 + i))).ToList();
        var hq = TinhDinhBienMua.HoiQuy(diem)!.Value;
        Assert.Equal(1.5m, hq.A);
        Assert.Equal(0.08m, hq.B);
        Assert.Equal(1m, hq.R2);
        Assert.Null(TinhDinhBienMua.HoiQuy([(1m, 2m)]));
        Assert.Null(TinhDinhBienMua.HoiQuy([(1m, 2m), (1m, 3m)]));
    }

    [Fact]
    public void Kha_nang_nhan_su_tuan()
    {
        ODeXuatDinhBienDto O(LoaiNgay l, int n) => new(1, l, null, n, 1);
        var kq = DeXuatDinhBienService.TinhKhaNang([O(LoaiNgay.NgayThuong, 4), O(LoaiNgay.CuoiTuan, 6), O(LoaiNgay.NgayLe, 9)], 4);
        Assert.Equal(32m, kq.CanMoiTuan);
        Assert.Equal(24m, kq.CoMoiTuan);
        Assert.Equal(8m, kq.ThieuMoiTuan);
        Assert.Equal(25m, kq.TyLeThieu);
    }

    [Fact]
    public void TC_DB_09_kiem_dong_import_ke_hoach()
    {
        IReadOnlyList<string> R(params string[] c) => c;
        var (hopLe, loi) = KeHoachCongSuatService.KiemDong([
            R("01/07/2027", "KH", "120", "110", "", ""),
            R("02/07/2027", "TT", "100", "", "190", "150"),
            R("32/07/2027", "KH", "1"),
            R("03/07/2027", "XX", "1"),
            R("04/07/2027", "KH", "-1"),
            R("05/07/2027", "KH", ""),
            R("01/07/2027", "", "5"),
            R("", "", "", "", "", ""),
            R("06/07/2027", "kh", "10", "1.5"),
        ]);
        Assert.Equal(2, hopLe.Count);
        Assert.Equal(new DongKeHoachLenh(D(2027, 7, 1), false, 120, 110, null, null), hopLe[0]);
        Assert.True(hopLe[1].LaThucTe);
        Assert.Equal(["K01", "K04", "K02", "K02", "K03", "K02"], loi.Select(l => l.Ma));
        Assert.Equal([4, 5, 6, 7, 8, 10], loi.Select(l => l.Dong));
        Assert.Equal("Phòng trả", loi[^1].Cot);
    }
}
