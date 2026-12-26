using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B5B.1 – sinh lịch theo mẫu (module-5/02 §3.2, TC-LICH-01/02) và gộp nguồn lịch cho M4 (02 §6.1, TC-LICH-17).</summary>
public class SinhLichTests
{
    private static readonly DateOnly D0 = new(2027, 1, 1);

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(7, 8)]
    [InlineData(8, 1)]
    [InlineData(-1, 8)]   // ngày trước ngày bắt đầu chu kỳ: mod không âm
    [InlineData(-9, 8)]
    public void Ngay_thu_trong_chu_ky_8_ngay(int lech, int mongDoi) =>
        Assert.Equal(mongDoi, SinhLich.NgayThu(D0.AddDays(lech), D0, 8));

    [Fact]
    public void Bon_kip_lech_pha_2_ngay_luon_du_moi_ca_moi_ngay()
    {
        // S=1 C=2 D=3 OFF=9: S S C C D D OFF OFF.
        int[] mau = [1, 1, 2, 2, 3, 3, 9, 9];
        var kips = Enumerable.Range(0, 4).Select(i => new KipSinhLich(i, D0.AddDays(-2 * i), mau)).ToList();
        for (var n = 0; n < 31; n++)
        {
            var ca = kips.Select(k => SinhLich.CaCuaNgay(k, D0.AddDays(n))).Order().ToList();
            Assert.Equal([1, 2, 3, 9], ca);
        }
    }

    [Fact]
    public void Quyet_dinh_ghi_de_theo_trang_thai_va_nguon()
    {
        Assert.Equal(HanhDongSinh.Them, SinhLich.QuyetDinh(null, 1, false));
        Assert.Equal(HanhDongSinh.BoQua, SinhLich.QuyetDinh(new(1, TrangThaiLich.DaCongBo, NguonLich.MauXoayVong, 2), 1, true));
        Assert.Equal(HanhDongSinh.BoQua, SinhLich.QuyetDinh(new(1, TrangThaiLich.Nhap, NguonLich.PhanTay, 2), 1, false));
        Assert.Equal(HanhDongSinh.CapNhat, SinhLich.QuyetDinh(new(1, TrangThaiLich.Nhap, NguonLich.PhanTay, 2), 1, true));
        Assert.Equal(HanhDongSinh.CapNhat, SinhLich.QuyetDinh(new(1, TrangThaiLich.Nhap, NguonLich.MauXoayVong, 2), 1, false));
        Assert.Equal(HanhDongSinh.BoQua, SinhLich.QuyetDinh(new(1, TrangThaiLich.Nhap, NguonLich.MauXoayVong, 1), 1, false));
    }

    [Fact]
    public void Khoang_lam_viec_cat_theo_ngay_vao_va_nghi()
    {
        Assert.Equal((D0.AddDays(14), D0.AddDays(30)), SinhLich.KhoangLamViec(D0, D0.AddDays(30), D0.AddDays(14), null));
        Assert.Equal((D0, D0.AddDays(9)), SinhLich.KhoangLamViec(D0, D0.AddDays(30), D0.AddYears(-1), D0.AddDays(9)));
        Assert.Null(SinhLich.KhoangLamViec(D0, D0.AddDays(30), D0.AddDays(31), null));
    }

    [Fact]
    public void Gop_nguon_lich_le_va_ngoai_nhan_su_giu_quy_uoc()
    {
        var le = new NgayLich(D0, LoaiNgayLich.Le, 0m);
        Assert.Equal(le, LichPhanCaNguon.GopNgay(le, (false, 8m)));
        var ngoai = new NgayLich(D0, LoaiNgayLich.KhongThuocNhanSu, 0m);
        Assert.Equal(ngoai, LichPhanCaNguon.GopNgay(ngoai, (false, 8m)));
        var cn = new NgayLich(D0, LoaiNgayLich.NghiTuan, 0m);
        Assert.Equal(cn, LichPhanCaNguon.GopNgay(cn, null)); // không có lịch ⇒ giữ quy ước
    }

    [Fact]
    public void Gop_nguon_lich_ca_lam_va_ca_nghi()
    {
        var cn = new NgayLich(D0, LoaiNgayLich.NghiTuan, 0m);
        Assert.Equal(new NgayLich(D0, LoaiNgayLich.LamViec, 7.5m), LichPhanCaNguon.GopNgay(cn, (false, 7.5m)));
        var t2 = new NgayLich(D0, LoaiNgayLich.LamViec, 8m);
        Assert.Equal(new NgayLich(D0, LoaiNgayLich.NghiTuan, 0m), LichPhanCaNguon.GopNgay(t2, (true, 0m)));
    }
}
