using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Jobs;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.QuyetDinhMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>3E – job hết hạn HĐ (TC-JOB) và sinh biến động BHXH từ HĐ / phụ lục / QĐ thôi việc (TC-BH).</summary>
public class HopDongHangNgayBaoHiemTests
{
    private static readonly DateOnly DauThangNay = new(2026, 12, 1);

    private static async Task<SqliteTestHost> HostAsync()
    {
        var host = await HopDongMau.TaoHostAsync();
        await HopDongMau.DangNhapAsync(host, "hr.bh", null,
            (DanhSachQuyen.QuyetDinhXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.QuyetDinhQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.QuyetDinhKy, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.HopDongQuanLy, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.HopDongXemLuong, PhamViDuLieu.ToanKhachSan));
        return host;
    }

    private static Task<KetQuaKichHoatLoDto> JobAsync(SqliteTestHost host) =>
        HopDongHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default);

    private static async Task<T> DocAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static Task<List<BienDongBaoHiem>> BienDongAsync(SqliteTestHost host, int nvId) =>
        DocAsync(host, db => db.BienDongBaoHiem.AsNoTracking().Where(b => b.NhanVienId == nvId).OrderBy(b => b.Id).ToListAsync());

    private static Task<TrangThaiHopDong> TrangThaiAsync(SqliteTestHost host, int hdId) =>
        DocAsync(host, db => db.HopDong.Where(h => h.Id == hdId).Select(h => h.TrangThai).SingleAsync());

    private static async Task GhiAsync(SqliteTestHost host, Func<AppDbContext, Task> ghi)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await ghi(db);
        await db.SaveChangesAsync();
    }

    private static Task ThemBienDongAsync(SqliteTestHost host, int nvId, PhuongAnBaoHiem pa, DateOnly tuThang) =>
        GhiAsync(host, db =>
        {
            db.BienDongBaoHiem.Add(new BienDongBaoHiem
            {
                NhanVienId = nvId, PhuongAn = pa, TuThang = tuThang, TrangThai = TrangThaiBienDongBH.DaXacNhan,
            });
            return Task.CompletedTask;
        });

    [Fact] // TC-JOB-01…03: hết hạn hôm qua ⇒ HET_HAN; hết hạn hôm nay / KXĐTH giữ nguyên; chạy lại không đổi; không sinh BH
    public async Task Job_chuyen_het_han_dung_ngay_va_chay_lai_an_toan()
    {
        await using var host = await HostAsync();
        var (a, b, c) = (await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV"),
            await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV"), await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV"));
        var homQua = await HopDongMau.ThemHopDongAsync(host, a, LoaiHopDong.XacDinhThoiHan,
            new DateOnly(2026, 1, 1), HomNay.AddDays(-1), TrangThaiHopDong.HieuLuc);
        var homNay = await HopDongMau.ThemHopDongAsync(host, b, LoaiHopDong.XacDinhThoiHan,
            new DateOnly(2026, 1, 1), HomNay, TrangThaiHopDong.HieuLuc);
        var kxd = await HopDongMau.ThemHopDongAsync(host, c, LoaiHopDong.KhongXacDinhThoiHan,
            new DateOnly(2026, 1, 1), null, TrangThaiHopDong.HieuLuc);

        Assert.Equal(new KetQuaKichHoatLoDto(1, 0), await JobAsync(host));
        Assert.Equal(new KetQuaKichHoatLoDto(0, 0), await JobAsync(host));

        Assert.Equal((TrangThaiHopDong.HetHan, TrangThaiHopDong.HieuLuc, TrangThaiHopDong.HieuLuc),
            (await TrangThaiAsync(host, homQua), await TrangThaiAsync(host, homNay), await TrangThaiAsync(host, kxd)));
        Assert.Equal(1, await DocAsync(host, db => db.LichSuXuLyHopDong.CountAsync(l => l.HopDongId == homQua
            && l.HanhDong == HanhDongHopDong.HetHan)));
        Assert.Equal(0, await DocAsync(host, db => db.BienDongBaoHiem.CountAsync()));
        Assert.Equal(TrangThaiNhanVien.ChinhThuc,
            await DocAsync(host, db => db.NhanVien.Where(n => n.Id == a.Id).Select(n => n.TrangThai).SingleAsync()));
    }

    [Fact] // TC-BH-01: NV chưa đóng, kích hoạt HĐ XĐTH ⇒ TANG_MOI từ tháng hiệu lực; chạy lại không trùng
    public async Task Kich_hoat_hop_dong_dau_tien_sinh_tang_moi()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hd = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan,
            new DateOnly(2026, 12, 10), new DateOnly(2027, 12, 9), TrangThaiHopDong.DaKy);

        Assert.Equal(new KetQuaKichHoatLoDto(1, 0), await JobAsync(host));
        await HopDongMau.DungAsync<IKyHopDongService, int>(host, async s => { await s.KichHoatTuDongAsync(hd); return 0; });

        var bd = Assert.Single(await BienDongAsync(host, nv.Id));
        Assert.Equal((PhuongAnBaoHiem.TangMoi, DauThangNay, (decimal?)9_000_000m, (int?)hd, TrangThaiBienDongBH.ChoKeKhai),
            (bd.PhuongAn, bd.TuThang, bd.LuongDongMoi, bd.HopDongId, bd.TrangThai));
    }

    [Fact] // TC-BH-02: đã từng báo giảm ⇒ TANG_LAI
    public async Task Da_tung_bao_giam_sinh_tang_lai()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await ThemBienDongAsync(host, nv.Id, PhuongAnBaoHiem.TangMoi, new DateOnly(2025, 1, 1));
        await ThemBienDongAsync(host, nv.Id, PhuongAnBaoHiem.Giam, new DateOnly(2025, 6, 1));
        await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan,
            HomNay, HomNay.AddYears(1), TrangThaiHopDong.DaKy);

        await JobAsync(host);

        Assert.Equal(PhuongAnBaoHiem.TangLai, (await BienDongAsync(host, nv.Id)).Last().PhuongAn);
    }

    [Fact] // TC-BH-05: thử việc (tham số false) và thời vụ < 1 tháng ⇒ không sinh; tham số true ⇒ TANG_MOI
    public async Task Thu_viec_va_thoi_vu_ngan_theo_dien_dong()
    {
        await using var host = await HostAsync();
        var tv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var tvu = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await HopDongMau.ThemHopDongAsync(host, tv, LoaiHopDong.ThuViec, HomNay, HomNay.AddDays(29), TrangThaiHopDong.DaKy);
        await HopDongMau.ThemHopDongAsync(host, tvu, LoaiHopDong.ThoiVu, HomNay, HomNay.AddDays(19), TrangThaiHopDong.DaKy);

        Assert.Equal(new KetQuaKichHoatLoDto(2, 0), await JobAsync(host));
        Assert.Empty(await BienDongAsync(host, tv.Id));
        Assert.Empty(await BienDongAsync(host, tvu.Id));

        await GhiAsync(host, async db =>
            (await db.ThamSoHeThong.SingleAsync(t => t.Ma == MaThamSo.HdThuViecDongBh)).GiaTri = "true");
        var tv2 = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await HopDongMau.ThemHopDongAsync(host, tv2, LoaiHopDong.ThuViec, HomNay, HomNay.AddDays(29), TrangThaiHopDong.DaKy);
        await JobAsync(host);
        Assert.Equal(PhuongAnBaoHiem.TangMoi, Assert.Single(await BienDongAsync(host, tv2.Id)).PhuongAn);
    }

    [Fact] // TC-BH-06: thử việc (không đóng) → HĐ chính thức ⇒ TANG_MOI
    public async Task Thu_viec_sang_chinh_thuc_sinh_tang_moi()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var tv = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.ThuViec,
            new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 30), TrangThaiHopDong.HieuLuc);
        var ct = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan,
            HomNay, HomNay.AddYears(1), TrangThaiHopDong.DaKy, truoc: tv, coBan: 12_000_000m);

        await JobAsync(host);

        Assert.Equal(TrangThaiHopDong.ChamDut, await TrangThaiAsync(host, tv));
        var bd = Assert.Single(await BienDongAsync(host, nv.Id));
        Assert.Equal((PhuongAnBaoHiem.TangMoi, (decimal?)12_000_000m, (int?)ct), (bd.PhuongAn, bd.LuongDongMoi, bd.HopDongId));
    }

    [Fact] // TC-BH-03, 07: HĐ kế tiếp đổi lương BH + chức danh khi đang đóng ⇒ 2 dòng điều chỉnh
    public async Task Hop_dong_ke_tiep_doi_luong_va_chuc_danh_sinh_hai_dong()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await ThemBienDongAsync(host, nv.Id, PhuongAnBaoHiem.TangMoi, new DateOnly(2026, 1, 1));
        var cu = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31), TrangThaiHopDong.HieuLuc);
        var moi = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan,
            HomNay, HomNay.AddYears(1), TrangThaiHopDong.DaKy, truoc: cu, coBan: 11_000_000m);
        var (cdMoi, tenCd) = await DocAsync(host, async db => await db.ChucDanh.Where(c => c.Id != nv.ChucDanhId)
            .Select(c => new ValueTuple<int, string>(c.Id, c.Ten)).FirstAsync());
        await GhiAsync(host, async db => (await db.HopDong.SingleAsync(h => h.Id == moi)).ChucDanhId = cdMoi);

        await JobAsync(host);

        var ds = (await BienDongAsync(host, nv.Id)).Where(b => b.HopDongId == moi).ToList();
        Assert.Equal(2, ds.Count);
        var luong = ds.Single(b => b.PhuongAn == PhuongAnBaoHiem.DieuChinhMucDong);
        Assert.Equal(((decimal?)9_000_000m, (decimal?)11_000_000m, DauThangNay), (luong.LuongDongCu, luong.LuongDongMoi, luong.TuThang));
        Assert.Equal(tenCd, ds.Single(b => b.PhuongAn == PhuongAnBaoHiem.DieuChinhChucDanh).ChucDanhMoi);
    }

    [Fact] // TC-BH-04: phụ lục tăng lương BH 9 → 10 triệu khi đang đóng ⇒ DIEU_CHINH_MUC_DONG
    public async Task Phu_luc_doi_luong_bao_hiem_sinh_dieu_chinh()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await ThemBienDongAsync(host, nv.Id, PhuongAnBaoHiem.TangMoi, new DateOnly(2026, 1, 1));
        var hd = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31), TrangThaiHopDong.HieuLuc);
        var pl = new PhuLucHopDong
        {
            HopDongId = hd, SoPhuLuc = "PL-BH-01", SoThuTu = 1, NgayKy = HomNay, NgayHieuLuc = HomNay,
            TrangThai = TrangThaiHopDong.DaKy, LuongCoBanMoi = 10_000_000m, LuongDongBaoHiemMoi = 10_000_000m,
        };
        await GhiAsync(host, db => { db.PhuLucHopDong.Add(pl); return Task.CompletedTask; });

        Assert.Equal(new KetQuaKichHoatLoDto(1, 0), await JobAsync(host));

        var bd = (await BienDongAsync(host, nv.Id)).Single(b => b.PhuLucHopDongId == pl.Id);
        Assert.Equal((PhuongAnBaoHiem.DieuChinhMucDong, (decimal?)9_000_000m, (decimal?)10_000_000m, DauThangNay),
            (bd.PhuongAn, bd.LuongDongCu, bd.LuongDongMoi, bd.TuThang));
    }

    [Theory] // TC-BH-08: QĐ thôi việc khi đang đóng ⇒ GIAM từ tháng sau (cả khi HĐ đã hết hạn); không đóng ⇒ không sinh
    [InlineData(TrangThaiHopDong.HieuLuc, true)]
    [InlineData(TrangThaiHopDong.HetHan, true)]
    [InlineData(TrangThaiHopDong.HieuLuc, false)]
    public async Task Qd_thoi_viec_sinh_giam_thang_sau(TrangThaiHopDong ttHd, bool dangDong)
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        if (dangDong) await ThemBienDongAsync(host, nv.Id, PhuongAnBaoHiem.TangMoi, new DateOnly(2026, 1, 1));
        var den = ttHd == TrangThaiHopDong.HetHan ? new DateOnly(2026, 12, 10) : new DateOnly(2027, 12, 31);
        await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, new DateOnly(2026, 1, 1), den, ttHd);
        var lyDo = await IdAsync(host, "LyDoNghiViec", "");

        var qd = await LapVaKyAsync(host, LoaiQuyetDinh.ThoiViec, nv.Id, ThongTin(HomNay, noiDung: "Nghỉ", lyDoNghiViecId: lyDo));
        await ApDungAsync(host, s => s.ApDungAsync(qd.Id, RV(qd)));
        await JobAsync(host);

        var giam = (await BienDongAsync(host, nv.Id)).Where(b => b.PhuongAn == PhuongAnBaoHiem.Giam).ToList();
        if (!dangDong) { Assert.Empty(giam); return; }
        var bd = Assert.Single(giam);
        Assert.Equal((new DateOnly(2027, 1, 1), (int?)qd.Id, (decimal?)9_000_000m), (bd.TuThang, bd.QuyetDinhId, bd.LuongDongCu));
    }
}
