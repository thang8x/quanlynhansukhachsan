using HotelHR.Application.Common;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using D = HotelHR.Domain.Enums.TrangThaiDeNghi;
using H = HotelHR.Domain.Enums.TrangThaiHoSoTuyenDung;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2E.5 – đề nghị tuyển dụng: TC-TD-08, 09, 10 (BR-23) + thông tin nhận việc.</summary>
public class DeNghiTuyenDungServiceTests
{
    [Fact]
    public async Task Kiem_tra_thu_viec_luong_85_va_mot_de_nghi_dang_mo()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host);
        await host.DangNhapHrAsync();

        // HK-NVB trình độ phổ thông ⇒ tối đa 6 ngày.
        Assert.Equal("THU_VIEC_VUOT_THOI_HAN", await LoiAsync(host, s => s.TaoAsync(new(c.HoSo, ThongTin(c.Buong, c.NvBuong) with { SoNgayThuViec = 30 }))));
        Assert.Equal("LUONG_THU_VIEC_DUOI_85", await LoiAsync(host, s => s.TaoAsync(new(c.HoSo, ThongTin(c.LeTan, c.NvLeTan) with { LuongThuViec = 5_600_000 }))));
        Assert.Equal("CHUC_DANH_KHONG_THUOC_BO_PHAN", await LoiAsync(host, s => s.TaoAsync(new(c.HoSo, ThongTin(c.Buong, c.NvLeTan)))));

        var dn = await VoiAsync(host, s => s.TaoAsync(new(c.HoSo, ThongTin(c.LeTan, c.NvLeTan))));
        Assert.Equal((1, D.Nhap, false), (dn.LanDeNghi, dn.TrangThai, dn.CanDuyet));
        Assert.Equal(H.DeNghi, await TrangThaiHoSoAsync(host, c.HoSo));
        Assert.Equal("DA_CO_DE_NGHI_DANG_MO", await LoiAsync(host, s => s.TaoAsync(new(c.HoSo, ThongTin(c.LeTan, c.NvLeTan)))));

        // Hủy rồi đề nghị lại – lần 2, hồ sơ vẫn ở "Đề nghị".
        await VoiAsync(host, s => s.HuyAsync(new(dn.Id, "Điều chỉnh lương", Rv(dn))));
        var lan2 = await VoiAsync(host, s => s.TaoAsync(new(c.HoSo, ThongTin(c.LeTan, c.NvLeTan))));
        Assert.Equal(2, lan2.LanDeNghi);
    }

    [Fact]
    public async Task Vuot_khung_can_gm_duyet_truoc_khi_ghi_nhan_phan_hoi_khung_0_0_bo_qua()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host);
        var (bac1, bac2) = await DbAsync(host, async db =>
        {
            var ds = await db.CapBac.OrderBy(x => x.Bac).Take(2).ToListAsync();
            ds[0].LuongToiThieu = 6_000_000;
            ds[0].LuongToiDa = 8_000_000;
            await db.SaveChangesAsync();
            return (ds[0].Id, ds[1].Id); // bậc 2 giữ khung 0–0 = chưa cấu hình
        });
        await host.DangNhapHrAsync();

        var khongCan = await VoiAsync(host, s => s.TaoAsync(new(c.HoSo, ThongTin(c.LeTan, c.NvLeTan) with { CapBacId = bac2, LuongThuViec = 7_300_000, LuongChinhThuc = 8_500_000 })));
        Assert.False(khongCan.CanDuyet);
        await VoiAsync(host, s => s.HuyAsync(new(khongCan.Id, null, Rv(khongCan))));

        var dn = await VoiAsync(host, s => s.TaoAsync(new(c.HoSo, ThongTin(c.LeTan, c.NvLeTan) with
        {
            CapBacId = bac1, LuongThuViec = 8_500_000, LuongChinhThuc = 9_500_000,
        })));
        Assert.True(dn.CanDuyet);
        Assert.Equal([LyDoCanDuyetDeNghi.NgoaiKhungCapBac, LyDoCanDuyetDeNghi.VuotLuongDuKien], dn.LyDoCanDuyet);
        dn = await VoiAsync(host, s => s.GuiAsync(new(dn.Id, null, Rv(dn))));
        Assert.Equal(D.ChoDuyet, dn.TrangThai);
        Assert.Equal("LUONG_DE_NGHI_CAN_DUYET", await LoiAsync(host, s => s.GhiNhanPhanHoiAsync(new(dn.Id, true, null, Rv(dn)))));
        await using (var scope = host.CreateScope())
            Assert.DoesNotContain(HanhDongTuyenDung.Duyet, scope.ServiceProvider.GetRequiredService<IDeNghiTuyenDungService>().HanhDongDuocPhep(dn));

        await host.DangNhapGmAsync();
        Assert.Single(await VoiAsync(host, s => s.ChoDuyetAsync()));
        Assert.Equal("THIEU_Y_KIEN", await LoiAsync(host, s => s.TraLaiAsync(new(dn.Id, null, Rv(dn)))));
        dn = await VoiAsync(host, s => s.DuyetAsync(new(dn.Id, null, Rv(dn))));
        Assert.Equal(D.DaGui, dn.TrangThai);
        Assert.NotNull(dn.NgayDuyet);
    }

    [Fact]
    public async Task Phan_hoi_dong_y_sang_nhan_viec_tu_choi_sang_khong_tuyen()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host);
        var hoSo2 = await DbAsync(host, async db =>
            (await TuyenDungMau.ThemHoSoAsync(db, c.Phieu, H.PhongVan)).Id);
        await host.DangNhapHrAsync();

        var dn = await GuiAsync(host, c.HoSo, c);
        dn = await VoiAsync(host, s => s.GhiNhanPhanHoiAsync(new(dn.Id, true, null, Rv(dn))));
        Assert.Equal(D.DongY, dn.TrangThai);
        Assert.NotNull(dn.NgayPhanHoi);
        Assert.Equal(H.NhanViec, await TrangThaiHoSoAsync(host, c.HoSo));

        var dn2 = await GuiAsync(host, hoSo2, c);
        await VoiAsync(host, s => s.GhiNhanPhanHoiAsync(new(dn2.Id, false, "Nhận việc nơi khác", Rv(dn2))));
        var (trangThai, lyDo) = await DbAsync(host, async db => await db.HoSoTuyenDung.Where(h => h.Id == hoSo2)
            .Select(h => new ValueTuple<H, string?>(h.TrangThai, h.LyDoKhongTuyen!.Ma)).SingleAsync());
        Assert.Equal((H.KhongTuyen, MaDanhMucHeThong.TuChoiDeNghi), (trangThai, lyDo));
    }

    [Fact]
    public async Task Thong_tin_nhan_viec_kiem_tra_cccd_va_chu_tai_khoan_mac_dinh()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host);
        await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", tuyChinh: n => n.SoCCCD = "001095000009");
        var nganHang = await DbAsync(host, db => TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.NganHang, db.DanhMuc
            .Where(d => d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.NganHang).Select(d => d.Ma).First()));
        await host.DangNhapHrAsync();
        var h = await VoiAsync<IHoSoTuyenDungTruyVanService, HoSoTuyenDungDto>(host, s => s.ChiTietAsync(c.HoSo));

        Assert.Equal("UNG_VIEN_DANG_LA_NHAN_VIEN", await LoiAsync<IHoSoTuyenDungService, HoSoTuyenDungDto>(host,
            s => s.CapNhatThongTinNhanViecAsync(new(c.HoSo, Rv(h), NhanViec("001095000009", nganHang)))));
        h = await VoiAsync<IHoSoTuyenDungService, HoSoTuyenDungDto>(host,
            s => s.CapNhatThongTinNhanViecAsync(new(c.HoSo, Rv(h), NhanViec("079200000123", nganHang))));
        Assert.Equal(("079200000123", "TRAN THI BINH"), (h.NhanViec.SoCCCD, h.NhanViec.ChuTaiKhoan));
    }

    internal static ThongTinNhanViecLenh NhanViec(string cccd, int nganHangId) => new(
        cccd, new DateOnly(2021, 5, 1), "Cục CS QLHC về TTXH", null, null, TinhTrangHonNhan.DocThan,
        "12 Lê Lợi, Huế", null, null, null, nganHangId, null, "0123456789", null, "Trần Văn Cha", "0905111222");

    private static async Task<DeNghiTuyenDungDto> GuiAsync(SqliteTestHost host, int hoSo, CanhTest c)
    {
        var dn = await VoiAsync(host, s => s.TaoAsync(new(hoSo, ThongTin(c.LeTan, c.NvLeTan))));
        return await VoiAsync(host, s => s.GuiAsync(new(dn.Id, null, Rv(dn))));
    }

    internal sealed record CanhTest(int Phieu, int HoSo, int LeTan, int NvLeTan, int Buong, int NvBuong);

    /// <summary>Phiếu lễ tân đang tuyển (lương dự kiến đến 9 triệu) + một hồ sơ đang phỏng vấn.</summary>
    internal static Task<CanhTest> DungAsync(SqliteTestHost host) => DbAsync(host, async db =>
    {
        var p = await TuyenDungMau.ThemPhieuAsync(db, tuyChinh: x => { x.LuongDuKienTu = 7_000_000; x.LuongDuKienDen = 9_000_000; });
        var h = await TuyenDungMau.ThemHoSoAsync(db, p.Id, H.PhongVan);
        int Bp(string ma) => db.BoPhan.Single(b => b.Ma == ma).Id;
        int Cd(string ma) => db.ChucDanh.Single(x => x.Ma == ma).Id;
        return new CanhTest(p.Id, h.Id, Bp("FO-LT"), Cd("LT-NV"), Bp("HK-BP"), Cd("HK-NVB"));
    });

    internal static ThongTinDeNghiLenh ThongTin(int boPhanId, int chucDanhId) => new(
        boPhanId, chucDanhId, null, LoaiHinhLamViec.ToanThoiGian, NhomLaoDong.XoayCa, 6_800_000, 8_000_000, 6,
        new DateOnly(2027, 1, 5), new DateOnly(2026, 12, 24), null);

    private static string Rv(DeNghiTuyenDungDto d) => DongThoi.MaHoa(d.RowVersionGoc);
    private static string Rv(HoSoTuyenDungDto h) => DongThoi.MaHoa(h.RowVersionGoc);

    private static Task<H> TrangThaiHoSoAsync(SqliteTestHost host, int id) =>
        DbAsync(host, db => db.HoSoTuyenDung.Where(h => h.Id == id).Select(h => h.TrangThai).SingleAsync());

    private static Task<T> VoiAsync<T>(SqliteTestHost host, Func<IDeNghiTuyenDungService, Task<T>> f) => VoiAsync<IDeNghiTuyenDungService, T>(host, f);

    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> f) where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static Task<string> LoiAsync<T>(SqliteTestHost host, Func<IDeNghiTuyenDungService, Task<T>> f) => LoiAsync<IDeNghiTuyenDungService, T>(host, f);

    private static async Task<string> LoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> f) where TService : notnull =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync(host, f))).Ma;

    private static async Task<T> DbAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}
