using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;

namespace HotelHR.Api.GraphQL.Types;

[ObjectType<LichSuInVanBanDto>]
public static partial class LichSuInVanBanType
{
    static partial void Configure(IObjectTypeDescriptor<LichSuInVanBanDto> descriptor)
        => descriptor.Ignore(x => x.HopDongId);
}

/// <summary>Trang in: HĐ đang in nạp theo lô (đã lọc phạm vi, che lương theo quyền).</summary>
[ObjectType<ThongTinInDto>]
public static partial class ThongTinInType
{
    static partial void Configure(IObjectTypeDescriptor<ThongTinInDto> descriptor)
        => descriptor.Ignore(x => x.HopDongId);

    public static Task<HopDongDto> GetHopDongAsync(
        [Parent] ThongTinInDto x, IHopDongTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(x.HopDongId, ct);
}
