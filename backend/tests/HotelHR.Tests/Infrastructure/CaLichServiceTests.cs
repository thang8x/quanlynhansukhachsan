using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5A.3 – danh mục ca, mẫu xoay vòng, kíp, định biên (module-5/07 §2.1 TC-CA / TC-MX / TC-DB).</summary>
public class CaLichServiceTests
{
    private static TimeOnly G(int h) => new(h, 0);
    private static readonly DoanGioLenh[] CaSang = [new(G(6), G(14))];

    private static ThongTinCaLenh Ca(string ten = "Ca sáng", int? boPhanId = null, DoanGioLenh[]? doan = null,
        bool laCaNghi = false, decimal cong = 1m, int nghi = 0) =>
        new(ten, boPhanId, laCaNghi, cong, doan ?? (laCaNghi ? [] : CaSang), nghi, true, 5, 5, "#0067C0");

    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static async Task<T> DocAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static async Task<string> MaLoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    private static void DangNhapHR(SqliteTestHost host) => host.CurrentUser.DangNhap(null,
        (DanhSachQuyen.CaXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.CaQuanLy, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.LichXem, PhamViDuLieu.ToanKhachSan));

    private static void DangNhapTBP(SqliteTestHost host, int nhanVienId) => host.CurrentUser.DangNhap(nhanVienId,
        (DanhSachQuyen.CaXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.CaQuanLy, PhamViDuLieu.BoPhan),
        (DanhSachQuyen.LichXem, PhamViDuLieu.BoPhan));

    private static Task<KetQuaCaDto> TaoCaAsync(SqliteTestHost host, string ma, ThongTinCaLenh lenh) =>
        VoiAsync<ICaService, KetQuaCaDto>(host, s => s.TaoAsync(ma, lenh));

