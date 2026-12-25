using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Application.Services.NghiPhep.TangCa;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader cho đơn từ (module-4/04 §1) – ngày, lịch sử, bút toán, giấy tờ, loại nghỉ theo lô.</summary>
public static class DonTuDataLoaders
{
    [DataLoader]
    public static Task<ILookup<int, NgayTrongDonDto>> NgayTheoDonAsync(
        IReadOnlyList<int> dsId, IDonNghiTruyVanService s, CancellationToken ct) => s.NgayTheoDonAsync(dsId, ct);

    [DataLoader]
    public static Task<ILookup<int, LichSuDuyetDto>> LichSuTheoDonAsync(
        IReadOnlyList<int> dsId, IDonNghiTruyVanService s, CancellationToken ct) => s.LichSuTheoDonAsync(dsId, ct);

    [DataLoader]
    public static Task<ILookup<int, ButToanNghiDto>> ButToanTheoDonAsync(
        IReadOnlyList<int> dsId, IDonNghiTruyVanService s, CancellationToken ct) => s.ButToanTheoDonAsync(dsId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, TaiLieuDto>> GiayToTheoDonAsync(
        IReadOnlyList<int> dsId, IDonNghiTruyVanService s, CancellationToken ct) => s.GiayToTheoDonAsync(dsId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, LoaiNghiPhepDto>> LoaiNghiPhepTheoIdAsync(
        IReadOnlyList<int> dsId, IDonNghiTruyVanService s, CancellationToken ct) => s.LoaiNghiTheoIdAsync(dsId, ct);

    [DataLoader]
    public static Task<ILookup<int, PhanDoanOTDto>> PhanDoanTheoPhieuAsync(
        IReadOnlyList<int> dsId, IPhieuOTTruyVanService s, CancellationToken ct) => s.PhanDoanTheoPhieuAsync(dsId, ct);
}
