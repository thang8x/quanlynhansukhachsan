using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B4C.2 – tính ngày nghỉ thuần (02 §4.2 bước 3–4): đơn vị, buổi, ngày lịch, rải giờ nghỉ bù.</summary>
public class TinhNgayNghiTests
{
    private static readonly DateOnly T2 = new(2027, 3, 8);

    /// <summary>T2–CN tuần 08/03/2027: T7, CN nghỉ tuần; T4 là lễ.</summary>
    private static IReadOnlyList<NgayLich> Lich() => [.. Enumerable.Range(0, 7).Select(i =>
    {
        var d = T2.AddDays(i);
        var loai = i is 5 or 6 ? LoaiNgayLich.NghiTuan : i == 2 ? LoaiNgayLich.Le : LoaiNgayLich.LamViec;
        return new NgayLich(d, loai, loai == LoaiNgayLich.LamViec ? 8 : 0);
    })];

    private static IReadOnlyList<NgayTrongDonDto> Tinh(DonViNghi donVi, BuoiNghi dau, BuoiNghi cuoi, int soNgay = 7,
        CachDemNgayNghi dem = CachDemNgayNghi.NgayLamViec, decimal? gio = null) =>
        TinhNgayNghi.Tinh(Lich(), donVi, dem, T2, T2.AddDays(soNgay - 1), dau, cuoi, gio);

    [Fact]
    public void Ngay_lam_viec_bo_le_va_cuoi_tuan_nua_ngay_dau_cuoi()
    {
        var kq = Tinh(DonViNghi.NuaNgay, BuoiNghi.Chieu, BuoiNghi.Sang, soNgay: 5);
        Assert.Equal([0.5m, 1m, 0m, 1m, 0.5m], kq.Select(x => x.SoNgay));
        Assert.Equal(3m, kq.Where(x => x.Tinh).Sum(x => x.SoNgay));
    }

    [Fact]
    public void Ngay_lich_tinh_ca_le_va_cuoi_tuan()
    {
        var kq = Tinh(DonViNghi.Ngay, BuoiNghi.CaNgay, BuoiNghi.CaNgay, dem: CachDemNgayNghi.NgayLich);
        Assert.Equal(7m, kq.Sum(x => x.SoNgay));
    }

    [Theory]
    [InlineData(DonViNghi.Ngay, BuoiNghi.Sang, BuoiNghi.CaNgay)]
    [InlineData(DonViNghi.NuaNgay, BuoiNghi.Sang, BuoiNghi.CaNgay)]   // nhiều ngày không bắt đầu buổi sáng
    [InlineData(DonViNghi.NuaNgay, BuoiNghi.CaNgay, BuoiNghi.Chieu)]  // nhiều ngày không kết thúc buổi chiều
    public void Sai_don_vi_E7009(DonViNghi donVi, BuoiNghi dau, BuoiNghi cuoi)
    {
        var ex = Assert.Throws<LoiNghiepVuException>(() => Tinh(donVi, dau, cuoi, soNgay: 2));
        Assert.Equal(MaLoiNghiPhep.DonViNghiKhongHopLe, ex.Ma);
    }

    [Fact]
    public void Chi_cuoi_tuan_E7008()
    {
        var ex = Assert.Throws<LoiNghiepVuException>(() =>
            TinhNgayNghi.Tinh(Lich(), DonViNghi.Ngay, CachDemNgayNghi.NgayLamViec, T2.AddDays(5), T2.AddDays(6),
                BuoiNghi.CaNgay, BuoiNghi.CaNgay, null));
        Assert.Equal(MaLoiNghiPhep.KhongCoNgayNghi, ex.Ma);
    }

    [Fact]
    public void Nghi_bu_rai_gio_theo_gio_chuan()
    {
        var kq = Tinh(DonViNghi.Gio, BuoiNghi.CaNgay, BuoiNghi.CaNgay, soNgay: 4, gio: 20);
        Assert.Equal([8m, 8m, 0m, 4m], kq.Select(x => x.SoGio ?? 0));
        Assert.Equal([1m, 1m, 0m, 0.5m], kq.Select(x => x.SoNgay));
    }

    [Theory]
    [InlineData(BuoiNghi.CaNgay, BuoiNghi.Sang, true)]
    [InlineData(BuoiNghi.Sang, BuoiNghi.Chieu, false)]
    [InlineData(BuoiNghi.Chieu, BuoiNghi.Chieu, true)]
    public void Chong_buoi(BuoiNghi a, BuoiNghi b, bool chong) => Assert.Equal(chong, TinhNgayNghi.ChongBuoi(a, b));
}
