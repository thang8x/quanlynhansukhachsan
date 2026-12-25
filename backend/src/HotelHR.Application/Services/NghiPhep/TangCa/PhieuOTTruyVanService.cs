using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Đọc phiếu OT (module-4/04 §2): danh sách, chi tiết, của tôi, hàng chờ, phân đoạn theo lô, báo cáo giờ OT.</summary>
public interface IPhieuOTTruyVanService
{
    Task<IReadOnlyList<PhieuOTDto>> DanhSachAsync(BoLocPhieuOT loc, CancellationToken ct = default);
    /// <summary>null khi không tồn tại hoặc ngoài phạm vi.</summary>
    Task<PhieuOTDto?> ChiTietAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<PhieuOTDto>> CuaToiAsync(IReadOnlyList<TrangThaiDon>? trangThai, int? nam, CancellationToken ct = default);
    Task<IReadOnlyList<PhieuOTDto>> ChoDuyetAsync(int? boPhanId, CancellationToken ct = default);
    Task<ILookup<int, PhanDoanOTDto>> PhanDoanTheoPhieuAsync(IReadOnlyList<int> phieuIds, CancellationToken ct = default);
    Task<IReadOnlyList<DongTongHopGioOTDto>> TongHopAsync(int nam, int? thang, int? boPhanId, CancellationToken ct = default);
}

