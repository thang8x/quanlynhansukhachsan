using HotelHR.Application.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep;

/// <summary>
/// Kỳ đơn từ = <c>KyLuong</c> (tháng). Kỳ không còn trạng thái <c>Mo</c> ⇒ ngày trong kỳ bị khóa (module-4/02 §8, E7005).
/// </summary>
public static class KyDonTu
{
    /// <summary>Các khoảng [TuNgay, DenNgay] của kỳ đã chốt / khóa giao với [tuNgay, denNgay].</summary>
    public static async Task<IReadOnlyList<(DateOnly TuNgay, DateOnly DenNgay)>> KhoangDaChotAsync(
        this IAppDbContext db, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        var ds = await db.KyLuong.AsNoTracking()
            .Where(k => k.TrangThai != TrangThaiKyLuong.Mo && k.TuNgay <= denNgay && k.DenNgay >= tuNgay)
            .Select(k => new { k.TuNgay, k.DenNgay })
            .ToListAsync(ct);
        return [.. ds.Select(k => (k.TuNgay, k.DenNgay))];
    }

    public static bool ThuocKhoang(this IReadOnlyList<(DateOnly TuNgay, DateOnly DenNgay)> khoang, DateOnly ngay) =>
        khoang.Any(k => k.TuNgay <= ngay && ngay <= k.DenNgay);

    /// <summary>Ném E7005 nếu có ngày trong [tuNgay, denNgay] thuộc kỳ đã chốt.</summary>
    public static async Task DamBaoKyMoAsync(this IAppDbContext db, DateOnly tuNgay, DateOnly denNgay,
        CancellationToken ct = default)
    {
        if ((await db.KhoangDaChotAsync(tuNgay, denNgay, ct)).Count > 0)
            throw new LoiNghiepVuException(MaLoiNghiPhep.KyDonTuDaChot, "Ngày thuộc kỳ đơn từ đã chốt.");
    }
}
