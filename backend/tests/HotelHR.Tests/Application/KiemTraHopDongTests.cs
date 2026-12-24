using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B3B.1 – quy tắc lập HĐ thuần (TC-HD-02…07, 18, 22…25; BR-31…36, BR-45).</summary>
public class KiemTraHopDongTests
{
    private static readonly DateOnly D = new(2027, 1, 1);
    private const decimal ToiThieuThang = 5_310_000m;

    private static ThongTinHopDongLenh Lenh(
        LoaiHopDong loai = LoaiHopDong.XacDinhThoiHan, DateOnly? hieuLuc = null, DateOnly? hetHan = null,
        decimal coBan = 8_000_000m, decimal hieuQua = 0, decimal? chinhThuc = null, decimal? baoHiem = null, decimal? tyLe = null,
        int? truoc = null, int chucDanh = 1, HinhThucTraLuong hinhThuc = HinhThucTraLuong.TheoThang)
    {
        var tu = hieuLuc ?? D;
        return new(loai, truoc, tu, tu, hetHan ?? (loai == LoaiHopDong.KhongXacDinhThoiHan ? null : tu.AddMonths(12).AddDays(-1)),
            chucDanh, 1, null, hinhThuc, coBan, hieuQua, tyLe ?? (loai == LoaiHopDong.ThuViec ? 100m : null), chinhThuc, null, baoHiem ?? coBan, [], null, null, null);
    }

    private static BoiCanhKiemTraHopDong BoiCanh(
        TrinhDoYeuCau trinhDo = TrinhDoYeuCau.TrungCap, decimal phuCapBh = 0, params HopDongDaCo[] khac) =>
        new(trinhDo, 85, 36, 2, ToiThieuThang, 25_500m, khac, phuCapBh);

    private static string Loi(ThongTinHopDongLenh lenh, BoiCanhKiemTraHopDong bc) =>
        Assert.Throws<LoiNghiepVuException>(() => KiemTraHopDong.KiemTraTatCa(lenh, bc)).Ma;

    private static HopDongDaCo HD(int id, LoaiHopDong loai, DateOnly tu, DateOnly? den,
        TrangThaiHopDong tt = TrangThaiHopDong.HetHan, int? truoc = null, int chucDanh = 1) =>
        new(id, loai, tt, tu, den, chucDanh, truoc);

    [Theory] // TC-HD-02: ngày lịch, tính cả hai đầu
    [InlineData(TrinhDoYeuCau.CaoDangTroLen, 60, true)]
    [InlineData(TrinhDoYeuCau.CaoDangTroLen, 61, false)]
    [InlineData(TrinhDoYeuCau.TrungCap, 30, true)]
    [InlineData(TrinhDoYeuCau.TrungCap, 31, false)]
    [InlineData(TrinhDoYeuCau.PhoThong, 6, true)]
    [InlineData(TrinhDoYeuCau.PhoThong, 7, false)]
    public void Thoi_han_thu_viec_theo_trinh_do(TrinhDoYeuCau trinhDo, int soNgay, bool hopLe)
    {
        var lenh = Lenh(LoaiHopDong.ThuViec, hetHan: D.AddDays(soNgay - 1), chinhThuc: 8_000_000m);
        if (hopLe) KiemTraHopDong.KiemTraTatCa(lenh, BoiCanh(trinhDo));
        else Assert.Equal(MaLoiHopDong.ThuViecVuotThoiHan, Loi(lenh, BoiCanh(trinhDo)));
    }

    [Fact] // TC-HD-03
    public void XDTH_toi_da_36_thang_va_KXDTH_khong_co_ngay_het_han()
    {
        KiemTraHopDong.KiemTraTatCa(Lenh(hetHan: D.AddMonths(36).AddDays(-1)), BoiCanh());
        Assert.Equal(MaLoiHopDong.HopDongVuotThoiHanToiDa, Loi(Lenh(hetHan: D.AddMonths(36)), BoiCanh()));
        var kxdth = Lenh(LoaiHopDong.KhongXacDinhThoiHan) with { NgayHetHan = D.AddYears(1) };
        Assert.Equal(KiemTra.MaLoi, Loi(kxdth, BoiCanh()));
        Assert.Equal(KiemTra.MaLoi, Loi(Lenh(LoaiHopDong.ThoiVu) with { NgayHetHan = null }, BoiCanh()));
    }

