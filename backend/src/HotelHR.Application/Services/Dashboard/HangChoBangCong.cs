using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Dashboard;

/// <summary>
/// Hàng chờ bảng công (module-5/06 B5D.3): TBP (<c>BANG_CONG.XAC_NHAN</c>) – bộ phận trong phạm vi chưa xác nhận kỳ đã
/// kết thúc còn mở; HR (<c>BANG_CONG.CHOT</c>) – kỳ đã kết thúc chờ chốt. Mục <c>Id</c> = <c>KyLuong.Id</c>.
/// </summary>
public sealed class HangChoBangCong(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, TimeProvider time)
{
    public bool CoQuyen => user.CoQuyen(DanhSachQuyen.BangCongXacNhan) || user.CoQuyen(DanhSachQuyen.BangCongChot);

    public async Task<(int SoLuong, IReadOnlyList<MucChoDuyet> Muc)> LayAsync(int soMuc, CancellationToken ct)
    {
        var homNay = time.HomNay();
        var ky = await db.KyLuong.AsNoTracking().Where(k => k.TrangThai == TrangThaiKyLuong.Mo && k.DenNgay < homNay)
            .OrderBy(k => k.DenNgay).Select(k => new { k.Id, k.Nam, k.Thang, k.DenNgay, k.HanXacNhanCong }).ToListAsync(ct);
        if (ky.Count == 0) return (0, []);
        var muc = new List<MucChoDuyet>();
        if (user.CoQuyen(DanhSachQuyen.BangCongXacNhan))
        {
            var dsBp = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.BangCongXacNhan, ct);
            var kyIds = ky.Select(k => k.Id).ToList();
            var daXn = await db.XacNhanBangCongBoPhan.AsNoTracking().Where(x => kyIds.Contains(x.KyLuongId))
                .Select(x => new { x.KyLuongId, x.BoPhanId }).ToListAsync(ct);
            var bp = await db.BoPhan.AsNoTracking().Where(b => dsBp == null || dsBp.Contains(b.Id))
                .Where(b => db.NhanVien.Any(n => n.BoPhanId == b.Id && n.TrangThai != TrangThaiNhanVien.DaNghiViec))
                .Select(b => new { b.Id, b.Ten }).ToListAsync(ct);
            foreach (var k in ky)
                foreach (var b in bp.Where(b => !daXn.Any(x => x.KyLuongId == k.Id && x.BoPhanId == b.Id)))
                    muc.Add(new MucChoDuyet(k.Id, LoaiYeuCauDuyet.BangCong, $"Bảng công {k.Thang:D2}/{k.Nam} – {b.Ten}",
                        string.Empty, k.DenNgay.ToDateTime(TimeOnly.MinValue), k.HanXacNhanCong, "ChoXacNhan"));
        }
        if (user.CoQuyen(DanhSachQuyen.BangCongChot))
            muc.AddRange(ky.Select(k => new MucChoDuyet(k.Id, LoaiYeuCauDuyet.BangCong, $"Bảng công {k.Thang:D2}/{k.Nam}",
                string.Empty, k.DenNgay.ToDateTime(TimeOnly.MinValue), k.HanXacNhanCong, "ChoChot")));
        return (muc.Count, [.. muc.Take(soMuc)]);
    }
}
