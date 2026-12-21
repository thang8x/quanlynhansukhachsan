using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using H = HotelHR.Domain.Enums.TrangThaiHoSoTuyenDung;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2E.7 – ẩn danh hóa (TC-TD-15, BR-26) và báo cáo tuyển dụng (TC-TD-16).</summary>
public class AnDanhBaoCaoTuyenDungTests
{
    private static readonly DateOnly HomNay = new(2026, 12, 17);

    [Fact]
    public async Task Job_an_danh_ho_so_khong_tuyen_qua_han_giu_thong_ke_xoa_tep_khong_dung_chung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        string tepRieng, tepChung;
        await using (var scope = host.CreateScope())
        {
            var luuTru = scope.ServiceProvider.GetRequiredService<ILuuTruTep>();
            tepRieng = await luuTru.LuuAsync(NguonTepHoSoTuyenDung.MaLoai, "cv.pdf", new MemoryStream([1, 2, 3]));
            tepChung = await luuTru.LuuAsync(NguonTepHoSoTuyenDung.MaLoai, "bang.pdf", new MemoryStream([4, 5]));
        }
        var lyDo = 0;
        var (quaHan, chuaHan, daTiepNhan, dungChung) = await DbAsync(host, async db =>
        {
            lyDo = await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.LyDoKhongTuyen, "KHONG_DAT_CHUYEN_MON");
            var p = await TuyenDungMau.ThemPhieuAsync(db);
            var nv = await NhanVienMau.ThemAsync(db, "FO-LT", "LT-NV");
            var a = await TuyenDungMau.ThemHoSoAsync(db, p.Id, H.KhongTuyen, h => KhongTuyen(h, lyDo, HomNay.AddMonths(-13)));
            var b = await TuyenDungMau.ThemHoSoAsync(db, p.Id, H.KhongTuyen, h => KhongTuyen(h, null, HomNay.AddMonths(-11), lyDo));
            var c = await TuyenDungMau.ThemHoSoAsync(db, p.Id, H.DaTiepNhan, h => { h.NhanVienId = nv.Id; h.NgayKetThuc = HomNay.AddMonths(-24); });
            var d = await TuyenDungMau.ThemHoSoAsync(db, p.Id, H.Moi);
            db.HoSoTuyenDungTep.AddRange(
                new HoSoTuyenDungTep { HoSoTuyenDungId = a.Id, Loai = LoaiTaiLieu.CV, TenFile = "cv.pdf", DuongDan = tepRieng },
                new HoSoTuyenDungTep { HoSoTuyenDungId = a.Id, Loai = LoaiTaiLieu.BangCap, TenFile = "bang.pdf", DuongDan = tepChung },
                new HoSoTuyenDungTep { HoSoTuyenDungId = d.Id, Loai = LoaiTaiLieu.BangCap, TenFile = "bang.pdf", DuongDan = tepChung });
            db.PhongVanUngVien.Add(new PhongVanUngVien
            {
                HoSoTuyenDungId = a.Id, Vong = 1, ThoiGian = DateTime.UtcNow, NguoiPhongVanId = nv.Id, DiemTrungBinh = 2.5m,
                NhanXet = "Thiếu kinh nghiệm", TrangThai = TrangThaiPhongVan.DaHoanThanh,
            });
            await db.SaveChangesAsync();
            return (a.Id, b.Id, c.Id, d.Id);
        });

        Assert.Equal(1, await VoiAsync<IAnDanhHoSoTuyenDungService, int>(host, s => s.AnDanhDenHanAsync()));

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var a = await db.HoSoTuyenDung.Include(x => x.PhongVan).SingleAsync(x => x.Id == quaHan);
            Assert.True(a.DaAnDanh);
            Assert.Equal(($"Ứng viên {a.MaHoSo}", new DateOnly(2000, 1, 1)), (a.HoTen, a.NgaySinh));
            Assert.Null(a.SoDienThoai);
            Assert.Null(a.Email);
            Assert.Equal((H.KhongTuyen, (int?)lyDo), (a.TrangThai, a.LyDoKhongTuyenId));
            Assert.Equal((2.5m, (string?)null), (a.PhongVan.Single().DiemTrungBinh, a.PhongVan.Single().NhanXet));
            Assert.Equal(0, await db.HoSoTuyenDungTep.CountAsync(t => t.HoSoTuyenDungId == quaHan));
            Assert.False((await db.HoSoTuyenDung.SingleAsync(x => x.Id == chuaHan)).DaAnDanh);
            Assert.False((await db.HoSoTuyenDung.SingleAsync(x => x.Id == daTiepNhan)).DaAnDanh);

            var luuTru = scope.ServiceProvider.GetRequiredService<ILuuTruTep>();
            Assert.Null(await luuTru.MoDocAsync(tepRieng));               // tệp riêng bị xóa vật lý
            await using var conLai = await luuTru.MoDocAsync(tepChung);   // tệp còn hồ sơ khác dùng ⇒ giữ
            Assert.NotNull(conLai);
        }

        await host.DangNhapHrAsync();
        Assert.Equal("CHUYEN_TRANG_THAI_KHONG_HOP_LE", (await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<IAnDanhHoSoTuyenDungService, HoSoTuyenDungDto>(host, s => s.AnDanhAsync(dungChung)))).Ma);
        var ngay = await VoiAsync<IAnDanhHoSoTuyenDungService, HoSoTuyenDungDto>(host, s => s.AnDanhAsync(chuaHan));
        Assert.True(ngay.DaAnDanh); // HR ẩn danh ngay theo yêu cầu, không chờ hạn
    }

    [Fact]
    public async Task Bao_cao_dem_pheu_thoi_gian_va_nguon_theo_pham_vi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var tbpNv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var (web, tuDen) = await DbAsync(host, async db =>
        {
            var web = await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.NguonTuyenDung, "WEBSITE");
            var tuDen = await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.NguonTuyenDung, "TU_DEN");
            var p = await TuyenDungMau.ThemPhieuAsync(db, soLuong: 3, tuyChinh: x =>
            {
                x.SoDaTiepNhan = 1;
                x.NgayDuyet = new DateTime(2026, 12, 2, 3, 0, 0, DateTimeKind.Utc);
            });
            await TuyenDungMau.ThemHoSoAsync(db, p.Id);
            await TuyenDungMau.ThemHoSoAsync(db, p.Id, H.PhongVan, h => h.NguonUngTuyenId = tuDen);
            await TuyenDungMau.ThemHoSoAsync(db, p.Id, H.DaTiepNhan, h =>
            {
                h.NhanVienId = tbpNv.Id;
                h.NgayKetThuc = new DateOnly(2026, 12, 12);
            });
            var hk = await TuyenDungMau.ThemPhieuAsync(db, "HK-BP", "HK-NVB");
            await TuyenDungMau.ThemHoSoAsync(db, hk.Id);
            return (web, tuDen);
        });

        await host.DangNhapHrAsync();
        var bc = await BaoCaoAsync(host);
        Assert.Equal(2, bc.PhieuDangTuyen.Count);
        Assert.Equal((2, 0, 1, 0, 1, 0), (bc.Pheu.SoMoi, bc.Pheu.SoSangLoc, bc.Pheu.SoPhongVan, bc.Pheu.SoDeNghi, bc.Pheu.SoNhanViec, bc.Pheu.SoKhongTuyen));
        Assert.Equal(10.0, bc.ThoiGianTuyenTrungBinhNgay); // 02/12 duyệt → 12/12 tiếp nhận
        Assert.Equal((3, 1), (bc.TheoNguon.Single(n => n.NguonUngTuyenId == web).SoHoSo, bc.TheoNguon.Single(n => n.NguonUngTuyenId == web).SoTiepNhan));

        await host.DangNhapTbpAsync(tbpNv.Id);
        bc = await BaoCaoAsync(host);
        var phieu = Assert.Single(bc.PhieuDangTuyen);
        Assert.Equal((3, 1, 2), (phieu.SoLuong, phieu.SoDaTiepNhan, phieu.SoConThieu));
        Assert.Equal(3, bc.TheoNguon.Sum(n => n.SoHoSo));
        Assert.Equal("KHOANG_NGAY_KHONG_HOP_LE", (await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<IBaoCaoTuyenDungService, BaoCaoTuyenDungDto>(host, s => s.BaoCaoAsync(HomNay, HomNay.AddDays(-1))))).Ma);
    }

    private static void KhongTuyen(HoSoTuyenDung h, int? lyDo, DateOnly ngayKetThuc, int? lyDoKhac = null)
    {
        h.LyDoKhongTuyenId = lyDo ?? lyDoKhac;
        h.NgayKetThuc = ngayKetThuc;
        h.SoCCCD = "001200000555";
        h.DiaChiThuongTru = "Huế";
    }

    private static Task<BaoCaoTuyenDungDto> BaoCaoAsync(SqliteTestHost host) =>
        VoiAsync<IBaoCaoTuyenDungService, BaoCaoTuyenDungDto>(host, s => s.BaoCaoAsync(new DateOnly(2026, 12, 1), HomNay));

    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> f) where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static async Task<T> DbAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}
