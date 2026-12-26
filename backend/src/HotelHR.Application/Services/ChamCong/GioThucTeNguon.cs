using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.TangCa;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>
/// Cài đặt <see cref="IGioThucTeNguon"/> (module-5/02 §6.2): ngày công của ngày (hoặc ngày trước nếu ca qua đêm ra vào
/// ngày đó) có đủ vào / ra ⇒ dùng; không ⇒ log nhỏ nhất / lớn nhất trong [ngày − 6h, ngày + 1 12:00]; &lt; 2 log ⇒ null.
/// </summary>
public sealed class GioThucTeNguon(IAppDbContext db, TimeProvider time) : IGioThucTeNguon
{
    public async Task<GioThucTe?> LayGioThucTeAsync(int nhanVienId, DateOnly ngay, CancellationToken ct = default)
    {
        var truoc = ngay.AddDays(-1);
        var nc = await db.NgayCong.AsNoTracking()
            .Where(n => n.NhanVienId == nhanVienId && (n.Ngay == ngay || n.Ngay == truoc)
                && n.GioVaoThucTe != null && n.GioRaThucTe != null)
            .Select(n => new { n.Ngay, Vao = n.GioVaoThucTe!.Value, Ra = n.GioRaThucTe!.Value }).ToListAsync(ct);
        var homNay = nc.FirstOrDefault(n => n.Ngay == ngay);
        var quaDem = nc.FirstOrDefault(n => n.Ngay == truoc && DateOnly.FromDateTime(time.SangDiaPhuong(n.Ra)) == ngay);
        if ((homNay ?? quaDem) is { } x) return new GioThucTe(time.SangDiaPhuong(x.Vao), time.SangDiaPhuong(x.Ra));

        var tu = time.SangUtc(ngay.ToDateTime(TimeOnly.MinValue).AddHours(-6));
        var den = time.SangUtc(ngay.AddDays(1).ToDateTime(new TimeOnly(12, 0)));
        var log = await db.LogChamCong.AsNoTracking()
            .Where(l => l.NhanVienId == nhanVienId && l.ThoiDiem >= tu && l.ThoiDiem <= den)
            .Select(l => l.ThoiDiem).ToListAsync(ct);
        if (log.Count < 2) return null;
        var (min, max) = (log.Min(), log.Max());
        return max > min ? new GioThucTe(time.SangDiaPhuong(min), time.SangDiaPhuong(max)) : null;
    }
}
