using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B4A.2 – quy tắc phân loại ngày của lịch quy ước (module-4/02 §2, BR-CH-02/03) và gợi ý nghỉ bù lễ (W7008).</summary>
public class LichQuyUocTests
{
    // Tuần 07/12/2026 (T2) … 13/12/2026 (CN).
    private static readonly DateOnly T2 = new(2026, 12, 7);
    private static readonly DateOnly T3 = T2.AddDays(1);
    private static readonly DateOnly T4 = T2.AddDays(2);
    private static readonly DateOnly T7 = T2.AddDays(5);
    private static readonly DateOnly CN = T2.AddDays(6);
    private static readonly DateOnly VaoLam = new(2024, 1, 2);

    private static LoaiNgayLich PhanLoai(NhomLaoDong nhom, DateOnly ngay, LoaiNgayLe? le = null, bool? khaiBao = null,
        DateOnly? vaoLam = null, DateOnly? nghiViec = null) =>
        LichQuyUoc.PhanLoai(nhom, vaoLam ?? VaoLam, nghiViec, ngay, le, khaiBao);

    [Fact]
    public void Moc_ngay_dung_thu()
    {
        Assert.Equal(DayOfWeek.Monday, T2.DayOfWeek);
        Assert.Equal(DayOfWeek.Sunday, CN.DayOfWeek);
    }

    [Theory]
    [InlineData(0, LoaiNgayLich.LamViec)]
    [InlineData(2, LoaiNgayLich.LamViec)]
    [InlineData(4, LoaiNgayLich.LamViec)]
    [InlineData(5, LoaiNgayLich.NghiTuan)]
    [InlineData(6, LoaiNgayLich.NghiTuan)]
    public void BO_nghi_T7_CN(int lechNgay, LoaiNgayLich mongDoi) =>
        Assert.Equal(mongDoi, PhanLoai(NhomLaoDong.BO, T2.AddDays(lechNgay)));

    [Theory]
    [InlineData(0, LoaiNgayLich.LamViec)]
    [InlineData(5, LoaiNgayLich.LamViec)]
    [InlineData(6, LoaiNgayLich.NghiTuan)]
    public void Xoay_ca_mac_dinh_nghi_CN(int lechNgay, LoaiNgayLich mongDoi) =>
        Assert.Equal(mongDoi, PhanLoai(NhomLaoDong.XoayCa, T2.AddDays(lechNgay)));

    [Fact]
    public void Xoay_ca_khai_bao_ghi_de_quy_uoc()
    {
        Assert.Equal(LoaiNgayLich.LamViec, PhanLoai(NhomLaoDong.XoayCa, CN, khaiBao: false));
        Assert.Equal(LoaiNgayLich.NghiTuan, PhanLoai(NhomLaoDong.XoayCa, T3, khaiBao: true));
    }

    [Fact]
    public void BO_bo_qua_khai_bao() =>
        Assert.Equal(LoaiNgayLich.NghiTuan, PhanLoai(NhomLaoDong.BO, CN, khaiBao: false));

    [Theory]
    [InlineData(NhomLaoDong.BO, LoaiNgayLe.TheoLuat)]
    [InlineData(NhomLaoDong.XoayCa, LoaiNgayLe.TheoLuat)]
    [InlineData(NhomLaoDong.BO, LoaiNgayLe.CongTy)]
    [InlineData(NhomLaoDong.XoayCa, LoaiNgayLe.CongTy)]
    [InlineData(NhomLaoDong.BO, LoaiNgayLe.NghiBuLe)]
    public void Ngay_le_la_Le(NhomLaoDong nhom, LoaiNgayLe loai) =>
        Assert.Equal(LoaiNgayLich.Le, PhanLoai(nhom, T4, loai));

    [Fact]
    public void Ngay_nghi_bu_le_voi_xoay_ca_la_ngay_thuong()
    {
        Assert.Equal(LoaiNgayLich.LamViec, PhanLoai(NhomLaoDong.XoayCa, T2, LoaiNgayLe.NghiBuLe));
        Assert.Equal(LoaiNgayLich.NghiTuan, PhanLoai(NhomLaoDong.XoayCa, CN, LoaiNgayLe.NghiBuLe));
        Assert.Equal(LoaiNgayLich.NghiTuan, PhanLoai(NhomLaoDong.XoayCa, T3, LoaiNgayLe.NghiBuLe, khaiBao: true));
    }

    [Fact]
    public void Le_uu_tien_hon_khai_bao_lam_viec() =>
        Assert.Equal(LoaiNgayLich.Le, PhanLoai(NhomLaoDong.XoayCa, CN, LoaiNgayLe.TheoLuat, khaiBao: false));

    [Fact]
    public void Ngoai_thoi_gian_lam_viec_khong_thuoc_nhan_su()
    {
        Assert.Equal(LoaiNgayLich.KhongThuocNhanSu, PhanLoai(NhomLaoDong.BO, T2, vaoLam: T3));
        Assert.Equal(LoaiNgayLich.LamViec, PhanLoai(NhomLaoDong.BO, T3, vaoLam: T3));
        Assert.Equal(LoaiNgayLich.LamViec, PhanLoai(NhomLaoDong.BO, T3, nghiViec: T3));
        Assert.Equal(LoaiNgayLich.KhongThuocNhanSu, PhanLoai(NhomLaoDong.BO, T4, LoaiNgayLe.TheoLuat, nghiViec: T3));
    }

    [Fact]
    public void Goi_y_nghi_bu_khi_le_theo_luat_vao_T7_CN()
    {
        var trong = new HashSet<DateOnly>();
        Assert.Equal(T2.AddDays(7), NgayLeService.GoiYNgayNghiBu(T7, LoaiNgayLe.TheoLuat, trong));
        Assert.Equal(T2.AddDays(7), NgayLeService.GoiYNgayNghiBu(CN, LoaiNgayLe.TheoLuat, trong));
        // T2 kế tiếp cũng là lễ ⇒ dời sang T3.
        Assert.Equal(T2.AddDays(8), NgayLeService.GoiYNgayNghiBu(CN, LoaiNgayLe.TheoLuat, new HashSet<DateOnly> { T2.AddDays(7) }));
    }

    [Fact]
    public void Khong_goi_y_khi_ngay_thuong_hoac_khong_phai_le_theo_luat()
    {
        var trong = new HashSet<DateOnly>();
        Assert.Null(NgayLeService.GoiYNgayNghiBu(T4, LoaiNgayLe.TheoLuat, trong));
        Assert.Null(NgayLeService.GoiYNgayNghiBu(T7, LoaiNgayLe.CongTy, trong));
        Assert.Null(NgayLeService.GoiYNgayNghiBu(CN, LoaiNgayLe.NghiBuLe, trong));
    }
}
