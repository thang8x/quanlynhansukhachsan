using HotelHR.Application.Common;
using HotelHR.Application.Services.BangCongThang;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.DonNghiMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5D.1–B5D.4 – tổng hợp, xác nhận, chốt hợp nhất, mở khóa, đối soát (07 TC-BC-04…12).</summary>
public class BangCongServiceTests
{
    private const int Nam = 2027, Thang = 3, CaHc = 1;
    private static readonly DateOnly HanXacNhan = new(2027, 4, 2);

    private static readonly (string, PhamViDuLieu)[] QuyenHrBc =
    [
        (DanhSachQuyen.BangCongXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.BangCongChot, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.BangCongMoKhoa, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.DonXem, PhamViDuLieu.ToanKhachSan),
    ];
    private static readonly (string, PhamViDuLieu)[] QuyenTbpBc =
        [(DanhSachQuyen.BangCongXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.BangCongXacNhan, PhamViDuLieu.BoPhan)];

    private static async Task<(SqliteTestHost Host, Vai Tbp, Vai Hr, Vai Khac)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.DatHomNay(HanXacNhan);
        var tbp = await TaoVaiAsync(host, "TBP HCNS", "HCNS", "HCNS-CV", Nam, QuyenTbpBc);
        var hr = await TaoVaiAsync(host, "HR", "HCNS", "HCNS-CV", Nam, QuyenHrBc);
        var khac = await TaoVaiAsync(host, "NV buồng", "HK-BP", "HK-NVB", Nam, QuyenNv);
        return (host, tbp, hr, khac);
    }

    private static Task<int> LichAsync(SqliteTestHost host, int nv, DateOnly ngay) => host.DocAsync(async db =>
    {
        var l = new LichLamViec { NhanVienId = nv, Ngay = ngay, CaId = CaHc, TrangThai = TrangThaiLich.DaCongBo };
        db.LichLamViec.Add(l);
        await db.SaveChangesAsync();
        return l.Id;
    });

    private static Task<T> GoiAsync<TS, T>(SqliteTestHost host, Vai ai, Func<TS, Task<T>> f) where TS : notnull
    {
        host.La(ai);
        return host.GoiAsync(f);
    }

    private static async Task<string> LoiAsync(Func<Task> f) => (await Assert.ThrowsAsync<LoiNghiepVuException>(f)).Ma;

    private static Task XacNhanAsync(SqliteTestHost host, Vai tbp, int boPhanId) =>
        GoiAsync<IBangCongService, int>(host, tbp, async s => { await s.XacNhanAsync(Nam, Thang, boPhanId, "OK"); return 0; });

    private static Task<IReadOnlyList<string>> ChotAsync(SqliteTestHost host, Vai hr, string? lyDo, bool xacNhan) =>
        GoiAsync<IChotKyService, IReadOnlyList<string>>(host, hr, s => s.ChotAsync(Nam, Thang, lyDo, xacNhan));

    private static Task<int> BoPhanAsync(SqliteTestHost host, int nv) =>
        host.DocAsync(db => db.NhanVien.Where(n => n.Id == nv).Select(n => n.BoPhanId).SingleAsync());

    [Fact]
    public async Task TC_BC_04_xac_nhan_lap_E8053_va_tu_huy_khi_du_lieu_doi()
    {
        var (host, tbp, _, khac) = await TaoAsync();
        var bp = await BoPhanAsync(host, tbp.NhanVienId);
        await XacNhanAsync(host, tbp, bp);
        Assert.Equal(MaLoiBangCong.BangCongDaXacNhan, await LoiAsync(() => XacNhanAsync(host, tbp, bp)));
        var bpKhac = await BoPhanAsync(host, khac.NhanVienId);
        Assert.Equal(PhamViDuLieuService.MaLoiKhongDuQuyen,
            await LoiAsync(() => XacNhanAsync(host, tbp, bpKhac)));
        Assert.True(await host.DocAsync(db => db.BangCong.AnyAsync(b => b.BoPhanId == bp && b.TrangThai == TrangThaiBangCong.DaXacNhan)));

        await GoiAsync<IHuyXacNhanBangCong, int>(host, tbp, async s =>
        {
            await s.HuyAsync([tbp.NhanVienId], new DateOnly(Nam, Thang, 10), new DateOnly(Nam, Thang, 10));
            return 0;
        });
        Assert.False(await host.DocAsync(db => db.XacNhanBangCongBoPhan.AnyAsync(x => x.BoPhanId == bp)));
        Assert.False(await host.DocAsync(db => db.BangCong.AnyAsync(b => b.TrangThai == TrangThaiBangCong.DaXacNhan)));
        await XacNhanAsync(host, tbp, bp); // xác nhận lại được sau khi hủy
    }

    [Fact]
    public async Task TC_BC_05_06_chot_truoc_han_E8051_sau_han_can_ly_do_va_mo_khoa()
    {
        var (host, _, hr, _) = await TaoAsync();
        await LichAsync(host, hr.NhanVienId, new DateOnly(Nam, Thang, 31));
        Assert.Equal(MaLoiBangCong.BoPhanChuaXacNhan, await LoiAsync(() => ChotAsync(host, hr, null, true)));

        host.DatHomNay(HanXacNhan.AddDays(1));
        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, await LoiAsync(() => ChotAsync(host, hr, null, true)));
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => ChotAsync(host, hr, "TBP nghỉ ốm", false));
        Assert.Equal(MaLoiBangCong.BangCongConCanhBao, loi.Ma);
        Assert.Contains(MaLoiBangCong.CanhBaoChung, loi.ChiTiet!);

        var canhBao = await ChotAsync(host, hr, "TBP nghỉ ốm", true);
        Assert.Contains(MaLoiBangCong.CanhBaoChung, canhBao);
        Assert.Equal(TrangThaiKyLuong.DaChotCong,
            await host.DocAsync(db => db.KyLuong.Where(k => k.Nam == Nam && k.Thang == Thang).Select(k => k.TrangThai).SingleAsync()));
        Assert.True(await host.DocAsync(db => db.LichLamViec.AllAsync(l => l.TrangThai == TrangThaiLich.DaKhoa)));
        Assert.True(await host.DocAsync(db => db.BangCong.AllAsync(b => b.TrangThai == TrangThaiBangCong.DaChot)));
        Assert.Equal(MaLoiNghiPhep.DonSaiTrangThai, await LoiAsync(() => ChotAsync(host, hr, "lại", true)));

        Assert.Equal(MaLoiNghiPhep.LyDoBatBuoc, await LoiAsync(() =>
            GoiAsync<IChotKyService, int>(host, hr, async s => { await s.MoKhoaAsync(Nam, Thang, " "); return 0; })));
        await GoiAsync<IChotKyService, int>(host, hr, async s => { await s.MoKhoaAsync(Nam, Thang, "Sửa công"); return 0; });
        Assert.True(await host.DocAsync(db => db.LichLamViec.AllAsync(l => l.TrangThai == TrangThaiLich.DaCongBo)));
        Assert.True(await host.DocAsync(db => db.BangCong.AllAsync(b => b.TrangThai == TrangThaiBangCong.Nhap)));
    }

    [Fact]
    public async Task TC_BC_05_con_don_doi_ca_cho_thi_E8050()
    {
        var (host, _, hr, _) = await TaoAsync();
        var lich = await LichAsync(host, hr.NhanVienId, new DateOnly(Nam, Thang, 20));
        await host.DocAsync(async db =>
        {
            db.DonDoiCa.Add(new DonDoiCa
            {
                Loai = LoaiDon.DoiCa, NhanVienId = hr.NhanVienId, LichLamViecId = lich, NgayGui = DateTime.UtcNow,
                TrangThai = TrangThaiDon.ChoDuyet,
            });
            return await db.SaveChangesAsync();
        });
        Assert.Equal(MaLoiBangCong.ConDonCaChamCongCho, await LoiAsync(() => ChotAsync(host, hr, null, true)));
    }

    [Fact]
    public async Task TC_BC_11_12_doi_soat_DS01_thieu_ngay_cong_va_trang_thai_ky()
    {
        var (host, tbp, hr, _) = await TaoAsync();
        await LichAsync(host, hr.NhanVienId, new DateOnly(Nam, Thang, 15));
        var ds = await GoiAsync<IBangCongTruyVanService, IReadOnlyList<DongDoiSoatDto>>(host, hr, s => s.DoiSoatAsync(Nam, Thang, null, true));
        var ds01 = Assert.Single(ds);
        Assert.Equal((DoiSoatBangCong.DS01, hr.NhanVienId, "E8054"), (ds01.Ma, ds01.NhanVienId!.Value, ds01.MaThongBao));

        var tt = await GoiAsync<IBangCongTruyVanService, TrangThaiBangCongKyDto>(host, tbp, s => s.TrangThaiAsync(Nam, Thang));
        Assert.Equal(HanXacNhan, tt.HanXacNhan);
        Assert.Single(tt.BoPhan); // TBP chỉ thấy bộ phận mình
        Assert.Contains(tt.DieuKienChot, d => d.Ma == DoiSoatBangCong.DS01 && !d.Dat && d.Chan);
        var dong = await GoiAsync<IBangCongTruyVanService, IReadOnlyList<DongBangCongDto>>(host, tbp,
            s => s.DanhSachAsync(Nam, Thang, null, null, false));
        Assert.Equal(2, dong.Count);
        Assert.All(dong, d => Assert.Equal(23m, d.CongChuan)); // BO tháng 3/2027: 23 ngày T2–T6
    }
}
