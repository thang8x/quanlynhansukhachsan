using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.ToChuc;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader tổ chức & thẻ nhân viên (module-2/04 §1) – gom truy vấn theo lô, tránh N+1.</summary>
public static class ToChucDataLoaders
{
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, BoPhanDto>> BoPhanTheoIdAsync(
        IReadOnlyList<int> dsId, IBoPhanService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, NhanVienTomTatDto>> NhanVienTomTatTheoIdAsync(
        IReadOnlyList<int> dsId, INhanVienTomTatService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);
}
