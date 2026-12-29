using HotChocolate.CostAnalysis.Types;
using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.Luong;
using HotelHR.Application.Services.Luong.TinhLuong;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Bảng lương (module-6/04 §1): <c>kyLuong</c> và danh sách dòng phân trang <c>dong(...)</c>.</summary>
[ExtendObjectType<BangLuongDto>]
public static class BangLuongType
{
    [Cost(2)]
    public static async Task<KyLuongLuongTomTatDto> GetKyLuongAsync([Parent] BangLuongDto x, IKyLuongLuongService s,
        CancellationToken ct) => (await s.KyLuongAsync(x.KyLuongId, ct))!;

    [UsePaging(ConnectionName = "DongBangLuong", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static async Task<IQueryable<DongBangLuongDto>> GetDongAsync([Parent] BangLuongDto x, int? boPhanId, string? timKiem,
        bool? chiCoCanhBao, IBangLuongTruyVanService s, CancellationToken ct)
        => (await s.DongAsync(x.Id, new LocBangLuong(boPhanId, timKiem, chiCoCanhBao ?? false), ct)).AsQueryable();
}

/// <summary>Dòng bảng lương: <c>nhanVien</c> nạp theo lô.</summary>
[ExtendObjectType<DongBangLuongDto>]
public static class DongBangLuongType
{
    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] DongBangLuongDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);
}
