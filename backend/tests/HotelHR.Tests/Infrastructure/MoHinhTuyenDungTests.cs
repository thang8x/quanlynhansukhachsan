using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2E.1 – seed, CHECK/unique và view của 8 bảng tuyển dụng (module-2/03 §3.3, §4.3–4.5, §5).</summary>
public class MoHinhTuyenDungTests
{
    [Fact]
    public void Gia_tri_enum_khop_check_constraint_va_view()
    {
        // CK_HoSoTuyenDung_* và vw_TienDoTuyenDung dùng số cứng.
        Assert.Equal(6, (int)TrangThaiHoSoTuyenDung.DaTiepNhan);
        Assert.Equal(7, (int)TrangThaiHoSoTuyenDung.KhongTuyen);
        Assert.Equal([1, 2, 3, 4, 5], new[]
        {
            TrangThaiHoSoTuyenDung.Moi, TrangThaiHoSoTuyenDung.SangLoc, TrangThaiHoSoTuyenDung.PhongVan,
            TrangThaiHoSoTuyenDung.DeNghi, TrangThaiHoSoTuyenDung.NhanViec,
        }.Select(x => (int)x));
        // UX_DeNghiTuyenDung_MotDeNghiDangMo lọc TrangThai IN (1, 2, 3).
        Assert.Equal([1, 2, 3], new[] { TrangThaiDeNghi.Nhap, TrangThaiDeNghi.ChoDuyet, TrangThaiDeNghi.DaGui }.Select(x => (int)x));
        Assert.Equal(7, (int)LoaiThayDoiCongTac.TaiTuyen);
    }

    [Fact]
    public async Task Seed_quyen_ma_tran_danh_muc_va_tham_so_tuyen_dung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var quyen = await db.Quyen.Where(q => q.Id >= 45 && q.Id <= 48).OrderBy(q => q.Id).Select(q => q.Ma).ToListAsync();
        Assert.Equal([DanhSachQuyen.TuyenDungXem, DanhSachQuyen.TuyenDungDeXuat, DanhSachQuyen.TuyenDungQuanLy, DanhSachQuyen.TuyenDungDuyet], quyen);

        var maTran = await db.VaiTroQuyen.Where(v => v.QuyenId >= 45 && v.QuyenId <= 48).OrderBy(v => v.Id)
            .Select(v => new { v.Id, v.VaiTroId, v.QuyenId, v.PhamVi }).ToListAsync();
        // 03 §4.3 ghi 8 dòng nhưng ma trận "2T 3B 5T · 2T 3B · 2T · 5T" chỉ có 7 (Id 123–129).
        Assert.Equal(Enumerable.Range(123, 7), maTran.Select(x => x.Id));
        Assert.Contains(maTran, x => x is { VaiTroId: 3, QuyenId: 46, PhamVi: PhamViDuLieu.BoPhan });
        Assert.Contains(maTran, x => x is { VaiTroId: 5, QuyenId: 48, PhamVi: PhamViDuLieu.ToanKhachSan });

        var soMuc = await db.DanhMuc.Where(d => d.LoaiDanhMucId >= 8).GroupBy(d => d.LoaiDanhMuc.Ma)
            .Select(g => new { g.Key, SoMuc = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.SoMuc);
        Assert.Equal(9, soMuc[MaLoaiDanhMuc.NguonTuyenDung]);
        Assert.Equal(11, soMuc[MaLoaiDanhMuc.LyDoKhongTuyen]);
        Assert.Equal(6, soMuc[MaLoaiDanhMuc.TieuChiPhongVan]);
        foreach (var (loai, ma) in MaDanhMucHeThong.KhongNgungDuoc)
            Assert.True(await db.DanhMuc.AnyAsync(d => d.LoaiDanhMuc.Ma == loai && d.Ma == ma));

        Assert.True(await db.ThamSoHeThong.AnyAsync(t => t.Ma == MaThamSo.TuyenDungThoiHanLuuThang && t.GiaTri == "12"));
    }

    [Fact]
    public async Task Check_constraint_ho_so_tuyen_dung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var phieuId = await ChayAsync(host, async db => (await TuyenDungMau.ThemPhieuAsync(db)).Id);

