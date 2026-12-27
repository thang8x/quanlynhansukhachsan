using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Đọc đơn đổi ca (module-5/04 §2.2): chi tiết, đơn của tôi, chờ tôi đồng ý, hàng chờ TBP duyệt.</summary>
public interface IDoiCaTruyVanService
{
    /// <summary>null khi không tồn tại hoặc ngoài phạm vi (không phải A / B, ngoài <c>DON.XEM</c>).</summary>
    Task<DonDoiCaDto?> ChiTietAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<DonDoiCaDto>> CuaToiAsync(IReadOnlyList<TrangThaiDon>? trangThai, int? nam, CancellationToken ct = default);
    Task<IReadOnlyList<DonDoiCaDto>> ChoToiDongYAsync(CancellationToken ct = default);
    /// <summary>Đơn người nhận đã đồng ý, người xem duyệt được (phạm vi <c>DON.DUYET</c>, không phải A / B).</summary>
    Task<IReadOnlyList<DonDoiCaDto>> ChoDuyetAsync(int? boPhanId, CancellationToken ct = default);
    /// <summary>Đồng nghiệp cùng bộ phận (đang làm) cho ô lịch của chính người dùng – rỗng nếu ô không thuộc mình.</summary>
    Task<IReadOnlyList<UngVienDoiCaDto>> UngVienAsync(int lichLamViecId, CancellationToken ct = default);
}

