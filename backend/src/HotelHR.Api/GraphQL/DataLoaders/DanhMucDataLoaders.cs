using HotelHR.Application.Services.DanhMucChung;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader tránh N+1 khi nhiều bản ghi cùng tham chiếu tỉnh thành (04 §1).</summary>
public static class DanhMucDataLoaders
{
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, TinhThanhDto>> TinhThanhTheoIdAsync(
        IReadOnlyList<int> dsId, ITinhThanhService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);
}
