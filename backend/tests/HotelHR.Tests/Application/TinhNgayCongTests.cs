using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B5C.2 – engine ngày công (module-5/02 §4): bảng tình huống §4.5 + biên cửa sổ, dung sai, nửa ngày, lễ.</summary>
public class TinhNgayCongTests
{
    private static readonly DateOnly Ngay = new(2027, 1, 5);
    private static readonly ThamSoChamCong TS = new(120, 240, 240, 360, true, 15, new TimeOnly(22, 0), new TimeOnly(6, 0));

    private static TimeOnly G(int h, int m = 0) => new(h, m);
    private static DateTime L(int h, int m = 0, int lechNgay = 0) => Ngay.AddDays(lechNgay).ToDateTime(new TimeOnly(h, m));

    private static CaDuLieu Ca(int nghi, bool tinhCong, decimal cong, params (TimeOnly Tu, TimeOnly Den)[] doan) =>
        new(false, [.. doan.Select((d, i) => new DoanGioCa(i + 1, d.Tu, d.Den))], nghi, tinhCong, cong);

    private static readonly CaDuLieu S = Ca(0, true, 1m, (G(6), G(14)));
    private static readonly CaDuLieu C = Ca(0, true, 1m, (G(14), G(22)));
    private static readonly CaDuLieu D = Ca(0, true, 1m, (G(22), G(6)));
    private static readonly CaDuLieu Gay = Ca(0, true, 1m, (G(6), G(10)), (G(17), G(21)));
    private static readonly CaDuLieu HC = Ca(60, false, 1m, (G(8), G(17)));
    private static readonly CaDuLieu OFF = new(true, [], 0, false, 0m);

    private static KetQuaNgayCong? Tinh(CaDuLieu ca, DateTime[] log, NghiTrongNgay? nghi = null, bool le = false,
        decimal otCongNhan = 0m, DateTime? bayGio = null, int dungSai = 5, ThamSoChamCong? ts = null) =>
        TinhNgayCong.Tinh(new DauVaoNgayCong(Ngay, ca, dungSai, dungSai, log, nghi, le, otCongNhan,
            bayGio ?? Ngay.AddDays(3).ToDateTime(TimeOnly.MinValue)), ts ?? TS);

    private static KetQuaNgayCong KQ(CaDuLieu ca, params DateTime[] log) => Tinh(ca, log)!;

    // ---- 02 §4.5 – ví dụ tính tay ----

    [Fact]
    public void VD01_vao_som_ra_muon_it_la_du_cong()
    {
        var k = KQ(S, L(5, 55), L(14, 2));
        Assert.Equal(TrangThaiNgayCong.DuCong, k.TrangThai);
        Assert.Equal((0, 0, 8m, 1m), (k.PhutDiMuon, k.PhutVeSom, k.GioLamThucTe, k.SoCong));
        Assert.Equal(0m, k.GioOTPhatSinh);
    }

    [Fact]
    public void VD02_muon_trong_dung_sai_la_du_cong()
    {
        var k = KQ(S, L(6, 4), L(14));
        Assert.Equal(TrangThaiNgayCong.DuCong, k.TrangThai);
        Assert.Equal(0, k.PhutDiMuon);
    }

    [Fact]
    public void VD03_muon_vuot_dung_sai_tru_toan_bo()
    {
        var k = KQ(S, L(6, 12), L(14));
        Assert.Equal(TrangThaiNgayCong.DiMuon, k.TrangThai);
        Assert.Equal((12, 7.8m, 1m), (k.PhutDiMuon, k.GioLamThucTe, k.SoCong));
    }

    [Fact]
    public void VD04_chi_co_log_vao_la_thieu_cham()
    {
        var k = KQ(S, L(5, 58));
        Assert.Equal(TrangThaiNgayCong.ThieuCham, k.TrangThai);
        Assert.Equal((L(5, 58), (DateTime?)null, 0m), (k.GioVao!.Value, k.GioRa, k.SoCong));
    }

