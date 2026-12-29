using HotelHR.Application.Services.Luong.TinhLuong;
using HotelHR.Domain.Enums;
using static HotelHR.Tests.Common.EngineLuongMau;

namespace HotelHR.Tests.Application.Luong;

/// <summary>
/// Golden engine G01–G14 (module-6/07 §2) – số kỳ vọng tính tay. Mặc định: lương 10.400.000, công chuẩn 26 ⇒
/// đơn giá ngày 400.000, giờ 50.000; BH 10,5 % = 1.092.000; TNTT = 0.
/// </summary>
public class EngineLuongGoldenTests
{
    [Fact]
    public void G01_BO_du_cong_khong_OT_khong_NPT()
    {
        var d = Tinh(NhanVien());
        Assert.Equal(10_400_000, d.Tien("LUONG_TG"));
        Assert.Equal(26, d.KhoanCua("LUONG_TG").SoLuong);
        Assert.Equal(400_000, d.KhoanCua("LUONG_TG").DonGia);
        Assert.Equal(1_092_000, d.KhauTruBaoHiem);
        Assert.Equal(10_400_000, d.ThuNhapChiuThue);
        Assert.Equal(0, d.ThuNhapTinhThue);
        Assert.Equal(0, d.ThueTNCN);
        Assert.Equal(9_308_000, d.ThucLinh);
        Assert.DoesNotContain(d.Khoan, k => k.SoTien == 0);
        Assert.Empty(d.CanhBao);
    }

    [Fact]
    public void G03_Luong_hieu_qua_he_so_1_2()
    {
        var d = Tinh(NhanVien(hopDong: HopDong(luongHieuQua: 2_000_000)) with { HeSoHieuQua = 1.2m });
        Assert.Equal(2_400_000, d.Tien("LUONG_HQ"));
        Assert.Equal(120, d.KhoanCua("LUONG_HQ").HeSo);
        Assert.Equal(12_800_000, d.TongLuongThoiGian);
    }

    [Fact]
    public void G04_OT_150_200_300_tra_tien_va_mien_thue_phan_chenh()
    {
        var nv = NhanVien(cong: Cong() with { GioOT150 = 2, GioOT200 = 3, GioOT300 = 1 }) with
        {
            OT = [OT(LoaiOT.NgayThuong, 2, 1.5m), OT(LoaiOT.NgayNghiTuan, 3, 2m), OT(LoaiOT.NgayLe, 1, 3m)],
        };
        var d = Tinh(nv);
        Assert.Equal(150_000, d.Tien("OT_150"));
        Assert.Equal(300_000, d.Tien("OT_200"));
        Assert.Equal(150_000, d.Tien("OT_300"));
        Assert.Equal(50_000, d.KhoanCua("OT_150").DonGia);
        Assert.Equal(150, d.KhoanCua("OT_150").HeSo);
        Assert.Equal(600_000, d.TongOT);
        Assert.Equal(300_000, d.ThuNhapMienThue);
        Assert.Equal(10_700_000, d.ThuNhapChiuThue);
        Assert.DoesNotContain(d.CanhBao, c => c.Ma == MaCanhBaoLuong.GioOtLechBangCong);
    }

    [Fact]
    public void G05_OT_dem_nhieu_he_so_gom_mot_khoan()
    {
        var nv = NhanVien() with { OT = [OT(LoaiOT.NgayThuong, 2, 2.1m, dem: true), OT(LoaiOT.NgayNghiTuan, 1, 2.7m, dem: true)] };
        var d = Tinh(nv);
        Assert.Equal(345_000, d.Tien("OT_DEM"));
        Assert.Equal(3, d.KhoanCua("OT_DEM").SoLuong);
        Assert.Null(d.KhoanCua("OT_DEM").HeSo);
        // Giờ phiếu (3) ≠ giờ OT bảng công (0) ⇒ cảnh báo lệch.
        Assert.Contains(d.CanhBao, c => c.Ma == MaCanhBaoLuong.GioOtLechBangCong);
    }

    [Fact]
    public void G06_OT_nghi_bu_chi_tra_phan_chenh_khong_chiu_thue()
    {
        var d = Tinh(NhanVien() with { OT = [OT(LoaiOT.NgayThuong, 4, 1.5m, bu: HinhThucBuOT.NghiBu)] });
        Assert.Equal(100_000, d.Tien("OT_CHENH_NGHI_BU"));
        Assert.Equal(0, d.Tien("OT_150"));
        Assert.Equal(10_500_000, d.TongThuNhap);
        Assert.Equal(10_400_000, d.ThuNhapChiuThue);
    }

    [Fact]
    public void G07_Phu_cap_dem_ca_thuong()
    {
        var d = Tinh(NhanVien(cong: Cong() with { GioDem = 10 }));
        Assert.Equal(150_000, d.Tien("PC_DEM"));
        Assert.Equal(30, d.KhoanCua("PC_DEM").HeSo);
    }

