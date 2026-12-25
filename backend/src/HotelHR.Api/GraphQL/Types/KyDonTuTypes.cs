using HotChocolate.CostAnalysis.Types;
using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep.ChotKy;

namespace HotelHR.Api.GraphQL.Types;

[ObjectType<DongTongHopThangDto>]
public static partial class DongTongHopThangType
{
    static partial void Configure(IObjectTypeDescriptor<DongTongHopThangDto> descriptor) => descriptor.Ignore(x => x.NhanVienId);

    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] DongTongHopThangDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);
}