public sealed class DoiCaTruyVanService(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, TimeProvider time)
    : IDoiCaTruyVanService
{
    public async Task<DonDoiCaDto?> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var don = await db.DonDoiCa.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
        if (don is null) return null;
        var laBen = user.NhanVienId is int me && (me == don.NhanVienId || me == don.NhanVienNhanId);
        if (!laBen && !await phamVi.CoTrongPhamViAsync(don.NhanVienId, DanhSachQuyen.DonXem, ct)) return null;
        return (await SangDtoAsync([don], ct))[0];
    }

    public async Task<IReadOnlyList<DonDoiCaDto>> CuaToiAsync(IReadOnlyList<TrangThaiDon>? trangThai, int? nam,
        CancellationToken ct = default)
    {
        if (user.NhanVienId is not int me) return [];
        var q = db.DonDoiCa.AsNoTracking().Where(d => d.NhanVienId == me);
        if (trangThai is { Count: > 0 } tt) q = q.Where(d => tt.Contains(d.TrangThai));
        if (nam is int n) q = q.Where(d => d.LichLamViec.Ngay.Year == n);
        return await SangDtoAsync(await q.ToListAsync(ct), ct);
    }

    public async Task<IReadOnlyList<DonDoiCaDto>> ChoToiDongYAsync(CancellationToken ct = default)
    {
        if (user.NhanVienId is not int me) return [];
        var ds = await db.DonDoiCa.AsNoTracking()
            .Where(d => d.NhanVienNhanId == me && d.TrangThai == TrangThaiDon.ChoDuyet && d.ThoiDiemNguoiNhanDongY == null)
            .OrderBy(d => d.NgayGui).ToListAsync(ct);
        return await SangDtoAsync(ds, ct);
    }

    public async Task<IReadOnlyList<DonDoiCaDto>> ChoDuyetAsync(int? boPhanId, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.DonDuyet)) return [];
        var q = db.DonDoiCa.AsNoTracking().Where(d => d.TrangThai == TrangThaiDon.ChoDuyet && d.ThoiDiemNguoiNhanDongY != null);
        if (boPhanId is int bp) q = q.Where(d => d.NhanVien.BoPhanId == bp);
        var ds = await SangDtoAsync(await q.OrderBy(d => d.NgayGui).ToListAsync(ct), ct);
        return [.. ds.Where(d => d.ThaoTac.Duyet)];
    }

    public async Task<IReadOnlyList<UngVienDoiCaDto>> UngVienAsync(int lichLamViecId, CancellationToken ct = default)
    {
        if (user.NhanVienId is not int me) return [];
        var a = await db.LichLamViec.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lichLamViecId && l.NhanVienId == me, ct);
        if (a is null) return [];
        var homNay = time.HomNay();
        var den = homNay.AddDays(SoNgayUngVien);
        var boPhan = await db.NhanVien.Where(n => n.Id == me).Select(n => n.BoPhanId).SingleAsync(ct);
        var nv = await db.NhanVien.AsNoTracking()
            .Where(n => n.BoPhanId == boPhan && n.Id != me && n.TrangThai != TrangThaiNhanVien.DaNghiViec && n.NhomLaoDong != NhomLaoDong.BO)
            .OrderBy(n => n.HoTen).Select(n => new { n.Id, n.MaNhanVien, n.HoTen }).ToListAsync(ct);
        var ids = nv.Select(n => n.Id).ToList();
        var lich = await db.LichLamViec.AsNoTracking().Include(l => l.Ca)
            .Where(l => ids.Contains(l.NhanVienId) && l.TrangThai == TrangThaiLich.DaCongBo && l.Ngay >= homNay && l.Ngay <= den)
            .OrderBy(l => l.Ngay).ToListAsync(ct);
        var theoNv = lich.ToLookup(l => l.NhanVienId);
        return [.. nv.Select(n => new UngVienDoiCaDto(n.Id, n.MaNhanVien, n.HoTen,
            theoNv[n.Id].Any(l => l.Ngay == a.Ngay && !l.Ca.LaCaNghi),
            [.. theoNv[n.Id].Where(l => !l.Ca.LaCaNghi).Select(DonDoiCaDto.O)]))];
    }

    public const int SoNgayUngVien = 31;

    /// <summary>Ô lịch, ca và thao tác được phép của người xem cho từng đơn – một lượt truy vấn.</summary>
    public async Task<IReadOnlyList<DonDoiCaDto>> SangDtoAsync(IReadOnlyList<DonDoiCa> ds, CancellationToken ct)
    {
        if (ds.Count == 0) return [];
        var lichIds = ds.Select(d => d.LichLamViecId).Concat(ds.Where(d => d.LichLamViecDoiId != null).Select(d => d.LichLamViecDoiId!.Value))
            .Distinct().ToList();
        var lich = await db.LichLamViec.AsNoTracking().IgnoreQueryFilters().Include(l => l.Ca)
            .Where(l => lichIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id, ct);
        var duyet = await NhanVienDuyetDuocAsync([.. ds.Select(d => d.NhanVienId).Distinct()], ct);
        var me = user.NhanVienId;
        var homNay = time.HomNay();

        return [.. ds.Select(d =>
        {
            var cho = d.TrangThai == TrangThaiDon.ChoDuyet;
            var choB = cho && d.ThoiDiemNguoiNhanDongY is null;
            var laBen = me == d.NhanVienId || me == d.NhanVienNhanId;
            var coTheDuyet = cho && !choB && duyet.Contains(d.NhanVienId) && !laBen && lich[d.LichLamViecId].Ngay >= homNay;
            var thaoTac = ThaoTacDonDto.Khong with { Duyet = coTheDuyet, TuChoi = cho && !choB && duyet.Contains(d.NhanVienId) && !laBen,
                Huy = cho && me == d.NhanVienId };
            return new DonDoiCaDto(d.Id, d.NhanVienId, d.NguoiLapId, d.TrangThai, d.NgayGui, d.LyDo, d.CanDuyetCap2, thaoTac,
                d.RowVersion, DonDoiCaDto.O(lich[d.LichLamViecId]), d.NhanVienNhanId ?? 0,
                d.LichLamViecDoiId is int b ? DonDoiCaDto.O(lich[b]) : null, d.ThoiDiemNguoiNhanDongY, choB,
                choB && me == d.NhanVienNhanId);
        })];
    }

    private async Task<IReadOnlySet<int>> NhanVienDuyetDuocAsync(IReadOnlyList<int> nvIds, CancellationToken ct)
    {
        if (!user.CoQuyen(DanhSachQuyen.DonDuyet)) return new HashSet<int>();
        var bp = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.DonDuyet, ct);
        var q = db.NhanVien.AsNoTracking().Where(n => nvIds.Contains(n.Id));
        if (bp is not null)
        {
            var ds = bp.ToList();
            q = q.Where(n => ds.Contains(n.BoPhanId));
        }
        return (await q.Select(n => n.Id).ToListAsync(ct)).ToHashSet();
    }
}
