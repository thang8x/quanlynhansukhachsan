using HotChocolate.Authorization;
using HotelHR.Application.Services.CaLich;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Đơn đổi ca – đợt 5B (module-5/04 §2.2). Phạm vi (A, B, <c>DON.XEM</c>) kiểm trong service.</summary>
[QueryType]
public static class DoiCaQueries
{
    /// <summary>null nếu không tồn tại hoặc người xem không phải A / B / trong phạm vi <c>DON.XEM</c>.</summary>
    [Authorize]
    public static Task<DonDoiCaDto?> GetChiTietDonDoiCaAsync(int id, IDoiCaTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Đồng nghiệp cùng bộ phận + ca đã công bố 31 ngày tới, cho ô lịch của chính người dùng (form đổi ca).</summary>
    [Authorize]
    public static Task<IReadOnlyList<UngVienDoiCaDto>> GetUngVienDoiCaAsync(int lichLamViecId, IDoiCaTruyVanService s, CancellationToken ct)
        => s.UngVienAsync(lichLamViecId, ct);

    /// <summary>Đơn đổi / nhường ca đang chờ chính người dùng đồng ý (người nhận).</summary>
    [Authorize]
    public static Task<IReadOnlyList<DonDoiCaDto>> GetDoiCaChoToiDongYAsync(IDoiCaTruyVanService s, CancellationToken ct)
        => s.ChoToiDongYAsync(ct);
}
