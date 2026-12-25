using HotelHR.Application.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>D4F.1 – dữ liệu mẫu Module 4: ngày lễ, số dư đầu kỳ, nghỉ tuần xoay ca, đơn / phiếu tháng trước; chạy lặp không nhân bản.</summary>
public class NghiPhepMauSeederTests
{
    private static async Task<SqliteTestHost> HostDaSeedAsync(int soLan)
    {
        var cfg = TaiKhoanDemo.CauHinh();
        cfg["Seed:DuLieuMau"] = "true";
        var host = await SqliteTestHost.CreateAsync(cauHinhThem: cfg);
        for (var i = 0; i < soLan; i++)
        {
            await using var scope = host.CreateScope();
            await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync(true);
        }
        return host;
    }

    private static async Task<T> DocAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    [Fact]
    public async Task Seed_hai_lan_khong_nhan_ban()
    {
        await using var host = await HostDaSeedAsync(2);
        var nam = host.Services.GetRequiredService<TimeProvider>().HomNay().Year;

        Assert.True(await DocAsync(host, db => db.NgayLe.CountAsync(x => x.Ngay.Year == nam)) >= 4);
        Assert.True(await DocAsync(host, db => db.NgayLe.AnyAsync(x => x.Ngay == new DateOnly(nam + 1, 1, 1))));
        // 9 NV DEMO còn làm × (phép năm nay + tồn năm trước)
        Assert.Equal(18, await DocAsync(host, db => db.SoDuNghi.CountAsync(x => x.MaNguon!.StartsWith("DEMO:DAUKY:"))));
        Assert.Equal(3, await DocAsync(host, db => db.DonTu.CountAsync(d => d.LyDo == "Dữ liệu mẫu (DEMO)")));
        Assert.True(await DocAsync(host, db => db.NgayNghiTuanKhaiBao.CountAsync()) > 10);
        Assert.Equal(2, await DocAsync(host, db => db.KyPhepNam.CountAsync(k => k.Nam >= nam - 1)));
    }

    [Fact]
    public async Task So_du_mau_dung_cho_E2E()
    {
        await using var host = await HostDaSeedAsync(1);
        var nam = host.Services.GetRequiredService<TimeProvider>().HomNay().Year;
        var nvDemo = await DocAsync(host, db => db.NhanVien.Where(n => n.MaNhanVien == "DEMO01").Select(n => n.Id).SingleAsync());
        var phong = await DocAsync(host, db => db.NhanVien.Where(n => n.MaNhanVien == "DEMO04").Select(n => n.Id).SingleAsync());

        Assert.Equal(12m, (await DocAsync(host, db => db.SoDuNghi
            .Where(x => x.NhanVienId == nvDemo && x.LoaiQuy == LoaiQuyNghi.PhepNam && x.NamPhep == nam).Select(x => x.SoLuong).ToListAsync())).Sum());
        Assert.Equal(3m, (await DocAsync(host, db => db.SoDuNghi
            .Where(x => x.NhanVienId == phong && x.LoaiQuy == LoaiQuyNghi.NghiBu).Select(x => x.SoLuong).ToListAsync())).Sum());
        Assert.Equal(2, await DocAsync(host, db => db.PhieuOT.CountAsync(p => p.DaXacNhanGio && p.PhanDoan.Count == 1)));
    }
}
