using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Đọc đơn giải trình (04 §2.2 <c>chiTietDonGiaiTrinh</c>; nguồn cho <c>donCuaToi</c> / <c>donChoDuyet</c>).</summary>
public interface IGiaiTrinhTruyVanService
{
    /// <summary>null khi không tồn tại hoặc ngoài phạm vi (không phải người gửi, ngoài <c>DON.XEM</c>).</summary>
    Task<DonGiaiTrinhDto?> ChiTietAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<DonGiaiTrinhDto>> CuaToiAsync(IReadOnlyList<TrangThaiDon>? trangThai, int? nam, CancellationToken ct = default);
    /// <summary>Đơn chờ người xem duyệt được (phạm vi <c>DON.DUYET</c>, không phải đơn của mình).</summary>
    Task<IReadOnlyList<DonGiaiTrinhDto>> ChoDuyetAsync(int? boPhanId, CancellationToken ct = default);
}

public sealed class GiaiTrinhTruyVanService(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi)
    : IGiaiTrinhTruyVanService
{
    public async Task<DonGiaiTrinhDto?> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var don = await db.DonGiaiTrinhChamCong.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
        if (don is null) return null;
        if (user.NhanVienId != don.NhanVienId && !await phamVi.CoTrongPhamViAsync(don.NhanVienId, DanhSachQuyen.DonXem, ct))
            return null;
        return (await SangDtoAsync([don], ct))[0];
    }

    public async Task<IReadOnlyList<DonGiaiTrinhDto>> CuaToiAsync(IReadOnlyList<TrangThaiDon>? trangThai, int? nam,
        CancellationToken ct = default)
    {
        if (user.NhanVienId is not int me) return [];
        var q = db.DonGiaiTrinhChamCong.AsNoTracking().Where(d => d.NhanVienId == me);
        if (trangThai is { Count: > 0 } tt) q = q.Where(d => tt.Contains(d.TrangThai));
        if (nam is int n) q = q.Where(d => d.NgayCong.Ngay.Year == n);
        return await SangDtoAsync(await q.ToListAsync(ct), ct);
    }

    public async Task<IReadOnlyList<DonGiaiTrinhDto>> ChoDuyetAsync(int? boPhanId, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.DonDuyet)) return [];
        var q = db.DonGiaiTrinhChamCong.AsNoTracking().Where(d => d.TrangThai == TrangThaiDon.ChoDuyet);
        if (boPhanId is int bp) q = q.Where(d => d.NhanVien.BoPhanId == bp);
        var ds = await SangDtoAsync(await q.OrderBy(d => d.NgayGui).ToListAsync(ct), ct);
        return [.. ds.Where(d => d.ThaoTac.Duyet)];
    }

    /// <summary>Ngày công + thao tác của người xem cho từng đơn – một lượt truy vấn.</summary>
    public async Task<IReadOnlyList<DonGiaiTrinhDto>> SangDtoAsync(IReadOnlyList<DonGiaiTrinhChamCong> ds, CancellationToken ct)
    {
        if (ds.Count == 0) return [];
        var ncIds = ds.Select(d => d.NgayCongId).Distinct().ToList();
        var ngay = await db.NgayCong.AsNoTracking().IgnoreQueryFilters().Where(n => ncIds.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, n => n.Ngay, ct);
        var duyet = await NhanVienDuyetDuocAsync([.. ds.Select(d => d.NhanVienId).Distinct()], ct);
        var kyChot = await db.KhoangDaChotAsync(ngay.Values.Min(), ngay.Values.Max(), ct);
        var me = user.NhanVienId;

        return [.. ds.Select(d =>
        {
            var cho = d.TrangThai == TrangThaiDon.ChoDuyet;
            var mo = !kyChot.ThuocKhoang(ngay[d.NgayCongId]);
            var coTheDuyet = cho && mo && duyet.Contains(d.NhanVienId) && me != d.NhanVienId;
            var thaoTac = ThaoTacDonDto.Khong with { Duyet = coTheDuyet, TuChoi = coTheDuyet, Huy = cho && me == d.NhanVienId };
            return new DonGiaiTrinhDto(d.Id, d.NhanVienId, d.NguoiLapId, d.TrangThai, Utc(d.NgayGui), d.LyDo, d.CanDuyetCap2, thaoTac,
                d.RowVersion, d.NgayCongId, ngay[d.NgayCongId], UtcN(d.GioVaoDeNghi), UtcN(d.GioRaDeNghi));
        })];
    }

    private async Task<IReadOnlySet<int>> NhanVienDuyetDuocAsync(IReadOnlyList<int> nvIds, CancellationToken ct)
    {
        if (!user.CoQuyen(DanhSachQuyen.DonDuyet)) return new HashSet<int>();
        var nv = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.DonDuyet, ct);
        return (await nv.Where(n => nvIds.Contains(n.Id)).Select(n => n.Id).ToListAsync(ct)).ToHashSet();
    }

    private static DateTime Utc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc);
    private static DateTime? UtcN(DateTime? d) => d is { } x ? Utc(x) : null;
}
