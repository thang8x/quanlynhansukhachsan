using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.ToChuc;

namespace HotelHR.Api.GraphQL.Types;

[ObjectType<BoPhanDto>]
public static partial class BoPhanType
{
    static partial void Configure(IObjectTypeDescriptor<BoPhanDto> descriptor)
    {
        descriptor.Ignore(x => x.TruongBoPhanId); // lộ ra dạng truongBoPhan
    }

    /// <summary>Chỉ đọc – gán qua QĐ bổ nhiệm (FR-TC-04).</summary>
    public static async Task<NhanVienTomTatDto?> GetTruongBoPhanAsync(
        [Parent] BoPhanDto boPhan, INhanVienTomTatTheoIdDataLoader loader, CancellationToken ct)
        => boPhan.TruongBoPhanId is int id ? await loader.LoadAsync(id, ct) : null;
}

[ObjectType<ChucDanhDto>]
public static partial class ChucDanhType
{
    public static async Task<BoPhanDto> GetBoPhanAsync(
        [Parent] ChucDanhDto chucDanh, IBoPhanTheoIdDataLoader loader, CancellationToken ct)
        => await loader.LoadRequiredAsync(chucDanh.BoPhanId, ct);
}
