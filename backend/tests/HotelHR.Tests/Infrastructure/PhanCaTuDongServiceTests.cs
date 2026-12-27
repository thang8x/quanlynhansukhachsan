using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5F.2 – service phân ca tự động trên CSDL (M5-AN-06 TC-TD-05, TC-TD-09, E8063, ghi nháp TuDong).</summary>
public class PhanCaTuDongServiceTests
{
    private static readonly DateOnly T1 = new(2027, 1, 1);
    private static readonly DateOnly T31 = new(2027, 1, 31);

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

    private static Task<KetQuaPhanCaTuDongDto> ChayAsync(SqliteTestHost host, int bp, bool ghi, DateOnly? den = null) =>
        GoiAsync<IPhanCaTuDongService, KetQuaPhanCaTuDongDto>(host, s => ghi
            ? s.GhiAsync(new PhanCaTuDongLenh(bp, T1, den ?? T31))
            : s.XemTruocAsync(new PhanCaTuDongLenh(bp, T1, den ?? T31)));

    [Fact]
    public async Task TC_TD_05_09_xem_truoc_ghi_nhap_giu_o_phan_tay_va_khong_dung_NV_BO()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhap(null, (DanhSachQuyen.LichXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.LichQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.CaXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.CaQuanLy, PhamViDuLieu.ToanKhachSan));
        var nv = new NhanVien[6];
        for (var i = 0; i < nv.Length; i++)
        {
            nv[i] = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", $"NV {i}");
            await HopDongMau.ThemHopDongAsync(host, nv[i], LoaiHopDong.KhongXacDinhThoiHan, new DateOnly(2024, 1, 1), null, TrangThaiHopDong.HieuLuc);
        }
        var bo = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "NV BO", n => n.NhomLaoDong = NhomLaoDong.BO);
        var bp = nv[0].BoPhanId;
        var (s, c, d) = await DbAsync(host, async db =>
        {
            Ca CaMoi(string ma, int h1, int h2) => new()
            {
                Ma = ma, Ten = ma, SoCongQuyDoi = 1, DoanGio = [new CaDoanGio { ThuTu = 1, GioBatDau = new(h1, 0), GioKetThuc = new(h2, 0) }],
            };
            var x = (CaMoi("S", 6, 14), CaMoi("C", 14, 22), CaMoi("D", 22, 6));
            db.Ca.AddRange(x.Item1, x.Item2, x.Item3);
            await db.SaveChangesAsync();
            return (x.Item1.Id, x.Item2.Id, x.Item3.Id);
        });

        Assert.Equal(MaLoiCaLich.KhongDuDuLieuPhanCaTuDong, await LoiAsync(() => ChayAsync(host, bp, false)));
        await GoiAsync<IDinhBienService, IReadOnlyList<DinhBienDto>>(host, x => x.LuuAsync(bp, [.. new[] { s, c, d }
            .SelectMany(ca => new[] { LoaiNgay.NgayThuong, LoaiNgay.CuoiTuan, LoaiNgay.NgayLe }.Select(l => new DongDinhBienLenh(ca, l, 1)))]));
        await DbAsync(host, async db =>
        {
            db.LichLamViec.Add(new LichLamViec { NhanVienId = nv[0].Id, Ngay = T1, CaId = c, Nguon = NguonLich.PhanTay });
            db.LichLamViec.Add(new LichLamViec { NhanVienId = nv[1].Id, Ngay = T1, CaId = d, Nguon = NguonLich.MauXoayVong });
            return await db.SaveChangesAsync();
        });

        var xem = await ChayAsync(host, bp, false);
        Assert.DoesNotContain(xem.O, o => o.NhanVienId == nv[0].Id && o.Ngay == T1);
        Assert.Contains(xem.O, o => o.NhanVienId == nv[1].Id && o.Ngay == T1);
        Assert.DoesNotContain(xem.O, o => o.NhanVienId == bo.Id);
        Assert.Equal(6 * 31 - 1, xem.O.Count);
        Assert.Equal(1, xem.SoOBoQua);
        // Xem trước báo số ô sẽ ghi (FE bật nút "Ghi bản nháp" theo số này) nhưng không ghi gì.
        Assert.Equal(xem.O.Count(o => o.LaThayDoi), xem.SoOGhi);
        Assert.True(xem.SoOGhi > 0);
        Assert.Equal(100m, xem.TyLeLapDinhBien);
        Assert.Equal(2, await DbAsync(host, db => db.LichLamViec.CountAsync()));

        var ghi = await ChayAsync(host, bp, true);
        Assert.Equal(xem.O.Count(o => o.LaThayDoi), ghi.SoOGhi);
        Assert.Equal(xem.O.Select(o => (o.NhanVienId, o.Ngay, o.CaId)), ghi.O.Select(o => (o.NhanVienId, o.Ngay, o.CaId)));
        var dong = await DbAsync(host, db => db.LichLamViec.AsNoTracking().ToListAsync());
        Assert.Equal(6 * 31, dong.Count);
        Assert.Equal(NguonLich.PhanTay, dong.Single(x => x.NhanVienId == nv[0].Id && x.Ngay == T1).Nguon);
        Assert.All(dong.Where(x => x.NhanVienId != nv[0].Id || x.Ngay != T1), x => Assert.Equal((TrangThaiLich.Nhap, NguonLich.TuDong), (x.TrangThai, x.Nguon)));
        Assert.DoesNotContain(dong, x => x.NhanVienId == bo.Id);

        var lan2 = await ChayAsync(host, bp, true);
        Assert.Equal(0, lan2.SoOGhi); // tất định ⇒ không đổi gì

        Assert.Equal(MaLoiCaLich.KhoangNgayQuaDai, await LoiAsync(() => ChayAsync(host, bp, false, T31.AddDays(40))));
        host.CurrentUser.DangNhap(nv[2].Id, (DanhSachQuyen.LichXem, PhamViDuLieu.CaNhan));
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await LoiAsync(() => ChayAsync(host, bp, false)));
    }
}
