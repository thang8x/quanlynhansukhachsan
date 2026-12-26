using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using static HotelHR.Tests.Common.DonNghiMau;
using static HotelHR.Tests.Common.PhieuOTMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4D.3 / B4D.4 – duyệt cấp 1 / 2, từ chối, hủy theo trạng thái, xác nhận giờ (TC-OT-17, 18, 20), hàng chờ, báo cáo.</summary>
public class DuyetPhieuOTServiceTests
{
    private static readonly DateOnly HomNay = new(2027, 3, 8);
    private static readonly DateOnly T3 = HomNay.AddDays(1);

    private static async Task<(SqliteTestHost Host, Vai Nv, Vai Tbp, Vai Gm, Vai Hr)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.DatHomNay(HomNay);
        var nv = await TaoVaiAsync(host, "Trần Bình", "HCNS", "HCNS-CV", 2027, QuyenNv);
        var tbp = await TaoVaiAsync(host, "Lê Cường", "HCNS", "HCNS-CV", 2027, QuyenTbp);
        var gm = await TaoVaiAsync(host, "Võ Giang", "HCNS", "HCNS-CV", 2027, QuyenGm);
        var hr = await TaoVaiAsync(host, "Phạm Dung", "HCNS", "HCNS-CV", 2027, QuyenHr);
        host.La(nv);
        return (host, nv, tbp, gm, hr);
    }

    private static async Task<string> LoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    [Fact]
    public async Task NV_tu_dang_ky_TBP_duyet_va_khong_tu_duyet()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(21));
        Assert.Equal(MaLoiNghiPhep.KhongTuDuyetDon, await LoiAsync(() => host.DuyetAsync(p)));

        host.La(tbp);
        var cho = await host.GoiAsync<IDonNghiTruyVanService, IReadOnlyList<IDonTuChung>>(s => s.ChoDuyetAsync([LoaiDon.DangKyOT], null));
        Assert.Equal(p.Id, Assert.Single(cho).Id);
        var duyet = await host.DuyetAsync(p);
        Assert.Equal(TrangThaiDon.DaDuyet, duyet.TrangThai);
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, await LoiAsync(() => host.DuyetAsync(duyet)));

        host.La(nv);
        var cuaToi = await host.GoiAsync<IDonNghiTruyVanService, IReadOnlyList<IDonTuChung>>(s => s.CuaToiAsync(null, null, 2027));
        Assert.IsType<PhieuOTDto>(Assert.Single(cuaToi));
    }

    [Fact]
    public async Task Phieu_canh_bao_tran_qua_cap_2_GM()
    {
        var (host, nv, tbp, gm, _) = await TaoAsync();
        await using var _h = host;
        await ThemGioDaDuyetAsync(host, nv.NhanVienId, new DateOnly(2027, 3, 1), 30);
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(21));
        Assert.True(p.CanDuyetCap2);

        host.La(tbp);
        var cap1 = await host.DuyetAsync(p);
        Assert.Equal(TrangThaiDon.ChoGMDuyet, cap1.TrangThai);
        Assert.Equal(MaLoiNghiPhep.KhongTuDuyetDon, await LoiAsync(() => host.DuyetAsync(cap1)));
        host.La(gm);
        Assert.Equal(TrangThaiDon.DaDuyet, (await host.DuyetAsync(cap1)).TrangThai);
    }

    [Fact]
    public async Task Tu_choi_bat_buoc_ly_do()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(21));
        host.La(tbp);
        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, await LoiAsync(() =>
            host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.TuChoiAsync(p.Id, Rv(p), " "))));
        var kq = await host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.TuChoiAsync(p.Id, Rv(p), "Không cần"));
        Assert.Equal(TrangThaiDon.TuChoi, kq.Phieu.TrangThai);
    }

    [Fact]
    public async Task Huy_theo_trang_thai_va_xac_nhan_gio()
    {
        var (host, nv, tbp, _, hr) = await TaoAsync();
        await using var _h = host;
        var p1 = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        host.La(tbp);
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, await LoiAsync(() => host.HuyAsync(p1)));
        host.La(nv);
        Assert.Equal(TrangThaiDon.DaHuy, (await host.HuyAsync(p1)).TrangThai);

        var p2 = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        host.La(tbp);
        var duyet = await host.DuyetAsync(p2);
        Assert.False(duyet.ThaoTac.XacNhanGio); // chưa tới ngày OT
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, await LoiAsync(() => host.XacNhanAsync(duyet, G(18), G(20))));

        host.DatHomNay(T3);
        var xn = await host.XacNhanAsync(duyet, G(18), G(19, 30));
        Assert.Equal((true, 1.5m), (xn.DaXacNhanGio, xn.GioCongNhan));
        Assert.Equal(MaLoiNghiPhep.KhongDuQuyen, await LoiAsync(() => host.HuyAsync(xn, "Sai")));
        host.La(hr);
        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, await LoiAsync(() => host.HuyAsync(xn)));
        Assert.Equal(TrangThaiDon.DaHuy, (await host.HuyAsync(xn, "Nhập nhầm")).TrangThai);
    }

    [Fact]
    public async Task TC_OT_17_18_xac_nhan_qua_dem_phan_doan_lai()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var t6 = new DateOnly(2027, 3, 12); // T6 22:00 → T7 06:00 (T7 nghỉ tuần của BO, trần 12h)
        var p = await host.TaoMotAsync(nv.NhanVienId, t6, G(22), G(6));
        Assert.Equal(8m, p.SoGio);
        host.La(tbp);
        var duyet = await host.DuyetAsync(p);
        host.DatHomNay(t6.AddDays(1));

        Assert.Equal(MaLoiNghiPhep.GioXacNhanVuotPhieu, await LoiAsync(() => host.XacNhanAsync(duyet, G(21), G(5))));
        Assert.Equal(MaLoiNghiPhep.GioXacNhanVuotPhieu, await LoiAsync(() => host.XacNhanAsync(duyet, G(23), G(7))));
        var xn = await host.XacNhanAsync(duyet, G(22, 30), G(5));

        Assert.Equal(6.5m, xn.GioCongNhan);
        var doan = await host.PhanDoanAsync(xn.Id);
        Assert.Equal([1.5m, 5m], doan.Select(d => d.SoGio));
        Assert.All(doan, d => Assert.True(d.LaDem));
        Assert.Equal(TrangThaiDon.DaDuyet, xn.TrangThai);
    }

    [Fact]
    public async Task TC_OT_20_doi_he_so_sau_xac_nhan_doan_cu_giu_snapshot()
    {
        var (host, nv, tbp, _, hr) = await TaoAsync();
        await using var _h = host;
        await NghiPhepMau.ThemNgayLeAsync(host, T3);
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(8), G(10));
        host.La(tbp);
        var duyet = await host.DuyetAsync(p);
        host.DatHomNay(T3);
        await host.XacNhanAsync(duyet, G(8), G(10));

        await DatThamSoAsync(host, MaThamSo.OtHeSoLe, "4", T3);
        Assert.Equal(3m, Assert.Single(await host.PhanDoanAsync(p.Id)).HeSo);
        host.La(nv);
        var moi = await host.TaoMotAsync(nv.NhanVienId, T3, G(13), G(15));
        Assert.Equal(4m, Assert.Single(await host.PhanDoanAsync(moi.Id)).HeSo);

        host.La(hr);
        Assert.Equal(MaLoiNghiPhep.NgayLeDaDuocDung, await LoiAsync(async () =>
        {
            var le = await host.GoiAsync<INgayLeService, IReadOnlyList<NgayLeDto>>(s => s.DanhSachAsync(2027));
            await host.GoiAsync<INgayLeService, int>(s => s.XoaAsync(le[0].Id, le[0].RowVersion));
        }));
    }

    [Fact]
    public async Task Duyet_nhieu_gom_don_nghi_va_phieu_OT()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var don = (await host.GuiAsync(PhepNam, T3.AddDays(7), T3.AddDays(7))).Don;
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        host.La(tbp);
        var kq = await host.GoiAsync<IDuyetDonService, IReadOnlyList<KetQuaDuyetDonDto>>(s =>
            s.DuyetNhieuAsync([new DonCanDuyet(don.Id, DonNghiMau.Rv(don)), new DonCanDuyet(p.Id, Rv(p))], null));
        Assert.All(kq, x => Assert.True(x.ThanhCong));
        Assert.Equal(TrangThaiDon.DaDuyet, (await host.ChiTietPhieuAsync(p.Id))!.TrangThai);
    }

    [Fact]
    public async Task Tong_hop_gio_OT_chi_tinh_phieu_da_duyet()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(19), G(23));
        await host.TaoMotAsync(nv.NhanVienId, T3.AddDays(1), G(18), G(20));
        host.La(tbp);
        await host.DuyetAsync(p);

        var ds = await host.GoiAsync<IPhieuOTTruyVanService, IReadOnlyList<DongTongHopGioOTDto>>(s => s.TongHopAsync(2027, 3, null));
        var dong = Assert.Single(ds);
        Assert.Equal((4m, 4m, 1m, 6.6m, 1), (dong.TongGio, dong.GioNgayThuong, dong.GioDem, dong.GioQuyDoi, dong.SoPhieu));
        Assert.Equal(0.1m, dong.TyLeTran);
    }

    [Fact]
    public async Task M5_xac_nhan_gio_lech_gio_quet_can_ghi_chu_E8022_va_tra_W8020()
    {
        var (host, nv, tbp, _, _) = await TaoAsync();
        await using var _h = host;
        var p = await host.TaoMotAsync(nv.NhanVienId, T3, G(18), G(20));
        host.La(tbp);
        var duyet = await host.DuyetAsync(p);
        host.DatHomNay(T3.AddDays(1));
        await ChamCongMau.LogAsync(host, nv.NhanVienId, T3, NguonChamCong.ImportExcel, (18, 0, 0), (19, 0, 0));

        Assert.Equal(HotelHR.Application.Services.ChamCong.MaLoiChamCong.ThieuGhiChuLechGio,
            await LoiAsync(() => host.XacNhanAsync(duyet, G(18), G(20))));
        var kq = await host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(
            s => s.XacNhanGioAsync(duyet.Id, Rv(duyet), G(18), G(20), "Quên quét thẻ ra"));
        Assert.Contains(DoiChieuGioOT.LechGioQuet, kq.CanhBao);
        Assert.True(kq.Phieu.DaXacNhanGio);
    }
}
