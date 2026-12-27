using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.DinhBienMua;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5F.1 – mùa, kế hoạch công suất, định mức, đề xuất / áp dụng, hiệu chỉnh (M5-AN-05 §8 TC-DB).</summary>
public class DinhBienMuaServiceTests
{
    private static DateOnly D(int y, int m, int d) => new(y, m, d);

    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> thaoTac) where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static async Task<T> DocAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static async Task<string> MaLoiAsync(Func<Task> thaoTac) => (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    private static void DangNhapHR(SqliteTestHost host) => host.CurrentUser.DangNhap(null,
        (DanhSachQuyen.CaXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.CaQuanLy, PhamViDuLieu.ToanKhachSan));

    private static void DangNhapTBP(SqliteTestHost host, int nhanVienId) => host.CurrentUser.DangNhap(nhanVienId,
        (DanhSachQuyen.CaXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.CaQuanLy, PhamViDuLieu.BoPhan));

    private static ThongTinMuaLenh Mua(string ma, DateOnly tu, DateOnly den, int uuTien = 1, bool lap = false) =>
        new(ma, $"Mùa {ma}", tu, den, uuTien, lap, "#D97706");

    private static async Task<CaDto> TaoCaAsync(SqliteTestHost host, string ma, int h) =>
        (await VoiAsync<ICaService, KetQuaCaDto>(host, s => s.TaoAsync(ma, new ThongTinCaLenh($"Ca {ma}", null, false, 1m,
            [new(new TimeOnly(h, 0), new TimeOnly((h + 8) % 24, 0))], 0, true, 5, 5, null)))).Ca;

    [Fact]
    public async Task TC_DB_03_mua_crud_chong_ngay_va_quyen()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var he = await VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, s => s.TaoAsync(Mua("he", D(2000, 6, 1), D(2000, 8, 31), 1, true)));
        Assert.Equal("HE", he.Ma);
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, s => s.TaoAsync(Mua("LE", D(2027, 8, 30), D(2027, 9, 2)))));
        Assert.Equal(MaLoiDinhBienMua.MuaChongNgay, loi.Ma);
        Assert.Equal(["HE"], loi.ChiTiet);
        // Ưu tiên khác ⇒ được chồng.
        var le = await VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, s => s.TaoAsync(Mua("LE", D(2027, 8, 30), D(2027, 9, 2), 5)));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() =>
            VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, s => s.TaoAsync(Mua("LE", D(2027, 1, 1), D(2027, 1, 2), 7)))));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() =>
            VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, s => s.TaoAsync(Mua("X", D(2027, 3, 2), D(2027, 3, 1))))));

        var ngung = await VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, s => s.DoiTrangThaiAsync(he.Id, he.RowVersion, false));
        Assert.False(ngung.DangHoatDong);
        Assert.Single(await VoiAsync<IMuaKinhDoanhService, IReadOnlyList<MuaKinhDoanhDto>>(host, s => s.DanhSachAsync(false)));
        var sua = await VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host,
            s => s.CapNhatAsync(le.Id, le.RowVersion, Mua("LE", D(2027, 8, 30), D(2027, 9, 3), 1)));
        Assert.Equal(D(2027, 9, 3), sua.DenNgay);
        // Mở lại mùa hè ⇒ chồng với LE (cùng ưu tiên 1).
        Assert.Equal(MaLoiDinhBienMua.MuaChongNgay, await MaLoiAsync(() =>
            VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, s => s.DoiTrangThaiAsync(he.Id, ngung.RowVersion, true))));

        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        DangNhapTBP(host, nv.Id);
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await MaLoiAsync(() =>
            VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, s => s.TaoAsync(Mua("TBP", D(2027, 1, 1), D(2027, 1, 2), 9)))));
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await MaLoiAsync(() =>
            VoiAsync<IKeHoachCongSuatService, int>(host, s => s.LuuAsync([new(D(2027, 1, 1), false, 1, null, null, null)]))));
    }

    [Fact]
    public async Task TC_DB_04_07_dinh_muc_de_xuat_va_ap_dung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", tuyChinh: n => n.NhomLaoDong = NhomLaoDong.BO);
        var bp = nv.BoPhanId;
        var s = await TaoCaAsync(host, "S", 6);
        var c = await TaoCaAsync(host, "C", 14);

        Assert.Equal(MaLoiDinhBienMua.ThieuKeHoachCongSuat, await MaLoiAsync(() =>
            VoiAsync<IDeXuatDinhBienService, KetQuaDeXuatDinhBienDto>(host, x => x.DeXuatAsync(bp, null, 2027))));
        Assert.Equal(MaLoiDinhBienMua.TyLePhanBoKhongDu, await MaLoiAsync(() => VoiAsync<IDinhMucNangSuatService, DinhMucNangSuatDto>(host,
            x => x.LuuAsync(new LuuDinhMucLenh(bp, ChiSoDan.PhongBan, 14m, D(2027, 1, 1), null, [new(s.Id, 70m, 0), new(c.Id, 20m, 0)])))));
        var hc = await DocAsync(host, db => db.Ca.Where(x => x.LaCaHanhChinh).Select(x => x.Id).FirstAsync());
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() => VoiAsync<IDinhMucNangSuatService, DinhMucNangSuatDto>(host,
            x => x.LuuAsync(new LuuDinhMucLenh(bp, ChiSoDan.PhongBan, 14m, D(2027, 1, 1), null, [new(hc, 100m, 0)])))));
        var dm = await VoiAsync<IDinhMucNangSuatService, DinhMucNangSuatDto>(host,
            x => x.LuuAsync(new LuuDinhMucLenh(bp, ChiSoDan.PhongBan, 14m, D(2027, 1, 1), "HK", [new(s.Id, 70m, 0), new(c.Id, 30m, 2)])));
        Assert.Equal(2, dm.Ca.Count);

        var mua = await VoiAsync<IMuaKinhDoanhService, MuaKinhDoanhDto>(host, x => x.TaoAsync(Mua("CAO", D(2027, 7, 5), D(2027, 7, 11))));
        // 05–09/07 (T2–T6) 100 phòng; 10–11/07 (T7–CN) 140 phòng; 12/07 ngoài mùa 10 phòng.
        var dong = Enumerable.Range(5, 5).Select(d => new DongKeHoachLenh(D(2027, 7, d), false, 100, null, null, null))
            .Concat([new(D(2027, 7, 10), false, 140, null, null, null), new(D(2027, 7, 11), false, 140, null, null, null),
                new(D(2027, 7, 12), false, 10, null, null, null), new(D(2027, 7, 12), true, 999, null, null, null)]).ToList();
        Assert.Equal(9, await VoiAsync<IKeHoachCongSuatService, int>(host, x => x.LuuAsync(dong)));

        var kq = await VoiAsync<IDeXuatDinhBienService, KetQuaDeXuatDinhBienDto>(host, x => x.DeXuatAsync(bp, mua.Id, 2027));
        Assert.Equal(14, kq.Ngay.Count);
        ODeXuatDinhBienDto O(int caId, LoaiNgay l) => kq.O.Single(o => o.CaId == caId && o.LoaiNgay == l);
        Assert.Equal(5, O(s.Id, LoaiNgay.NgayThuong).DeXuat);   // ⌈100 × 70 % ÷ 14⌉
        Assert.Equal(5, O(s.Id, LoaiNgay.NgayThuong).SoNgay);
        Assert.Equal(7, O(s.Id, LoaiNgay.CuoiTuan).DeXuat);     // ⌈140 × 70 % ÷ 14⌉
        Assert.Equal(3, O(c.Id, LoaiNgay.CuoiTuan).DeXuat);     // ⌈3⌉
        Assert.Equal(2, O(c.Id, LoaiNgay.NgayLe).DeXuat);       // không có ngày ⇒ sàn
        Assert.Null(O(s.Id, LoaiNgay.NgayThuong).HienHanh);
        Assert.Equal(1, kq.KhaNang.SoNhanVien);                // chỉ tính NV xoay ca
        Assert.Equal([MaLoiDinhBienMua.CanhBaoVuotKhaNang], kq.CanhBao);
        var ngoaiMua = await VoiAsync<IDeXuatDinhBienService, KetQuaDeXuatDinhBienDto>(host, x => x.DeXuatAsync(bp, null, 2027));
        Assert.Equal(2, ngoaiMua.Ngay.Count);
        Assert.Equal(2, ngoaiMua.O.Single(o => o.CaId == c.Id && o.LoaiNgay == LoaiNgay.NgayThuong).DeXuat);

        await VoiAsync<IDinhBienService, IReadOnlyList<DinhBienDto>>(host, x => x.LuuAsync(bp, [new(c.Id, LoaiNgay.NgayThuong, 4)], mua.Id));
        var ap = await VoiAsync<IDeXuatDinhBienService, IReadOnlyList<DinhBienDto>>(host,
            x => x.ApDungAsync(bp, mua.Id, [new(s.Id, LoaiNgay.NgayThuong, 5), new(s.Id, LoaiNgay.CuoiTuan, 7)]));
        Assert.Equal(3, ap.Count);
        Assert.Contains(ap, d => d.Ca.Id == c.Id && d.SoNguoiToiThieu == 4);  // ô không chọn giữ nguyên
        Assert.All(ap, d => Assert.Equal(mua.Id, d.MuaKinhDoanhId));
        Assert.Empty(await VoiAsync<IDinhBienService, IReadOnlyList<DinhBienDto>>(host, x => x.DanhSachAsync(bp, null)));
        var ls = await DocAsync(host, db => db.LichSuApDungDinhBien.SingleAsync());
        Assert.Equal(mua.Id, ls.MuaKinhDoanhId);
        Assert.Contains("\"SoNguoi\":7", ls.NoiDungJson);

        DangNhapTBP(host, nv.Id);
        Assert.Equal(PhamViCaLich.KhongDuQuyen, await MaLoiAsync(() => VoiAsync<IDeXuatDinhBienService, IReadOnlyList<DinhBienDto>>(host,
            x => x.ApDungAsync(bp, mua.Id, [new(s.Id, LoaiNgay.NgayThuong, 1)]))));
        Assert.NotNull(await VoiAsync<IDeXuatDinhBienService, KetQuaDeXuatDinhBienDto>(host, x => x.DeXuatAsync(bp, mua.Id, 2027)));
    }

    [Fact]
    public async Task TC_DB_08_bao_cao_hieu_chinh_tu_cong_thuc_te()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        DangNhapHR(host);
        var nv1 = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var nv2 = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var bp = nv1.BoPhanId;
        var s = await TaoCaAsync(host, "S", 6);
        await VoiAsync<IDinhMucNangSuatService, DinhMucNangSuatDto>(host,
            x => x.LuuAsync(new LuuDinhMucLenh(bp, ChiSoDan.PhongBan, 14m, D(2027, 1, 1), null, [new(s.Id, 100m, 1)])));
        await VoiAsync<IKeHoachCongSuatService, int>(host, x => x.LuuAsync([
            new(D(2027, 3, 1), true, 30, null, null, null), new(D(2027, 3, 2), true, 40, null, null, null),
            new(D(2027, 3, 3), true, 50, null, null, null)]));
        await DocAsync(host, async db =>
        {
            foreach (var (ngay, nvs) in new[] { (D(2027, 3, 1), new[] { nv1 }), (D(2027, 3, 2), new[] { nv1, nv2 }), (D(2027, 3, 3), new[] { nv1, nv2 }) })
                foreach (var nv in nvs)
                {
                    var lich = new LichLamViec { NhanVienId = nv.Id, Ngay = ngay, CaId = s.Id };
                    db.LichLamViec.Add(lich);
                    db.NgayCong.Add(new NgayCong { LichLamViec = lich, NhanVienId = nv.Id, Ngay = ngay, SoCong = 1, TrangThai = TrangThaiNgayCong.DuCong });
                }
            return await db.SaveChangesAsync();
        });
        var bc = await VoiAsync<IHieuChinhDinhMucService, BaoCaoHieuChinhDto>(host, x => x.BaoCaoAsync(bp, D(2027, 2, 1), D(2027, 3, 31)));
        Assert.Equal(3, bc.SoNgayDuLieu);
        Assert.Equal([30m, 20m, 25m], bc.Diem.Select(d => d.NangSuat));
        Assert.Equal(25m, bc.NangSuatTrungVi);
        Assert.Equal(14m, bc.NangSuatHienHanh);
        Assert.Null(bc.HeSoB); // < 60 ngày ⇒ chưa hồi quy
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() =>
            VoiAsync<IHieuChinhDinhMucService, BaoCaoHieuChinhDto>(host, x => x.BaoCaoAsync(bp, D(2026, 1, 1), D(2027, 3, 31)))));
    }
}
