using System.Text.Json;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.Luong.TinhLuong;
using HotelHR.Domain.Enums;
using static HotelHR.Tests.Common.EngineLuongMau;

namespace HotelHR.Tests.Application.Luong;

/// <summary>Golden engine G15–G28 (module-6/07 §2): thanh toán, BH, thuế, đoàn phí, thực lĩnh, SVC chi riêng, cảnh báo.</summary>
public class EngineLuongKhauTruTests
{
    [Fact]
    public void G15_Phep_ton_quy_doi_vao_ky() =>
        Assert.Equal(800_000, Tinh(NhanVien() with { ThanhToan = new ThanhToanNghiTinh(0, 0, 0, 2) }).Tien("QUY_DOI_PHEP_TON"));

    [Fact]
    public void G16_Luong_vuot_tran_BHXH_va_BHTN()
    {
        var d = Tinh(NhanVien(hopDong: HopDong(luongCoBan: 60_000_000)), ThamSo with { LuongToiThieuVung = 2_000_000 });
        // BHXH+BHYT: 46.800.000 × 9,5 % = 4.446.000; BHTN: 40.000.000 × 1 % = 400.000.
        Assert.Equal(4_846_000, d.KhauTruBaoHiem);
        Assert.Equal(46_800_000, d.KhoanCua("BH_NLD").SoLuong);
        Assert.Equal(10.5m, d.KhoanCua("BH_NLD").HeSo);
    }

    [Fact]
    public void G17_Nghi_khong_luong_tu_14_ngay_thi_khong_dong_BH()
    {
        var d = Tinh(NhanVien(cong: Cong(26, 12) with { CongKhongLuong = 14 }));
        Assert.Equal(0, d.KhauTruBaoHiem);
        Assert.Equal("true", d.ThamSoRieng["bhTamDung"]);
        Assert.Equal(1_092_000, Tinh(NhanVien(cong: Cong(26, 13) with { CongKhongLuong = 13 })).KhauTruBaoHiem);
    }

    [Theory]
    [InlineData(2, 0)]
    [InlineData(1, 257_500)] // TNTT = 30.000.000 − 3.150.000 − 15.500.000 − 6.200.000 = 5.150.000 × 5 %
    public void G18_Giam_tru_nguoi_phu_thuoc(int soNpt, decimal thue)
    {
        var d = Tinh(NhanVien(hopDong: HopDong(luongCoBan: 30_000_000)) with { SoNguoiPhuThuoc = soNpt });
        Assert.Equal(thue, d.ThueTNCN);
    }

    [Theory]
    [InlineData(25_500_000, 500_000)]    // TNTT 10.000.000 – hết bậc 1
    [InlineData(45_500_000, 2_500_000)]  // TNTT 30.000.000 – ranh giới bậc 2/3
    [InlineData(45_500_005, 2_500_001)]  // 5 đồng ở bậc 3 × 20 % = 1
    public void G19_Thue_luy_tien_tai_ranh_gioi_bac(decimal luong, decimal thue)
    {
        var d = Tinh(NhanVien(hopDong: HopDong(luongCoBan: luong, luongBh: 0)));
        Assert.Equal(thue, d.ThueTNCN);
        Assert.Equal("LUY_TIEN", d.ThamSoRieng["cachTinhThue"]);
    }

    [Fact]
    public void G20_HD_thoi_vu_khau_tru_10_phan_tram_tru_khi_cam_ket_08()
    {
        var hd = HopDong(luongCoBan: 5_200_000, luongBh: 0, loai: LoaiHopDong.ThoiVu);
        Assert.Equal(520_000, Tinh(NhanVien(hopDong: hd)).ThueTNCN);
        Assert.Equal(0, Tinh(NhanVien(hopDong: hd) with { CamKet08 = true }).ThueTNCN);
        Assert.Equal(0, Tinh(NhanVien(hopDong: hd with { LuongCoBan = 1_950_000 }) with
        {
            DoanLuong = [Doan(hd with { LuongCoBan = 1_950_000 }, Ky.TuNgay, Ky.DenNgay)],
        }).ThueTNCN);
    }

