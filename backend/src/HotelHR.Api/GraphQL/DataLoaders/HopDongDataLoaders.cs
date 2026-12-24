using HotelHR.Application.Services.HopDongLaoDong;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader hợp đồng (3B) – đã lọc phạm vi và che lương trong service.</summary>
public static class HopDongDataLoaders
{
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, HopDongDto>> HopDongTheoIdAsync(
        IReadOnlyList<int> dsId, IHopDongTruyVanService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, HopDongDto>> HopDongHienHanhTheoNhanVienAsync(
        IReadOnlyList<int> dsNhanVienId, IHopDongTruyVanService service, CancellationToken ct)
        => service.HienHanhTheoNhanVienAsync(dsNhanVienId, ct);

    [DataLoader]
    public static Task<ILookup<int, HopDongPhuCapDto>> PhuCapTheoHopDongAsync(
        IReadOnlyList<int> dsHopDongId, IHopDongTruyVanService service, CancellationToken ct)
        => service.PhuCapTheoHopDongAsync(dsHopDongId, ct);
}

/// <summary>DataLoader lịch sử in (3C).</summary>
public static class InVanBanDataLoaders
{
    [DataLoader]
    public static Task<ILookup<int, HotelHR.Application.Services.HopDongLaoDong.InVanBan.LichSuInVanBanDto>>
        LichSuInTheoHopDongAsync(
            IReadOnlyList<int> dsHopDongId, HotelHR.Application.Services.HopDongLaoDong.InVanBan.IInVanBanService service,
            CancellationToken ct)
        => service.LichSuInTheoHopDongAsync(dsHopDongId, ct);
}
