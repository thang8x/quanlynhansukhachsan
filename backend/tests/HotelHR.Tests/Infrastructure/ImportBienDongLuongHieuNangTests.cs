using static HotelHR.Tests.Infrastructure.ImportBienDongLuongServiceTests;

namespace HotelHR.Tests.Infrastructure;

/// <summary>
/// Collection hiệu năng: xUnit chạy các collection <c>DisableParallelization</c> SAU khi nhóm song song xong ⇒
/// phép đo thời gian không bị các test khác tranh CPU (review 6A M-01). Lọc riêng: <c>--filter Category=Perf</c>.
/// </summary>
[CollectionDefinition(Ten, DisableParallelization = true)]
public sealed class HieuNangCollection
{
    public const string Ten = "HieuNang";
}

/// <summary>06 B6A-3 / 07 P5: import 2.000 dòng (SQLite in-memory – mốc thô; đo chuẩn trên SQL Server: RT-6A-02).</summary>
[Collection(HieuNangCollection.Ten)]
[Trait("Category", "Perf")]
public class ImportBienDongLuongHieuNangTests
{
    [Fact]
    public async Task TC_IMP_05_hai_nghin_dong_duoi_5_giay()
    {
        var (host, ky, ma) = await DungAsync();
        await using var _ = host;
        var dong = Enumerable.Range(1, 2000).Select(i => new[] { ma, "THUONG", (1000 + i).ToString(), "", "" }).ToArray();
        var tep = Tep(dong);

        var dongHo = System.Diagnostics.Stopwatch.StartNew();
        var kq = await ImportAsync(host, ky, tep);
        dongHo.Stop();

        Assert.Equal((2000, true), (kq.SoDongHopLe, kq.DaGhi));
        Assert.True(dongHo.Elapsed < TimeSpan.FromSeconds(5), $"Import 2.000 dòng mất {dongHo.Elapsed.TotalSeconds:F1} s");
    }
}