        // Chưa đồng ý xử lý dữ liệu.
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db =>
            TuyenDungMau.ThemHoSoAsync(db, phieuId, tuyChinh: h => h.DongYXuLyDuLieu = false)));
        // Lý do không tuyển khi chưa ở trạng thái KhongTuyen.
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, async db =>
        {
            var lyDo = await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.LyDoKhongTuyen, MaDanhMucHeThong.TuChoiDeNghi);
            return await TuyenDungMau.ThemHoSoAsync(db, phieuId, tuyChinh: h => h.LyDoKhongTuyenId = lyDo);
        }));
        // Đã tiếp nhận mà chưa có NV.
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db =>
            TuyenDungMau.ThemHoSoAsync(db, phieuId, TrangThaiHoSoTuyenDung.DaTiepNhan)));
        // Hợp lệ.
        await ChayAsync(host, db => TuyenDungMau.ThemHoSoAsync(db, phieuId));
    }

    [Fact]
    public async Task Check_constraint_phieu_nhu_cau()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db => TuyenDungMau.ThemPhieuAsync(db, soLuong: 51)));
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db =>
            TuyenDungMau.ThemPhieuAsync(db, tuyChinh: p => p.SoDaTiepNhan = 3)));
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db =>
            TuyenDungMau.ThemPhieuAsync(db, tuyChinh: p => { p.LuongDuKienTu = 9_000_000; p.LuongDuKienDen = 8_000_000; })));
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db =>
            TuyenDungMau.ThemPhieuAsync(db, tuyChinh: p => p.NgayCanCo = p.NgayLap.AddDays(-1))));
    }

    [Fact]
    public async Task Moi_ho_so_chi_mot_de_nghi_dang_mo()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var hoSoId = await ChayAsync(host, async db =>
            (await TuyenDungMau.ThemHoSoAsync(db, (await TuyenDungMau.ThemPhieuAsync(db)).Id, TrangThaiHoSoTuyenDung.DeNghi)).Id);

        await ChayAsync(host, db => ThemDeNghiAsync(db, hoSoId, 1, TrangThaiDeNghi.DaHuy));
        await ChayAsync(host, db => ThemDeNghiAsync(db, hoSoId, 2, TrangThaiDeNghi.Nhap));
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db => ThemDeNghiAsync(db, hoSoId, 3, TrangThaiDeNghi.DaGui)));
    }

    [Fact]
    public async Task Lich_su_xu_ly_dung_mot_doi_tuong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var (phieuId, hoSoId) = await ChayAsync(host, async db =>
        {
            var p = await TuyenDungMau.ThemPhieuAsync(db);
            return (p.Id, (await TuyenDungMau.ThemHoSoAsync(db, p.Id)).Id);
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db => ThemLichSuAsync(db, phieuId, hoSoId)));
        await Assert.ThrowsAsync<DbUpdateException>(() => ChayAsync(host, db => ThemLichSuAsync(db, null, null)));
        await ChayAsync(host, db => ThemLichSuAsync(db, phieuId, null));
    }

    [Fact]
    public async Task View_tien_do_dem_pheu_theo_trang_thai_bo_qua_ho_so_da_xoa()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var phieuId = await ChayAsync(host, async db =>
        {
            var p = await TuyenDungMau.ThemPhieuAsync(db);
            await TuyenDungMau.ThemHoSoAsync(db, p.Id);
            await TuyenDungMau.ThemHoSoAsync(db, p.Id);
            await TuyenDungMau.ThemHoSoAsync(db, p.Id, TrangThaiHoSoTuyenDung.PhongVan);
            await TuyenDungMau.ThemHoSoAsync(db, p.Id, TrangThaiHoSoTuyenDung.NhanViec);
            var xoa = await TuyenDungMau.ThemHoSoAsync(db, p.Id);
            db.HoSoTuyenDung.Remove(xoa); // xóa mềm qua interceptor
            await db.SaveChangesAsync();
            await TuyenDungMau.ThemPhieuAsync(db, trangThai: TrangThaiPhieuNhuCau.Nhap); // phiếu không hồ sơ
            return p.Id;
        });

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var dong = await db.TienDoTuyenDung.SingleAsync(v => v.PhieuNhuCauTuyenDungId == phieuId);
        Assert.Equal((2, 0, 1, 0, 1, 0), (dong.SoMoi, dong.SoSangLoc, dong.SoPhongVan, dong.SoDeNghi, dong.SoNhanViec, dong.SoKhongTuyen));
        Assert.Equal("Lễ tân", dong.TenBoPhan);
        Assert.Equal(TrangThaiPhieuNhuCau.DangTuyen, dong.TrangThai);
        Assert.Equal(2, await db.TienDoTuyenDung.CountAsync());
    }

    private static Task ThemDeNghiAsync(AppDbContext db, int hoSoId, int lan, TrangThaiDeNghi trangThai)
    {
        db.DeNghiTuyenDung.Add(new DeNghiTuyenDung
        {
            HoSoTuyenDungId = hoSoId, LanDeNghi = lan, BoPhanId = 2, ChucDanhId = 1,
            LoaiHinhLamViec = LoaiHinhLamViec.ToanThoiGian, NhomLaoDong = NhomLaoDong.XoayCa,
            LuongThuViec = 6_000_000, LuongChinhThuc = 7_000_000, SoNgayThuViec = 30,
            NgayVaoLamDuKien = new DateOnly(2027, 1, 5), HanPhanHoi = new DateOnly(2026, 12, 30), TrangThai = trangThai,
        });
        return db.SaveChangesAsync();
    }

    private static Task ThemLichSuAsync(AppDbContext db, int? phieuId, int? hoSoId)
    {
        db.LichSuXuLyTuyenDung.Add(new LichSuXuLyTuyenDung
        {
            PhieuNhuCauTuyenDungId = phieuId, HoSoTuyenDungId = hoSoId, HanhDong = HanhDongTuyenDung.Tao,
            TrangThaiSau = 1, ThoiDiem = DateTime.UtcNow,
        });
        return db.SaveChangesAsync();
    }

    private static async Task<T> ChayAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> thaoTac)
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static async Task ChayAsync(SqliteTestHost host, Func<AppDbContext, Task> thaoTac)
    {
        await using var scope = host.CreateScope();
        await thaoTac(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}