    [Fact]
    public void HD_xac_dinh_thoi_han_duoi_3_thang_tinh_10_phan_tram()
    {
        var ngan = HopDong(loai: LoaiHopDong.XacDinhThoiHan, ngayHieuLuc: new DateOnly(2026, 12, 1), ngayKetThuc: new DateOnly(2027, 2, 27));
        var du3 = ngan with { NgayKetThuc = new DateOnly(2027, 2, 28) };
        Assert.True(TinhThueTNCN.HopDongDuoi3Thang(ngan));
        Assert.False(TinhThueTNCN.HopDongDuoi3Thang(du3));
        Assert.False(TinhThueTNCN.HopDongDuoi3Thang(HopDong()));
    }

    [Fact]
    public void G21_Khong_cu_tru_20_phan_tram_TNCT() =>
        Assert.Equal(2_080_000, Tinh(NhanVien(hopDong: HopDong(luongBh: 0)) with { CuTru = TinhTrangCuTru.KhongCuTru }).ThueTNCN);

    [Fact]
    public void G22_Doan_phi_cham_tran()
    {
        Assert.Equal(234_000, Tinh(NhanVien(hopDong: HopDong(luongCoBan: 30_000_000)) with { LaDoanVien = true }).DoanPhi);
        Assert.Equal(104_000, Tinh(NhanVien() with { LaDoanVien = true }).DoanPhi);
        Assert.Equal(0, Tinh(NhanVien() with { LaDoanVien = true }, ThamSo with { DoanPhiBat = false }).DoanPhi);
    }

    [Fact]
    public void G23_Tam_ung_lon_thuc_linh_am_thi_chan()
    {
        var d = Tinh(NhanVien() with { BienDong = [new(IdKhoan("TAM_UNG"), 20_000_000)] });
        Assert.Equal(-10_692_000, d.ThucLinh);
        Assert.Equal(20_000_000, d.TongKhauTruKhac);
        Assert.Contains(d.CanhBao, c => c.Ma == MaCanhBaoLuong.ThucLinhAm && c.Muc == MucRangBuoc.Chan);
        Assert.True(d.CoCanhBaoChan);
    }

    [Fact]
    public void G24_Luong_gio()
    {
        var hd = HopDong(luongCoBan: 25_000, luongBh: 0, hinhThuc: HinhThucTraLuong.TheoGio);
        var d = Tinh(NhanVien(hopDong: hd, cong: Cong(26, 12) with { GioLamThucTe = 100 }));
        Assert.Equal(2_500_000, d.Tien("LUONG_TG"));
        Assert.Equal(100, d.KhoanCua("LUONG_TG").SoLuong);
        Assert.Equal(25_000, d.DonGiaGio);
        Assert.Equal(200_000, d.DonGiaNgay);
    }

    [Fact]
    public void G25_Truy_linh_chiu_thue_ky_nhan_hoan_thue_khong_chiu_thue()
    {
        var d = Tinh(NhanVien() with { BienDong = [new(IdKhoan("TRUY_LINH"), 1_000_000), new(IdKhoan("HOAN_THUE"), 300_000)] });
        Assert.Equal(11_400_000, d.ThuNhapChiuThue);
        Assert.Equal(11_700_000, d.TongThuNhap);
    }

    [Fact]
    public void G26_Tinh_hai_lan_cung_dau_vao_ket_qua_giong_het()
    {
        var du = DuLieu(Ky with { QuySVC = 777_777 }, ThamSo,
            NhanVien(1, cong: Cong(nhom: NhomLaoDong.XoayCa)) with { BoPhanHuongSVC = true, HeSoDiemSVC = 1.3m },
            NhanVien(2, cong: Cong(nhom: NhomLaoDong.XoayCa)) with { BoPhanHuongSVC = true, HeSoDiemSVC = 1.1m, LaDoanVien = true });
        string Chup(KetQuaKy kq) => JsonSerializer.Serialize(kq.Dong.Select(x => new { x.NhanVien.Id, Khoan = x.Khoan.Select(k => new { k.Khoan.Ma, k.SoTien }), x.ThucLinh }));
        Assert.Equal(Chup(EngineLuong.Tinh(du)), Chup(EngineLuong.Tinh(du)));
    }

