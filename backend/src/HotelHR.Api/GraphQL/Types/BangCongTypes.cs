using HotChocolate.CostAnalysis.Types;
using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Api.GraphQL.Queries;
using HotelHR.Application.Services.BangCongThang;
using HotelHR.Application.Services.HoSoNhanVien;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Dòng bảng công (module-5/04 §1): <c>nhanVien</c> nạp theo lô.</summary>
[ExtendObjectType<DongBangCongDto>]
public static class DongBangCongType
{
    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] DongBangCongDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);
}

[ExtendObjectType<DongDoiSoatDto>]
public static class DongDoiSoatType
{
    [Cost(1)]
    public static async Task<NhanVienTomTatDto?> GetNhanVienAsync(
        [Parent] DongDoiSoatDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => x.NhanVienId is int id ? await l.LoadAsync(id, ct) : null;
}

/// <summary>Phân trang danh sách dòng đối soát.</summary>
[ExtendObjectType<KetQuaDoiSoatBangCong>]
public static class KetQuaDoiSoatBangCongType
{
    [BindMember(nameof(KetQuaDoiSoatBangCong.Dong))]
    [UsePaging(ConnectionName = "DongDoiSoat", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static IQueryable<DongDoiSoatDto> GetDong([Parent] KetQuaDoiSoatBangCong x) => x.Dong.AsQueryable();
}
