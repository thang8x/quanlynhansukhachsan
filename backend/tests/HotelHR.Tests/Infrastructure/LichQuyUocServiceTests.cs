using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4A.2 – <see cref="LichQuyUocService"/> trên CSDL: ngày lễ, khai báo, giờ chuẩn (TC-CH-05, TC-CH-06).</summary>
public class LichQuyUocServiceTests
{
    private static readonly DateOnly T2 = new(2026, 12, 7);
    private static readonly DateOnly CN = T2.AddDays(6);

    private static async Task<IReadOnlyDictionary<int, IReadOnlyList<NgayLich>>> LayAsync(
        SqliteTestHost host, IReadOnlyCollection<int> ids, DateOnly tu, DateOnly den)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ILichLamViecNguon>().LayLichAsync(ids, tu, den);
    }

    [Fact]
    public async Task TC_CH_05_BO_tuan_co_le_T4()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", tuyChinh: n => n.NhomLaoDong = NhomLaoDong.BO);
        await NghiPhepMau.ThemNgayLeAsync(host, T2.AddDays(2));

        var lich = (await LayAsync(host, [nv.Id], T2, CN))[nv.Id];

        Assert.Equal(
            [LoaiNgayLich.LamViec, LoaiNgayLich.LamViec, LoaiNgayLich.Le, LoaiNgayLich.LamViec, LoaiNgayLich.LamViec,
                LoaiNgayLich.NghiTuan, LoaiNgayLich.NghiTuan],
            lich.Select(d => d.Loai));
        Assert.Equal([8m, 8m, 0m, 8m, 8m, 0m, 0m], lich.Select(d => d.GioChuan));
    }

    [Fact]
    public async Task TC_CH_06_xoay_ca_khai_bao_va_ngay_nghi_bu_le()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await NghiPhepMau.KhaiBaoAsync(host, nv.Id, CN, laNgayNghi: false);
        await NghiPhepMau.KhaiBaoAsync(host, nv.Id, T2.AddDays(1), laNgayNghi: true);
        await NghiPhepMau.ThemNgayLeAsync(host, T2.AddDays(4), LoaiNgayLe.NghiBuLe);

        var lich = (await LayAsync(host, [nv.Id], T2, CN))[nv.Id];

        Assert.Equal(LoaiNgayLich.NghiTuan, lich[1].Loai);
        Assert.Equal(LoaiNgayLich.LamViec, lich[4].Loai);
        Assert.Equal(LoaiNgayLich.LamViec, lich[6].Loai);
        Assert.Equal(6, lich.Count(d => d.Loai == LoaiNgayLich.LamViec));
    }

    [Fact]
    public async Task Khai_bao_cua_NV_khac_khong_anh_huong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var a = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "A");
        var b = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "B");
        await NghiPhepMau.KhaiBaoAsync(host, a.Id, CN, laNgayNghi: false);

        var lich = await LayAsync(host, [a.Id, b.Id], CN, CN);

        Assert.Equal(LoaiNgayLich.LamViec, lich[a.Id][0].Loai);
        Assert.Equal(LoaiNgayLich.NghiTuan, lich[b.Id][0].Loai);
    }

    [Fact]
    public async Task NV_vao_lam_giua_khoang_va_NV_khong_ton_tai()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", tuyChinh: n => n.NgayVaoLam = T2.AddDays(3));

        var lich = await LayAsync(host, [nv.Id, 999_999], T2, CN);

        Assert.False(lich.ContainsKey(999_999));
        Assert.All(lich[nv.Id].Take(3), d => Assert.Equal(LoaiNgayLich.KhongThuocNhanSu, d.Loai));
        Assert.Equal(LoaiNgayLich.LamViec, lich[nv.Id][3].Loai);
        Assert.Equal(0m, lich[nv.Id][0].GioChuan);
    }

    [Fact]
    public async Task Khoang_rong_hoac_nguoc_tra_rong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        Assert.Empty(await LayAsync(host, [], T2, CN));
        Assert.Empty(await LayAsync(host, [1], CN, T2));
    }
}
