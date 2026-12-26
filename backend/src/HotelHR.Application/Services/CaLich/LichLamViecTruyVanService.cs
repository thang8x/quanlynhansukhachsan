using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Đọc lịch làm việc (module-5/04 §2.2): lưới NV × ngày, kiểm ràng buộc, lịch của tôi.</summary>
public interface ILichLamViecTruyVanService
{
    Task<LuoiLichDto> LuoiAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay, int? kipId, string? timKiem,
        CancellationToken ct = default);
    Task<IReadOnlyList<ViPhamRangBuoc>> KiemTraRangBuocAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay,
        IReadOnlyList<OLichLenh>? thayDoi, CancellationToken ct = default);
    /// <summary>Chỉ ô đã công bố / đã khóa của chính người dùng.</summary>
    Task<IReadOnlyList<OLichDto>> LichCuaToiAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
}

public sealed class LichLamViecTruyVanService(IAppDbContext db, ICurrentUser user, PhamViLich phamVi, NapRangBuocLich nap)
    : ILichLamViecTruyVanService
{
    public async Task<LuoiLichDto> LuoiAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay, int? kipId, string? timKiem,
        CancellationToken ct = default)
    {
        await phamVi.DamBaoBoPhanAsync(boPhanId, PhamViLich.Xem, ct);
        await phamVi.DamBaoKhoangAsync(tuNgay, denNgay, ct);

        var dieuDong = db.LichLamViec.Where(l => l.BoPhanLamViecId == boPhanId && l.Ngay >= tuNgay && l.Ngay <= denNgay)
            .Select(l => l.NhanVienId);
        var qNv = db.NhanVien.AsNoTracking()
            .Where(n => (n.BoPhanId == boPhanId || dieuDong.Contains(n.Id))
                && n.NgayVaoLam <= denNgay && (n.NgayNghiViec == null || n.NgayNghiViec >= tuNgay));
        if (kipId is int k) qNv = qNv.Where(n => n.KipId == k);
        if (!string.IsNullOrWhiteSpace(timKiem))
        {
            var tk = timKiem.Trim();
            qNv = qNv.Where(n => n.HoTen.Contains(tk) || n.MaNhanVien.Contains(tk));
        }
        var dsNv = await qNv.OrderBy(n => n.KipId == null).ThenBy(n => n.KipId).ThenBy(n => n.MaNhanVien)
            .Select(n => new { n.Id, n.MaNhanVien, n.HoTen, n.KipId, n.BoPhanId }).ToListAsync(ct);
        var maKip = await db.Kip.AsNoTracking().Where(x => x.BoPhanId == boPhanId).ToDictionaryAsync(x => x.Id, x => x.Ma, ct);

        var ids = dsNv.Select(n => n.Id).ToList();
        var duLieu = await nap.NapAsync([boPhanId], ids, tuNgay, denNgay, ct);
        var viPham = RangBuocLich.Kiem(duLieu, [], (tuNgay, denNgay));
        var dong = await DongAsync(ids, tuNgay, denNgay, ct);

        var hang = dsNv.Select(n => new HangLichDto(n.Id, n.MaNhanVien, n.HoTen, n.KipId,
            n.KipId is int kp ? maKip.GetValueOrDefault(kp) : null, n.BoPhanId != boPhanId,
            DungO(n.Id, tuNgay, denNgay, dong, duLieu, viPham))).ToList();

        var ngayLe = await db.NgayLe.AsNoTracking().Where(x => x.Ngay >= tuNgay && x.Ngay <= denNgay)
            .OrderBy(x => x.Ngay).Select(x => new NgayLeTomTatDto(x.Ngay, x.Ten)).ToListAsync(ct);
        var ky = await db.KhoangDaChotAsync(tuNgay, denNgay, ct);
        var kyDaChot = Enumerable.Range(0, denNgay.DayNumber - tuNgay.DayNumber + 1).Select(tuNgay.AddDays)
            .Where(ky.ThuocKhoang).ToList();

        return new LuoiLichDto(hang, DinhBienTheoNgay(duLieu, boPhanId, tuNgay, denNgay), ngayLe,
            viPham.Count(v => v.Muc == MucRangBuoc.Chan), viPham.Count(v => v.Muc == MucRangBuoc.CanhBao),
            dong.Values.Count(d => d.TrangThai == TrangThaiLich.Nhap),
            await phamVi.CoBoPhanAsync(boPhanId, PhamViLich.QuanLy, ct) && phamVi.PhamVi(PhamViLich.QuanLy) is not null,
            kyDaChot, [.. viPham.Where(v => v.NhanVienId is null)]);
    }

    public async Task<IReadOnlyList<ViPhamRangBuoc>> KiemTraRangBuocAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay,
        IReadOnlyList<OLichLenh>? thayDoi, CancellationToken ct = default)
    {
        await phamVi.DamBaoBoPhanAsync(boPhanId, PhamViLich.Xem, ct);
        await phamVi.DamBaoKhoangAsync(tuNgay, denNgay, ct);
        var doi = (thayDoi ?? []).Select(o => new OLichDuKien(o.NhanVienId, o.Ngay, o.CaId)).ToList();
        var duLieu = await nap.NapAsync([boPhanId], [.. doi.Select(o => o.NhanVienId).Distinct()], tuNgay, denNgay, ct);
        return RangBuocLich.Kiem(duLieu, doi, (tuNgay, denNgay));
    }

    public async Task<IReadOnlyList<OLichDto>> LichCuaToiAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        await phamVi.DamBaoKhoangAsync(tuNgay, denNgay, ct);
        if (user.NhanVienId is not int me) return [];
        var dong = (await DongAsync([me], tuNgay, denNgay, ct))
            .Where(x => x.Value.TrangThai != TrangThaiLich.Nhap).ToDictionary(x => x.Key, x => x.Value);
        var nghi = await db.DonNghiPhepNgay.AsNoTracking()
            .Where(x => x.DonTu.NhanVienId == me && x.DonTu.TrangThai == TrangThaiDon.DaDuyet && x.Ngay >= tuNgay && x.Ngay <= denNgay)
            .Select(x => new { x.Ngay, x.Buoi }).ToListAsync(ct);
        var le = (await db.NgayLe.AsNoTracking().Where(x => x.Ngay >= tuNgay && x.Ngay <= denNgay).Select(x => x.Ngay)
            .ToListAsync(ct)).ToHashSet();
        var ca = await CaTomTatAsync(dong.Values.Select(d => d.CaId), ct);
        return [.. Enumerable.Range(0, denNgay.DayNumber - tuNgay.DayNumber + 1).Select(tuNgay.AddDays).Select(ngay =>
        {
            var d = dong.GetValueOrDefault((me, ngay));
            var n = nghi.Where(x => x.Ngay == ngay).Select(x => (BuoiNghi?)x.Buoi).FirstOrDefault();
            return new OLichDto(d?.Id, ngay, d?.CaId, d?.TrangThai, d?.Nguon, d?.KipId, d?.DaThayDoiSauCongBo ?? false,
                n, le.Contains(ngay), [], d is null ? null : DongThoi.MaHoa(d.RowVersion),
                d is null ? null : ca[d.CaId].Ma, d is null ? null : ca[d.CaId].Mau, d is null ? null : ca[d.CaId].Gio);
        })];
    }

    /// <summary>Mã, màu, khung giờ ("06:00–14:00, 17:00–21:00") của các ca.</summary>
    private async Task<Dictionary<int, (string Ma, string? Mau, string Gio)>> CaTomTatAsync(IEnumerable<int> caIds, CancellationToken ct)
    {
        var ids = caIds.Distinct().ToList();
        return (await db.Ca.AsNoTracking().Include(c => c.DoanGio).Where(c => ids.Contains(c.Id)).ToListAsync(ct))
            .ToDictionary(c => c.Id, c => (c.Ma, c.MauHienThi, string.Join(", ", c.DoanGio.Where(d => !d.DaXoa).OrderBy(d => d.ThuTu)
                .Select(d => $"{d.GioBatDau:HH\\:mm}–{d.GioKetThuc:HH\\:mm}"))));
    }

    private async Task<Dictionary<(int, DateOnly), LichLamViec>> DongAsync(IReadOnlyList<int> nvIds, DateOnly tu, DateOnly den,
        CancellationToken ct) =>
        (await db.LichLamViec.AsNoTracking().Where(l => nvIds.Contains(l.NhanVienId) && l.Ngay >= tu && l.Ngay <= den)
            .ToListAsync(ct)).ToDictionary(l => (l.NhanVienId, l.Ngay));

    private static List<OLichDto> DungO(int nv, DateOnly tu, DateOnly den, Dictionary<(int, DateOnly), LichLamViec> dong,
        DuLieuRangBuoc duLieu, IReadOnlyList<ViPhamRangBuoc> viPham)
    {
        var theoO = viPham.Where(v => v.NhanVienId == nv).ToLookup(v => v.Ngay);
        var kq = new List<OLichDto>(den.DayNumber - tu.DayNumber + 1);
        for (var ngay = tu; ngay <= den; ngay = ngay.AddDays(1))
        {
            var d = dong.GetValueOrDefault((nv, ngay));
            BuoiNghi? nghi = duLieu.NghiCoDon.TryGetValue((nv, ngay), out var b) ? b : null;
            kq.Add(new OLichDto(d?.Id, ngay, d?.CaId, d?.TrangThai, d?.Nguon, d?.KipId, d?.DaThayDoiSauCongBo ?? false,
                nghi, duLieu.NgayLe.Contains(ngay), [.. theoO[ngay]], d is null ? null : DongThoi.MaHoa(d.RowVersion)));
        }
        return kq;
    }

    /// <summary>Hàng định biên: mọi ngày × ca có định biên &gt; 0 của bộ phận (số người theo lịch / tối thiểu).</summary>
    private static List<DinhBienNgayDto> DinhBienTheoNgay(DuLieuRangBuoc d, int boPhanId, DateOnly tu, DateOnly den)
    {
        var kq = new List<DinhBienNgayDto>();
        for (var ngay = tu; ngay <= den; ngay = ngay.AddDays(1))
        {
            var loai = DinhBienService.LoaiCuaNgay(ngay, d.NgayLe);
            foreach (var ((bp, caId, _), toiThieu) in d.DinhBien.Where(x => x.Key.BoPhanId == boPhanId && x.Key.Loai == loai && x.Value > 0))
            {
                var co = d.Lich.Count(l => l.Key.Ngay == ngay && l.Value.CaId == caId
                    && (l.Value.BoPhanLamViecId ?? d.NhanVien.GetValueOrDefault(l.Key.NhanVienId)?.BoPhanId) == bp);
                kq.Add(new DinhBienNgayDto(ngay, caId, co, toiThieu));
            }
        }
        return kq;
    }
}
