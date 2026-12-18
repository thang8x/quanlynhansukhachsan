using HotelHR.Application.Services.TaiKhoan;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader cho type TaiKhoan (đợt 2C).</summary>
public static class TaiKhoanDataLoaders
{
    [DataLoader]
    public static Task<ILookup<int, VaiTroTomTatDto>> VaiTroTheoTaiKhoanAsync(
        IReadOnlyList<int> dsTaiKhoanId, ITaiKhoanService service, CancellationToken ct)
        => service.VaiTroTheoTaiKhoanAsync(dsTaiKhoanId, ct);
}
