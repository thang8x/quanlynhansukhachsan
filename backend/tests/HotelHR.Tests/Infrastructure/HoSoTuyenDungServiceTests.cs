using HotelHR.Application.Common;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using H = HotelHR.Domain.Enums.TrangThaiHoSoTuyenDung;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2E.4 – hồ sơ ứng viên & phỏng vấn: TC-TD-05, 06, 07, 14, 17 (BR-21, BR-22, BR-27).</summary>
public class HoSoTuyenDungServiceTests
{
    [Fact]
    public async Task Lap_ho_so_kiem_tra_phieu_dong_y_trung_cccd_va_sinh_ma()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var (phieu, tamDung, web, gioiThieu) = await DbAsync(host, async db => (
            (await TuyenDungMau.ThemPhieuAsync(db)).Id,
            (await TuyenDungMau.ThemPhieuAsync(db, trangThai: TrangThaiPhieuNhuCau.TamDung)).Id,
            await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.NguonTuyenDung, "WEBSITE"),
            await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.NguonTuyenDung, MaDanhMucHeThong.GioiThieuNoiBo)));
        await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", tuyChinh: n => n.SoCCCD = "001095000001");
        var daNghi = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", tuyChinh: n =>
        {
            n.SoCCCD = "001095000002";
            n.TrangThai = TrangThaiNhanVien.DaNghiViec;
            n.NgayNghiViec = new DateOnly(2025, 3, 31);
        });
        await host.DangNhapHrAsync();

        Assert.Equal("PHIEU_NHU_CAU_KHONG_DANG_TUYEN", await LoiAsync(host, s => s.TaoAsync(new(tamDung, UngVien(web)))));
        Assert.Equal("CHUA_DONG_Y_XU_LY_DU_LIEU", await LoiAsync(host, s => s.TaoAsync(new(phieu, UngVien(web) with { DongYXuLyDuLieu = false }))));
        Assert.Equal("UNG_VIEN_DANG_LA_NHAN_VIEN", await LoiAsync(host, s => s.TaoAsync(new(phieu, UngVien(web) with { SoCCCD = "001095000001" }))));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", await LoiAsync(host, s => s.TaoAsync(new(phieu, UngVien(gioiThieu)))));
        Assert.Equal("CHUA_DU_TUOI_LAO_DONG", await LoiAsync(host, s => s.TaoAsync(new(phieu, UngVien(web) with { NgaySinh = new DateOnly(2013, 1, 1) }))));

        var h1 = await VoiAsync(host, s => s.TaoAsync(new(phieu, UngVien(web) with { HoTen = "  trần   thị  bình " })));
        Assert.Equal(("UV000001", "Trần Thị Bình", H.Moi), (h1.MaHoSo, h1.HoTen, h1.TrangThai));
        Assert.NotNull(h1.NgayDongY);

        var taiTuyen = await VoiAsync(host, s => s.TaoAsync(new(phieu, UngVien(web) with
        {
            SoCCCD = "001095000002", SoDienThoai = "0912000002", ChungChi = [new(LoaiChungChi.ATTP, "ATTP", null, null, new DateOnly(2025, 1, 1), null)],
        })));
        Assert.Equal(("UV000002", daNghi.Id), (taiTuyen.MaHoSo, taiTuyen.NhanVienCuId));

        // SĐT trùng hồ sơ cũ ⇒ cảnh báo kèm danh sách (không chặn).
        var trung = await VoiAsync<IKiemTraTrungUngVien, KetQuaKiemTraTrungDto>(host, s => s.KiemTraAsync(null, "0912 000 001", null, null));
        Assert.False(trung.Chan);
        Assert.Equal(["UV000001"], trung.HoSoTrung.Select(x => x.MaHoSo));
        var chan = await VoiAsync<IKiemTraTrungUngVien, KetQuaKiemTraTrungDto>(host, s => s.KiemTraAsync("001095000001", null, null, null));
        Assert.Equal((true, "UNG_VIEN_DANG_LA_NHAN_VIEN"), (chan.Chan, chan.MaLoiChan));
    }

    [Fact]
    public async Task Chuyen_trang_thai_theo_bang_hop_le_va_loai_bat_buoc_ly_do()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var (hoSo, lyDo, nguon) = await DbAsync(host, async db => (
            (await TuyenDungMau.ThemHoSoAsync(db, (await TuyenDungMau.ThemPhieuAsync(db)).Id)).Id,
            await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.LyDoKhongTuyen, "KHONG_DAT_CHUYEN_MON"),
            await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.NguonTuyenDung, "WEBSITE")));
        await host.DangNhapHrAsync();
        var h = await ChiTietAsync(host, hoSo);

        Assert.Equal("CHUYEN_TRANG_THAI_KHONG_HOP_LE", await LoiAsync(host, s => s.ChuyenTrangThaiAsync(new(hoSo, H.NhanViec, null, null, Rv(h)))));
        h = await VoiAsync(host, s => s.ChuyenTrangThaiAsync(new(hoSo, H.SangLoc, null, null, Rv(h))));
        Assert.Equal("THIEU_Y_KIEN", await LoiAsync(host, s => s.ChuyenTrangThaiAsync(new(hoSo, H.KhongTuyen, null, null, Rv(h)))));
        Assert.Equal("DANH_MUC_SAI_LOAI", await LoiAsync(host, s => s.ChuyenTrangThaiAsync(new(hoSo, H.KhongTuyen, nguon, null, Rv(h)))));
        h = await VoiAsync(host, s => s.ChuyenTrangThaiAsync(new(hoSo, H.KhongTuyen, lyDo, "Kỹ năng chưa đạt", Rv(h))));
        Assert.Equal((H.KhongTuyen, lyDo, "Kỹ năng chưa đạt"), (h.TrangThai, h.LyDoKhongTuyenId, h.GhiChuKetQua));
        Assert.Equal(new DateOnly(2026, 12, 17), h.NgayKetThuc);

        var lichSu = await VoiAsync<IHoSoTuyenDungTruyVanService, IReadOnlyList<LichSuXuLyTuyenDungDto>>(host, s => s.LichSuAsync(hoSo));
        Assert.Equal([(int)H.Moi, (int)H.SangLoc], lichSu.Select(l => l.TrangThaiTruoc!.Value));
    }

    [Fact]
    public async Task Phong_van_dat_lich_cham_diem_va_quyen_nguoi_phong_van()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var hoSo = await DbAsync(host, async db =>
            (await TuyenDungMau.ThemHoSoAsync(db, (await TuyenDungMau.ThemPhieuAsync(db)).Id, H.SangLoc)).Id);
        var nguoiPv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-TC", "Lê Văn Phỏng");
        var nguoiKhac = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Ngô Thị Khác");
        var tieuChi = await DbAsync(host, db => db.DanhMuc.Where(d => d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.TieuChiPhongVan)
            .OrderBy(d => d.ThuTu).Select(d => d.Id).ToListAsync());
        await host.DangNhapHrAsync();

        var thoiGian = new DateTime(2026, 12, 18, 2, 0, 0, DateTimeKind.Utc);
        var pv = await VoiAsync<IPhongVanService, PhongVanDto>(host, s => s.DatLichAsync(new(hoSo, 1, thoiGian, HinhThucPhongVan.TrucTiep, "Phòng họp 2", nguoiPv.Id)));
        Assert.Equal(H.PhongVan, (await ChiTietAsync(host, hoSo)).TrangThai);
        Assert.Equal("TRUNG_LICH_PHONG_VAN", await LoiAsync<IPhongVanService, PhongVanDto>(host,
            s => s.DatLichAsync(new(hoSo, 1, thoiGian, HinhThucPhongVan.TrucTiep, null, nguoiPv.Id))));

        await host.DangNhapNhanVienAsync("khac.td", nguoiKhac.Id);
        Assert.Equal("KHONG_PHAI_NGUOI_PHONG_VAN", await LoiAsync<IPhongVanService, PhongVanDto>(host,
            s => s.GhiKetQuaAsync(new(pv.Id, KetQuaPhongVan.Dat, [new(tieuChi[0], 4, null)], null))));
        Assert.Equal("KHONG_DU_QUYEN", await LoiAsync<IHoSoTuyenDungTruyVanService, HoSoTuyenDungDto>(host, s => s.ChiTietAsync(hoSo)));

        await host.DangNhapNhanVienAsync("pv.td", nguoiPv.Id);
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", await LoiAsync<IPhongVanService, PhongVanDto>(host,
            s => s.GhiKetQuaAsync(new(pv.Id, KetQuaPhongVan.Dat, [new(tieuChi[0], 6, null)], null))));
        pv = await VoiAsync<IPhongVanService, PhongVanDto>(host, s => s.GhiKetQuaAsync(new(pv.Id, KetQuaPhongVan.Dat,
            [new(tieuChi[0], 4, null), new(tieuChi[1], 5, "Niềm nở"), new(tieuChi[2], 4, null)], "Phù hợp")));
        Assert.Equal((TrangThaiPhongVan.DaHoanThanh, 4.33m, 3), (pv.TrangThai, pv.DiemTrungBinh, pv.DanhGia.Count));

        // Người phỏng vấn xem được hồ sơ mình phỏng vấn nhưng không thấy thông tin nhận việc; có trong lịch của tôi.
        await VoiAsync<IHoSoTuyenDungTruyVanService, HoSoTuyenDungDto>(host, s => s.ChiTietAsync(hoSo));
        await using (var scope = host.CreateScope())
            Assert.False(scope.ServiceProvider.GetRequiredService<IHoSoTuyenDungTruyVanService>().XemDuocNhanViec);
        Assert.Single(await VoiAsync<IPhongVanService, IReadOnlyList<PhongVanDto>>(host, s => s.LichCuaToiAsync(new DateOnly(2026, 12, 17), null)));

        // TC-TD-17: ngừng tiêu chí đã chấm – chấm lại vẫn giữ được; lịch mới không chấm được tiêu chí đó.
        await DbAsync(host, async db =>
        {
            await db.DanhMuc.Where(d => d.Id == tieuChi[2]).ExecuteUpdateAsync(x => x.SetProperty(d => d.DangHoatDong, false));
            return 0;
        });
        pv = await VoiAsync<IPhongVanService, PhongVanDto>(host, s => s.GhiKetQuaAsync(new(pv.Id, KetQuaPhongVan.Dat,
            [new(tieuChi[0], 5, null), new(tieuChi[2], 5, null)], null)));
        Assert.Equal(5m, pv.DiemTrungBinh);
        await host.DangNhapHrAsync();
        var pv2 = await VoiAsync<IPhongVanService, PhongVanDto>(host, s => s.DatLichAsync(new(hoSo, 2, thoiGian.AddDays(1), HinhThucPhongVan.TrucTuyen, null, nguoiPv.Id)));
        await host.DangNhapNhanVienAsync("pv.td", nguoiPv.Id);
        Assert.Equal("DANH_MUC_SAI_LOAI", await LoiAsync<IPhongVanService, PhongVanDto>(host,
            s => s.GhiKetQuaAsync(new(pv2.Id, KetQuaPhongVan.Dat, [new(tieuChi[2], 3, null)], null))));
    }

    [Fact]
    public async Task Sao_chep_sang_phieu_dang_tuyen_giu_ho_so_goc_va_tro_cung_tep()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var (goc, phieuDich) = await DbAsync(host, async db =>
        {
            var h = await TuyenDungMau.ThemHoSoAsync(db, (await TuyenDungMau.ThemPhieuAsync(db)).Id, H.PhongVan);
            db.HoSoTuyenDungTep.Add(new HoSoTuyenDungTep { HoSoTuyenDungId = h.Id, Loai = LoaiTaiLieu.CV, TenFile = "cv.pdf", DuongDan = "ho-so-tuyen-dung/2026/12/a.pdf", KichThuoc = 10 });
            db.HoSoTuyenDungChungChi.Add(new HoSoTuyenDungChungChi { HoSoTuyenDungId = h.Id, Ten = "TOEIC", NgayCap = new DateOnly(2024, 1, 1) });
            await db.SaveChangesAsync();
            return (h.Id, (await TuyenDungMau.ThemPhieuAsync(db, "BEP-NONG", "BEP-COM")).Id);
        });
        await host.DangNhapHrAsync();

        var moi = await VoiAsync(host, s => s.SaoChepAsync(new(goc, phieuDich)));
        Assert.Equal((H.Moi, goc, phieuDich), (moi.TrangThai, moi.HoSoGocId, moi.PhieuNhuCauTuyenDungId));
        var (tep, chungChi, gocTrangThai) = await DbAsync(host, async db => (
            await db.HoSoTuyenDungTep.Where(t => t.HoSoTuyenDungId == moi.Id).Select(t => t.DuongDan).SingleAsync(),
            await db.HoSoTuyenDungChungChi.CountAsync(c => c.HoSoTuyenDungId == moi.Id),
            await db.HoSoTuyenDung.Where(h => h.Id == goc).Select(h => h.TrangThai).SingleAsync()));
        Assert.Equal(("ho-so-tuyen-dung/2026/12/a.pdf", 1, H.PhongVan), (tep, chungChi, gocTrangThai));
    }

    [Fact]
    public async Task Tbp_chi_thay_ho_so_phieu_bo_phan_minh_va_khong_thay_nhan_viec()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var (fo, hk) = await DbAsync(host, async db => (
            (await TuyenDungMau.ThemHoSoAsync(db, (await TuyenDungMau.ThemPhieuAsync(db)).Id)).Id,
            (await TuyenDungMau.ThemHoSoAsync(db, (await TuyenDungMau.ThemPhieuAsync(db, "HK-BP", "HK-NVB")).Id)).Id));
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await host.DangNhapTbpAsync(tbp.Id);

        var ds = await VoiAsync<IHoSoTuyenDungTruyVanService, List<HoSoTuyenDungDto>>(host,
            async s => await (await s.DanhSachAsync(new(null, null, null))).ToListAsync());
        Assert.Equal([fo], ds.Select(x => x.Id));
        Assert.Equal("KHONG_DU_QUYEN", await LoiAsync<IHoSoTuyenDungTruyVanService, HoSoTuyenDungDto>(host, s => s.ChiTietAsync(hk)));
    }

    internal static ThongTinUngVienLenh UngVien(int nguonId) => new(
        nguonId, null, new DateOnly(2026, 12, 10), 8_000_000, null, true, "Trần Thị Bình", GioiTinh.Nu,
        new DateOnly(2000, 3, 4), null, null, null, null, null, "0912000001", "binh@example.com", null, null, null,
        null, null, null, null);

    private static string Rv(HoSoTuyenDungDto h) => DongThoi.MaHoa(h.RowVersionGoc);

    private static Task<HoSoTuyenDungDto> ChiTietAsync(SqliteTestHost host, int id) =>
        VoiAsync<IHoSoTuyenDungTruyVanService, HoSoTuyenDungDto>(host, s => s.ChiTietAsync(id));

    private static Task<T> VoiAsync<T>(SqliteTestHost host, Func<IHoSoTuyenDungService, Task<T>> f) => VoiAsync<IHoSoTuyenDungService, T>(host, f);

    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> f) where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static Task<string> LoiAsync<T>(SqliteTestHost host, Func<IHoSoTuyenDungService, Task<T>> f) => LoiAsync<IHoSoTuyenDungService, T>(host, f);

    private static async Task<string> LoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> f) where TService : notnull =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync(host, f))).Ma;

    private static async Task<T> DbAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}
