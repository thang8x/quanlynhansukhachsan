using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Jobs;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4B.3 – <see cref="CapPhepService"/> và <see cref="NghiPhepHangNgayJob"/> trên CSDL (TC-PN-01..05).</summary>
public class CapPhepServiceTests
{
    private static async Task<KetQuaCapPhepDto> CapAsync(SqliteTestHost host, int nam, int? nvId = null)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ICapPhepService>().CapPhepAsync(nam, nvId);
    }

    private static async Task<List<SoDuNghi>> SoAsync(SqliteTestHost host, int nvId)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().SoDuNghi.AsNoTracking()
            .Where(x => x.NhanVienId == nvId).OrderBy(x => x.NgayHieuLuc).ThenBy(x => x.Id).ToListAsync();
    }

    [Fact]
    public async Task TC_PN_01_cap_du_nam_tao_ky_va_chay_lai_khong_trung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", tuyChinh: n => n.NgayVaoLam = new DateOnly(2024, 1, 2));
        host.DatHomNay(new DateOnly(2027, 1, 1));

        var kq = await CapAsync(host, 2027, nv.Id);
        Assert.Equal(1, kq.SoNhanVienDuocCap);
        var bt = Assert.Single(await SoAsync(host, nv.Id));
        Assert.Equal(("CAP:2027", LoaiButToanNghi.CapPhep, 2027, new DateOnly(2028, 3, 31)),
            (bt.MaNguon, bt.LoaiButToan, bt.NamPhep!.Value, bt.NgayHetHan!.Value));

        await using (var scope = host.CreateScope())
        {
            var ky = await scope.ServiceProvider.GetRequiredService<AppDbContext>().KyPhepNam.SingleAsync(k => k.Nam == 2027);
            Assert.Equal((TrangThaiKyPhep.Mo, new DateOnly(2028, 3, 31)), (ky.TrangThai, ky.HanTon));
        }

        var lai = await CapAsync(host, 2027, nv.Id);
        Assert.Equal((0, 1), (lai.SoNhanVienDuocCap, lai.SoNhanVienBoQua));
        Assert.Single(await SoAsync(host, nv.Id));
    }

    [Fact]
    public async Task Dinh_muc_rieng_cua_NV_va_bo_qua_NV_da_nghi_viec()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var a = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", "A", n => n.SoNgayPhepNamRieng = 14);
        var b = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", "B", n => n.TrangThai = TrangThaiNhanVien.DaNghiViec);
        host.DatHomNay(new DateOnly(2027, 1, 5));

        await CapAsync(host, 2027);

        Assert.Equal(14m, Assert.Single(await SoAsync(host, a.Id)).SoLuong);
        Assert.Empty(await SoAsync(host, b.Id));
    }

    [Fact]
    public async Task TC_PN_04_thang_vao_lam_duoi_nua_thang_khong_tich_luy()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        // BO, vào T7 25/07/2026: tháng 7 chỉ còn 5 / 23 ngày làm việc < 50%.
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", tuyChinh: n =>
        {
            n.NgayVaoLam = new DateOnly(2026, 7, 25);
            n.NhomLaoDong = NhomLaoDong.BO;
            n.TrangThai = TrangThaiNhanVien.ThuViec;
        });
        host.DatHomNay(new DateOnly(2027, 1, 2));

        await CapAsync(host, 2026, nv.Id);

        var so = await SoAsync(host, nv.Id);
        Assert.Equal(["TL:2026-08", "TL:2026-09", "TL:2026-10", "TL:2026-11", "TL:2026-12"], so.Select(x => x.MaNguon));
        Assert.Equal(5m, so.Sum(x => x.SoLuong));
    }

    [Fact]
    public async Task TC_PN_05_job_chay_qua_hai_nam_tich_luy_roi_cap_phan_con_lai()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var nv = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", tuyChinh: n =>
        {
            n.NgayVaoLam = new DateOnly(2026, 7, 15);
            n.NhomLaoDong = NhomLaoDong.BO;
        });

        host.DatHomNay(new DateOnly(2026, 12, 17));
        await NghiPhepHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default);
        Assert.Equal(5, (await SoAsync(host, nv.Id)).Count); // T7–T11

        host.DatHomNay(new DateOnly(2027, 1, 1));
        await NghiPhepHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default);
        var so2026 = (await SoAsync(host, nv.Id)).Where(x => x.NamPhep == 2026).ToList();
        Assert.Equal(6m, so2026.Sum(x => x.SoLuong)); // TC-PN-03

        host.DatHomNay(new DateOnly(2027, 7, 20));
        var kq = await NghiPhepHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default);
        await NghiPhepHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default); // chạy lại
        var so2027 = (await SoAsync(host, nv.Id)).Where(x => x.NamPhep == 2027).ToList();
        Assert.Equal(1, kq.SoNhanVienDuocCap);
        Assert.Equal(6, so2027.Count(x => x.MaNguon!.StartsWith("TL:", StringComparison.Ordinal))); // T1–T6
        Assert.Contains(so2027, x => x.MaNguon == "CAP:2027" && x.SoLuong == 5m);
        Assert.Equal(11m, so2027.Sum(x => x.SoLuong));
    }

    [Fact]
    public async Task Job_dem_ky_qua_han_ton_chua_chot()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await NghiPhepMau.ThemKyPhepAsync(host, 2025, TrangThaiKyPhep.DaChotNam);
        var kl = await NghiPhepMau.ThemKyLuongAsync(host, 2025, 4, TrangThaiKyLuong.DaKhoa);
        await NghiPhepMau.ThemKyPhepAsync(host, 2024, TrangThaiKyPhep.DaChotTon, kyLuongQuyDoiId: kl.Id);
        host.DatHomNay(new DateOnly(2026, 4, 2));

        var kq = await NghiPhepHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default);

        Assert.Equal(1, kq.SoKyTonQuaHan);
    }
}
