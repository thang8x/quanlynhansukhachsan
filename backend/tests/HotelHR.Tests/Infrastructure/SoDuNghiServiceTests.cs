using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4B.2 / B4B.4 – sổ cái trên CSDL: tạm giữ / trừ / hoàn, hoàn vào tồn đã chốt, điều chỉnh, nhập đầu kỳ.</summary>
public class SoDuNghiServiceTests
{
    private static readonly DateOnly Han2026 = new(2027, 3, 31);

    private static async Task<SqliteTestHost> TaoHostAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhap(null, (DanhSachQuyen.PhepQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.DonXem, PhamViDuLieu.ToanKhachSan));
        host.DatHomNay(new DateOnly(2027, 3, 20));
        return host;
    }

    /// <summary>NV còn 2 ngày phép 2026 (hạn 31/03/2027) và 12 ngày 2027.</summary>
    private static async Task<int> NhanVienCoPhepAsync(SqliteTestHost host)
    {
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV");
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.PhepNam, LoaiButToanNghi.CapPhep, 12, new(2026, 1, 1), 2026, Han2026);
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.PhepNam, LoaiButToanNghi.Tru, -10, new(2026, 8, 1), 2026);
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.PhepNam, LoaiButToanNghi.CapPhep, 12, new(2027, 1, 1), 2027,
            new DateOnly(2028, 3, 31));
        return nv.Id;
    }

    private static async Task ChayAsync(SqliteTestHost host, Func<ISoDuNghiService, Task> thaoTac)
    {
        await using var scope = host.CreateScope();
        await thaoTac(scope.ServiceProvider.GetRequiredService<ISoDuNghiService>());
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().SaveChangesAsync();
    }

    private static async Task<IReadOnlyDictionary<int, decimal>> KhaDungAsync(SqliteTestHost host, int nvId)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ISoDuNghiService>().KhaDungPhepAsync(nvId);
    }

    private static IReadOnlyList<NgayTru> Ngay(DateOnly tu, int so) => [.. Enumerable.Range(0, so).Select(i => new NgayTru(tu.AddDays(i), 1m))];

    [Fact]
    public async Task TC_PN_06_tam_giu_duyet_hoan_theo_ton_truoc()
    {
        await using var host = await TaoHostAsync();
        var nvId = await NhanVienCoPhepAsync(host);
        var don = await NghiPhepMau.ThemDonNghiAsync(host, nvId, new(2027, 3, 30), new(2027, 4, 1));
        var ngay = Ngay(new DateOnly(2027, 3, 30), 3);

        await ChayAsync(host, s => s.TamGiuAsync(nvId, don, LoaiQuyNghi.PhepNam, ngay));
        Assert.Equal((0m, 11m), ((await KhaDungAsync(host, nvId))[2026], (await KhaDungAsync(host, nvId))[2027]));

        await ChayAsync(host, s => s.TruAsync(nvId, don, LoaiQuyNghi.PhepNam, ngay, new DateOnly(2027, 3, 21)));
        await using (var scope = host.CreateScope())
        {
            var so = await scope.ServiceProvider.GetRequiredService<AppDbContext>().SoDuNghi.AsNoTracking()
                .Where(x => x.DonTuId == don && x.LoaiButToan == LoaiButToanNghi.Tru).OrderBy(x => x.NamPhep).ToListAsync();
            Assert.Equal([(2026, -2m, (DateOnly?)Han2026), (2027, -1m, null)],
                so.Select(x => (x.NamPhep!.Value, x.SoLuong, x.NgayHetHan)));
        }
        Assert.Equal((0m, 11m), ((await KhaDungAsync(host, nvId))[2026], (await KhaDungAsync(host, nvId))[2027]));

        // Rút ngắn 1 ngày: hoàn phần năm hiện tại trước.
        await ChayAsync(host, s => s.HoanLaiAsync(don, LoaiQuyNghi.PhepNam, 1m, new DateOnly(2027, 3, 22)));
        Assert.Equal((0m, 12m), ((await KhaDungAsync(host, nvId))[2026], (await KhaDungAsync(host, nvId))[2027]));
    }

    [Fact]
    public async Task TC_KP_11_hoan_vao_ton_da_chot_ton_them_quy_doi_tien()
    {
        await using var host = await TaoHostAsync();
        var nvId = await NhanVienCoPhepAsync(host);
        var kl = await NghiPhepMau.ThemKyLuongAsync(host, 2027, 4, TrangThaiKyLuong.Mo);
        await NghiPhepMau.ThemKyPhepAsync(host, 2026, TrangThaiKyPhep.DaChotTon, kyLuongQuyDoiId: kl.Id);
        var don = await NghiPhepMau.ThemDonNghiAsync(host, nvId, new(2027, 3, 30), new(2027, 3, 31));
        await NghiPhepMau.ThemButToanAsync(host, nvId, LoaiQuyNghi.PhepNam, LoaiButToanNghi.Tru, -2, new(2027, 3, 25), 2026, Han2026, don);
        host.DatHomNay(new DateOnly(2027, 4, 5));

        await ChayAsync(host, s => s.HoanLaiAsync(don, LoaiQuyNghi.PhepNam, 2m, new DateOnly(2027, 4, 5)));

        await using var scope = host.CreateScope();
        var qdt = await scope.ServiceProvider.GetRequiredService<AppDbContext>().SoDuNghi.AsNoTracking()
            .SingleAsync(x => x.LoaiButToan == LoaiButToanNghi.QuyDoiTienPhepTon);
        Assert.Equal((-2m, 2026, new DateOnly(2027, 4, 5)), (qdt.SoLuong, qdt.NamPhep!.Value, qdt.NgayHieuLuc));
        Assert.Equal(0m, (await KhaDungAsync(host, nvId))[2026]);
    }

    [Fact]
    public async Task Nghi_bu_tam_giu_tru_nguon_va_hoan_tra_lai()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV");
        var nguon = await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 8,
            new(2027, 2, 1), ngayHetHan: new(2027, 5, 1));
        var don = await NghiPhepMau.ThemDonNghiAsync(host, nv.Id, new(2027, 3, 25), new(2027, 3, 25));

        await ChayAsync(host, s => s.TamGiuAsync(nv.Id, don, LoaiQuyNghi.NghiBu, [new(new DateOnly(2027, 3, 25), 3m)]));
        await using (var scope = host.CreateScope())
            Assert.Equal(5m, Assert.Single(await scope.ServiceProvider.GetRequiredService<ISoDuNghiService>()
                .NguonNghiBuAsync(nv.Id)).ConLai);

        await ChayAsync(host, s => s.HoanTamGiuAsync(don, new DateOnly(2027, 3, 21)));
        await ChayAsync(host, s => s.HoanTamGiuAsync(don, new DateOnly(2027, 3, 21))); // lặp không hoàn hai lần
        await using (var scope = host.CreateScope())
        {
            var ds = await scope.ServiceProvider.GetRequiredService<ISoDuNghiService>().NguonNghiBuAsync(nv.Id);
            Assert.Equal((nguon.Id, 8m), (Assert.Single(ds).ButToanId, ds[0].ConLai));
        }
    }

    private static async Task<SoDuNghiDto> DieuChinhAsync(SqliteTestHost host, DieuChinhSoDuLenh lenh)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IDieuChinhSoDuService>().DieuChinhAsync(lenh);
    }

    [Fact]
    public async Task Dieu_chinh_kiem_ly_do_nam_da_chot_va_so_du_am()
    {
        await using var host = await TaoHostAsync();
        var nvId = await NhanVienCoPhepAsync(host);
        var ngay = new DateOnly(2027, 3, 20);

        var e1 = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            DieuChinhAsync(host, new(nvId, LoaiQuyNghi.PhepNam, 1, 2027, ngay, null, " ")));
        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, e1.Ma);

        var e2 = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            DieuChinhAsync(host, new(nvId, LoaiQuyNghi.PhepNam, -3, 2026, ngay, null, "Sai số")));
        Assert.Equal(MaLoiNghiPhep.SoDuPhepKhongDu, e2.Ma);

        await NghiPhepMau.ThemKyPhepAsync(host, 2025, TrangThaiKyPhep.DaChotNam);
        var e3 = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            DieuChinhAsync(host, new(nvId, LoaiQuyNghi.PhepNam, 1, 2025, ngay, null, "Bổ sung")));
        Assert.Equal(MaLoiNghiPhep.KyPhepDaChot, e3.Ma);

        await NghiPhepMau.ChotKyAsync(host, 2027, 2);
        var e4 = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            DieuChinhAsync(host, new(nvId, LoaiQuyNghi.PhepNam, 1, 2027, new DateOnly(2027, 2, 10), null, "Bổ sung")));
        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot, e4.Ma);

        var kq = await DieuChinhAsync(host, new(nvId, LoaiQuyNghi.PhepNam, 1.5m, 2027, ngay, null, "Thưởng thâm niên"));
        Assert.Equal((13.5m, 13.5m, 2m), (kq.DaCap, kq.ConLai, kq.TonNamTruoc));
    }

    [Fact]
    public async Task Dieu_chinh_giam_nghi_bu_tieu_nguon_theo_han()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV");
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 4, new(2027, 1, 5), ngayHetHan: new(2027, 4, 5));
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 8, new(2027, 2, 5), ngayHetHan: new(2027, 5, 5));

        var kq = await DieuChinhAsync(host, new(nv.Id, LoaiQuyNghi.NghiBu, -6, null, new DateOnly(2027, 3, 20), null, "Trừ nhầm"));

        Assert.Equal(6m, kq.NghiBuConLai);
        Assert.Equal([new DateOnly(2027, 5, 5)], kq.NguonNghiBu.Select(x => x.HanDung));
        var e = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            DieuChinhAsync(host, new(nv.Id, LoaiQuyNghi.NghiBu, -7, null, new DateOnly(2027, 3, 20), null, "Quá")));
        Assert.Equal(MaLoiNghiPhep.SoDuNghiBuKhongDu, e.Ma);
    }

    private static async Task<KetQuaNhapSoDuDto> NhapAsync(SqliteTestHost host, params string?[][] dong)
    {
        var bytes = XlsxDonGian.Tao("SoDu", ["Mã NV", "Họ tên", "Quỹ", "Năm", "Số lượng", "Hạn", "Ghi chú"], dong);
        await using var scope = host.CreateScope();
        using var ms = new MemoryStream(bytes);
        return await scope.ServiceProvider.GetRequiredService<IDieuChinhSoDuService>().NhapDauKyAsync(ms);
    }

    [Fact]
    public async Task Nhap_dau_ky_tat_ca_hoac_khong_va_nhap_lai_khong_trung()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV");

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => NhapAsync(host,
            [nv.MaNhanVien, null, "PHEP", "2027", "5", null, null],
            ["KHONG_CO", null, "PHEP", "2027", "1", null, null],
            [nv.MaNhanVien, null, "BU", "2027", "abc", null, null],
            [nv.MaNhanVien, null, "PHEP", "2027", "2", null, null]));
        Assert.Equal(MaLoiNghiPhep.NhapSoDuLoi, loi.Ma);
        Assert.Equal(["3: MA_NV_KHONG_TON_TAI", "4: SO_LUONG_KHONG_HOP_LE", "5: TRUNG_DONG"], loi.ChiTiet);
        Assert.Empty(await KhaDungAsync(host, nv.Id));

        var dong = new[]
        {
            new[] { nv.MaNhanVien, null, "PHEP", "2027", "5", null, null },
            new[] { nv.MaNhanVien.ToLowerInvariant(), null, "bu", "2027", "7,5", "30/06/2027", "OT cũ" },
        };
        var kq = await NhapAsync(host, dong);
        Assert.Equal((2, 2), (kq.SoDong, kq.SoButToanMoi));
        Assert.Equal(5m, (await KhaDungAsync(host, nv.Id))[2027]);
        Assert.Equal((0), (await NhapAsync(host, dong)).SoButToanMoi);

        await using var scope = host.CreateScope();
        var sd = await scope.ServiceProvider.GetRequiredService<ISoDuNghiTruyVanService>().CuaNhanVienAsync(nv.Id, 2027);
        Assert.Equal((7.5m, new DateOnly(2027, 6, 30)), (sd.NghiBuConLai, Assert.Single(sd.NguonNghiBu).HanDung));
    }
}
