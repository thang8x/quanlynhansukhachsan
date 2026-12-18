using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Application.Services.ToChuc;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader quyết định & chức vụ (2D).</summary>
public static class QuyetDinhDataLoaders
{
    /// <summary>Mức phụ cấp đã che theo quyền trong service (D4).</summary>
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, ChucVuDto>> ChucVuTheoIdAsync(
        IReadOnlyList<int> dsId, IChucVuService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, BoNhiemChucVuDto>> ChucVuHienTaiTheoNhanVienAsync(
        IReadOnlyList<int> dsNhanVienId, IQuyetDinhTruyVanService service, CancellationToken ct)
        => service.ChucVuHienTaiAsync(dsNhanVienId, ct);
}
