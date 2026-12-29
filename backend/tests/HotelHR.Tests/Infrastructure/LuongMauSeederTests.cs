using HotelHR.Application.Services.Luong.TinhLuong;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.LuongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>Seed kỳ lương mẫu đã chốt công (đợt 6B – dữ liệu cho E2E-M6-05..07): idempotent và tính lương được ngay.</summary>
public class LuongMauSeederTests
{
    private static async Task<SqliteTestHost> HostDaSeedAsync()
    {
        var cfg = TaiKhoanDemo.CauHinh();
        cfg["Seed:DuLieuMau"] = "True";
        var host = await SqliteTestHost.CreateAsync(cauHinhThem: cfg);
        for (var i = 0; i < 2; i++)
        {
            await using var scope = host.CreateScope();
            await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync(true);
        }
        return host;
    }

    [Fact]
    public async Task Seed_hai_lan_tao_mot_ky_da_chot_cong_va_tinh_luong_duoc()
    {
        await using var host = await HostDaSeedAsync();
        var ky = await ChamCongMau.DbAsync(host, db => db.KyLuong.Where(k => k.TrangThai == TrangThaiKyLuong.DaChotCong)
            .Select(k => new { k.Id, SoCong = db.BangCong.Count(b => b.KyLuongId == k.Id) }).ToListAsync());
        var k = Assert.Single(ky);
        Assert.True(k.SoCong >= 3);

        host.CurrentUser.DangNhapKeToan();
        var kq = await ChamCongMau.GoiAsync<ITinhLuongService, TomTatTinhLuongDto>(host, s => s.TinhLuongThangAsync(new(k.Id, null)));
        Assert.Equal(k.SoCong, kq.SoNhanVien);
        Assert.True(kq.TongThucLinh > 0);
        Assert.Equal(0, kq.SoCanhBaoChan);
    }
}
