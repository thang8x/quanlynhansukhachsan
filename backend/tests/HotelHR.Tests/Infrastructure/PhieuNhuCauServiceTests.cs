using HotelHR.Application.Common;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using A = HotelHR.Domain.Enums.HanhDongTuyenDung;
using P = HotelHR.Domain.Enums.TrangThaiPhieuNhuCau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2E.3 – phiếu nhu cầu: TC-TD-01…04 (FR-TD-01…04, BR-06, BR-19, BR-20).</summary>
public class PhieuNhuCauServiceTests
{
    [Fact]
    public async Task Lap_phieu_kiem_tra_pham_vi_so_luong_ly_do_va_so_phieu_theo_nam()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var (leTan, nvLeTan, buong) = (await IdAsync(host, "FO-LT"), await ChucDanhAsync(host, "LT-NV"), await IdAsync(host, "HK-BP"));
        var nvBuong = await ChucDanhAsync(host, "HK-NVB");
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await host.DangNhapTbpAsync(tbp.Id);

        Assert.Equal("KHONG_DU_QUYEN", await LoiAsync(host, s => s.TaoAsync(ThongTin(buong, nvBuong))));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", await LoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvLeTan) with { SoLuong = 0 })));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", await LoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvLeTan) with { LyDo = LyDoTuyenDung.ThayThe })));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", await LoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvLeTan) with { LyDo = LyDoTuyenDung.ThoiVu })));
        Assert.Equal("CHUC_DANH_KHONG_THUOC_BO_PHAN",
            await LoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvBuong))));

        var p1 = await VoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvLeTan) with { LyDo = LyDoTuyenDung.ThayThe, NhanVienThayTheId = tbp.Id }));
        var p2 = await VoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvLeTan)));
        Assert.Equal(("YCTD-2026-0001", "YCTD-2026-0002"), (p1.SoPhieu, p2.SoPhieu));
        Assert.Equal((P.Nhap, tbp.Id), (p1.TrangThai, p1.NhanVienThayTheId));

        host.Time.Advance(TimeSpan.FromDays(30)); // sang 2027 – đánh lại từ 0001
        var p3 = await VoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvLeTan) with { NgayCanCo = new DateOnly(2027, 3, 1) }));
        Assert.Equal("YCTD-2027-0001", p3.SoPhieu);
    }

    [Fact]
    public async Task Tbp_gui_hr_tra_lai_bat_buoc_y_kien_roi_tham_dinh_gm_duyet()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await host.DangNhapTbpAsync(tbp.Id);
        var (leTan, nvLeTan) = (await IdAsync(host, "FO-LT"), await ChucDanhAsync(host, "LT-NV"));
        var p = await VoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvLeTan)));
        p = await VoiAsync(host, s => s.GuiAsync(new(p.Id, null, Rv(p))));
        Assert.Equal(P.ChoThamDinh, p.TrangThai);
        Assert.Equal([A.Huy], await HanhDongAsync(host, p.Id));

        await host.DangNhapHrAsync();
        Assert.Equal([A.ThamDinhDat, A.TraLai, A.TuChoi, A.Huy], await HanhDongAsync(host, p.Id));
        Assert.Equal("THIEU_Y_KIEN", await LoiAsync(host, s => s.ThamDinhAsync(new(p.Id, KetQuaThamDinh.TraLai, " ", Rv(p)))));
        p = await VoiAsync(host, s => s.ThamDinhAsync(new(p.Id, KetQuaThamDinh.TraLai, "Bổ sung mô tả ca làm", Rv(p))));
        Assert.Equal(P.Nhap, p.TrangThai);

        await host.DangNhapTbpAsync(tbp.Id);
        Assert.Equal(1, (await TruyVanAsync(host, s => s.DemAsync(null, null))).CanToiXuLy); // bị trả lại
        p = await VoiAsync(host, s => s.GuiAsync(new(p.Id, null, Rv(p))));

        await host.DangNhapHrAsync();
        Assert.Equal(1, (await TruyVanAsync(host, s => s.DemAsync(null, null))).CanToiXuLy); // chờ thẩm định
        p = await VoiAsync(host, s => s.ThamDinhAsync(new(p.Id, KetQuaThamDinh.Dat, null, Rv(p))));
        Assert.Equal(P.ChoDuyet, p.TrangThai);
        Assert.Equal("KHONG_DU_QUYEN", await LoiAsync(host, s => s.DuyetAsync(new(p.Id, null, Rv(p))))); // TC-TD-03

        await host.DangNhapGmAsync();
        Assert.Single(await TruyVanAsync(host, async s => await (await s.DanhSachAsync(new(null, null, null, true))).ToListAsync()));
        Assert.Equal("THIEU_Y_KIEN", await LoiAsync(host, s => s.TuChoiAsync(new(p.Id, null, Rv(p)))));
        p = await VoiAsync(host, s => s.DuyetAsync(new(p.Id, null, Rv(p))));
        Assert.Equal(P.DangTuyen, p.TrangThai);
        Assert.NotNull(p.NgayDuyet);

        var lichSu = await TruyVanAsync(host, s => s.LichSuPhieuAsync(p.Id));
        Assert.Equal([A.Tao, A.Gui, A.TraLai, A.Gui, A.ThamDinhDat, A.Duyet], lichSu.Select(l => l.HanhDong));
        Assert.Equal("Bổ sung mô tả ca làm", lichSu[2].YKien);
        Assert.Equal((int)P.ChoThamDinh, lichSu[2].TrangThaiTruoc);
    }

    [Fact]
    public async Task Phieu_hr_lap_gui_thang_cho_duyet_va_thong_tin_tham_dinh()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await host.DangNhapHrAsync();
        var (leTan, nvLeTan) = (await IdAsync(host, "FO-LT"), await ChucDanhAsync(host, "LT-NV"));
        var p = await VoiAsync(host, s => s.TaoAsync(ThongTin(leTan, nvLeTan)));
        Assert.Equal([A.CapNhat, A.Gui, A.Huy], await HanhDongAsync(host, p.Id));
        p = await VoiAsync(host, s => s.GuiAsync(new(p.Id, null, Rv(p))));
        Assert.Equal(P.ChoDuyet, p.TrangThai); // TC-TD-02: bỏ qua thẩm định

        var tt = await TruyVanAsync(host, async s => await s.ThongTinThamDinhAsync(await s.ChiTietAsync(p.Id)));
        Assert.Equal(1, tt!.SoDangLam);
    }

    [Fact]
    public async Task Tam_dung_mo_lai_dong_va_khong_huy_khi_da_tiep_nhan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var (id1, id2) = await ChayDbAsync(host, async db => (
            (await TuyenDungMau.ThemPhieuAsync(db)).Id,
            (await TuyenDungMau.ThemPhieuAsync(db, tuyChinh: x => x.SoDaTiepNhan = 1)).Id));
        await host.DangNhapHrAsync();

        var p = await TruyVanAsync(host, s => s.ChiTietAsync(id1));
        p = await VoiAsync(host, s => s.TamDungAsync(new(p.Id, null, Rv(p))));
        Assert.Equal(P.TamDung, p.TrangThai);
        p = await VoiAsync(host, s => s.MoLaiAsync(new(p.Id, null, Rv(p))));
        Assert.Equal(P.DangTuyen, p.TrangThai);
        Assert.Equal("THIEU_Y_KIEN", await LoiAsync(host, s => s.HuyAsync(new(p.Id, null, Rv(p)))));
        p = await VoiAsync(host, s => s.HuyAsync(new(p.Id, "Không còn nhu cầu", Rv(p))));
        Assert.Equal(P.DaHuy, p.TrangThai);

        var daTiepNhan = await TruyVanAsync(host, s => s.ChiTietAsync(id2));
        Assert.DoesNotContain(A.Huy, await HanhDongAsync(host, id2));
        Assert.Equal("CHUYEN_TRANG_THAI_KHONG_HOP_LE", await LoiAsync(host, s => s.HuyAsync(new(id2, "x", Rv(daTiepNhan)))));
        var dong = await VoiAsync(host, s => s.DongAsync(new(id2, null, Rv(daTiepNhan))));
        Assert.Equal(P.HoanThanh, dong.TrangThai);
    }

    [Fact]
    public async Task Tbp_chi_thay_phieu_bo_phan_minh()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var (fo, hk) = await ChayDbAsync(host, async db => (
            (await TuyenDungMau.ThemPhieuAsync(db)).Id,
            (await TuyenDungMau.ThemPhieuAsync(db, "HK-BP", "HK-NVB")).Id));
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await host.DangNhapTbpAsync(tbp.Id);

        var ds = await TruyVanAsync(host, async s => await (await s.DanhSachAsync(new(null, null, null, false))).ToListAsync());
        Assert.Equal([fo], ds.Select(x => x.Id));
        Assert.Equal("KHONG_DU_QUYEN", (await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            TruyVanAsync(host, s => s.ChiTietAsync(hk)))).Ma);
        Assert.Null(await TruyVanAsync(host, async s => await s.ThongTinThamDinhAsync(await s.ChiTietAsync(fo))));
    }

    private static ThongTinPhieuNhuCauLenh ThongTin(int boPhanId, int chucDanhId) => new(
        boPhanId, chucDanhId, null, 2, LoaiHinhLamViec.ToanThoiGian, NhomLaoDong.XoayCa, LyDoTuyenDung.BoSungNhanLuc,
        null, null, null, "Đón tiếp khách", null, null, null, null, 7_000_000, 9_000_000, new DateOnly(2027, 1, 15));

    private static string Rv(PhieuNhuCauDto p) => DongThoi.MaHoa(p.RowVersionGoc);

    private static Task<IReadOnlyList<A>> HanhDongAsync(SqliteTestHost host, int id) =>
        TruyVanAsync(host, async s => await s.HanhDongDuocPhepAsync(await s.ChiTietAsync(id)));

    private static async Task<T> VoiAsync<T>(SqliteTestHost host, Func<IPhieuNhuCauService, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<IPhieuNhuCauService>());
    }

    private static async Task<T> TruyVanAsync<T>(SqliteTestHost host, Func<IPhieuNhuCauTruyVanService, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<IPhieuNhuCauTruyVanService>());
    }

    private static async Task<string> LoiAsync<T>(SqliteTestHost host, Func<IPhieuNhuCauService, Task<T>> f) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync(host, f))).Ma;

    private static async Task<T> ChayDbAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static Task<int> IdAsync(SqliteTestHost host, string maBoPhan) =>
        ChayDbAsync(host, db => db.BoPhan.Where(b => b.Ma == maBoPhan).Select(b => b.Id).SingleAsync());

    private static Task<int> ChucDanhAsync(SqliteTestHost host, string ma) =>
        ChayDbAsync(host, db => db.ChucDanh.Where(c => c.Ma == ma).Select(c => c.Id).SingleAsync());
}
