using HotChocolate.Authorization;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.BangCongThang;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Bảng công tháng, trạng thái kỳ, đối soát – đợt 5D (module-5/04 §2.4). Phạm vi B / T lọc trong service.</summary>
[QueryType]
public static class BangCongQueries
{
    [Authorize(Policy = DanhSachQuyen.BangCongXem)]
    [UsePaging(ConnectionName = "DongBangCong", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static async Task<IQueryable<DongBangCongDto>> GetBangCongThangAsync(
        int nam, int thang, int? boPhanId, string? timKiem, bool? chiCoCanhBao, IBangCongTruyVanService s, CancellationToken ct)
        => (await s.DanhSachAsync(nam, thang, boPhanId, timKiem, chiCoCanhBao ?? false, ct)).AsQueryable();

    [Authorize(Policy = DanhSachQuyen.BangCongXem)]
    public static Task<TrangThaiBangCongKyDto> GetTrangThaiBangCongAsync(int nam, int thang, IBangCongTruyVanService s,
        CancellationToken ct) => s.TrangThaiAsync(nam, thang, ct);

    [Authorize(Policy = DanhSachQuyen.BangCongXem)]
    public static Task<TepXuatDto> GetXuatBangCongThangAsync(int nam, int thang, int? boPhanId, IXuatBangCongService s,
        CancellationToken ct) => s.XuatBangCongAsync(nam, thang, boPhanId, ct);

    /// <summary>Đối soát ĐS-01..08: tổng theo mã + danh sách dòng phân trang (field <c>dong</c>).</summary>
    [Authorize(Policy = DanhSachQuyen.BangCongXem)]
    public static async Task<KetQuaDoiSoatBangCong> GetDoiSoatBangCongAsync(int nam, int thang, int? boPhanId, bool? chiChan,
        IBangCongTruyVanService s, CancellationToken ct)
    {
        var ds = await s.DoiSoatAsync(nam, thang, boPhanId, false, ct);
        return new KetQuaDoiSoatBangCong(DoiSoatBangCong.TongTheoMa(ds),
            chiChan == true ? [.. ds.Where(x => x.Chan)] : ds);
    }

    [Authorize(Policy = DanhSachQuyen.BangCongXem)]
    public static Task<TepXuatDto> GetXuatDoiSoatBangCongAsync(int nam, int thang, int? boPhanId, IXuatBangCongService s,
        CancellationToken ct) => s.XuatDoiSoatAsync(nam, thang, boPhanId, ct);
}

/// <summary>Kết quả đối soát: <c>tongTheoMa</c> và <c>dong</c> (phân trang ở <c>KetQuaDoiSoatBangCongType</c>).</summary>
public sealed record KetQuaDoiSoatBangCong(IReadOnlyList<SoLuongTheoMaDoiSoatDto> TongTheoMa, IReadOnlyList<DongDoiSoatDto> Dong);
