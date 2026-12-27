using HotChocolate.Authorization;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Danh mục ca, mẫu xoay vòng, kíp, định biên – đợt 5A (module-5/04 §2.1). Phạm vi lọc trong service.</summary>
[QueryType]
public static class CaLichQueries
{
    /// <summary>Ca dùng chung + ca của bộ phận trong phạm vi <c>CA.XEM</c>.</summary>
    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<IReadOnlyList<CaDto>> GetDanhSachCaAsync(
        int? boPhanId, ICaService s, CancellationToken ct, bool baoGomNgung = false)
        => s.DanhSachAsync(boPhanId, baoGomNgung, ct);

    /// <summary>null nếu không tồn tại hoặc ngoài phạm vi.</summary>
    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<CaDto?> GetChiTietCaAsync(int id, ICaService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<IReadOnlyList<MauXoayVongDto>> GetDanhSachMauXoayVongAsync(
        int? boPhanId, IMauXoayVongService s, CancellationToken ct)
        => s.DanhSachAsync(boPhanId, ct);

    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<MauXoayVongDto?> GetChiTietMauXoayVongAsync(int id, IMauXoayVongService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<IReadOnlyList<KipDto>> GetDanhSachKipAsync(int? boPhanId, IKipService s, CancellationToken ct)
        => s.DanhSachAsync(boPhanId, ct);

    [Authorize(Policy = DanhSachQuyen.CaXem)]
    public static Task<IReadOnlyList<DinhBienDto>> GetDanhSachDinhBienAsync(
        int boPhanId, int? muaKinhDoanhId, IDinhBienService s, CancellationToken ct)
        => s.DanhSachAsync(boPhanId, muaKinhDoanhId, ct);

    /// <summary>Ngày × ca thiếu định biên theo lịch (≤ <c>LICH_SINH_TOI_DA_NGAY</c> ngày).</summary>
    [Authorize(Policy = DanhSachQuyen.LichXem)]
    public static Task<IReadOnlyList<DinhBienNgayDto>> GetKiemTraDinhBienAsync(
        int boPhanId, DateOnly tuNgay, DateOnly denNgay, IDinhBienService s, CancellationToken ct)
        => s.KiemTraAsync(boPhanId, tuNgay, denNgay, ct);
}