    [Fact]
    public void G27_Chi_rieng_SVC_thue_nhu_gop_va_tach_thuc_linh()
    {
        var nv = NhanVien(cong: Cong(nhom: NhomLaoDong.XoayCa), hopDong: HopDong(luongCoBan: 30_000_000)) with
            { BoPhanHuongSVC = true, HeSoDiemSVC = 1 };
        var ky = Ky with { QuySVC = 1_000_000 };
        var gop = Tinh(nv, ky: ky);
        var rieng = Tinh(nv, ThamSo with { HinhThucChiSVC = HinhThucChiSVC.ChiRieng }, ky);

        Assert.Equal(gop.ThueTNCN, rieng.ThueTNCN);
        Assert.Equal(gop.ThucLinh, rieng.ThucLinh);
        Assert.Equal(0, gop.TienSVCChiRieng);
        Assert.Equal(1_000_000, rieng.TienSVCChiRieng);
        Assert.Equal(rieng.ThucLinh, rieng.ThucLinhLuong + rieng.TienSVCChiRieng);
    }

    [Fact]
    public void G28_Chi_rieng_khau_tru_lon_an_vao_SVC_thi_canh_bao()
    {
        var nv = NhanVien(cong: Cong(nhom: NhomLaoDong.XoayCa)) with
            { BoPhanHuongSVC = true, HeSoDiemSVC = 1, BienDong = [new(IdKhoan("TAM_UNG"), 9_800_000)] };
        var d = Tinh(nv, ThamSo with { HinhThucChiSVC = HinhThucChiSVC.ChiRieng }, Ky with { QuySVC = 1_000_000 });
        Assert.Equal(508_000, d.ThucLinh);
        Assert.Equal(508_000, d.TienSVCChiRieng);
        Assert.Equal(0, d.ThucLinhLuong);
        Assert.Contains(d.CanhBao, c => c.Ma == MaCanhBaoLuong.SvcBuTruKhauTru);
    }

    [Fact]
    public void Canh_bao_thong_tin_va_thieu_bang_cong()
    {
        var kq = EngineLuong.Tinh(DuLieu(
            NhanVien(1, hopDong: HopDong(luongBh: 4_000_000), cong: Cong() with { GioOTPhatSinhChuaPhieu = 2 }) with
                { SoTaiKhoan = null, SoHopDongTrongKy = 2 },
            NhanVien(2) with { Cong = null }));
        var ma1 = kq.Dong[0].CanhBao.Select(c => c.Ma).ToList();
        Assert.Contains(MaCanhBaoLuong.ThieuTaiKhoan, ma1);
        Assert.Contains(MaCanhBaoLuong.NhieuHopDongTrongKy, ma1);
        Assert.Contains(MaCanhBaoLuong.OtChuaPhieu, ma1);
        Assert.Contains(MaCanhBaoLuong.LuongBhDuoiToiThieuVung, ma1);
        Assert.Contains(kq.Dong[1].CanhBao, c => c.Ma == MaCanhBaoLuong.ThieuBangCong && c.Muc == MucRangBuoc.Chan);
        Assert.Equal("W9033", MaCanhBaoLuong.TraMaThongBao(MaCanhBaoLuong.ThieuTaiKhoan));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10_000_000, 500_000)]
    [InlineData(120_000_000, 27_500_000)]
    public void Thue_luy_tien_tung_bac(decimal tntt, decimal thue) =>
        Assert.Equal(thue, TinhThueTNCN.LuyTien(tntt, BieuThue));
}
