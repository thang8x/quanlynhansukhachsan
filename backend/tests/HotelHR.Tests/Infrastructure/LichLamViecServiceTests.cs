using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5B.3–B5B.4 – sinh / phân / công bố lịch, lịch HC, lịch của tôi, nguồn lịch M4 (module-5/07 §2.2).</summary>
public class LichLamViecServiceTests
{
    private static readonly DateOnly T1 = new(2027, 1, 1);      // thứ Sáu
    private static readonly DateOnly T31 = new(2027, 1, 31);
    private static readonly DateOnly HomNay = new(2026, 12, 17); // FakeTimeProvider

    private sealed record Mau(int BoPhanId, int S, int C, int D, int Off, NhanVien[] Nv);

    private static async Task<T> GoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> f) where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static async Task<T> DbAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static async Task<string> LoiAsync(Func<Task> f) => (await Assert.ThrowsAsync<LoiNghiepVuException>(f)).Ma;

    private static void HR(SqliteTestHost host) => host.CurrentUser.DangNhap(null,
        (DanhSachQuyen.LichXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.LichQuanLy, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.CaXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.CaQuanLy, PhamViDuLieu.ToanKhachSan));

    private static void TBP(SqliteTestHost host, int nvId) => host.CurrentUser.DangNhap(nvId,
        (DanhSachQuyen.LichXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.LichQuanLy, PhamViDuLieu.BoPhan));

    /// <summary>Lễ tân: ca S / C / D, mẫu 8 ngày S S C C D D OFF OFF, 4 kíp lệch 2 ngày, mỗi kíp 1 NV có HĐ.</summary>
    private static async Task<Mau> DungAsync(SqliteTestHost host, int soKip = 4)
    {
        var nv = new NhanVien[soKip];
        for (var i = 0; i < soKip; i++)
        {
            nv[i] = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", $"NV kíp {i}");
            await HopDongMau.ThemHopDongAsync(host, nv[i], LoaiHopDong.KhongXacDinhThoiHan, new DateOnly(2024, 1, 1), null, TrangThaiHopDong.HieuLuc);
        }
        return await DbAsync(host, async db =>
        {
            Ca CaMoi(string ma, int h1, int h2) => new()
            {
                Ma = ma, Ten = ma, SoCongQuyDoi = 1, DoanGio = [new CaDoanGio { ThuTu = 1, GioBatDau = new(h1, 0), GioKetThuc = new(h2, 0) }],
            };
            var (s, c, d) = (CaMoi("S", 6, 14), CaMoi("C", 14, 22), CaMoi("D", 22, 6));
            db.Ca.AddRange(s, c, d);
            await db.SaveChangesAsync();
            const int off = 2;
            var mau = new MauXoayVong { Ma = "LT-4K", Ten = "Lễ tân", SoNgayChuKy = 8 };
            int[] chuoi = [s.Id, s.Id, c.Id, c.Id, d.Id, d.Id, off, off];
            for (var i = 0; i < 8; i++) mau.ChiTiet.Add(new MauXoayVongChiTiet { NgayThu = i + 1, CaId = chuoi[i] });
            db.MauXoayVong.Add(mau);
            await db.SaveChangesAsync();
            for (var i = 0; i < soKip; i++)
            {
                var kip = new Kip { Ma = $"K{i}", Ten = $"Kíp {i}", BoPhanId = nv[0].BoPhanId, MauXoayVongId = mau.Id, NgayBatDauChuKy = T1.AddDays(-2 * i) };
                db.Kip.Add(kip);
                await db.SaveChangesAsync();
                (await db.NhanVien.FindAsync(nv[i].Id))!.KipId = kip.Id;
            }
            await db.SaveChangesAsync();
            return new Mau(nv[0].BoPhanId, s.Id, c.Id, d.Id, off, nv);
        });
    }

    private static Task<KetQuaSinhLichDto> SinhAsync(SqliteTestHost host, Mau m, bool ghi = true, bool ghiDe = false) =>
        GoiAsync<ILichLamViecService, KetQuaSinhLichDto>(host, s => ghi
            ? s.SinhTheoMauAsync(new SinhLichLenh(m.BoPhanId, null, T1, T31, ghiDe))
            : s.XemTruocSinhAsync(new SinhLichLenh(m.BoPhanId, null, T1, T31, ghiDe)));

    private static Task<IReadOnlyList<KetQuaOLichDto>> PhanAsync(SqliteTestHost host, string? lyDo, params OLichLenh[] o) =>
        GoiAsync<ILichLamViecService, IReadOnlyList<KetQuaOLichDto>>(host, s => s.PhanCaAsync(o, lyDo));

    [Fact]
    public async Task TC_LICH_01_xem_truoc_khong_ghi_roi_sinh_du_4_kip_31_ngay()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        HR(host);
        var m = await DungAsync(host);

        var xem = await SinhAsync(host, m, ghi: false);
        Assert.Equal(124, xem.SoThem);
        Assert.Equal(0, await DbAsync(host, db => db.LichLamViec.CountAsync()));

        var kq = await SinhAsync(host, m);
        Assert.Equal((124, 0, 0), (kq.SoThem, kq.SoCapNhat, kq.SoBoQua));
        var luoi = await GoiAsync<ILichLamViecTruyVanService, LuoiLichDto>(host, s => s.LuoiAsync(m.BoPhanId, T1, T31, null, null));
        Assert.Equal(4, luoi.Hang.Count);
        Assert.Equal(124, luoi.SoNhap);
        // Mỗi ngày đủ S, C, D, OFF.
        for (var i = 0; i < 31; i++)
            Assert.Equal(new[] { m.S, m.C, m.D, m.Off }.Order(), luoi.Hang.Select(h => h.O[i].CaId!.Value).Order());
        Assert.All(luoi.Hang.SelectMany(h => h.O), o => Assert.Equal(NguonLich.MauXoayVong, o.Nguon));
    }

    [Fact]
    public async Task TC_LICH_02_03_sinh_lai_bo_qua_cong_bo_va_phan_tay_va_NV_vao_giua_thang()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        HR(host);
        var m = await DungAsync(host, soKip: 1);
        await DbAsync(host, async db => { (await db.NhanVien.FindAsync(m.Nv[0].Id))!.NgayVaoLam = T1.AddDays(14); return await db.SaveChangesAsync(); });
        Assert.Equal(17, (await SinhAsync(host, m)).SoThem); // 15/1 → 31/1

        await PhanAsync(host, null, new OLichLenh(m.Nv[0].Id, T1.AddDays(20), m.Off));
        Assert.Equal(1, (await SinhAsync(host, m)).SoBoQua - 16);       // phân tay giữ nguyên, phần còn lại trùng ca
        Assert.Equal(1, (await SinhAsync(host, m, ghiDe: true)).SoCapNhat);
    }

    [Fact]
    public async Task TC_LICH_04_lich_hanh_chinh_BO_ngay_le_OFF_va_chay_lai_khong_nhan_doi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        HR(host);
        var bo = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", "NV BO", n => n.NhomLaoDong = NhomLaoDong.BO);
        await DbAsync(host, async db => { db.NgayLe.Add(new NgayLe { Ngay = new(2027, 1, 6), Ten = "Lễ thử" }); return await db.SaveChangesAsync(); });

        var so = await GoiAsync<ILichHanhChinhService, int>(host, s => s.SinhAsync(new(2027, 1, 4), new(2027, 1, 10), null));
        Assert.Equal(7, so);
        var lich = await DbAsync(host, db => db.LichLamViec.Where(l => l.NhanVienId == bo.Id).OrderBy(l => l.Ngay).ToListAsync());
        Assert.Equal([1, 1, 2, 1, 1, 2, 2], lich.Select(l => l.CaId)); // T4 lễ, T7, CN = OFF
        Assert.All(lich, l => Assert.Equal((TrangThaiLich.DaCongBo, NguonLich.HanhChinh), (l.TrangThai, l.Nguon)));
        Assert.Equal(0, await GoiAsync<ILichHanhChinhService, int>(host, s => s.SinhAsync(new(2027, 1, 4), new(2027, 1, 10), null)));
    }

    [Fact]
    public async Task TC_LICH_13_lo_co_o_chan_van_luu_o_hop_le_va_xoa_o()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        HR(host);
        var m = await DungAsync(host, soKip: 1);
        var nv = m.Nv[0].Id;
        Assert.True((await PhanAsync(host, null, new OLichLenh(nv, T1, m.D)))[0].ThanhCong);
        var kq = await PhanAsync(host, null, new OLichLenh(nv, T1.AddDays(1), m.S), new OLichLenh(nv, T1.AddDays(3), m.C));
        Assert.Equal([false, true], kq.Select(k => k.ThanhCong));
        Assert.Equal("E8031", kq[0].Loi);
        Assert.Equal(2, await DbAsync(host, db => db.LichLamViec.CountAsync()));

        await PhanAsync(host, null, new OLichLenh(nv, T1.AddDays(3), null));
        Assert.Equal(1, await DbAsync(host, db => db.LichLamViec.CountAsync()));
    }

    [Fact]
    public async Task TC_LICH_14_cong_bo_chan_canh_bao_roi_xac_nhan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        HR(host);
        var m = await DungAsync(host, soKip: 1);
        var nv = m.Nv[0].Id;
        await PhanAsync(host, null, new OLichLenh(nv, T1, m.S));
        await DbAsync(host, async db => { db.LichLamViec.Add(new LichLamViec { NhanVienId = nv, Ngay = T1.AddDays(-1), CaId = m.D }); return await db.SaveChangesAsync(); });

        Task<KetQuaCongBoDto> CongBo(bool xn) => GoiAsync<ILichLamViecService, KetQuaCongBoDto>(host, s => s.CongBoAsync(m.BoPhanId, T1, T31, xn));
        Assert.Equal(MaLoiCaLich.LichConViPhamChan, await LoiAsync(() => CongBo(false)));

        await DbAsync(host, async db => { db.LichLamViec.Remove(await db.LichLamViec.SingleAsync(l => l.Ngay == T1.AddDays(-1))); return await db.SaveChangesAsync(); });
        await GoiAsync<IDinhBienService, IReadOnlyList<DinhBienDto>>(host, s => s.LuuAsync(m.BoPhanId, [new(m.S, LoaiNgay.NgayThuong, 2)]));
        Assert.Equal(MaLoiCaLich.LichConCanhBao, await LoiAsync(() => CongBo(false)));
        var kq = await CongBo(true);
        Assert.Equal(1, kq.SoDong);
        Assert.Contains("W8038", kq.CanhBao);
        Assert.Equal(TrangThaiLich.DaCongBo, await DbAsync(host, db => db.LichLamViec.Where(l => l.Ngay == T1).Select(l => l.TrangThai).SingleAsync()));
    }

    [Fact]
    public async Task TC_LICH_15_sua_sau_cong_bo_ngay_da_qua()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var m = await DungAsync(host, soKip: 1);
        var nv = m.Nv[0].Id;
        var qua = HomNay.AddDays(-2);
        HR(host);
        await PhanAsync(host, null, new OLichLenh(nv, qua, m.S));
        await GoiAsync<ILichLamViecService, KetQuaCongBoDto>(host, s => s.CongBoAsync(m.BoPhanId, qua, qua, true));

        TBP(host, nv);
        Assert.Equal("E8011", (await PhanAsync(host, null, new OLichLenh(nv, qua, m.C)))[0].Loi);
        HR(host);
        Assert.Equal("E7026", (await PhanAsync(host, null, new OLichLenh(nv, qua, m.C)))[0].Loi);
        Assert.True((await PhanAsync(host, "NV xin đổi", new OLichLenh(nv, qua, m.C)))[0].ThanhCong);
        var dong = await DbAsync(host, db => db.LichLamViec.SingleAsync());
        Assert.True(dong.DaThayDoiSauCongBo);
        Assert.Equal((m.C, "NV xin đổi"), (dong.CaId, dong.GhiChu));
    }

    [Fact]
    public async Task TC_LICH_16_17_19_nguon_lich_M4_va_lich_cua_toi_chi_o_da_cong_bo()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        HR(host);
        var m = await DungAsync(host, soKip: 1);
        var nv = m.Nv[0].Id;
        var cn = new DateOnly(2027, 1, 3);
        var t2 = new DateOnly(2027, 1, 4);
        var t3 = new DateOnly(2027, 1, 5);
        var truoc = (await GoiAsync<ILichLamViecNguon, IReadOnlyDictionary<int, IReadOnlyList<NgayLich>>>(host, s => s.LayLichAsync([nv], cn, t3)))[nv];
        Assert.Equal([LoaiNgayLich.NghiTuan, LoaiNgayLich.LamViec, LoaiNgayLich.LamViec], truoc.Select(n => n.Loai));

        await PhanAsync(host, null, new OLichLenh(nv, cn, m.D), new OLichLenh(nv, t2, m.Off), new OLichLenh(nv, t3, m.S));
        await GoiAsync<ILichLamViecService, KetQuaCongBoDto>(host, s => s.CongBoAsync(m.BoPhanId, cn, t2, true));
        var sau = (await GoiAsync<ILichLamViecNguon, IReadOnlyDictionary<int, IReadOnlyList<NgayLich>>>(host, s => s.LayLichAsync([nv], cn, t3)))[nv];
        Assert.Equal((LoaiNgayLich.LamViec, 8m), (sau[0].Loai, sau[0].GioChuan));   // CN có ca đêm đã công bố
        Assert.Equal(LoaiNgayLich.NghiTuan, sau[1].Loai);                            // T2 OFF
        Assert.Equal(truoc[2], sau[2]);                                              // T3 còn nháp ⇒ quy ước

        host.CurrentUser.DangNhap(nv, (DanhSachQuyen.LichXem, PhamViDuLieu.CaNhan));
        var cuaToi = await GoiAsync<ILichLamViecTruyVanService, IReadOnlyList<OLichDto>>(host, s => s.LichCuaToiAsync(cn, t3));
        Assert.Equal([m.D, m.Off, (int?)null], cuaToi.Select(o => o.CaId));
        Assert.Equal(("D", "22:00–06:00"), (cuaToi[0].MaCa, cuaToi[0].GioCa));
    }

    [Fact]
    public async Task TBP_khong_xem_hay_sinh_lich_bo_phan_khac()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var m = await DungAsync(host, soKip: 1);
        var hk = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "TBP buồng");
        TBP(host, hk.Id);
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await LoiAsync(() =>
            GoiAsync<ILichLamViecTruyVanService, LuoiLichDto>(host, s => s.LuoiAsync(m.BoPhanId, T1, T31, null, null))));
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await LoiAsync(() => SinhAsync(host, m)));
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await LoiAsync(() =>
            GoiAsync<ILichHanhChinhService, int>(host, s => s.SinhAsync(T1, T31, null))));
        Assert.Equal(MaLoiCaLich.KhoangNgayQuaDai, await LoiAsync(() =>
            GoiAsync<ILichLamViecTruyVanService, LuoiLichDto>(host, s => s.LuoiAsync(hk.BoPhanId, T1, T1.AddDays(70), null, null))));
    }
}