    [Fact]
    public void G08_Phu_cap_bon_cach_tinh_va_theo_quy_chi_thang_cuoi_quy()
    {
        var nv = NhanVien(cong: Cong(26, 13)) with
        {
            PhuCap =
            [
                PhuCap("XANG_XE", CachTinhPhuCap.TheoThang, 1_000_000), PhuCap("AN_CA", CachTinhPhuCap.TheoNgayCong, 30_000),
                PhuCap("DIEN_THOAI", CachTinhPhuCap.TheoGio, 10_000), PhuCap("TRACH_NHIEM", CachTinhPhuCap.TheoQuy, 900_000),
            ],
        };
        var d = Tinh(nv);
        Assert.Equal(5_200_000, d.Tien("LUONG_TG"));
        Assert.Equal(500_000, d.Tien("PC_XANG_XE"));
        Assert.Equal(390_000, d.Tien("PC_AN_CA"));
        Assert.Equal(1_040_000, d.Tien("PC_DIEN_THOAI"));
        Assert.Equal(900_000, d.Tien("PC_TRACH_NHIEM"));
        Assert.Equal(2_830_000, d.TongPhuCap);

        var thang11 = Ky with { Thang = 11, TuNgay = new DateOnly(2026, 11, 1), DenNgay = new DateOnly(2026, 11, 30) };
        Assert.Equal(0, Tinh(nv, ky: thang11).Tien("PC_TRACH_NHIEM"));
    }

    [Fact]
    public void G09_An_ca_vuot_muc_mien_thue()
    {
        var d = Tinh(NhanVien() with { PhuCap = [PhuCap("AN_CA", CachTinhPhuCap.TheoNgayCong, 40_000, mucMienThue: 730_000)] });
        Assert.Equal(1_040_000, d.Tien("PC_AN_CA"));
        Assert.Equal(730_000, d.ThuNhapMienThue);
        Assert.Equal(10_710_000, d.ThuNhapChiuThue);
    }

    [Fact]
    public void G10_SVC_phan_le_cho_diem_cao_nhat_hoa_thi_id_nho_nhat()
    {
        NhanVienTinh Xc(int id, decimal heSo) =>
            NhanVien(id, cong: Cong(nhom: NhomLaoDong.XoayCa)) with { BoPhanHuongSVC = true, HeSoDiemSVC = heSo };

        var hoa = EngineLuong.Tinh(DuLieu(Ky with { QuySVC = 100 }, ThamSo, Xc(3, 1), Xc(1, 1), Xc(2, 1)));
        Assert.Equal([34m, 33m, 33m], hoa.Dong.OrderBy(x => x.NhanVien.Id).Select(x => x.Tien("SVC")));

        var lech = EngineLuong.Tinh(DuLieu(Ky with { QuySVC = 1_000_000 }, ThamSo, Xc(1, 1), Xc(2, 1), Xc(3, 1.5m)));
        Assert.Equal(1_000_000, lech.Dong.Sum(x => x.Tien("SVC")));
        Assert.Equal(428_572, lech.Dong.Single(x => x.NhanVien.Id == 3).Tien("SVC")); // 428.571,43 + 1 đồng dư
        Assert.Equal(1.5m, lech.Dong.Single(x => x.NhanVien.Id == 3).KhoanCua("SVC").SoLuong);
    }

    [Fact]
    public void G11_Quy_SVC_khong_ai_du_dieu_kien_thi_chan_cap_bang()
    {
        var kq = EngineLuong.Tinh(DuLieu(Ky with { QuySVC = 1_000_000 }, ThamSo, NhanVien()));
        var cb = Assert.Single(kq.CanhBaoCapBang);
        Assert.Equal(MaCanhBaoLuong.QuySvcChuaPhanBo, cb.Ma);
        Assert.Equal(1, kq.SoCanhBaoChan);
    }

    [Fact]
    public void G12_Tang_luong_ngay_16_hai_doan()
    {
        var hd = HopDong(luongCoBan: 13_000_000);
        var congNgay = Enumerable.Range(1, 31).Select(n => new DateOnly(2026, 12, n))
            .Where(n => n.DayOfWeek != DayOfWeek.Sunday && n.Day is <= 13 or >= 16 and <= 30)
            .ToDictionary(n => n, _ => 1m);
        var nv = NhanVien(hopDong: hd) with
        {
            DoanLuong = [Doan(HopDong(), Ky.TuNgay, new DateOnly(2026, 12, 15)), Doan(hd, new DateOnly(2026, 12, 16), Ky.DenNgay)],
            CongTheoNgay = congNgay,
        };
        var d = Tinh(nv);
        // 1–15: 11 công × 400.000; 16–31: 13 công × 500.000.
        Assert.Equal(11, d.DoanLuong[0].CongHuongLuong);
        Assert.Equal(13, d.DoanLuong[1].CongHuongLuong);
        Assert.Equal(4_400_000 + 6_500_000, d.Tien("LUONG_TG"));
        Assert.Equal(500_000, d.DonGiaNgay);
        Assert.Equal(13_000_000, d.LuongDongBaoHiem);
    }

    [Fact]
    public void G13_Vao_lam_ngay_10_dung_cong_chuan_ca_thang()
    {
        var d = Tinh(NhanVien(cong: Cong(26, 18)));
        Assert.Equal(7_200_000, d.Tien("LUONG_TG"));
        Assert.Equal(26, d.CongChuan);
    }

    [Fact]
    public void G14_Nghi_viec_thanh_toan_phep_va_nghi_bu()
    {
        var d = Tinh(NhanVien(cong: Cong(26, 16)) with { ThanhToan = new ThanhToanNghiTinh(3, 8, 4, 0) });
        Assert.Equal(1_200_000, d.Tien("THANH_TOAN_PHEP"));
        Assert.Equal(600_000, d.Tien("THANH_TOAN_NGHI_BU"));
        Assert.Equal(12, d.KhoanCua("THANH_TOAN_NGHI_BU").SoLuong);
        Assert.Equal(1_800_000, d.TongThuongKhac);
    }
}
