using HotelHR.Application.Common;
using HotelHR.Application.Services.Luong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B6A – quy tắc thuần: dòng biến động, liên tục biểu thuế, chuẩn hóa tham số, đọc ô import.</summary>
public class QuyTacLuongTests
{
    private static readonly KyLuong Ky12 = new()
    {
        Nam = 2026, Thang = 12, TuNgay = new(2026, 12, 1), DenNgay = new(2026, 12, 31), TrangThai = TrangThaiKyLuong.Mo,
    };

    private static KhoanLuong Khoan(string ma, CachTinhKhoanLuong ct = CachTinhKhoanLuong.NhapTay, bool hd = true) =>
        new() { Ma = ma, Ten = ma, CachTinh = ct, DangHoatDong = hd };

    [Theory]
    [InlineData("1", null)]
    [InlineData("1000000000", null)]
    [InlineData("0", MaLoiLuong.SoTienKhongHopLe)]
    [InlineData("0.5", MaLoiLuong.SoTienKhongHopLe)]
    [InlineData("1000000001", MaLoiLuong.SoTienKhongHopLe)]
    public void SoTien(string v, string? ma) =>
        Assert.Equal(ma, KiemTraBienDong.SoTien(decimal.Parse(v, System.Globalization.CultureInfo.InvariantCulture)));

    [Fact]
    public void Khoan_ngung_va_khong_nhap_tay()
    {
        Assert.Null(KiemTraBienDong.Khoan(Khoan("THUONG")));
        Assert.Equal(MaLoiLuong.DongKhoanKhongTonTai, KiemTraBienDong.Khoan(null));
        Assert.Equal(MaLoiLuong.DongKhoanKhongTonTai, KiemTraBienDong.Khoan(Khoan("X", hd: false)));
        Assert.Equal(MaLoiLuong.KhoanKhongNhapTay, KiemTraBienDong.Khoan(Khoan("BH_NLD", CachTinhKhoanLuong.CoDinh)));
    }

    [Fact]
    public void Nhan_vien_nghi_truoc_ky_chi_nhan_truy_khoan()
    {
        var nghi = new NhanVienBienDong(1, new(2025, 1, 1), new(2026, 10, 31));
        Assert.Equal(MaLoiLuong.NhanVienKhongThuocKy, KiemTraBienDong.NhanVien(nghi, Khoan("THUONG"), Ky12));
        Assert.Null(KiemTraBienDong.NhanVien(nghi, Khoan("TRUY_LINH"), Ky12));
        Assert.Equal(MaLoiLuong.NhanVienKhongThuocKy,
            KiemTraBienDong.NhanVien(new(2, new(2027, 1, 1), null), Khoan("THUONG"), Ky12));
    }

    [Fact]
    public void Ky_goc_phai_khoa_va_truoc_ky_nhan()
    {
        var khoa = new KyGocBienDong(5, new(2026, 10, 31), TrangThaiKyLuong.DaKhoa);
        Assert.Null(KiemTraBienDong.KyGoc(Khoan("TRUY_THU"), khoa, 5, Ky12));
        Assert.Equal(MaLoiLuong.ThieuKyGoc, KiemTraBienDong.KyGoc(Khoan("TRUY_THU"), khoa with { TrangThai = TrangThaiKyLuong.Mo }, 5, Ky12));
        Assert.Equal(MaLoiLuong.ThieuKyGoc, KiemTraBienDong.KyGoc(Khoan("TRUY_THU"), khoa with { DenNgay = new(2026, 12, 31) }, 5, Ky12));
        Assert.Equal(MaLoiLuong.ThieuKyGoc, KiemTraBienDong.KyGoc(Khoan("THUONG"), khoa, 5, Ky12));
        Assert.Null(KiemTraBienDong.KyGoc(Khoan("THUONG"), null, null, Ky12));
    }

    public static TheoryData<BacThueLenh[]> BieuThueSai => new()
    {
        Array.Empty<BacThueLenh>(),
        new BacThueLenh[] { new(1, 1, null, 5) },
        new BacThueLenh[] { new(1, 0, 10, 5), new(2, 11, null, 10) },
        new BacThueLenh[] { new(1, 0, 10, 5), new(2, 10, 20, 10) },
        new BacThueLenh[] { new(1, 0, null, 5), new(2, 10, null, 10) },
        new BacThueLenh[] { new(1, 0, null, 101) },
        new BacThueLenh[] { new(1, 0, 10, 5), new(3, 10, null, 10) },
    };

    [Theory]
    [MemberData(nameof(BieuThueSai))]
    public void Bieu_thue_khong_lien_tuc(BacThueLenh[] bac) =>
        Assert.Equal(MaLoiLuong.BieuThueKhongLienTuc, Assert.Throws<LoiNghiepVuException>(() => BieuThueService.KiemTraLienTuc(bac)).Ma);

    [Fact]
    public void Bieu_thue_hop_le_khong_phu_thuoc_thu_tu_gui() =>
        BieuThueService.KiemTraLienTuc([new(2, 10, null, 10), new(1, 0, 10, 5)]);

    [Theory]
    [InlineData(MaThamSo.LuongCoSo, " 2530000 ", "2530000")]
    [InlineData(MaThamSo.BhTyLeBhxhNld, "8.50", "8.5")]
    [InlineData(MaThamSo.DoanPhiBat, "TRUE", "true")]
    [InlineData(MaThamSo.SvcHinhThucChiTra, "chi_rieng", "CHI_RIENG")]
    public void Chuan_hoa_tham_so(string ma, string vao, string ra) =>
        Assert.Equal(ra, ThamSoLuongDinhNghia.ChuanHoa(ThamSoLuongDinhNghia.Tim(ma), vao));

    [Theory]
    [InlineData(MaThamSo.LuongCoSo, "2530000.5")]
    [InlineData(MaThamSo.BhTyLeBhxhNld, "-1")]
    [InlineData(MaThamSo.DoanPhiBat, "co")]
    [InlineData(MaThamSo.SvcHinhThucChiTra, "TIEN_MAT")]
    [InlineData(MaThamSo.LuongImportToiDaDong, "abc")]
    public void Tham_so_sai(string ma, string vao) =>
        Assert.Equal(MaLoiLuong.GiaTriThamSoKhongHopLe,
            Assert.Throws<LoiNghiepVuException>(() => ThamSoLuongDinhNghia.ChuanHoa(ThamSoLuongDinhNghia.Tim(ma), vao)).Ma);

    [Fact]
    public void Doc_o_import()
    {
        Assert.Equal(1500000m, ImportBienDongLuongService.DocSoTien("1500000"));
        Assert.Null(ImportBienDongLuongService.DocSoTien("1.500.000"));
        Assert.Equal((2026, 10), ImportBienDongLuongService.DocKyGoc("10/2026"));
        Assert.Null(ImportBienDongLuongService.DocKyGoc("13/2026"));
        Assert.True(ImportBienDongLuongService.DungTieuDe(["manhanvien", "MaKhoan", "SoTien", "GhiChu", "KyGoc"]));
    }
}