    [Fact] // TC-HD-04: tỷ lệ lương thử việc ≥ tham số (85%) và ≤ 100% (analyze/dieu-chinh-lap-hop-dong P2)
    public void Ty_le_luong_thu_viec_toi_thieu_theo_tham_so()
    {
        ThongTinHopDongLenh ThuViec(decimal? tyLe) => Lenh(LoaiHopDong.ThuViec, hetHan: D.AddDays(29), coBan: 10_000_000m,
            chinhThuc: 10_000_000m, baoHiem: 7_000_000m, tyLe: tyLe).ChuanHoa();
        Assert.Equal(MaLoiHopDong.LuongThuViecDuoiTyLe, Loi(ThuViec(84.99m), BoiCanh()));
        KiemTraHopDong.KiemTraTatCa(ThuViec(85m), BoiCanh());
        KiemTraHopDong.KiemTraTatCa(ThuViec(100m), BoiCanh());
        Assert.Equal(KiemTra.MaLoi, Loi(ThuViec(100.01m), BoiCanh()));
        Assert.Equal(KiemTra.MaLoi, Loi(ThuViec(85m) with { TyLeLuongThuViec = null }, BoiCanh()));
        Assert.Equal(KiemTra.MaLoi, Loi(ThuViec(85m) with { LuongCoBanChinhThuc = null }, BoiCanh()));
    }

    [Fact] // Q4: lương thử việc = chính thức × tỷ lệ, làm tròn 2 chữ số; loại khác bỏ trường thử việc
    public void Chuan_hoa_luong_thu_viec_lam_tron_hai_so_le()
    {
        var tv = (Lenh(LoaiHopDong.ThuViec, chinhThuc: 10_000_001m, tyLe: 85m) with { LuongHieuQuaChinhThuc = 3_333_333m })
            .ChuanHoa();
        Assert.Equal(8_500_000.85m, tv.LuongCoBan);
        Assert.Equal(2_833_333.05m, tv.LuongHieuQua);
        Assert.Equal(13_333_334m, tv.LuongChinhThucDuKien);
        var xd = Lenh(chinhThuc: 1m, tyLe: 85m).ChuanHoa();
        Assert.Null(xd.TyLeLuongThuViec);
        Assert.Null(xd.LuongChinhThucDuKien);
        Assert.Equal(8_000_000m, xd.LuongCoBan);
    }

    [Fact] // TC-HD-05: so mức tháng hoặc mức giờ theo hình thức trả lương
    public void Luong_dong_BH_duoi_toi_thieu_vung()
    {
        Assert.Equal(MaLoiHopDong.LuongDongBhDuoiToiThieuVung, Loi(Lenh(baoHiem: 5_000_000m), BoiCanh()));
        var theoGio = Lenh(coBan: 30_000m, baoHiem: 25_000m, hinhThuc: HinhThucTraLuong.TheoGio);
        Assert.Equal(MaLoiHopDong.LuongDongBhDuoiToiThieuVung, Loi(theoGio, BoiCanh()));
        KiemTraHopDong.KiemTraTatCa(theoGio with { LuongDongBaoHiem = 25_500m }, BoiCanh());
        var chuaCauHinh = BoiCanh() with { MucThangToiThieuVung = null };
        Assert.Equal(KiemTra.MaLoi, Loi(Lenh(), chuaCauHinh));
    }

    [Fact] // TC-HD-23, TC-HD-24
    public void Canh_bao_luong_BH_vuot_khong_cong_luong_hieu_qua_va_luong_hieu_qua_khong_am()
    {
        var lenh = Lenh(coBan: 8_000_000m, hieuQua: 3_000_000m, baoHiem: 9_000_000m);
        Assert.Equal([MaCanhBaoHopDong.LuongDongBhVuotLuongCoBan], KiemTraHopDong.KiemTraTatCa(lenh, BoiCanh()));
        Assert.Empty(KiemTraHopDong.KiemTraTatCa(lenh, BoiCanh(phuCapBh: 1_000_000m)));
        Assert.Equal(KiemTra.MaLoi, Loi(Lenh(hieuQua: -1), BoiCanh()));
    }

    [Fact] // TC-HD-22: một lần thử việc / chức danh, HĐ đã hủy không tính
    public void Thu_viec_mot_lan_cho_mot_chuc_danh()
    {
        var thuViec = Lenh(LoaiHopDong.ThuViec, hetHan: D.AddDays(29), chinhThuc: 8_000_000m);
        var cu = HD(1, LoaiHopDong.ThuViec, new(2026, 1, 1), new(2026, 1, 30), TrangThaiHopDong.ChamDut);
        Assert.Equal(MaLoiHopDong.DaThuViecChucDanh, Loi(thuViec, BoiCanh(khac: cu)));
        KiemTraHopDong.KiemTraTatCa(thuViec with { ChucDanhId = 2 }, BoiCanh(khac: cu));
        KiemTraHopDong.KiemTraTatCa(thuViec, BoiCanh(khac: cu with { TrangThai = TrangThaiHopDong.DaHuy }));
    }

