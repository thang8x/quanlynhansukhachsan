using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.NghiBu;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.DonNghiMau;
using static HotelHR.Tests.Common.PhieuOTMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4E.1 – TC-NB-01…07: quy đổi OT, đổi sang nghỉ bù, hủy phiếu đã quy đổi (E7020), dự kiến, job lễ / hết hạn.</summary>
public class NghiBuServiceTests
{
    private static readonly DateOnly HomNay = new(2027, 3, 8); // thứ Hai
    private static readonly DateOnly T3 = HomNay.AddDays(1);

    private static async Task<(SqliteTestHost Host, Vai Nv, Vai Tbp, Vai Hr)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.DatHomNay(HomNay);
        var nv = await TaoVaiAsync(host, "Trần Bình", "HCNS", "HCNS-CV", 2027, QuyenNv);
        var tbp = await TaoVaiAsync(host, "Lê Cường", "HCNS", "HCNS-CV", 2027, QuyenTbp);
        var hr = await TaoVaiAsync(host, "Phạm Dung", "HCNS", "HCNS-CV", 2027, QuyenHr);
        host.La(nv);
        return (host, nv, tbp, hr);
    }

    private static async Task<string> LoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    /// <summary>NV lập phiếu nghỉ bù 18:00–21:00 ngày T3, TBP duyệt.</summary>
    private static async Task<PhieuOTDto> PhieuNghiBuDaDuyetAsync(SqliteTestHost host, Vai nv, Vai tbp, int tu = 18, int den = 21, int lechNgay = 0)
    {
        host.La(nv);
        var p = (await host.TaoAsync([nv.NhanVienId], T3.AddDays(lechNgay), G(tu), G(den), HinhThucBuOT.NghiBu)).Phieu.Single();
        host.La(tbp);
        return await host.DuyetAsync(p);
    }

    private static Task<SoDuNghiDto> SoDuAsync(SqliteTestHost host, int nvId) =>
        host.GoiAsync<ISoDuNghiTruyVanService, SoDuNghiDto>(s => s.CuaNhanVienAsync(nvId, 2027));

    [Fact]
    public async Task TC_NB_01_xac_nhan_gio_ghi_quy_doi_va_du_kien_truoc_do()
    {
        var (host, nv, tbp, hr) = await TaoAsync();
        await using var _h = host;
        var p = await PhieuNghiBuDaDuyetAsync(host, nv, tbp);
        host.La(hr);
        Assert.Equal((0m, 3m), ((await SoDuAsync(host, nv.NhanVienId)).NghiBuConLai, (await SoDuAsync(host, nv.NhanVienId)).NghiBuDuKien));

        host.DatHomNay(T3);
        host.La(tbp);
        await host.XacNhanAsync(p, G(18), G(20, 30));
        var bt = await host.DocAsync(db => db.SoDuNghi.SingleAsync(x => x.MaNguon == NghiBuService.MaNguonOT(p.Id)));
        Assert.Equal((LoaiButToanNghi.QuyDoiOT, 2.5m, T3, new DateOnly(2027, 6, 9)),
            (bt.LoaiButToan, bt.SoLuong, bt.NgayHieuLuc, bt.NgayHetHan!.Value));
        host.La(hr);
        var sd = await SoDuAsync(host, nv.NhanVienId);
        Assert.Equal((2.5m, 0m, bt.Id), (sd.NghiBuConLai, sd.NghiBuDuKien, Assert.Single(sd.NguonNghiBu).ButToanId));
    }

    [Fact]
    public async Task TC_NB_01b_he_so_quy_doi_theo_tham_so()
    {
        var (host, nv, tbp, _) = await TaoAsync();
        await using var _h = host;
        await DatThamSoAsync(host, "NGHI_BU_HE_SO_QUY_DOI", "1.5", new DateOnly(2027, 1, 1));
        var p = await PhieuNghiBuDaDuyetAsync(host, nv, tbp);
        host.DatHomNay(T3);
        await host.XacNhanAsync(p, G(18), G(20));
        Assert.Equal(3m, await host.DocAsync(db => db.SoDuNghi.Where(x => x.LoaiButToan == LoaiButToanNghi.QuyDoiOT)
            .SumAsync(x => x.SoLuong)));
    }

    [Fact]
    public async Task TC_NB_02_doi_phieu_tra_tien_sang_nghi_bu_truoc_khi_xac_nhan()
    {
        var (host, nv, tbp, _) = await TaoAsync();
        await using var _h = host;
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        Assert.True(p.ThaoTac.DoiNghiBu);
        var doi = (await host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.DoiSangNghiBuAsync(p.Id, Rv(p)))).Phieu;
        Assert.Equal(HinhThucBuOT.NghiBu, doi.HinhThucBu);
        Assert.False(doi.ThaoTac.DoiNghiBu);
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, await LoiAsync(() =>
            host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.DoiSangNghiBuAsync(p.Id, Rv(doi)))));

        var p2 = await host.TaoMotAsync(nv.NhanVienId, T3.AddDays(1), G(18), G(20));
        host.La(tbp);
        var duyet = await host.DuyetAsync(p2);
        host.DatHomNay(T3.AddDays(1));
        var xn = await host.XacNhanAsync(duyet, G(18), G(20));
        host.La(nv);
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, await LoiAsync(() =>
            host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.DoiSangNghiBuAsync(xn.Id, Rv(xn)))));
        Assert.Equal(0, await host.DocAsync(db => db.SoDuNghi.CountAsync(x => x.LoaiButToan == LoaiButToanNghi.QuyDoiOT)));
    }

    [Fact]
    public async Task TC_NB_03_huy_phieu_da_quy_doi_chua_dung_thi_dao_da_dung_thi_E7020()
    {
        var (host, nv, tbp, hr) = await TaoAsync();
        await using var _h = host;
        var p1 = await PhieuNghiBuDaDuyetAsync(host, nv, tbp);
        var p2 = await PhieuNghiBuDaDuyetAsync(host, nv, tbp, 18, 20, lechNgay: 1);
        host.DatHomNay(T3);
        host.La(tbp);
        var xn1 = await host.XacNhanAsync(p1, G(18), G(21));

        host.La(hr);
        await host.HuyAsync(xn1, "Nhập nhầm");
        Assert.Equal(0m, (await SoDuAsync(host, nv.NhanVienId)).NghiBuConLai);

        host.DatHomNay(T3.AddDays(1));
        host.La(tbp);
        var xn2 = await host.XacNhanAsync((await host.ChiTietPhieuAsync(p2.Id))!, G(18), G(20));
        host.La(nv);
        await host.GuiAsync(NghiBu, new DateOnly(2027, 3, 15), new DateOnly(2027, 3, 15), soGio: 2);
        host.La(hr);
        Assert.Equal(MaLoiNghiPhep.NghiBuDaSuDung, await LoiAsync(() => host.HuyAsync(xn2, "Nhập nhầm")));
    }

    [Fact]
    public async Task TC_NB_05_job_het_han_chuyen_tien_phan_con_lai_va_chay_lai_khong_trung()
    {
        var (host, nv, _, _) = await TaoAsync();
        await using var _h = host;
        var nguon = await NghiPhepMau.ThemButToanAsync(host, nv.NhanVienId, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 8,
            new DateOnly(2026, 12, 1), ngayHetHan: new DateOnly(2027, 3, 1));
        await NghiPhepMau.ThemButToanAsync(host, nv.NhanVienId, LoaiQuyNghi.NghiBu, LoaiButToanNghi.Tru, -3,
            new DateOnly(2027, 1, 5), ngayHetHan: new DateOnly(2027, 3, 1), butToanGocId: nguon.Id);
        await NghiPhepMau.ThemButToanAsync(host, nv.NhanVienId, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 4,
            new DateOnly(2027, 2, 1), ngayHetHan: new DateOnly(2027, 5, 1));

        Assert.Equal(1, await host.GoiAsync<INghiBuService, int>(s => s.ChuyenTienHetHanAsync(HomNay)));
        Assert.Equal(0, await host.GoiAsync<INghiBuService, int>(s => s.ChuyenTienHetHanAsync(HomNay)));
        var hh = await host.DocAsync(db => db.SoDuNghi.SingleAsync(x => x.LoaiButToan == LoaiButToanNghi.ChuyenTienHetHan));
        Assert.Equal((-5m, nguon.Id, new DateOnly(2027, 3, 2)), (hh.SoLuong, hh.ButToanGocId!.Value, hh.NgayHieuLuc));
    }

    [Fact]
    public async Task TC_NB_06_le_theo_luat_trung_ngay_nghi_tuan_NV_xoay_ca_cong_8h()
    {
        var (host, nvBo, _, _) = await TaoAsync();
        await using var _h = host;
        var cn = new DateOnly(2027, 3, 7); // Chủ nhật – nghỉ tuần mặc định của Xoay ca
        var thu4 = new DateOnly(2027, 3, 3);
        var xoay = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", "Đỗ Hải");
        var xoayLam = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", "Ngô Khánh");
        await NghiPhepMau.KhaiBaoAsync(host, xoayLam.Id, cn, laNgayNghi: false);
        var xoayNghiThu4 = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", "Mai Lan");
        await NghiPhepMau.KhaiBaoAsync(host, xoayNghiThu4.Id, thu4, laNgayNghi: true);
        await NghiPhepMau.ThemNgayLeAsync(host, cn);
        await NghiPhepMau.ThemNgayLeAsync(host, thu4);
        await NghiPhepMau.ThemNgayLeAsync(host, new DateOnly(2027, 3, 6), LoaiNgayLe.CongTy);

        Assert.True(await host.GoiAsync<INghiBuService, int>(s => s.CongLeTrungNghiTuanAsync(HomNay)) >= 2); // + NV Xoay ca của dữ liệu seed
        Assert.Equal(0, await host.GoiAsync<INghiBuService, int>(s => s.CongLeTrungNghiTuanAsync(HomNay)));
        int[] cuaTest = [nvBo.NhanVienId, xoay.Id, xoayLam.Id, xoayNghiThu4.Id];
        var ds = await host.DocAsync(db => db.SoDuNghi
            .Where(x => x.LoaiButToan == LoaiButToanNghi.QuyDoiOT && cuaTest.Contains(x.NhanVienId))
            .Select(x => new { x.NhanVienId, x.SoLuong, x.MaNguon, x.NgayHetHan }).ToListAsync());
        Assert.Equal([(xoay.Id, "LE:2027-03-07"), (xoayNghiThu4.Id, "LE:2027-03-07"), (xoayNghiThu4.Id, "LE:2027-03-03")],
            ds.OrderByDescending(x => x.MaNguon).ThenBy(x => x.NhanVienId).Select(x => (x.NhanVienId, x.MaNguon!)).ToList());
        Assert.All(ds, x => Assert.Equal(8m, x.SoLuong));
        Assert.DoesNotContain(ds, x => x.NhanVienId == nvBo.NhanVienId || x.NhanVienId == xoayLam.Id);
        Assert.Equal(new DateOnly(2027, 6, 7), ds.Single(x => x.NhanVienId == xoay.Id).NgayHetHan);
    }

    [Fact]
    public async Task TC_NB_07_doi_nghi_bu_chi_NV_cua_phieu_hoac_nguoi_duyet()
    {
        var (host, nv, tbp, _) = await TaoAsync();
        await using var _h = host;
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        var khac = await TaoVaiAsync(host, "Vũ Minh", "HCNS", "HCNS-CV", 2027, QuyenNv);
        host.La(khac);
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, await LoiAsync(() =>
            host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.DoiSangNghiBuAsync(p.Id, Rv(p)))));
        host.La(tbp);
        var kq = await host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.DoiSangNghiBuAsync(p.Id, Rv(p)));
        Assert.Equal(HinhThucBuOT.NghiBu, kq.Phieu.HinhThucBu);
    }
}