    [Fact]
    public void VD05_khong_log_la_vang_khong_phep()
    {
        var k = KQ(S);
        Assert.Equal(TrangThaiNgayCong.VangKhongPhep, k.TrangThai);
        Assert.Equal(0m, k.SoCong);
    }

    [Fact]
    public void VD06_ca_dem_qua_ngay_thuoc_ngay_bat_dau()
    {
        var k = KQ(D, L(21, 58), L(6, 3, 1));
        Assert.Equal(TrangThaiNgayCong.DuCong, k.TrangThai);
        Assert.Equal((8m, 8m, 1m), (k.GioLamThucTe, k.GioDem, k.SoCong));
    }

    [Fact]
    public void VD07_ca_gay_ot_phat_sinh_cong_truoc_va_sau()
    {
        var k = KQ(Gay, L(5, 45), L(21, 5));
        Assert.Equal(TrangThaiNgayCong.DuCong, k.TrangThai);
        Assert.Equal((8m, 0.33m), (k.GioLamThucTe, k.GioOTPhatSinh));
    }

    [Fact]
    public void VD08_nghi_buoi_dau_doi_moc_vao_giua_ca()
    {
        var k = Tinh(S, [L(9, 58), L(14, 1)], new NghiTrongNgay(BuoiNghi.Sang, LoaiNghi.PhepNam))!;
        Assert.Equal(TrangThaiNgayCong.DuCong, k.TrangThai);
        Assert.Equal((0.5m, 0.5m, 4m), (k.SoCong, k.SoCongNghi, k.GioLamThucTe));
    }

    [Fact]
    public void VD09_ngay_le_ca_nghi_la_nghi_le()
    {
        var k = Tinh(OFF, [], le: true)!;
        Assert.Equal(TrangThaiNgayCong.NghiLe, k.TrangThai);
        Assert.Equal((0m, 1m), (k.SoCong, k.SoCongNghi));
    }

    [Fact]
    public void VD10_lam_ngay_le_chua_phieu_canh_bao_W8040()
    {
        var k = Tinh(S, [L(5, 57), L(14, 5)], le: true)!;
        Assert.Equal(TrangThaiNgayCong.DuCong, k.TrangThai);
        Assert.Equal((0m, 1m), (k.SoCong, k.SoCongNghi));
        Assert.Contains("W8040", k.CanhBao);
    }

    [Fact]
    public void VD11_log_giua_ca_bi_bo_qua()
    {
        var k = KQ(S, L(5, 50), L(8), L(14, 3));
        Assert.Equal((L(5, 50), L(14, 3)), (k.GioVao!.Value, k.GioRa!.Value));
        Assert.Equal(TrangThaiNgayCong.DuCong, k.TrangThai);
    }

    [Fact]
    public void VD12_mot_log_gan_gio_ra_gan_cho_ra()
    {
        var k = KQ(C, L(21, 55));
        Assert.Equal(TrangThaiNgayCong.ThieuCham, k.TrangThai);
        Assert.Null(k.GioVao);
        Assert.Equal(L(21, 55), k.GioRa);
    }

    // ---- Biên & quy tắc bổ sung ----

    [Fact]
    public void Lam_ngay_le_co_phieu_phu_ca_khong_canh_bao()
    {
        var k = Tinh(S, [L(6), L(14)], le: true, otCongNhan: 8m)!;
        Assert.Empty(k.CanhBao);
    }

    [Fact]
    public void Lam_ngay_le_vang_khong_canh_bao_W8040()
    {
        var k = Tinh(S, [], le: true)!;
        Assert.Equal(TrangThaiNgayCong.VangKhongPhep, k.TrangThai);
        Assert.Equal(1m, k.SoCongNghi);
        Assert.Empty(k.CanhBao);
    }

