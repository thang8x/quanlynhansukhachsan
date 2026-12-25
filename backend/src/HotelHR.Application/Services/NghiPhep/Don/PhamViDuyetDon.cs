using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>NV thuộc phạm vi DON.DUYET ∪ DON.DUYET_CAP2 của người xem – nguồn hàng chờ duyệt đơn nghỉ và phiếu OT.</summary>
public static class PhamViDuyetDon
{
    /// <returns>null khi người xem không có quyền duyệt nào.</returns>
    public static async Task<IQueryable<NhanVien>?> NhanVienAsync(IAppDbContext db, ICurrentUser user,
        IPhamViDuLieuService phamVi, int? boPhanId, CancellationToken ct)
    {
        var duyet = user.CoQuyen(DanhSachQuyen.DonDuyet);
        var cap2 = user.CoQuyen(DanhSachQuyen.DonDuyetCap2);
        if (!duyet && !cap2) return null;
        var nv = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(),
            duyet ? DanhSachQuyen.DonDuyet : DanhSachQuyen.DonDuyetCap2, ct);
        if (duyet && cap2)
            nv = nv.Union(await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.DonDuyetCap2, ct));
        if (boPhanId is int bp) nv = nv.Where(n => n.BoPhanId == bp);
        return nv;
    }
}
