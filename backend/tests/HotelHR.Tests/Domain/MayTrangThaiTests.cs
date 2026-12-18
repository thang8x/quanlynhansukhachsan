using HotelHR.Application.Common;
using HotelHR.Domain.Common;

namespace HotelHR.Tests.Domain;

public class MayTrangThaiTests
{
    private enum TrangThai { Nhap, ChoDuyet, DaDuyet, TuChoi }
    private enum HanhDong { Gui, Duyet, TuChoi, TraLai }

    private static readonly MayTrangThai<TrangThai, HanhDong> May = new(
    [
        (TrangThai.Nhap, HanhDong.Gui, TrangThai.ChoDuyet),
        (TrangThai.ChoDuyet, HanhDong.Duyet, TrangThai.DaDuyet),
        (TrangThai.ChoDuyet, HanhDong.TuChoi, TrangThai.TuChoi),
        (TrangThai.ChoDuyet, HanhDong.TraLai, TrangThai.Nhap),
    ]);

    [Fact]
    public void Chuyen_hop_le_tra_trang_thai_moi()
    {
        Assert.Equal(TrangThai.ChoDuyet, May.Chuyen(TrangThai.Nhap, HanhDong.Gui));
        Assert.Equal(TrangThai.Nhap, May.Chuyen(TrangThai.ChoDuyet, HanhDong.TraLai));
    }

    [Fact]
    public void Chuyen_khong_hop_le_nem_loi_nghiep_vu()
    {
        Assert.False(May.CoTheThucHien(TrangThai.DaDuyet, HanhDong.Duyet));
        var loi = Assert.Throws<LoiNghiepVuException>(() => May.Chuyen(TrangThai.Nhap, HanhDong.Duyet));
        Assert.Equal("CHUYEN_TRANG_THAI_KHONG_HOP_LE", loi.Ma);
    }

    [Fact]
    public void Hanh_dong_hop_le_theo_trang_thai()
    {
        Assert.Equal([HanhDong.Duyet, HanhDong.TuChoi, HanhDong.TraLai], May.HanhDongHopLe(TrangThai.ChoDuyet));
        Assert.Empty(May.HanhDongHopLe(TrangThai.DaDuyet));
    }

    [Fact]
    public void Khai_bao_trung_chuyen_trang_thai_bi_chan()
    {
        Assert.Throws<ArgumentException>(() => new MayTrangThai<TrangThai, HanhDong>(
        [
            (TrangThai.Nhap, HanhDong.Gui, TrangThai.ChoDuyet),
            (TrangThai.Nhap, HanhDong.Gui, TrangThai.DaDuyet),
        ]));
    }
}