public sealed class PhieuOTTruyVanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, ChuyenDoiPhieuOT chuyenDoi, TinhPhieuOT tinh)
    : IPhieuOTTruyVanService
{
    private static readonly TrangThaiDon[] ChoDuyet = [TrangThaiDon.ChoDuyet, TrangThaiDon.ChoGMDuyet];

    public async Task<IReadOnlyList<PhieuOTDto>> DanhSachAsync(BoLocPhieuOT loc, CancellationToken ct = default)
    {
        var nv = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.DonXem, ct);
        if (loc.BoPhanId is int bp) nv = nv.Where(n => n.BoPhanId == bp);
        if (!string.IsNullOrWhiteSpace(loc.TimKiem))
        {
            var tk = loc.TimKiem.Trim();
            nv = nv.Where(n => n.HoTen.Contains(tk) || n.MaNhanVien.Contains(tk));
        }
        var nvIds = nv.Select(n => n.Id);
        var q = db.PhieuOT.AsNoTracking().Where(p => nvIds.Contains(p.NhanVienId));
        if (loc.NhanVienId is int id) q = q.Where(p => p.NhanVienId == id);
        if (loc.TrangThai is { Count: > 0 } tt) q = q.Where(p => tt.Contains(p.TrangThai));
        if (loc.DaXacNhanGio is bool xn) q = q.Where(p => p.DaXacNhanGio == xn);
        if (loc.TuNgay is DateOnly tu) q = q.Where(p => p.NgayOT >= tu);
        if (loc.DenNgay is DateOnly den) q = q.Where(p => p.NgayOT <= den);
        return await chuyenDoi.SangDtoAsync(await q.OrderByDescending(p => p.NgayOT).ThenByDescending(p => p.Id).ToListAsync(ct), ct);
    }

    public async Task<PhieuOTDto?> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var p = await db.PhieuOT.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return null;
        var cuaToi = user.NhanVienId is int me && (me == p.NhanVienId || me == p.NguoiLapId);
        if (!cuaToi && !await phamVi.CoTrongPhamViAsync(p.NhanVienId, DanhSachQuyen.DonXem, ct)) return null;
        return await chuyenDoi.SangDtoAsync(p, ct);
    }

    public async Task<IReadOnlyList<PhieuOTDto>> CuaToiAsync(IReadOnlyList<TrangThaiDon>? trangThai, int? nam,
        CancellationToken ct = default)
    {
        if (user.NhanVienId is not int me) return [];
        var q = db.PhieuOT.AsNoTracking().Where(p => p.NhanVienId == me);
        if (trangThai is { Count: > 0 } tt) q = q.Where(p => tt.Contains(p.TrangThai));
        if (nam is int n) q = q.Where(p => p.NgayOT.Year == n);
        return await chuyenDoi.SangDtoAsync(await q.OrderByDescending(p => p.NgayGui).ThenByDescending(p => p.Id).ToListAsync(ct), ct);
    }

    public async Task<IReadOnlyList<PhieuOTDto>> ChoDuyetAsync(int? boPhanId, CancellationToken ct = default)
    {
        if (await PhamViDuyetDon.NhanVienAsync(db, user, phamVi, boPhanId, ct) is not { } nv) return [];
        var nvIds = nv.Select(n => n.Id);
        var ds = await db.PhieuOT.AsNoTracking()
            .Where(p => ChoDuyet.Contains(p.TrangThai) && nvIds.Contains(p.NhanVienId))
            .OrderBy(p => p.NgayGui).ThenBy(p => p.Id).ToListAsync(ct);
        return [.. (await chuyenDoi.SangDtoAsync(ds, ct)).Where(p => p.ThaoTac.Duyet)];
    }

    public async Task<ILookup<int, PhanDoanOTDto>> PhanDoanTheoPhieuAsync(IReadOnlyList<int> phieuIds,
        CancellationToken ct = default)
    {
        var ds = await db.PhieuOTPhanDoan.AsNoTracking().Where(x => phieuIds.Contains(x.DonTuId))
            .OrderBy(x => x.TuLuc).ToListAsync(ct);
        return ds.ToLookup(x => x.DonTuId, x => new PhanDoanOTDto(
            DateTime.SpecifyKind(x.TuLuc, DateTimeKind.Utc), DateTime.SpecifyKind(x.DenLuc, DateTimeKind.Utc),
            x.NgayLich, x.LoaiNgay, x.LaDem, x.SoGio, x.HeSo));
    }

    public async Task<IReadOnlyList<DongTongHopGioOTDto>> TongHopAsync(int nam, int? thang, int? boPhanId,
        CancellationToken ct = default)
    {
        if (nam is < 2000 or > 2100 || thang is < 1 or > 12)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe, "Kỳ báo cáo không hợp lệ.");
        var nv = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.DonXem, ct);
        if (boPhanId is int bp) nv = nv.Where(n => n.BoPhanId == bp);
        var nvIds = nv.Select(n => n.Id);
        var tu = new DateOnly(nam, thang ?? 1, 1);
        var den = thang is int t ? tu.AddMonths(1).AddDays(-1) : new DateOnly(nam, 12, 31);
        var doan = await db.PhieuOTPhanDoan.AsNoTracking()
            .Where(d => d.PhieuOT.TrangThai == TrangThaiDon.DaDuyet && nvIds.Contains(d.PhieuOT.NhanVienId)
                && d.NgayLich >= tu && d.NgayLich <= den)
            .Select(d => new { d.PhieuOT.NhanVienId, d.DonTuId, d.LoaiNgay, d.LaDem, d.SoGio, d.HeSo })
            .ToListAsync(ct);
        var ts = await tinh.TranAsync(tu, ct);
        var tran = thang is null ? ts.TranNam : ts.TranThang;
        return [.. doan.GroupBy(d => d.NhanVienId).Select(g =>
        {
            var tong = g.Sum(x => x.SoGio);
            return new DongTongHopGioOTDto(g.Key,
                g.Where(x => x.LoaiNgay == LoaiOT.NgayThuong).Sum(x => x.SoGio),
                g.Where(x => x.LoaiNgay == LoaiOT.NgayNghiTuan).Sum(x => x.SoGio),
                g.Where(x => x.LoaiNgay == LoaiOT.NgayLe).Sum(x => x.SoGio),
                g.Where(x => x.LaDem).Sum(x => x.SoGio), tong, g.Sum(x => Math.Round(x.SoGio * x.HeSo, 2)), tran,
                tran > 0 ? Math.Round(tong / tran, 4) : 0, g.Select(x => x.DonTuId).Distinct().Count());
        }).OrderByDescending(x => x.TongGio).ThenBy(x => x.NhanVienId)];
    }
}
