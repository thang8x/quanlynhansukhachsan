using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader phụ lục (3D) – đã lọc phạm vi và che lương trong service.</summary>
public static class PhuLucDataLoaders
{
    [DataLoader]
    public static Task<ILookup<int, PhuLucDto>> PhuLucTheoHopDongAsync(
        IReadOnlyList<int> dsHopDongId, IPhuLucTruyVanService service, CancellationToken ct)
        => service.TheoHopDongAsync(dsHopDongId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, PhuLucDto>> PhuLucTheoIdAsync(
        IReadOnlyList<int> dsId, IPhuLucTruyVanService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);

    [DataLoader]
    public static Task<ILookup<int, PhuCapDeXuatDto>> PhuCapDeXuatTheoPhuLucAsync(
        IReadOnlyList<int> dsPhuLucId, IPhuLucTruyVanService service, CancellationToken ct)
        => service.PhuCapDeXuatAsync(dsPhuLucId, ct);
}

/// <summary>Phụ cấp mới theo QĐ (3D) – type tự ẩn khi không được xem lương.</summary>
public static class QuyetDinhPhuCapDataLoaders
{
    [DataLoader]
    public static async Task<ILookup<int, PhuCapDeXuatDto>> PhuCapTheoQuyetDinhAsync(
        IReadOnlyList<int> dsQuyetDinhId, HotelHR.Application.Common.IAppDbContext db, CancellationToken ct)
        => (await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(
                db.QuyetDinhPhuCap.Where(p => dsQuyetDinhId.Contains(p.QuyetDinhId)).OrderBy(p => p.LoaiPhuCapId)
                    .Select(p => new { p.QuyetDinhId, Dto = new PhuCapDeXuatDto(p.LoaiPhuCapId, p.LoaiPhuCap.Ten,
                        p.SoTienMoi, p.TyLeMoi, p.LoaiPhuCap.DonViTinh, p.LoaiPhuCap.CoSoTinh) }), ct))
            .ToLookup(x => x.QuyetDinhId, x => x.Dto);
}

/// <summary>Lịch sử in phụ lục (3D).</summary>
public static class InPhuLucDataLoaders
{
    [DataLoader]
    public static Task<ILookup<int, HotelHR.Application.Services.HopDongLaoDong.InVanBan.LichSuInVanBanDto>>
        LichSuInTheoPhuLucAsync(
            IReadOnlyList<int> dsPhuLucId, HotelHR.Application.Services.HopDongLaoDong.InVanBan.IInPhuLucService service,
            CancellationToken ct)
        => service.LichSuInTheoPhuLucAsync(dsPhuLucId, ct);
}