    [Fact]
    public async Task Seed_co_ca_HC_va_OFF_va_tham_so_M5()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var ds = await VoiAsync<ICaService, IReadOnlyList<CaDto>>(host, s => s.DanhSachAsync(null, false));
        var hc = Assert.Single(ds, c => c.Ma == "HC");
        Assert.Equal(8m, hc.GioChuan);
        Assert.True(Assert.Single(ds, c => c.Ma == "OFF").LaCaNghi);
        Assert.Equal("12", await DocAsync(host, db => db.ThamSoHeThong
            .Where(t => t.Ma == MaThamSo.LichNghiGiuaCaToiThieuGio).Select(t => t.GiaTri).SingleAsync()));
    }

    [Fact]
    public async Task TC_CA_01_04_tao_ca_dem_va_trung_ma()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var kq = await TaoCaAsync(host, "d", Ca("Ca đêm", doan: [new(G(22), G(6))]));
        Assert.Equal("D", kq.Ca.Ma);
        Assert.Equal(8m, kq.Ca.GioChuan);
        Assert.Equal(8m, kq.Ca.GioDemChuan);
        Assert.True(kq.Ca.DoanGio[0].QuaNuaDem);
        Assert.Empty(kq.CanhBao);
        Assert.Equal(MaLoiCaLich.CaDaTonTai, await MaLoiAsync(() => TaoCaAsync(host, "D", Ca())));
    }

    [Fact]
    public async Task TC_CA_02_05_08_kiem_doan_gio_va_canh_bao_cong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        Assert.Equal(MaLoiCaLich.DoanGioChongNhau, await MaLoiAsync(() =>
            TaoCaAsync(host, "X", Ca(doan: [new(G(6), G(10)), new(G(9), G(12))]))));
        Assert.Equal(MaLoiCaLich.CaNghiCoDoanGio, await MaLoiAsync(() =>
            TaoCaAsync(host, "X", Ca(laCaNghi: true, doan: CaSang))));

        var kq = await TaoCaAsync(host, "HC9", Ca(doan: [new(G(8), G(17))]));
        Assert.Equal(9m, kq.Ca.GioChuan);
        Assert.Equal([MaLoiCaLich.CanhBaoLechCongQuyDoi], kq.CanhBao);
    }

    [Fact]
    public async Task Cap_nhat_ca_bo_doan_hai_va_ngung_ca()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var gay = await TaoCaAsync(host, "G", Ca("Ca gãy", doan: [new(G(6), G(10)), new(G(17), G(21))]));
        var sua = await VoiAsync<ICaService, KetQuaCaDto>(host, s => s.CapNhatAsync(gay.Ca.Id, gay.Ca.RowVersion,
            Ca("Ca gãy sửa", doan: [new(G(6), G(14))])));
        Assert.Single(sua.Ca.DoanGio);
        Assert.Equal(8m, sua.Ca.GioChuan);

        var ngung = await VoiAsync<ICaService, KetQuaCaDto>(host, s => s.DoiTrangThaiAsync(gay.Ca.Id, sua.Ca.RowVersion, false));
        Assert.False(ngung.Ca.DangHoatDong);
        var ds = await VoiAsync<ICaService, IReadOnlyList<CaDto>>(host, s => s.DanhSachAsync(null, false));
        Assert.DoesNotContain(ds, c => c.Id == gay.Ca.Id);
    }

    [Fact]
    public async Task TC_CA_06_khong_ngung_ca_dang_dung_trong_mau_hoac_ca_HC()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var s = (await TaoCaAsync(host, "S", Ca())).Ca;
        var mau = await VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host, m => m.TaoAsync("M1", null,
            new ThongTinMauLenh("Mẫu 1", 1, [new(1, s.Id)], null)));
        Assert.Single(mau.Mau.ChiTiet);
        Assert.Equal(MaLoiCaLich.CaDangSuDung, await MaLoiAsync(() =>
            VoiAsync<ICaService, KetQuaCaDto>(host, c => c.DoiTrangThaiAsync(s.Id, s.RowVersion, false))));
        var hc = (await VoiAsync<ICaService, IReadOnlyList<CaDto>>(host, c => c.DanhSachAsync(null, false))).Single(c => c.Ma == "HC");
        Assert.Equal(MaLoiCaLich.CaDangSuDung, await MaLoiAsync(() =>
            VoiAsync<ICaService, KetQuaCaDto>(host, c => c.DoiTrangThaiAsync(hc.Id, hc.RowVersion, false))));
    }

    [Fact]
    public async Task TC_CA_07_TBP_chi_quan_ly_ca_bo_phan_minh()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "TBP lễ tân");
        var nvHk = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "NV buồng");
        DangNhapTBP(host, tbp.Id);

        var caFo = await TaoCaAsync(host, "FO1", Ca(boPhanId: tbp.BoPhanId));
        Assert.Equal(tbp.BoPhanId, caFo.Ca.BoPhanId);
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await MaLoiAsync(() => TaoCaAsync(host, "X1", Ca())));
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await MaLoiAsync(() => TaoCaAsync(host, "X2", Ca(boPhanId: nvHk.BoPhanId))));

        DangNhapHR(host);
        var caHk = await TaoCaAsync(host, "HK1", Ca(boPhanId: nvHk.BoPhanId));
        DangNhapTBP(host, tbp.Id);
        var ds = await VoiAsync<ICaService, IReadOnlyList<CaDto>>(host, s => s.DanhSachAsync(null, false));
        Assert.Contains(ds, c => c.Ma == "FO1");
        Assert.Contains(ds, c => c.Ma == "HC");
        Assert.DoesNotContain(ds, c => c.Ma == "HK1");
        Assert.Null(await VoiAsync<ICaService, CaDto?>(host, s => s.ChiTietAsync(caHk.Ca.Id)));
    }

    [Fact]
    public async Task TC_MX_01_mau_thieu_ngay_hoac_ca_khac_bo_phan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var nvFo = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var nvHk = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB");
        var s = (await TaoCaAsync(host, "S", Ca())).Ca;
        var caHk = (await TaoCaAsync(host, "HK", Ca(boPhanId: nvHk.BoPhanId))).Ca;

        Assert.Equal(MaLoiCaLich.MauThieuNgay, await MaLoiAsync(() => VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host,
            m => m.TaoAsync("LT", nvFo.BoPhanId, new ThongTinMauLenh("Lễ tân", 2, [new(1, s.Id)], null)))));
        Assert.Equal(MaLoiCaLich.MauThieuNgay, await MaLoiAsync(() => VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host,
            m => m.TaoAsync("LT", nvFo.BoPhanId, new ThongTinMauLenh("Lễ tân", 1, [new(1, caHk.Id)], null)))));

        var mau = await VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host,
            m => m.TaoAsync("LT", nvFo.BoPhanId, new ThongTinMauLenh("Lễ tân", 2, [new(2, s.Id), new(1, s.Id)], null)));
        Assert.Equal([1, 2], mau.Mau.ChiTiet.Select(c => c.NgayThu));
        Assert.Equal(MaLoiCaLich.MauDaTonTai, await MaLoiAsync(() => VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host,
            m => m.TaoAsync("LT", null, new ThongTinMauLenh("Trùng", 1, [new(1, s.Id)], null)))));

        // Rút chu kỳ 2 → 1: ngày 2 xóa mềm, không trùng khóa khi tăng lại.
        var rut = await VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host, m => m.CapNhatAsync(mau.Mau.Id,
            mau.Mau.RowVersion, new ThongTinMauLenh("Lễ tân", 1, [new(1, s.Id)], null)));
        Assert.Single(rut.Mau.ChiTiet);
        var tang = await VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host, m => m.CapNhatAsync(mau.Mau.Id,
            rut.Mau.RowVersion, new ThongTinMauLenh("Lễ tân", 2, [new(1, s.Id), new(2, s.Id)], null)));
        Assert.Equal(2, tang.Mau.ChiTiet.Count);
    }

    [Fact]
    public async Task TC_MX_02_03_kip_trung_ma_va_gan_nhan_vien()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var nv1 = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "NV 1");
        var nv2 = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "NV 2");
        var nvBo = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "NV BO", n => n.NhomLaoDong = NhomLaoDong.BO);
        var nvHk = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "NV HK");
        var s = (await TaoCaAsync(host, "S", Ca())).Ca;
        var mau = (await VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host,
            m => m.TaoAsync("M1", null, new ThongTinMauLenh("Mẫu", 1, [new(1, s.Id)], null)))).Mau;
        var lenh = new ThongTinKipLenh("Kíp A", mau.Id, new DateOnly(2027, 1, 1));

        var kip = await VoiAsync<IKipService, KipDto>(host, k => k.TaoAsync("a", nv1.BoPhanId, lenh));
        Assert.Equal("A", kip.Ma);
        Assert.Equal(MaLoiCaLich.KipDaTonTai, await MaLoiAsync(() =>
            VoiAsync<IKipService, KipDto>(host, k => k.TaoAsync("A", nv1.BoPhanId, lenh))));
        await VoiAsync<IKipService, KipDto>(host, k => k.TaoAsync("A", nvHk.BoPhanId, lenh)); // khác bộ phận ⇒ OK

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<IKipService, KipDto>(host, k => k.GanNhanVienAsync(kip.Id, [nv1.Id, nvBo.Id, nvHk.Id])));
        Assert.Equal(MaLoiCaLich.NhanVienKhongHopLeChoKip, loi.Ma);
        Assert.Equal([nvBo.MaNhanVien, nvHk.MaNhanVien], loi.ChiTiet!.Order());

        var gan = await VoiAsync<IKipService, KipDto>(host, k => k.GanNhanVienAsync(kip.Id, [nv1.Id, nv2.Id]));
        Assert.Equal(2, gan.NhanVien.Count);
        var bot = await VoiAsync<IKipService, KipDto>(host, k => k.GanNhanVienAsync(kip.Id, [nv2.Id]));
        Assert.Equal([nv2.Id], bot.NhanVien.Select(n => n.Id));
        Assert.Null(await DocAsync(host, db => db.NhanVien.Where(n => n.Id == nv1.Id).Select(n => n.KipId).SingleAsync()));
    }

    [Fact]
    public async Task TC_DB_01_luu_dinh_bien_va_kiem_tra_thieu_theo_lich()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var s = (await TaoCaAsync(host, "S", Ca())).Ca;
        var bp = nv.BoPhanId;

        await VoiAsync<IDinhBienService, IReadOnlyList<DinhBienDto>>(host, d => d.LuuAsync(bp,
            [new(s.Id, LoaiNgay.NgayThuong, 3), new(s.Id, LoaiNgay.CuoiTuan, 4)]));
        var ds = await VoiAsync<IDinhBienService, IReadOnlyList<DinhBienDto>>(host, d => d.LuuAsync(bp,
            [new(s.Id, LoaiNgay.NgayThuong, 2)]));
        Assert.Equal(2, Assert.Single(ds).SoNguoiToiThieu);

        var t2 = new DateOnly(2027, 1, 4); // thứ Hai
        await DocAsync(host, async db =>
        {
            db.LichLamViec.Add(new LichLamViec { NhanVienId = nv.Id, Ngay = t2, CaId = s.Id });
            return await db.SaveChangesAsync();
        });
        var thieu = await VoiAsync<IDinhBienService, IReadOnlyList<DinhBienNgayDto>>(host,
            d => d.KiemTraAsync(bp, t2, t2.AddDays(6)));
        Assert.Equal(5, thieu.Count); // T2–T6, cuối tuần không có định biên
        Assert.Equal(new DinhBienNgayDto(t2, s.Id, 1, 2), thieu[0]);

        Assert.Equal(MaLoiCaLich.KhoangNgayQuaDai, await MaLoiAsync(() =>
            VoiAsync<IDinhBienService, IReadOnlyList<DinhBienNgayDto>>(host, d => d.KiemTraAsync(bp, t2, t2.AddDays(62)))));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() => VoiAsync<IDinhBienService, IReadOnlyList<DinhBienDto>>(host,
            d => d.LuuAsync(bp, [new(s.Id, LoaiNgay.NgayLe, 1), new(s.Id, LoaiNgay.NgayLe, 2)]))));
    }

    [Fact]
    public async Task TC_HC_05_mau_xoay_vong_khong_chua_ca_hanh_chinh()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var hc = await DocAsync(host, db => db.Ca.Where(c => c.LaCaHanhChinh).Select(c => c.Id).SingleAsync());
        Assert.Equal(MaLoiCaLich.MauCoCaHanhChinh, await MaLoiAsync(() => VoiAsync<IMauXoayVongService, KetQuaMauXoayVongDto>(host,
            m => m.TaoAsync("HCX", null, new ThongTinMauLenh("Có HC", 1, [new(1, hc)], null)))));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() => TaoCaAsync(host, "NX",
            Ca(laCaNghi: true) with { LaCaHanhChinh = true })));
        var ds = await VoiAsync<ICaService, IReadOnlyList<CaDto>>(host, c => c.DanhSachAsync(null, false));
        Assert.True(Assert.Single(ds, c => c.Ma == "HC").LaCaHanhChinh);

        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        DangNhapTBP(host, nv.Id);
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await MaLoiAsync(() => TaoCaAsync(host, "HC2",
            Ca(boPhanId: nv.BoPhanId) with { LaCaHanhChinh = true })));
    }
}