    [Fact]
    public void Ca_nghi_ngay_thuong_khong_sinh_ngay_cong() => Assert.Null(Tinh(OFF, [L(8), L(17)]));

    [Fact]
    public void Ngay_chua_toi_khong_tinh() => Assert.Null(Tinh(S, [], bayGio: L(5)));

    [Fact]
    public void Hom_nay_truoc_khi_het_cua_so_ra_la_dang_trong_ca() => Assert.Null(Tinh(S, [L(6)], bayGio: L(19, 59)));

    [Fact]
    public void Hom_nay_sau_cua_so_ra_thi_tinh()
    {
        var k = Tinh(S, [L(6)], bayGio: L(20))!;
        Assert.Equal(TrangThaiNgayCong.ThieuCham, k.TrangThai);
    }

    [Fact]
    public void Nghi_ca_ngay_phep_nam()
    {
        var k = Tinh(S, [], new NghiTrongNgay(BuoiNghi.CaNgay, LoaiNghi.PhepNam))!;
        Assert.Equal(TrangThaiNgayCong.NghiPhep, k.TrangThai);
        Assert.Equal((0m, 1m), (k.SoCong, k.SoCongNghi));
    }

    [Fact]
    public void Nghi_ca_ngay_nghi_bu()
    {
        var k = Tinh(S, [], new NghiTrongNgay(BuoiNghi.CaNgay, LoaiNghi.NghiBu))!;
        Assert.Equal(TrangThaiNgayCong.NghiBu, k.TrangThai);
    }

    [Fact]
    public void Nghi_ca_ngay_khong_luong_van_la_nghi_phep()
    {
        var k = Tinh(S, [], new NghiTrongNgay(BuoiNghi.CaNgay, LoaiNghi.KhongLuong))!;
        Assert.Equal(TrangThaiNgayCong.NghiPhep, k.TrangThai);
    }

    [Fact]
    public void Ngay_le_uu_tien_hon_don_nghi()
    {
        var k = Tinh(OFF, [], new NghiTrongNgay(BuoiNghi.CaNgay, LoaiNghi.PhepNam), le: true)!;
        Assert.Equal(TrangThaiNgayCong.NghiLe, k.TrangThai);
    }

    [Fact]
    public void Nghi_buoi_sau_doi_moc_ra_giua_ca()
    {
        var k = Tinh(S, [L(6), L(10, 1)], new NghiTrongNgay(BuoiNghi.Chieu, LoaiNghi.PhepNam))!;
        Assert.Equal(TrangThaiNgayCong.DuCong, k.TrangThai);
        Assert.Equal((0.5m, 0.5m, 4m), (k.SoCong, k.SoCongNghi, k.GioLamThucTe));
    }

    [Fact]
    public void Nua_ngay_thieu_cham_chi_con_cong_nghi()
    {
        var k = Tinh(S, [L(10)], new NghiTrongNgay(BuoiNghi.Sang, LoaiNghi.PhepNam))!;
        Assert.Equal(TrangThaiNgayCong.ThieuCham, k.TrangThai);
        Assert.Equal((0m, 0.5m), (k.SoCong, k.SoCongNghi));
    }

    [Fact]
    public void Ve_som_vuot_dung_sai()
    {
        var k = KQ(S, L(6), L(13, 40));
        Assert.Equal(TrangThaiNgayCong.VeSom, k.TrangThai);
        Assert.Equal((20, 7.67m, 1m), (k.PhutVeSom, k.GioLamThucTe, k.SoCong));
    }

    [Fact]
    public void Muon_va_som_cung_luc_uu_tien_di_muon()
    {
        var k = KQ(S, L(6, 30), L(13, 30));
        Assert.Equal(TrangThaiNgayCong.DiMuon, k.TrangThai);
        Assert.Equal((30, 30), (k.PhutDiMuon, k.PhutVeSom));
    }

