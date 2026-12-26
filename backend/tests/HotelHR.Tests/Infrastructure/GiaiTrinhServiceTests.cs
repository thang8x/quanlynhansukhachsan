using HotelHR.Application.Common;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.DonNghiMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5C.5 – giải trình chấm công: gửi → duyệt (log GiaiTrinh, tính lại) / từ chối / hủy; tự hủy khi đơn nghỉ duyệt.</summary>
public class GiaiTrinhServiceTests
{
    private static readonly DateOnly Ngay = ChamCongMau.Ngay; // 14/12, hôm nay 17/12, hạn 3 ngày

    private sealed record KichBan(Vai Nv, Vai Tbp, int CaS);

    private static async Task<Vai> VaiAsync(SqliteTestHost host, string ten, (string, PhamViDuLieu)[] quyen)
    {
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", ten);
        return new Vai(await TaoNguoiDungAsync(host, ten, nv.Id), nv.Id, quyen);
    }

    private static async Task<KichBan> DungAsync(SqliteTestHost host)
    {
        var nv = await VaiAsync(host, "NV lễ tân", QuyenNv);
        var tbp = await VaiAsync(host, "TBP lễ tân", QuyenTbp);
        var caS = await ChamCongMau.CaAsync(host, "S", 6, 14);
        return new KichBan(nv, tbp, caS);
    }

