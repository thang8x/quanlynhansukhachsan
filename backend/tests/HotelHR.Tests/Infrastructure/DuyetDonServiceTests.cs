using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.DonNghiMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4C.3 / B4C.4 / B4C.5 – duyệt cấp 1 / 2, không tự duyệt, duyệt nhiều, từ chối, hủy, rút ngắn, BHXH, hàng chờ, lịch.</summary>
public class DuyetDonServiceTests
{
    private static readonly DateOnly T2 = new(2027, 3, 8);

    private static async Task<(SqliteTestHost Host, Vai Nv, Vai Tbp, Vai Gm, Vai Hr)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.DatHomNay(new DateOnly(2027, 3, 1));
        var nv = await TaoVaiAsync(host, "Trần Bình", "HCNS", "HCNS-CV", 2027, QuyenNv);
        var tbp = await TaoVaiAsync(host, "Lê Cường", "HCNS", "HCNS-CV", 2027, QuyenTbp);
        var gm = await TaoVaiAsync(host, "Võ Giang", "HCNS", "HCNS-CV", 2027, QuyenGm);
        var hr = await TaoVaiAsync(host, "Phạm Dung", "HCNS", "HCNS-CV", 2027, QuyenHr);
        host.La(nv);
        return (host, nv, tbp, gm, hr);
    }

    private static Task<KetQuaDonNghiDto> DuyetAsync(SqliteTestHost host, DonNghiPhepDto don) =>
        host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s => s.DuyetAsync(don.Id, Rv(don), null));

    private static async Task<string> LoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    [Fact]
    public async Task TC_DN_05_duyet_cap_1_tru_quy_va_khong_tu_duyet()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var don = (await host.GuiAsync(PhepNam, T2, T2.AddDays(4))).Don;

        host.La(nv);
        Assert.Equal(MaLoiNghiPhep.KhongTuDuyetDon, await LoiAsync(() => DuyetAsync(host, don)));
        host.La(tbp);
        var kq = await DuyetAsync(host, don);

        Assert.Equal(TrangThaiDon.DaDuyet, kq.Don.TrangThai);
        Assert.Equal(7m, await host.KhaDungAsync(nv.NhanVienId, 2027));
        Assert.Equal(-5m, await host.DocAsync(db => db.SoDuNghi
            .Where(x => x.DonTuId == don.Id && x.LoaiButToan == LoaiButToanNghi.Tru).SumAsync(x => x.SoLuong)));
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, await LoiAsync(() => DuyetAsync(host, kq.Don)));
    }

    [Fact]
    public async Task TC_DN_06_cap_2_nguoi_duyet_cap_1_khong_duyet_tiep()
    {
        var (host, _, _, gm, hr) = await TaoAsync();
        await using var _h = host;
        var don = (await host.GuiAsync(KhongLuong, T2, T2.AddDays(7))).Don; // 6 ngày làm việc > ngưỡng 5
        Assert.True(don.CanDuyetCap2);

        host.La(hr);
        var cap1 = await DuyetAsync(host, don);
        Assert.Equal(TrangThaiDon.ChoGMDuyet, cap1.Don.TrangThai);
        Assert.Equal(MaLoiNghiPhep.KhongTuDuyetDon, await LoiAsync(() => DuyetAsync(host, cap1.Don)));

        host.La(gm);
        Assert.Equal(TrangThaiDon.DaDuyet, (await DuyetAsync(host, cap1.Don)).Don.TrangThai);
    }

    [Fact]
    public async Task Don_cua_TBP_chi_HR_duyet()
    {
        var (host, _, tbp, _, hr) = await TaoAsync();
        await using var _h = host;
        var tbp2 = await TaoVaiAsync(host, "Đỗ Hà", "HCNS", "HCNS-CV", 2027, QuyenTbp);
        await host.DocAsync(async db =>
        {
            var bp = await db.BoPhan.SingleAsync(b => b.Ma == "HCNS");
            bp.TruongBoPhanId = tbp.NhanVienId;
            return await db.SaveChangesAsync();
        });
        host.La(tbp);
        var don = (await host.GuiAsync(PhepNam, T2, T2)).Don;

        host.La(tbp2);
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, await LoiAsync(() => DuyetAsync(host, don)));
        host.La(hr);
        Assert.Equal(TrangThaiDon.DaDuyet, (await DuyetAsync(host, don)).Don.TrangThai);
    }

    [Fact]
    public async Task Tu_choi_can_ly_do_va_hoan_tam_giu()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var don = (await host.GuiAsync(PhepNam, T2, T2.AddDays(1))).Don;
        host.La(tbp);

        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, await LoiAsync(() =>
            host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s => s.TuChoiAsync(don.Id, Rv(don), " "))));
        var kq = await host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s => s.TuChoiAsync(don.Id, Rv(don), "Thiếu người"));

        Assert.Equal(TrangThaiDon.TuChoi, kq.Don.TrangThai);
        Assert.Equal(12m, await host.KhaDungAsync(nv.NhanVienId, 2027));
    }

    [Fact]
    public async Task TC_DN_08_huy_va_rut_ngan_sau_duyet_hoan_lai()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var don = (await host.GuiAsync(PhepNam, T2, T2.AddDays(4))).Don;
        host.La(tbp);
        var duyet = (await DuyetAsync(host, don)).Don;

        var rut = await host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s =>
            s.RutNganAsync(don.Id, Rv(duyet), T2.AddDays(2), BuoiNghi.CaNgay, "Về sớm"));
        Assert.Equal((3m, T2.AddDays(2)), (rut.Don.SoNgay, rut.Don.DenNgay));
        Assert.Equal(9m, await host.KhaDungAsync(nv.NhanVienId, 2027));

        host.DatHomNay(T2.AddDays(1)); // đã bắt đầu nghỉ
        host.La(nv);
        Assert.Equal(MaLoiNghiPhep.KhongTuHuyDonDaNghi, await LoiAsync(() =>
            host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s => s.HuyAsync(don.Id, Rv(rut.Don), null))));
        host.La(tbp);
        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, await LoiAsync(() =>
            host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s => s.HuyAsync(don.Id, Rv(rut.Don), null))));
        var huy = await host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s => s.HuyAsync(don.Id, Rv(rut.Don), "Đi làm lại"));

        Assert.Equal(TrangThaiDon.DaHuy, huy.Don.TrangThai);
        Assert.Equal(12m, await host.KhaDungAsync(nv.NhanVienId, 2027));
    }

    [Fact]
    public async Task Duyet_nhieu_tra_ket_qua_tung_don()
    {
        var (host, _, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var a = (await host.GuiAsync(PhepNam, T2, T2)).Don;
        var b = (await host.GuiAsync(PhepNam, T2.AddDays(1), T2.AddDays(1))).Don;
        host.La(tbp);

        var kq = await host.GoiAsync<IDuyetDonService, IReadOnlyList<KetQuaDuyetDonDto>>(s =>
            s.DuyetNhieuAsync([new DonCanDuyet(a.Id, Rv(a)), new DonCanDuyet(b.Id, "!!")], "OK"));

        Assert.Equal([(a.Id, true, (string?)null), (b.Id, false, "DU_LIEU_DA_THAY_DOI")],
            kq.Select(x => (x.Id, x.ThanhCong, x.Loi?.Ma)));
        Assert.Equal(TrangThaiDon.ChoDuyet, (await host.ChiTietAsync(b.Id))!.TrangThai);
    }

    [Fact]
    public async Task TC_DN_12_om_dau_du_nguong_sinh_bien_dong_BHXH_huy_thi_huy_bien_dong()
    {
        var (host, nv, _, _, hr) = await TaoAsync();
        await using var _h = host;
        var don = (await host.GuiAsync(OmDau, new(2027, 3, 1), new(2027, 3, 19))).Don; // 15 ngày làm việc
        host.La(hr);

        var duyet = await DuyetAsync(host, don);
        Assert.Contains(MaLoiNghiPhep.CanhBaoBienDongBh, duyet.CanhBao);
        var bd = await host.DocAsync(db => db.BienDongBaoHiem.Where(x => x.NhanVienId == nv.NhanVienId)
            .OrderBy(x => x.TuThang).Select(x => new { x.PhuongAn, x.TuThang, x.TrangThai }).ToListAsync());
        Assert.Equal([(PhuongAnBaoHiem.TamDungOmDau, new DateOnly(2027, 3, 1)), (PhuongAnBaoHiem.TangLai, new DateOnly(2027, 4, 1))],
            bd.Select(x => (x.PhuongAn, x.TuThang)));

        await host.GoiAsync<IDuyetDonService, KetQuaDonNghiDto>(s => s.HuyAsync(don.Id, Rv(duyet.Don), "Nhập nhầm"));
        Assert.All(await host.DocAsync(db => db.BienDongBaoHiem.Where(x => x.NhanVienId == nv.NhanVienId)
            .Select(x => x.TrangThai).ToListAsync()), t => Assert.Equal(TrangThaiBienDongBH.DaHuy, t));
    }

    [Fact]
    public async Task Hang_cho_va_lich_nghi_theo_pham_vi()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var don = (await host.GuiAsync(PhepNam, T2, T2.AddDays(1))).Don;

        host.La(tbp);
        var cho = await host.GoiAsync<IDonNghiTruyVanService, IReadOnlyList<IDonTuChung>>(s => s.ChoDuyetAsync(null, null));
        Assert.Equal([don.Id], cho.Select(x => x.Id));
        var lich = await host.GoiAsync<ILichNghiPhepService, LichNghiPhepDto>(s => s.LayAsync(
            new BoLocLichNghi(new(2027, 3, 1), new(2027, 3, 31), null, null, null, null, false)));
        var hang = lich.Hang.Single(h => h.NhanVienId == nv.NhanVienId);
        Assert.Equal((don.Id, false), (hang.Don.Single().Id, hang.Don.Single().DoiThoiGian));
        Assert.Contains(hang.NgayKhongLamViec, x => x.Ngay == new DateOnly(2027, 3, 6) && x.Loai == LoaiNgayLich.NghiTuan);
        Assert.Equal(1, lich.TongNghiTheoNgay.Single(x => x.Ngay == T2).SoNguoi);

        host.La(nv);
        var cuaToi = await host.GoiAsync<ILichNghiPhepService, LichNghiPhepDto>(s => s.LayAsync(
            new BoLocLichNghi(new(2027, 3, 1), new(2027, 3, 31), null, null, null, null, true)));
        Assert.True(cuaToi.Hang.Single().Don.Single().DoiThoiGian);
        Assert.Equal(MaLoiNghiPhep.DuLieuKhongHopLe, await LoiAsync(() => host.GoiAsync<ILichNghiPhepService, LichNghiPhepDto>(
            s => s.LayAsync(new BoLocLichNghi(new(2027, 1, 1), new(2027, 6, 1), null, null, null, null, true)))));
    }
}