    [Fact]
    public void Muon_vuot_dung_sai_chi_tru_phan_vuot_khi_tham_so_false()
    {
        var k = Tinh(S, [L(6, 12), L(14)], ts: TS with { TruToanBoKhiVuotDungSai = false })!;
        Assert.Equal(7, k.PhutDiMuon);
    }

    [Fact]
    public void Muon_dung_bang_dung_sai_khong_tinh()
    {
        var k = KQ(S, L(6, 5), L(14));
        Assert.Equal(0, k.PhutDiMuon);
    }

    [Fact]
    public void Log_ngoai_cua_so_vao_khong_duoc_ghep()
    {
        var k = KQ(S, L(3, 59), L(14));
        Assert.Null(k.GioVao);
        Assert.Equal(TrangThaiNgayCong.ThieuCham, k.TrangThai);
    }

    [Fact]
    public void Log_dung_bien_cua_so_vao_duoc_ghep()
    {
        var k = KQ(S, L(4), L(14));
        Assert.Equal(L(4), k.GioVao);
    }

    [Fact]
    public void Log_ra_qua_cua_so_ra_khong_duoc_ghep()
    {
        var k = KQ(S, L(6), L(20, 1));
        Assert.Null(k.GioRa);
    }

    [Fact]
    public void Log_trung_trong_mot_phut_bi_bo()
    {
        var log = TinhNgayCong.BoTrung([L(6), L(6).AddSeconds(30), L(14)]);
        Assert.Equal(2, log.Count);
    }

    [Fact]
    public void Ca_hanh_chinh_tru_nghi_trua_khi_lam_tron_ca()
    {
        var k = KQ(HC, L(7, 55), L(17, 2));
        Assert.Equal((TrangThaiNgayCong.DuCong, 8m), (k.TrangThai, k.GioLamThucTe));
    }

    [Fact]
    public void Ca_hanh_chinh_vao_sau_nghi_trua_khong_tru_nghi()
    {
        var k = Tinh(HC, [L(12, 40), L(17)], ts: TS with { VaoSauPhut = 300 })!;
        Assert.Equal((TrangThaiNgayCong.DiMuon, 4.33m), (k.TrangThai, k.GioLamThucTe));
    }

    [Fact]
    public void Ca_hanh_chinh_log_truoc_cua_so_ra_la_thieu_cham()
    {
        var k = KQ(HC, L(8), L(12));
        Assert.Equal(TrangThaiNgayCong.ThieuCham, k.TrangThai);
    }

    [Fact]
    public void Ca_dem_ot_phat_sinh_sau_ca_tren_nguong()
    {
        var k = KQ(D, L(22), L(7, 0, 1));
        Assert.Equal((1m, 8m), (k.GioOTPhatSinh, k.GioDem));
    }

    [Fact]
    public void Ca_chieu_mot_phan_gio_dem()
    {
        var k = KQ(C, L(14), L(22));
        Assert.Equal(0m, k.GioDem);
        var k2 = KQ(Ca(0, true, 1m, (G(18), G(2))), L(18), L(2, 0, 1));
        Assert.Equal(4m, k2.GioDem);
    }

    [Fact]
    public void Ca_gay_vao_muon_doan_1()
    {
        var k = KQ(Gay, L(6, 20), L(21));
        Assert.Equal(TrangThaiNgayCong.DiMuon, k.TrangThai);
        Assert.Equal((20, 7.67m), (k.PhutDiMuon, k.GioLamThucTe));
    }

    [Fact]
    public void So_cong_quy_doi_khac_mot()
    {
        var k = KQ(Ca(0, true, 0.5m, (G(8), G(12))), L(8), L(12));
        Assert.Equal(0.5m, k.SoCong);
    }

    [Fact]
    public void Gio_ot_cong_nhan_duoc_chuyen_tiep()
    {
        var k = Tinh(S, [L(6), L(16)], otCongNhan: 2m)!;
        Assert.Equal((2m, 2m), (k.GioOTCongNhan, k.GioOTPhatSinh));
    }
}
