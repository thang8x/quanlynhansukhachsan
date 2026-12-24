using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Application.Services.HopDongLaoDong.LuongApDung;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Jobs;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.HopDongMau;
using static HotelHR.Tests.Common.PhuLucMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>3D – in / ký / kích hoạt phụ lục, lương áp dụng, chấm dứt HĐ, gợi ý tái ký (TC-PL, TC-LG, TC-HD-20).</summary>
public class KyPhuLucLuongApDungTests
{
    private static Task<LuongApDungDto?> LuongAsync(SqliteTestHost host, int nvId, DateOnly ngay) =>
        DungAsync<ILuongApDungService, LuongApDungDto?>(host, s => s.TheoNgayAsync(nvId, ngay));

    private static async Task DatTrangThaiAsync(SqliteTestHost host, int plId, TrangThaiHopDong tt)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var pl = await db.PhuLucHopDong.SingleAsync(p => p.Id == plId);
        pl.TrangThai = tt;
        await db.SaveChangesAsync();
    }

    [Fact] // TC-PL-10…12: in trình ký → xác nhận ký → tự kích hoạt; lương áp dụng đổi từ ngày hiệu lực
    public async Task In_ky_kich_hoat_phu_luc_va_luong_ap_dung_theo_ngay()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var kyId = await InVanBanMau.ChuanBiDonViAsync(host);
        var mau = (await TaiMauPhuLucAsync(host)).MauVanBan;
        var nv = await InVanBanMau.ThemNhanVienAsync(host);
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var anCa = await LoaiPhuCapAsync(host, "AN_CA");
        var hieuLuc = new DateOnly(2026, 12, 1);
        var pl = await PhuLucChoKyAsync(host, hdId,
            LenhPl(hieuLuc, hieuQua: 2_000_000m, phuCap: [new PhuCapLenh(anCa, 0m, null)]));

        var tt = await DungAsync<IInPhuLucService, ThongTinInDto>(host, s => s.ThongTinInAsync(pl.Id, null, null));
        Assert.Equal((mau.Id, kyId, 0), (tt.MauMacDinhId, tt.NguoiKyMacDinhId, tt.TruongThieu.Count));
        var ban = await DungAsync<IInPhuLucService, KetQuaInVanBanDto>(host,
            s => s.InTrinhKyAsync(new InTrinhKyPhuLucLenh(pl.Id, mau.Id, kyId, DinhDangIn.Docx)));
        Assert.Equal(1, ban.LichSuIn.LanIn);
        Assert.Contains("_lan1.docx", ban.TenFile);

        var kq = await DungAsync<IKyPhuLucService, KetQuaXacNhanKyPhuLucDto>(host,
            s => s.XacNhanDaKyAsync(pl.Id, Rv(pl), HomNay, null));
        Assert.True(kq.DaKichHoat);
        Assert.Contains(MaCanhBaoHopDong.KySauNgayHieuLuc, kq.CanhBao);
        Assert.Equal(TrangThaiHopDong.HieuLuc, kq.PhuLuc.TrangThai);
        var lichSuIn = (await DungAsync<IInPhuLucService, ILookup<int, LichSuInVanBanDto>>(host,
            s => s.LichSuInTheoPhuLucAsync([pl.Id])))[pl.Id].Single();
        Assert.True(lichSuIn.DaXacNhanKy);

        var truoc = await LuongAsync(host, nv.Id, hieuLuc.AddDays(-1));
        Assert.Equal((9_000_000m, 1_000_000m, (int?)null), (truoc!.LuongCoBan, truoc.LuongHieuQua, truoc.PhuLucNguonId));
        Assert.Contains(truoc.PhuCap, p => p.LoaiPhuCapId == anCa && p.SoTien == 730_000m);
        var sau = await LuongAsync(host, nv.Id, hieuLuc.AddDays(9));
        Assert.Equal((10_000_000m, 2_000_000m, 12_000_000m, (int?)pl.Id),
            (sau!.LuongCoBan, sau.LuongHieuQua, sau.LuongThoaThuan, sau.PhuLucNguonId));
        Assert.DoesNotContain(sau.PhuCap, p => p.LoaiPhuCapId == anCa); // mức 0 = bỏ

        var doan = await DungAsync<ILuongApDungService, IReadOnlyList<DoanLuongApDungDto>>(host,
            s => s.TheoKhoangAsync(nv.Id, new DateOnly(2026, 11, 1), new DateOnly(2026, 12, 31)));
        Assert.Equal([(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30)), (hieuLuc, new DateOnly(2026, 12, 31))],
            doan.Select(d => (d.TuNgay, d.DenNgay)));
    }

    [Fact] // Phụ lục chờ ký chưa in ⇒ không xác nhận ký được; đã ký thì không in lại
    public async Task Xac_nhan_ky_can_ban_in_va_in_chi_khi_cho_ky()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var nhap = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)))).PhuLuc;
        Assert.Equal(MaLoiHopDong.HopDongChuaDuyet, await LoiAsync(() =>
            DungAsync<IInPhuLucService, ThongTinInDto>(host, s => s.ThongTinInAsync(nhap.Id, null, null))));

        var pl = await PhuLucChoKyAsync(host, hdId, LenhPl(new DateOnly(2027, 3, 1)));
        Assert.Equal(MaLoiHopDong.BanInKhongHopLe, await LoiAsync(() =>
            DungAsync<IKyPhuLucService, KetQuaXacNhanKyPhuLucDto>(host, s => s.XacNhanDaKyAsync(pl.Id, Rv(pl), HomNay, null))));
    }

    [Fact] // TC-PL-13: job kích hoạt phụ lục đã ký khi đến ngày; kích hoạt tay trước ngày bị chặn
    public async Task Job_kich_hoat_phu_luc_den_ngay_hieu_luc()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var pl = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)))).PhuLuc;
        await DatTrangThaiAsync(host, pl.Id, TrangThaiHopDong.DaKy);
        pl = await ChiTietPlAsync(host, pl.Id);

        Assert.Equal(MaLoiHopDong.ChuaDenNgayHieuLuc, await LoiAsync(() =>
            DungAsync<IKyPhuLucService, PhuLucDto>(host, s => s.KichHoatAsync(pl.Id, Rv(pl)))));
        var nhaMay = host.Services.GetRequiredService<IServiceScopeFactory>();
        Assert.Equal(new KetQuaKichHoatLoDto(0, 0), await HopDongHangNgayJob.ChayAsync(nhaMay, default));

        host.Time.Now = new DateTimeOffset(2027, 2, 1, 1, 0, 0, TimeSpan.Zero);
        Assert.Equal(new KetQuaKichHoatLoDto(1, 0), await HopDongHangNgayJob.ChayAsync(nhaMay, default));
        Assert.Equal(TrangThaiHopDong.HieuLuc, (await ChiTietPlAsync(host, pl.Id)).TrangThai);
        Assert.Equal(10_000_000m, (await LuongAsync(host, nv.Id, new DateOnly(2027, 2, 1)))!.LuongCoBan);
    }

    [Fact] // TC-LG: quyền xem lương áp dụng; khoảng ngày không hợp lệ
    public async Task Luong_ap_dung_chi_chinh_nhan_vien_hoac_nguoi_xem_luong()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var khac = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        Assert.Null(await LuongAsync(host, nv.Id, new DateOnly(2025, 6, 1))); // ngoài mọi HĐ
        Assert.Equal(MaLoiHopDong.KhoangNgay, await LoiAsync(() =>
            DungAsync<ILuongApDungService, IReadOnlyList<DoanLuongApDungDto>>(host,
                s => s.TheoKhoangAsync(nv.Id, new DateOnly(2026, 1, 1), new DateOnly(2027, 6, 1)))));

        await DangNhapAsync(host, "nv.test", nv.Id);
        Assert.Equal(9_000_000m, (await LuongAsync(host, nv.Id, HomNay))!.LuongCoBan);
        Assert.Equal(MaLoiHopDong.KhongDuQuyen, await LoiAsync(() => LuongAsync(host, khac.Id, HomNay)));
    }

    [Fact] // TC-HD-20: chấm dứt thủ công chỉ chuyển chính thức / khác; hủy phụ lục chưa hiệu lực
    public async Task Cham_dut_hop_dong_thu_cong()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var pl = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)))).PhuLuc;
        var hd = await InVanBanMau.ChiTietAsync(host, hdId);
        Task<HopDongDto> ChamDut(LyDoChamDutHopDong loai, string? lyDo, DateOnly ngay) =>
            DungAsync<IChamDutHopDongService, HopDongDto>(host, s => s.ChamDutAsync(hdId, HopDongMau.Rv(hd), ngay, loai, lyDo));

        Assert.Equal(MaLoiHopDong.CanQuyetDinhThoiViec,
            await LoiAsync(() => ChamDut(LyDoChamDutHopDong.NldDonPhuong, null, HomNay)));
        Assert.Equal(MaLoiHopDong.ThieuLyDo, await LoiAsync(() => ChamDut(LyDoChamDutHopDong.Khac, " ", HomNay)));
        // v0.10: ngày chấm dứt phải trong thời hạn HĐ.
        Assert.Equal(MaLoiHopDong.KhoangNgay,
            await LoiAsync(() => ChamDut(LyDoChamDutHopDong.Khac, "Sai ngày", TuHd.AddDays(-1))));
        Assert.Equal(MaLoiHopDong.KhoangNgay,
            await LoiAsync(() => ChamDut(LyDoChamDutHopDong.Khac, "Sai ngày", DenHd.AddDays(1))));

        hd = await ChamDut(LyDoChamDutHopDong.Khac, "Ký lại theo mẫu mới", HomNay);
        Assert.Equal((TrangThaiHopDong.ChamDut, (DateOnly?)HomNay), (hd.TrangThai, hd.NgayChamDut));
        Assert.Equal(TrangThaiHopDong.DaHuy, (await ChiTietPlAsync(host, pl.Id)).TrangThai);
    }

    [Fact] // Q-3D: tái ký gợi ý lương đang áp dụng (HĐ + phụ lục) tại ngày cuối HĐ
    public async Task Goi_y_tai_ky_lay_luong_dang_ap_dung()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, new DateOnly(2026, 12, 31),
            TrangThaiHopDong.HieuLuc);
        var anCa = await LoaiPhuCapAsync(host, "AN_CA");
        var pl = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2026, 12, 1), coBan: 11_000_000m,
            phuCap: [new PhuCapLenh(anCa, 800_000m, null)]))).PhuLuc;
        await DatTrangThaiAsync(host, pl.Id, TrangThaiHopDong.DaKy);
        pl = await ChiTietPlAsync(host, pl.Id);
        await DungAsync<IKyPhuLucService, PhuLucDto>(host, s => s.KichHoatAsync(pl.Id, Rv(pl)));

        var goiY = await DungAsync<IGoiYHopDongService, GoiYHopDongDto>(host, s => s.LayAsync(nv.Id, hdId));
        Assert.Equal((11_000_000m, 1_000_000m), (goiY.LuongCoBanGoiY, goiY.LuongHieuQuaGoiY));
        Assert.Contains(goiY.PhuCapGoiY, p => p.LoaiPhuCapId == anCa && p.SoTien == 800_000m);
    }
}
