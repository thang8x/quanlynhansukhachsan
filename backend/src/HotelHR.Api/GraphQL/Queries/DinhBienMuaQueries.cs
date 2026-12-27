using HotChocolate.Authorization;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.DinhBienMua;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Định biên theo mùa / tự động – đợt 5F.1 (API-DB-01..10). Phạm vi kiểm trong service.</summary>
[QueryType]
public static class DinhBienMuaQueries
{
    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<IReadOnlyList<MuaKinhDoanhDto>> GetDanhSachMuaKinhDoanhAsync(
        IMuaKinhDoanhService s, CancellationToken ct, bool baoGomNgung = false)
        => s.DanhSachAsync(baoGomNgung, ct);

    /// <summary>Kế hoạch + thực tế theo ngày (≤ 366 ngày).</summary>
    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<IReadOnlyList<KeHoachCongSuatNgayDto>> GetKeHoachCongSuatAsync(
        DateOnly tuNgay, DateOnly denNgay, IKeHoachCongSuatService s, CancellationToken ct)
        => s.DanhSachAsync(tuNgay, denNgay, ct);

    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    public static Task<TepXuatDto> GetTepMauKeHoachCongSuatAsync(IKeHoachCongSuatService s, CancellationToken ct)
        => s.TepMauAsync(ct);

    /// <summary>Bản hiệu lực mới nhất (≤ <c>ngay</c> nếu truyền); null khi chưa khai báo hoặc ngoài phạm vi.</summary>
    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<DinhMucNangSuatDto?> GetDinhMucNangSuatAsync(
        int boPhanId, DateOnly? ngay, IDinhMucNangSuatService s, CancellationToken ct)
        => s.LayAsync(boPhanId, ngay, ct);

    /// <summary>Đề xuất định biên của mùa (null = ngày ngoài mọi mùa) trong năm (mặc định năm nay).</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    public static Task<KetQuaDeXuatDinhBienDto> GetDeXuatDinhBienAsync(
        int boPhanId, int? muaKinhDoanhId, int? nam, IDeXuatDinhBienService s, CancellationToken ct)
        => s.DeXuatAsync(boPhanId, muaKinhDoanhId, nam, ct);

    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    public static Task<BaoCaoHieuChinhDto> GetBaoCaoHieuChinhDinhMucAsync(
        int boPhanId, DateOnly? tuNgay, DateOnly? denNgay, IHieuChinhDinhMucService s, CancellationToken ct)
        => s.BaoCaoAsync(boPhanId, tuNgay, denNgay, ct);
}
