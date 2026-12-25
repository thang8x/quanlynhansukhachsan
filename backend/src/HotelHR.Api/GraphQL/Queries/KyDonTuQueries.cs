using HotChocolate.Authorization;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.NghiPhep.ChotKy;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Kỳ đơn từ & tổng hợp tháng – đợt 4E (module-4/04 §2). Phạm vi toàn KS kiểm trong service.</summary>
[QueryType]
public static class KyDonTuQueries
{
    [Authorize(Policy = DanhSachQuyen.DonXem)]
    public static Task<TrangThaiKyDonTuDto> GetTrangThaiKyDonTuAsync(int nam, int thang, IKyDonTuService s,
        CancellationToken ct) => s.TrangThaiAsync(nam, thang, ct);

    [Authorize(Policy = DanhSachQuyen.DonXem)]
    [UsePaging(ConnectionName = "DongTongHopThang", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static async Task<IQueryable<DongTongHopThangDto>> GetTongHopNghiVaOTThangAsync(
        int nam, int thang, int? boPhanId, ITongHopThangService s, CancellationToken ct)
        => (await s.TongHopAsync(nam, thang, boPhanId, ct)).AsQueryable();

    [Authorize(Policy = DanhSachQuyen.DonXem)]
    public static Task<TepXuatDto> GetXuatTongHopNghiVaOTThangAsync(int nam, int thang, int? boPhanId,
        ITongHopThangService s, CancellationToken ct) => s.XuatAsync(nam, thang, boPhanId, ct);
}