    [Fact] // TC-HD-06, 07, 25
    public void Chong_thoi_gian_tru_hop_dong_ke_tiep_va_thay_the()
    {
        var hieuLuc = HD(1, LoaiHopDong.XacDinhThoiHan, new(2026, 7, 1), new(2027, 6, 30), TrangThaiHopDong.HieuLuc);
        Assert.Equal(MaLoiHopDong.HopDongChongThoiGian, Loi(Lenh(hieuLuc: new(2027, 6, 1)), BoiCanh(khac: hieuLuc)));
        KiemTraHopDong.KiemTraTatCa(Lenh(hieuLuc: new(2027, 7, 1)), BoiCanh(khac: hieuLuc));
        KiemTraHopDong.KiemTraTatCa(Lenh(hieuLuc: new(2027, 6, 1), truoc: 1), BoiCanh(khac: hieuLuc));

        var khac = HD(2, LoaiHopDong.ThoiVu, new(2027, 5, 1), new(2027, 8, 31), TrangThaiHopDong.DaKy);
        Assert.Equal(MaLoiHopDong.HopDongChongThoiGian,
            Loi(Lenh(hieuLuc: new(2027, 6, 1), truoc: 1), BoiCanh(khac: [hieuLuc, khac])));
    }

    [Fact] // R10
    public void Hop_dong_truoc_phai_hieu_luc_hoac_het_han()
    {
        var nhap = HD(1, LoaiHopDong.XacDinhThoiHan, new(2026, 1, 1), new(2026, 12, 31), TrangThaiHopDong.Nhap);
        Assert.Equal(KiemTra.MaLoi, Loi(Lenh(truoc: 1), BoiCanh(khac: nhap)));
        Assert.Equal(KiemTra.MaLoi, Loi(Lenh(truoc: 99), BoiCanh()));
    }

    [Fact] // TC-HD-18: thử việc → XĐTH → XĐTH ⇒ lần 3 bị chặn
    public void Dem_XDTH_lien_tiep_chan_lan_thu_ba()
    {
        var tv = HD(1, LoaiHopDong.ThuViec, new(2024, 12, 2), new(2024, 12, 31));
        var x1 = HD(2, LoaiHopDong.XacDinhThoiHan, new(2025, 1, 1), new(2025, 12, 31), truoc: 1);
        var x2 = HD(3, LoaiHopDong.XacDinhThoiHan, new(2026, 1, 1), new(2026, 12, 31), TrangThaiHopDong.HieuLuc, truoc: 2);
        HopDongDaCo[] chuoi = [tv, x1, x2];
        Assert.Equal(2, KiemTraHopDong.DemXdthLienTiep(x2, chuoi));
        Assert.Equal(MaLoiHopDong.VuotSoLanXacDinhThoiHan, Loi(Lenh(truoc: 3), BoiCanh(khac: chuoi)));
        // Không khai báo HĐ trước: nối HĐ kết thúc liền trước ngày hiệu lực.
        Assert.Equal(MaLoiHopDong.VuotSoLanXacDinhThoiHan, Loi(Lenh(), BoiCanh(khac: chuoi)));
        KiemTraHopDong.KiemTraTatCa(Lenh(LoaiHopDong.KhongXacDinhThoiHan, truoc: 3), BoiCanh(khac: chuoi));
    }

    [Fact] // TC-HD-18: thời vụ không tính nhưng không cắt chuỗi; khoảng nghỉ cắt chuỗi
    public void Dem_XDTH_thoi_vu_khong_tinh_khoang_nghi_cat_chuoi()
    {
        var x1 = HD(1, LoaiHopDong.XacDinhThoiHan, new(2025, 1, 1), new(2025, 6, 30));
        var tv = HD(2, LoaiHopDong.ThoiVu, new(2025, 7, 1), new(2025, 9, 30), truoc: 1);
        var x2 = HD(3, LoaiHopDong.XacDinhThoiHan, new(2025, 10, 1), new(2026, 9, 30), truoc: 2);
        Assert.Equal(2, KiemTraHopDong.DemXdthLienTiep(x2, [x1, tv, x2]));

        var nghi = x2 with { NgayHieuLuc = new(2025, 10, 15) };
        Assert.Equal(1, KiemTraHopDong.DemXdthLienTiep(nghi, [x1, tv, nghi]));
    }

    [Fact]
    public void Ngay_ky_khong_sau_ngay_hieu_luc()
    {
        Assert.Equal(MaLoiHopDong.KhoangNgay, Loi(Lenh() with { NgayKy = D.AddDays(1) }, BoiCanh()));
        Assert.Equal(MaLoiHopDong.KhoangNgay, Loi(Lenh(hetHan: D.AddDays(-1)), BoiCanh()));
    }

    [Theory] // Số HĐ theo năm tạo nháp
    [InlineData("HD-{yyyy}-{00000}", 2027, "HD-2027-", 5)]
    [InlineData("{yyyy}/HDLD/{0000}", 2026, "2026/HDLD/", 4)]
    public void Tach_mau_so_hop_dong(string mau, int nam, string tienTo, int soChuSo) =>
        Assert.Equal((tienTo, soChuSo), MauSoHopDong.Tach(mau, nam));

    [Fact]
    public void Mau_so_khong_hop_le_la_loi_cau_hinh() =>
        Assert.Throws<InvalidOperationException>(() => MauSoHopDong.Tach("HD-{00000}-{yyyy}", 2026));
}
