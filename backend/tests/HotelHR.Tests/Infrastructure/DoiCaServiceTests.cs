using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.DonNghiMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5B.5 – đơn đổi / nhường ca: A gửi → B đồng ý → TBP duyệt (module-5/02 §5, 07 TC-DC-01…08).</summary>
public class DoiCaServiceTests
{
    private static readonly DateOnly Ngay = new(2027, 1, 6);
    private const int Off = 2;

    private sealed record KichBan(Vai A, Vai B, Vai Tbp, int S, int C, int D);

    private static async Task<T> DbAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static async Task<Vai> NvAsync(SqliteTestHost host, string ten, (string, PhamViDuLieu)[] quyen)
    {
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", ten);
        await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.KhongXacDinhThoiHan, new DateOnly(2024, 1, 1), null, TrangThaiHopDong.HieuLuc);
        return new Vai(await TaoNguoiDungAsync(host, ten, nv.Id), nv.Id, quyen);
    }

    private static async Task<KichBan> DungAsync(SqliteTestHost host)
    {
        var a = await NvAsync(host, "NV A", QuyenNv);
        var b = await NvAsync(host, "NV B", QuyenNv);
        var tbp = await NvAsync(host, "TBP lễ tân", QuyenTbp);
        var (s, c, d) = await DbAsync(host, async db =>
        {
            Ca Moi(string ma, int h1, int h2) => new()
            {
                Ma = ma, Ten = ma, SoCongQuyDoi = 1, DoanGio = [new CaDoanGio { ThuTu = 1, GioBatDau = new(h1, 0), GioKetThuc = new(h2, 0) }],
            };
            var ca = new[] { Moi("S", 6, 14), Moi("C", 14, 22), Moi("D", 22, 6) };
            db.Ca.AddRange(ca);
            await db.SaveChangesAsync();
            return (ca[0].Id, ca[1].Id, ca[2].Id);
        });
        return new KichBan(a, b, tbp, s, c, d);
    }

    private static Task<int> LichAsync(SqliteTestHost host, int nv, DateOnly ngay, int ca) => DbAsync(host, async db =>
    {
        var l = new LichLamViec { NhanVienId = nv, Ngay = ngay, CaId = ca, TrangThai = TrangThaiLich.DaCongBo };
        db.LichLamViec.Add(l);
        await db.SaveChangesAsync();
        return l.Id;
    });

    private static Task<DonDoiCaDto> GuiAsync(SqliteTestHost host, Vai ai, int lich, int nhan, int? doi) =>
        DoAsync(host, ai, s => s.GuiAsync(new GuiDoiCaLenh(lich, nhan, doi, "Việc gia đình")));

    private static Task<DonDoiCaDto> DoAsync(SqliteTestHost host, Vai ai, Func<IDoiCaService, Task<DonDoiCaDto>> f)
    {
        host.La(ai);
        return host.GoiAsync(f);
    }

    private static string Rv(DonDoiCaDto d) => DongThoi.MaHoa(d.RowVersionGoc);

    private static async Task<string> LoiAsync(Func<Task> f) => (await Assert.ThrowsAsync<LoiNghiepVuException>(f)).Ma;

    [Fact]
    public async Task TC_DC_01_02_doi_ca_cung_ngay_qua_3_buoc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var la = await LichAsync(host, k.A.NhanVienId, Ngay, k.S);
        var lb = await LichAsync(host, k.B.NhanVienId, Ngay, k.C);

        var don = await GuiAsync(host, k.A, la, k.B.NhanVienId, lb);
        Assert.True(don.ChoNguoiNhan);
        host.La(k.Tbp);
        Assert.Empty(await host.GoiAsync<IDoiCaTruyVanService, IReadOnlyList<DonDoiCaDto>>(s => s.ChoDuyetAsync(null)));
        host.La(k.B);
        Assert.Single(await host.GoiAsync<IDoiCaTruyVanService, IReadOnlyList<DonDoiCaDto>>(s => s.ChoToiDongYAsync()));

        don = await DoAsync(host, k.B, s => s.DongYAsync(don.Id, Rv(don)));
        Assert.False(don.ChoNguoiNhan);
        host.La(k.Tbp);
        var cho = await host.GoiAsync<IDonNghiTruyVanService, IReadOnlyList<IDonTuChung>>(s => s.ChoDuyetAsync([LoaiDon.DoiCa], null));
        Assert.True(Assert.Single(cho).ThaoTac.Duyet);

        don = await DoAsync(host, k.Tbp, s => s.DuyetAsync(don.Id, Rv(don), null));
        Assert.Equal(TrangThaiDon.DaDuyet, don.TrangThai);
        var lich = await DbAsync(host, db => db.LichLamViec.Where(l => l.Ngay == Ngay).ToDictionaryAsync(l => l.NhanVienId));
        Assert.Equal((k.C, k.S), (lich[k.A.NhanVienId].CaId, lich[k.B.NhanVienId].CaId));
        Assert.All(lich.Values, l => Assert.Equal((NguonLich.DoiCa, true), (l.Nguon, l.DaThayDoiSauCongBo)));
        var lichSu = await DbAsync(host, db => db.LichSuDuyet.Where(x => x.DonTuId == don.Id).OrderBy(x => x.Id).Select(x => x.HanhDong).ToListAsync());
        Assert.Equal([HanhDongDuyet.Gui, HanhDongDuyet.DongY, HanhDongDuyet.Duyet], lichSu);
    }

    [Fact]
    public async Task Doi_ca_khac_ngay_hoan_doi_ca_hai_ngay()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var la = await LichAsync(host, k.A.NhanVienId, Ngay, k.S);
        await LichAsync(host, k.B.NhanVienId, Ngay, Off);
        await LichAsync(host, k.A.NhanVienId, Ngay.AddDays(2), Off);
        var lb = await LichAsync(host, k.B.NhanVienId, Ngay.AddDays(2), k.C);

        var don = await GuiAsync(host, k.A, la, k.B.NhanVienId, lb);
        don = await DoAsync(host, k.B, s => s.DongYAsync(don.Id, Rv(don)));
        await DoAsync(host, k.Tbp, s => s.DuyetAsync(don.Id, Rv(don), "OK"));

        var lich = await DbAsync(host, db => db.LichLamViec.ToDictionaryAsync(l => (l.NhanVienId, l.Ngay), l => l.CaId));
        Assert.Equal(Off, lich[(k.A.NhanVienId, Ngay)]);
        Assert.Equal(k.S, lich[(k.B.NhanVienId, Ngay)]);
        Assert.Equal(k.C, lich[(k.A.NhanVienId, Ngay.AddDays(2))]);
        Assert.Equal(Off, lich[(k.B.NhanVienId, Ngay.AddDays(2))]);
    }

    [Fact]
    public async Task TC_DC_03_nhuong_ca_nguoi_nhan_da_co_ca_lam_va_nhuong_hop_le()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var la = await LichAsync(host, k.A.NhanVienId, Ngay, k.S);
        var lb = await LichAsync(host, k.B.NhanVienId, Ngay, k.C);
        Assert.Equal(MaLoiCaLich.NguoiNhanKhongHopLe, await LoiAsync(() => GuiAsync(host, k.A, la, k.B.NhanVienId, null)));

        await DbAsync(host, async db => { (await db.LichLamViec.FindAsync(lb))!.CaId = Off; return await db.SaveChangesAsync(); });
        var don = await GuiAsync(host, k.A, la, k.B.NhanVienId, null);
        Assert.True(don.LaNhuongCa);
        don = await DoAsync(host, k.B, s => s.DongYAsync(don.Id, Rv(don)));
        await DoAsync(host, k.Tbp, s => s.DuyetAsync(don.Id, Rv(don), null));
        var lich = await DbAsync(host, db => db.LichLamViec.Where(l => l.Ngay == Ngay).ToDictionaryAsync(l => l.NhanVienId, l => l.CaId));
        Assert.Equal((Off, k.S), (lich[k.A.NhanVienId], lich[k.B.NhanVienId]));
    }

    [Fact]
    public async Task TC_DC_04_doi_ca_vi_pham_nghi_giua_ca_bi_chan_khi_gui()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var la = await LichAsync(host, k.A.NhanVienId, Ngay, k.S);
        await LichAsync(host, k.B.NhanVienId, Ngay.AddDays(-1), k.D); // B làm đêm hôm trước
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => GuiAsync(host, k.A, la, k.B.NhanVienId, null));
        Assert.Equal(MaLoiCaLich.DoiCaViPhamRangBuoc, loi.Ma);
        Assert.Contains("E8031", loi.ChiTiet!);
    }

    [Fact]
    public async Task TC_DC_06_07_chua_dong_y_tu_duyet_trung_don_va_huy()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var la = await LichAsync(host, k.A.NhanVienId, Ngay, k.S);
        var lb = await LichAsync(host, k.B.NhanVienId, Ngay, k.C);
        var don = await GuiAsync(host, k.A, la, k.B.NhanVienId, lb);

        Assert.Equal(MaLoiCaLich.ChuaCoNguoiNhanDongY, await LoiAsync(() => DoAsync(host, k.Tbp, s => s.DuyetAsync(don.Id, Rv(don), null))));
        Assert.Equal(MaLoiCaLich.DaCoDonDoiCaCho, await LoiAsync(() => GuiAsync(host, k.A, la, k.B.NhanVienId, lb)));
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await LoiAsync(() => DoAsync(host, k.Tbp, s => s.DongYAsync(don.Id, Rv(don)))));

        var huy = await DoAsync(host, k.A, s => s.HuyAsync(don.Id, Rv(don)));
        Assert.Equal(TrangThaiDon.DaHuy, huy.TrangThai);
        host.La(k.A);
        var cuaToi = await host.GoiAsync<IDonNghiTruyVanService, IReadOnlyList<IDonTuChung>>(s => s.CuaToiAsync([LoaiDon.DoiCa], null, null));
        Assert.Equal(LoaiDon.DoiCa, Assert.Single(cuaToi).LoaiDon);

        // TBP tự gửi đổi ca ⇒ không tự duyệt.
        var lt = await LichAsync(host, k.Tbp.NhanVienId, Ngay.AddDays(3), k.S);
        var lb2 = await LichAsync(host, k.B.NhanVienId, Ngay.AddDays(3), k.C);
        var don2 = await GuiAsync(host, k.Tbp, lt, k.B.NhanVienId, lb2);
        don2 = await DoAsync(host, k.B, s => s.DongYAsync(don2.Id, Rv(don2)));
        Assert.Equal(MaLoiNghiPhep.KhongTuDuyetDon, await LoiAsync(() => DoAsync(host, k.Tbp, s => s.DuyetAsync(don2.Id, Rv(don2), null))));
    }

    [Fact]
    public async Task Gui_tu_choi_khi_ca_chua_cong_bo_hoac_ngay_da_qua_hoac_khac_bo_phan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var qua = await LichAsync(host, k.A.NhanVienId, new DateOnly(2026, 12, 10), k.S);
        Assert.Equal(MaLoiCaLich.LichDoiCaKhongHopLe, await LoiAsync(() => GuiAsync(host, k.A, qua, k.B.NhanVienId, null)));
        var nhap = await DbAsync(host, async db =>
        {
            var l = new LichLamViec { NhanVienId = k.A.NhanVienId, Ngay = Ngay, CaId = k.S };
            db.LichLamViec.Add(l);
            await db.SaveChangesAsync();
            return l.Id;
        });
        Assert.Equal(MaLoiCaLich.LichDoiCaKhongHopLe, await LoiAsync(() => GuiAsync(host, k.A, nhap, k.B.NhanVienId, null)));
        var hk = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "NV buồng");
        var la = await LichAsync(host, k.A.NhanVienId, Ngay.AddDays(1), k.S);
        Assert.Equal(MaLoiCaLich.NguoiNhanKhongHopLe, await LoiAsync(() => GuiAsync(host, k.A, la, hk.Id, null)));
        Assert.Equal(MaLoiCaLich.NguoiNhanKhongHopLe, await LoiAsync(() => GuiAsync(host, k.A, la, k.A.NhanVienId, null)));
    }

    [Fact]
    public async Task Ung_vien_doi_ca_la_dong_nghiep_cung_bo_phan_kem_ca_da_cong_bo()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var la = await LichAsync(host, k.A.NhanVienId, Ngay, k.S);
        await LichAsync(host, k.B.NhanVienId, Ngay, k.C);
        await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "NV buồng");

        host.La(k.A);
        var ds = await host.GoiAsync<IDoiCaTruyVanService, IReadOnlyList<UngVienDoiCaDto>>(s => s.UngVienAsync(la));
        Assert.Equal(new[] { k.B.NhanVienId, k.Tbp.NhanVienId }.Order(), ds.Select(x => x.NhanVienId).Order());
        var b = ds.Single(x => x.NhanVienId == k.B.NhanVienId);
        Assert.True(b.CoCaLamNgayDo);
        Assert.Equal("C", Assert.Single(b.Lich).MaCa);

        host.La(k.B); // ô không thuộc B ⇒ rỗng
        Assert.Empty(await host.GoiAsync<IDoiCaTruyVanService, IReadOnlyList<UngVienDoiCaDto>>(s => s.UngVienAsync(la)));
    }

    [Fact]
    public async Task TC_HC_04b_nhan_vien_BO_khong_doi_ca_va_khong_la_ung_vien()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var k = await DungAsync(host);
        var la = await LichAsync(host, k.A.NhanVienId, Ngay, k.S);
        await DbAsync(host, async db =>
        {
            var b = await db.NhanVien.SingleAsync(n => n.Id == k.B.NhanVienId);
            b.NhomLaoDong = NhomLaoDong.BO;
            return await db.SaveChangesAsync();
        });
        Assert.Equal(MaLoiCaLich.DoiCaNhanVienBo, await LoiAsync(() => GuiAsync(host, k.A, la, k.B.NhanVienId, null)));
        host.La(k.A);
        var ds = await host.GoiAsync<IDoiCaTruyVanService, IReadOnlyList<UngVienDoiCaDto>>(s => s.UngVienAsync(la));
        Assert.DoesNotContain(ds, x => x.NhanVienId == k.B.NhanVienId);
    }
}
