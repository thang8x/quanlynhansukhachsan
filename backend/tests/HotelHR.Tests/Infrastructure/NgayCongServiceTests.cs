using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Jobs;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.ChamCongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5C.3 – tính lại ngày công theo lô, hook lịch / ngày lễ, job bước 2, nguồn giờ thực tế (module-5/02 §4.6, §6.2).</summary>
public class NgayCongServiceTests
{
    private const int CaOff = 2; // seed ca OFF dùng chung

    private static async Task<(SqliteTestHost Host, NhanVien Nv, int CaS)> DungAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "NV chấm công");
        var caS = await CaAsync(host, "S", 6, 14);
        return (host, nv, caS);
    }

    private static Task<KetQuaTinhLaiDto> TinhLaiAsync(SqliteTestHost host, int nvId, DateOnly tu, DateOnly den) =>
        GoiAsync<INgayCongService, KetQuaTinhLaiDto>(host, s => s.TinhLaiAsync([nvId], tu, den));

    private static Task<List<NgayCong>> NgayCongAsync(SqliteTestHost host, int nvId) =>
        DbAsync(host, db => db.NgayCong.AsNoTracking().Where(n => n.NhanVienId == nvId).OrderBy(n => n.Ngay).ToListAsync());

    [Fact]
    public async Task TC_NC_01_tinh_du_cong_luu_gio_utc_va_thoi_diem_tinh()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, Ngay, caS);
        await LogAsync(host, nv.Id, Ngay, NguonChamCong.ImportExcel, (5, 55, 0), (14, 2, 0));

        var kq = await TinhLaiAsync(host, nv.Id, Ngay, Ngay);

        Assert.Equal(new KetQuaTinhLaiDto(1, 0), kq);
        var nc = Assert.Single(await NgayCongAsync(host, nv.Id));
        Assert.Equal((TrangThaiNgayCong.DuCong, 8m, 1m, false), (nc.TrangThai, nc.GioLamThucTe, nc.SoCong, nc.LaNhapTay));
        Assert.Equal(host.Time.SangUtc(Ngay.ToDateTime(new TimeOnly(5, 55))), nc.GioVaoThucTe);
        Assert.Equal(host.Time.GetUtcNow().UtcDateTime, nc.ThoiDiemTinh);
    }

    [Fact]
    public async Task TC_NC_02_chay_lap_khong_tao_trung_va_cap_nhat_theo_log_moi()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, Ngay, caS);
        await LogAsync(host, nv.Id, Ngay, NguonChamCong.ImportExcel, (6, 0, 0));
        await TinhLaiAsync(host, nv.Id, Ngay, Ngay);
        Assert.Equal(TrangThaiNgayCong.ThieuCham, Assert.Single(await NgayCongAsync(host, nv.Id)).TrangThai);

        await LogAsync(host, nv.Id, Ngay, NguonChamCong.NhapTay, (14, 0, 0));
        await TinhLaiAsync(host, nv.Id, Ngay, Ngay);

        var nc = Assert.Single(await NgayCongAsync(host, nv.Id));
        Assert.Equal((TrangThaiNgayCong.DuCong, true), (nc.TrangThai, nc.LaNhapTay));
    }

    [Fact]
    public async Task TC_NC_03_lich_nhap_ngay_chua_toi_ca_nghi_khong_sinh_ngay_cong()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, Ngay, caS, TrangThaiLich.Nhap);
        await LichAsync(host, nv.Id, Ngay.AddDays(1), CaOff);
        await LichAsync(host, nv.Id, new DateOnly(2026, 12, 20), caS);

        var kq = await TinhLaiAsync(host, nv.Id, Ngay, new DateOnly(2026, 12, 31));

        Assert.Equal(0, kq.SoNgayCong);
        Assert.Empty(await NgayCongAsync(host, nv.Id));
    }

    [Fact]
    public async Task TC_NC_04_ky_da_chot_bo_qua_khong_ghi()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, new DateOnly(2026, 11, 30), caS);
        await LichAsync(host, nv.Id, new DateOnly(2026, 12, 1), caS);
        await ChotKyAsync(host, 2026, 11);

        var kq = await TinhLaiAsync(host, nv.Id, new DateOnly(2026, 11, 30), new DateOnly(2026, 12, 1));

        Assert.Equal(new KetQuaTinhLaiDto(1, 1), kq);
        Assert.Equal(new DateOnly(2026, 12, 1), Assert.Single(await NgayCongAsync(host, nv.Id)).Ngay);
    }

    [Fact]
    public async Task TC_NC_05_ca_nghi_ngay_le_ghi_nghi_le_va_hook_khi_them_ngay_le()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, Ngay, CaOff);
        await LichAsync(host, nv.Id, Ngay.AddDays(1), caS);
        await LogAsync(host, nv.Id, Ngay.AddDays(1), NguonChamCong.ImportExcel, (6, 0, 0), (14, 0, 0));
        await TinhLaiAsync(host, nv.Id, Ngay, Ngay.AddDays(1));
        Assert.Equal(0m, Assert.Single(await NgayCongAsync(host, nv.Id)).SoCongNghi);

        // Thêm ngày lễ qua service M4 ⇒ hook tính lại mọi NV của ngày đó.
        await GoiAsync<INgayLeService, KetQuaNgayLeDto>(host, s => s.TaoAsync(Ngay, "Lễ thử", LoaiNgayLe.TheoLuat));
        await GoiAsync<INgayLeService, KetQuaNgayLeDto>(host, s => s.TaoAsync(Ngay.AddDays(1), "Lễ thử 2", LoaiNgayLe.TheoLuat));

        var ds = await NgayCongAsync(host, nv.Id);
        Assert.Equal((TrangThaiNgayCong.NghiLe, 1m), (ds[0].TrangThai, ds[0].SoCongNghi));
        Assert.Equal((TrangThaiNgayCong.DuCong, 0m, 1m), (ds[1].TrangThai, ds[1].SoCong, ds[1].SoCongNghi));
        Assert.Equal(MaCanhBaoNgayCong.LamLeChuaPhieu, ds[1].MaCanhBao);
    }

    [Fact]
    public async Task TC_NC_06_don_nghi_ca_ngay_va_nua_ngay()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, Ngay, caS);
        await LichAsync(host, nv.Id, Ngay.AddDays(1), caS);
        await DonNghiDaDuyetAsync(host, nv.Id, Ngay, BuoiNghi.CaNgay, LoaiNghi.PhepNam);
        await DonNghiDaDuyetAsync(host, nv.Id, Ngay.AddDays(1), BuoiNghi.Sang, LoaiNghi.PhepNam);
        await LogAsync(host, nv.Id, Ngay.AddDays(1), NguonChamCong.ImportExcel, (10, 0, 0), (14, 0, 0));

        await TinhLaiAsync(host, nv.Id, Ngay, Ngay.AddDays(1));

        var ds = await NgayCongAsync(host, nv.Id);
        Assert.Equal((TrangThaiNgayCong.NghiPhep, 0m, 1m), (ds[0].TrangThai, ds[0].SoCong, ds[0].SoCongNghi));
        Assert.Equal((TrangThaiNgayCong.DuCong, 0.5m, 0.5m), (ds[1].TrangThai, ds[1].SoCong, ds[1].SoCongNghi));
    }

    [Fact]
    public async Task TC_NC_07_hr_xoa_o_lich_da_qua_thi_xoa_ngay_cong()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, Ngay, caS);
        await TinhLaiAsync(host, nv.Id, Ngay, Ngay);
        Assert.Single(await NgayCongAsync(host, nv.Id));

        host.CurrentUser.DangNhap(null, (DanhSachQuyen.LichXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.LichQuanLy, PhamViDuLieu.ToanKhachSan));
        var kq = await GoiAsync<ILichLamViecService, IReadOnlyList<KetQuaOLichDto>>(host,
            s => s.PhanCaAsync([new OLichLenh(nv.Id, Ngay, null)], "Sai lịch"));

        Assert.True(Assert.Single(kq).ThanhCong);
        Assert.Empty(await NgayCongAsync(host, nv.Id));
    }

    [Fact]
    public async Task TC_NC_08_job_buoc_2_tinh_lai_bay_ngay_truoc_hom_qua()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        var homQua = new DateOnly(2026, 12, 16);
        await LichAsync(host, nv.Id, homQua, caS);
        await LichAsync(host, nv.Id, homQua.AddDays(-7), caS);
        await LichAsync(host, nv.Id, homQua.AddDays(-8), caS);

        var kq = await CaChamCongHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), CancellationToken.None);

        Assert.Equal(2, kq.SoNgayCong);
        Assert.Equal([homQua.AddDays(-7), homQua], (await NgayCongAsync(host, nv.Id)).Select(n => n.Ngay));
    }

    [Fact]
    public async Task TC_NC_09_gio_thuc_te_uu_tien_ngay_cong_roi_log_roi_null()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, Ngay, caS);
        await LogAsync(host, nv.Id, Ngay, NguonChamCong.ImportExcel, (5, 50, 0), (16, 5, 0));
        await TinhLaiAsync(host, nv.Id, Ngay, Ngay);
        await LogAsync(host, nv.Id, Ngay.AddDays(1), NguonChamCong.ImportExcel, (9, 0, 0), (13, 30, 0));
        await LogAsync(host, nv.Id, Ngay.AddDays(4), NguonChamCong.ImportExcel, (9, 0, 0));

        var q1 = await GoiAsync<IGioThucTeNguon, GioThucTe?>(host, s => s.LayGioThucTeAsync(nv.Id, Ngay));
        var q2 = await GoiAsync<IGioThucTeNguon, GioThucTe?>(host, s => s.LayGioThucTeAsync(nv.Id, Ngay.AddDays(1)));
        var q3 = await GoiAsync<IGioThucTeNguon, GioThucTe?>(host, s => s.LayGioThucTeAsync(nv.Id, Ngay.AddDays(4)));

        Assert.Equal(new GioThucTe(Ngay.ToDateTime(new TimeOnly(5, 50)), Ngay.ToDateTime(new TimeOnly(16, 5))), q1);
        Assert.Equal(new GioThucTe(Ngay.AddDays(1).ToDateTime(new TimeOnly(9, 0)), Ngay.AddDays(1).ToDateTime(new TimeOnly(13, 30))), q2);
        Assert.Null(q3);
    }

    [Fact]
    public void Doi_chieu_gio_ot_canh_bao_va_goi_y()
    {
        var q = new GioThucTe(Ngay.ToDateTime(new TimeOnly(5, 50)), Ngay.ToDateTime(new TimeOnly(16, 5)));
        DateTime G(int h, int m = 0) => Ngay.ToDateTime(new TimeOnly(h, m));

        Assert.Equal((G(14), G(16, 5)), DoiChieuGioOT.GoiY(G(14), G(17), q));
        Assert.Null(DoiChieuGioOT.CanhBao(G(14), G(16, 10), q));
        Assert.Equal("W8020", DoiChieuGioOT.CanhBao(G(14), G(16, 11), q));
        Assert.Equal("W8021", DoiChieuGioOT.CanhBao(G(14), G(16), null));
    }
}