    /// <summary>Ngày công thiếu chấm (chỉ log vào 06:00) của NV ở <paramref name="ngay"/>.</summary>
    private static async Task<int> NgayThieuChamAsync(SqliteTestHost host, KichBan k, DateOnly ngay)
    {
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, ngay, k.CaS);
        await ChamCongMau.LogAsync(host, k.Nv.NhanVienId, ngay, NguonChamCong.ImportExcel, (6, 0, 0));
        await host.GoiAsync<INgayCongService, KetQuaTinhLaiDto>(s => s.TinhLaiAsync([k.Nv.NhanVienId], ngay, ngay));
        return await host.DocAsync(db => db.NgayCong.Where(n => n.NhanVienId == k.Nv.NhanVienId && n.Ngay == ngay).Select(n => n.Id).SingleAsync());
    }

    private static DateTime Gio(SqliteTestHost host, DateOnly ngay, int h) => host.Time.SangUtc(ngay.ToDateTime(new TimeOnly(h, 0)));

    private static Task<DonGiaiTrinhDto> GuiAsync(SqliteTestHost host, Vai ai, int ncId, DateTime? vao, DateTime? ra, string? lyDo = "Quên quét thẻ")
    {
        host.La(ai);
        return host.GoiAsync<IGiaiTrinhService, DonGiaiTrinhDto>(s => s.GuiAsync(new GuiGiaiTrinhLenh(ncId, vao, ra, lyDo)));
    }

    private static Task<DonGiaiTrinhDto> DoAsync(SqliteTestHost host, Vai ai, Func<IGiaiTrinhService, Task<DonGiaiTrinhDto>> f)
    {
        host.La(ai);
        return host.GoiAsync(f);
    }

    private static string Rv(DonGiaiTrinhDto d) => Convert.ToBase64String(d.RowVersionGoc is { Length: > 0 } r ? r : [0]);

    [Fact]
    public async Task TC_GT_01_gui_duyet_ghi_log_giai_trinh_va_tinh_lai_du_cong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var ncId = await NgayThieuChamAsync(host, k, Ngay);

        var don = await GuiAsync(host, k.Nv, ncId, null, Gio(host, Ngay, 14));
        Assert.Equal((TrangThaiDon.ChoDuyet, ncId, Ngay, true), (don.TrangThai, don.NgayCongId, don.Ngay, don.ThaoTac.Huy));

        host.La(k.Tbp);
        var cho = await host.GoiAsync<IDonNghiTruyVanService, IReadOnlyList<IDonTuChung>>(s => s.ChoDuyetAsync([LoaiDon.GiaiTrinhChamCong], null));
        Assert.Equal(don.Id, Assert.Single(cho).Id);

        var duyet = await DoAsync(host, k.Tbp, s => s.DuyetAsync(don.Id, Rv(don), "OK"));
        Assert.Equal(TrangThaiDon.DaDuyet, duyet.TrangThai);
        var log = await host.DocAsync(db => db.LogChamCong.Where(l => l.Nguon == NguonChamCong.GiaiTrinh).ToListAsync());
        Assert.Equal((Ngay, "Quên quét thẻ"), (Assert.Single(log).NgayGhiNhan, log[0].LyDo));
        var nc = await host.DocAsync(db => db.NgayCong.SingleAsync(n => n.Id == ncId));
        Assert.Equal(TrangThaiNgayCong.DuCong, nc.TrangThai);

        host.La(k.Nv);
        var cuaToi = await host.GoiAsync<IDonNghiTruyVanService, IReadOnlyList<IDonTuChung>>(s => s.CuaToiAsync([LoaiDon.GiaiTrinhChamCong], null, null));
        Assert.Equal(LoaiDon.GiaiTrinhChamCong, Assert.Single(cuaToi).LoaiDon);
    }

    [Fact]
    public async Task TC_GT_02_kiem_loi_gui()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var ncId = await NgayThieuChamAsync(host, k, Ngay);
        var ncQuaHan = await NgayThieuChamAsync(host, k, new DateOnly(2026, 12, 10));

        async Task Loi(string ma, Func<Task> f) => Assert.Equal(ma, (await Assert.ThrowsAsync<LoiNghiepVuException>(f)).Ma);

        await Loi(MaLoiChamCong.ThieuGioDeNghi, () => GuiAsync(host, k.Nv, ncId, null, null));
        await Loi(MaLoiChamCong.GioRaTruocGioVao, () => GuiAsync(host, k.Nv, ncId, Gio(host, Ngay, 14), Gio(host, Ngay, 6)));
        await Loi(MaLoiNghiPhep.LyDoBatBuoc, () => GuiAsync(host, k.Nv, ncId, null, Gio(host, Ngay, 14), " "));
        await Loi(MaLoiChamCong.QuaHanGiaiTrinh, () => GuiAsync(host, k.Nv, ncQuaHan, null, Gio(host, Ngay, 14)));
        await Loi(PhamViDuLieuService.MaLoiKhongDuQuyen, () => GuiAsync(host, k.Tbp, ncId, null, Gio(host, Ngay, 14)));

        await GuiAsync(host, k.Nv, ncId, null, Gio(host, Ngay, 14));
        await Loi(MaLoiChamCong.DaCoGiaiTrinhCho, () => GuiAsync(host, k.Nv, ncId, null, Gio(host, Ngay, 14)));

        // Ngày đủ công ⇒ không cần giải trình.
        var ngay2 = Ngay.AddDays(1);
        await ChamCongMau.LichAsync(host, k.Nv.NhanVienId, ngay2, k.CaS);
        await ChamCongMau.LogAsync(host, k.Nv.NhanVienId, ngay2, NguonChamCong.ImportExcel, (6, 0, 0), (14, 0, 0));
        await host.GoiAsync<INgayCongService, KetQuaTinhLaiDto>(s => s.TinhLaiAsync([k.Nv.NhanVienId], ngay2, ngay2));
        var ncDu = await host.DocAsync(db => db.NgayCong.Where(n => n.Ngay == ngay2).Select(n => n.Id).SingleAsync());
        await Loi(MaLoiChamCong.NgayCongKhongCanGiaiTrinh, () => GuiAsync(host, k.Nv, ncDu, null, Gio(host, ngay2, 14)));
    }

    [Fact]
    public async Task TC_GT_03_tu_choi_can_ly_do_huy_chi_nguoi_gui_khong_tu_duyet()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var ncId = await NgayThieuChamAsync(host, k, Ngay);
        var don = await GuiAsync(host, k.Nv, ncId, null, Gio(host, Ngay, 14));

        async Task Loi(string ma, Vai ai, Func<IGiaiTrinhService, Task<DonGiaiTrinhDto>> f) =>
            Assert.Equal(ma, (await Assert.ThrowsAsync<LoiNghiepVuException>(() => DoAsync(host, ai, f))).Ma);

        await Loi(MaLoiNghiPhep.LyDoBatBuoc, k.Tbp, s => s.TuChoiAsync(don.Id, Rv(don), null));
        await Loi(PhamViDuLieuService.MaLoiKhongDuQuyen, k.Tbp, s => s.HuyAsync(don.Id, Rv(don)));
        await Loi(PhamViDuLieuService.MaLoiKhongDuQuyen, k.Nv, s => s.DuyetAsync(don.Id, Rv(don), null));
        var nvCoQuyenDuyet = k.Nv with { Quyen = QuyenTbp };
        await Loi(MaLoiNghiPhep.KhongTuDuyetDon, nvCoQuyenDuyet, s => s.DuyetAsync(don.Id, Rv(don), null));

        var huy = await DoAsync(host, k.Nv, s => s.HuyAsync(don.Id, Rv(don)));
        Assert.Equal(TrangThaiDon.DaHuy, huy.TrangThai);
        await Loi(MaLoiNghiPhep.DonSaiTrangThai, k.Tbp, s => s.DuyetAsync(don.Id, Rv(huy), null));
    }

    [Fact]
    public async Task TC_GT_04_ky_chot_chan_gui_va_duyet()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var ncId = await NgayThieuChamAsync(host, k, Ngay);
        var don = await GuiAsync(host, k.Nv, ncId, null, Gio(host, Ngay, 14));
        await ChamCongMau.ChotKyAsync(host, 2026, 12);

        var ex = await Assert.ThrowsAsync<LoiNghiepVuException>(() => DoAsync(host, k.Tbp, s => s.DuyetAsync(don.Id, Rv(don), null)));
        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot, ex.Ma);
    }

    [Fact]
    public async Task TC_GT_05_don_nghi_duoc_duyet_tu_huy_giai_trinh_cho_trong_khoang()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var ncId = await NgayThieuChamAsync(host, k, Ngay);
        var don = await GuiAsync(host, k.Nv, ncId, null, Gio(host, Ngay, 14));

        var soHuy = await host.DocAsync(async db =>
        {
            var n = await GiaiTrinhService.TuHuyChoTrongKhoangAsync(db, k.Nv.NhanVienId, Ngay, Ngay, k.Tbp.NguoiDungId,
                host.Time.GetUtcNow().UtcDateTime, default);
            await db.SaveChangesAsync();
            return n;
        });

        Assert.Equal(1, soHuy);
        var dto = await host.GoiAsync<IGiaiTrinhTruyVanService, DonGiaiTrinhDto?>(s => s.ChiTietAsync(don.Id));
        Assert.Equal(TrangThaiDon.DaHuy, dto!.TrangThai);
        var ls = await host.DocAsync(db => db.LichSuDuyet.Where(x => x.DonTuId == don.Id).OrderBy(x => x.Id).ToListAsync());
        Assert.Equal(GiaiTrinhService.GhiChuTuHuy, ls[^1].GhiChu);
    }
}
