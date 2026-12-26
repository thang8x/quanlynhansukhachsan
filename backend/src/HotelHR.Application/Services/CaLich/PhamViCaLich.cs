using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;

namespace HotelHR.Application.Services.CaLich;

/// <summary>
/// Phạm vi dữ liệu cho danh mục ca (module-5/03 §6): <c>CA.XEM</c> / <c>CA.QUAN_LY</c>.
/// Phạm vi T ⇒ mọi bộ phận và danh mục dùng chung (<c>BoPhanId = null</c>); phạm vi B ⇒ chỉ bộ phận của mình.
/// </summary>
public sealed class PhamViCaLich(IPhamViDuLieuService phamVi, IThamSoService thamSo)
{
    public const string KhongDuQuyen = PhamViDuLieuService.MaLoiKhongDuQuyen;

    /// <summary>null = toàn khách sạn; tập rỗng = không có bộ phận nào.</summary>
    public Task<IReadOnlySet<int>?> BoPhanXemAsync(CancellationToken ct) =>
        phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.CaXem, ct);

    /// <summary>
    /// Bảo đảm được quản lý danh mục thuộc <paramref name="boPhanId"/>; <c>null</c> (dùng chung) chỉ phạm vi T.
    /// Ngoài phạm vi ⇒ <c>KHONG_DU_QUYEN</c>.
    /// </summary>
    public async Task DamBaoQuanLyAsync(int? boPhanId, CancellationToken ct)
    {
        var ds = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.CaQuanLy, ct);
        if (ds is null) return;
        if (boPhanId is not int id || !ds.Contains(id))
            throw new LoiNghiepVuException(KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    /// <summary>Có xem được danh mục thuộc bộ phận này không (null = dùng chung, luôn xem được).</summary>
    public static bool XemDuoc(IReadOnlySet<int>? ds, int? boPhanId) => ds is null || boPhanId is null || ds.Contains(boPhanId.Value);

    /// <summary>Khung giờ đêm (dùng chung tham số OT của M4).</summary>
    public async Task<(TimeOnly Tu, TimeOnly Den)> KhungDemAsync(CancellationToken ct) =>
        (await GioAsync(MaThamSo.OtDemTu, new TimeOnly(22, 0), ct), await GioAsync(MaThamSo.OtDemDen, new TimeOnly(6, 0), ct));

    private async Task<TimeOnly> GioAsync(string ma, TimeOnly macDinh, CancellationToken ct) =>
        TimeOnly.TryParse(await thamSo.LayGiaTriAsync(ma, ct: ct), CultureInfo.InvariantCulture, out var t) ? t : macDinh;
}
