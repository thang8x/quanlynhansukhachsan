using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Jobs;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5B.3 – job ca &amp; chấm công bước 1: từ ngày LICH_HC_NGAY_SINH sinh lịch HC tháng sau (module-5/02 §10).</summary>
public class CaChamCongJobTests
{
    [Fact]
    public async Task Truoc_ngay_20_khong_sinh_tu_ngay_20_sinh_thang_sau_va_chay_lai_an_toan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var bo = await NhanVienMau.ThemAsync(host, "HCNS", "HCNS-CV", "NV BO", n => n.NhomLaoDong = NhomLaoDong.BO);
        var scope = host.Services.GetRequiredService<IServiceScopeFactory>();

        host.Time.Now = new DateTimeOffset(2027, 1, 19, 3, 0, 0, TimeSpan.Zero);
        Assert.Equal(0, (await CaChamCongHangNgayJob.ChayAsync(scope, default)).SoDongLichHanhChinh);

        host.Time.Now = new DateTimeOffset(2027, 1, 20, 3, 0, 0, TimeSpan.Zero);
        Assert.Equal(28, (await CaChamCongHangNgayJob.ChayAsync(scope, default)).SoDongLichHanhChinh); // tháng 2/2027
        Assert.Equal(0, (await CaChamCongHangNgayJob.ChayAsync(scope, default)).SoDongLichHanhChinh);

        await using var s = host.CreateScope();
        var db = s.ServiceProvider.GetRequiredService<AppDbContext>();
        var lich = await db.LichLamViec.Where(l => l.NhanVienId == bo.Id).ToListAsync();
        Assert.All(lich, l => Assert.Equal((TrangThaiLich.DaCongBo, NguonLich.HanhChinh), (l.TrangThai, l.Nguon)));
        Assert.Equal(20, lich.Count(l => l.CaId == 1)); // 20 ngày T2–T6 của tháng 2/2027
    }
}
