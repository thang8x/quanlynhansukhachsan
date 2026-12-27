using System.Text.RegularExpressions;
using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Mẫu xoay vòng N ngày (FR-MX-01/02, BR-MX-01..03, module-5/04 §3). Mã bất biến, không xóa.</summary>
public interface IMauXoayVongService
{
    Task<IReadOnlyList<MauXoayVongDto>> DanhSachAsync(int? boPhanId, CancellationToken ct = default);
    Task<MauXoayVongDto?> ChiTietAsync(int id, CancellationToken ct = default);
    Task<KetQuaMauXoayVongDto> TaoAsync(string ma, int? boPhanId, ThongTinMauLenh lenh, CancellationToken ct = default);
    Task<KetQuaMauXoayVongDto> CapNhatAsync(int id, string rowVersion, ThongTinMauLenh lenh, CancellationToken ct = default);
}

public sealed partial class MauXoayVongService(IAppDbContext db, PhamViCaLich phamVi) : IMauXoayVongService
{
    public const int DoDaiTen = 200;
    public const int DoDaiMoTa = 500;
    public const int ChuKyToiDa = 56;

    [GeneratedRegex("^[A-Z0-9_-]{2,20}$")]
    private static partial Regex MaHopLe();

    public async Task<IReadOnlyList<MauXoayVongDto>> DanhSachAsync(int? boPhanId, CancellationToken ct = default)
    {
        var xem = await phamVi.BoPhanXemAsync(ct);
        var q = TruyVan();
        if (boPhanId is int bp) q = q.Where(x => x.BoPhanId == null || x.BoPhanId == bp);
        if (xem is not null)
        {
            var ds = xem.ToList();
            q = q.Where(x => x.BoPhanId == null || ds.Contains(x.BoPhanId.Value));
        }
        return await SangDtoAsync(await q.OrderBy(x => x.Ma).ToListAsync(ct), ct);
    }

    public async Task<MauXoayVongDto?> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var x = await TruyVan().FirstOrDefaultAsync(m => m.Id == id, ct);
        if (x is null || !PhamViCaLich.XemDuoc(await phamVi.BoPhanXemAsync(ct), x.BoPhanId)) return null;
        return (await SangDtoAsync([x], ct))[0];
    }

    public async Task<KetQuaMauXoayVongDto> TaoAsync(string ma, int? boPhanId, ThongTinMauLenh lenh,
        CancellationToken ct = default)
    {
        var maChuan = (ma ?? "").Trim().ToUpperInvariant();
        if (!MaHopLe().IsMatch(maChuan))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mã mẫu gồm 2–20 ký tự chữ in hoa, số, gạch ngang hoặc gạch dưới.");
        await phamVi.DamBaoQuanLyAsync(boPhanId, ct);
        if (boPhanId is int bp && !await db.BoPhan.AnyAsync(b => b.Id == bp, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Bộ phận không tồn tại.");
        if (await db.MauXoayVong.AnyAsync(x => x.Ma == maChuan, ct)) throw LoiTrungMa();

        var x = new MauXoayVong { Ma = maChuan, Ten = "", BoPhanId = boPhanId };
        await GanAsync(x, lenh, ct);
        db.MauXoayVong.Add(x);
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrungMa();
        }
        return new KetQuaMauXoayVongDto((await SangDtoAsync([await TaiAsync(x.Id, ct)], ct))[0], []);
    }

    public async Task<KetQuaMauXoayVongDto> CapNhatAsync(int id, string rowVersion, ThongTinMauLenh lenh,
        CancellationToken ct = default)
    {
        var x = await db.MauXoayVong.Include(m => m.ChiTiet).FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new LoiNghiepVuException(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        await phamVi.DamBaoQuanLyAsync(x.BoPhanId, ct);
        db.KiemTra(x, rowVersion);
        await GanAsync(x, lenh, ct);
        x.NgayCapNhat = DateTime.UtcNow; // chỉ đổi chi tiết thì gốc vẫn phải được kiểm RowVersion (interceptor ghi giá trị cuối)
        await db.LuuCoKiemTraAsync(ct);
        var dto = (await SangDtoAsync([await TaiAsync(x.Id, ct)], ct))[0];
        return new KetQuaMauXoayVongDto(dto, dto.SoKipDung > 0 ? [MaLoiCaLich.CanhBaoMauDangDung] : []);
    }

    /// <summary>BR-MX-01: đủ ngày 1..N, mỗi ngày một ca đang dùng; ca thuộc bộ phận của mẫu hoặc dùng chung; không có ca hành chính (D-M5-16).</summary>
    private async Task GanAsync(MauXoayVong x, ThongTinMauLenh lenh, CancellationToken ct)
    {
        if (lenh.SoNgayChuKy is < 1 or > ChuKyToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Chu kỳ từ 1 đến {ChuKyToiDa} ngày.");
        var chiTiet = lenh.ChiTiet ?? [];
        var ngay = chiTiet.Select(c => c.NgayThu).ToList();
        if (ngay.Count != lenh.SoNgayChuKy || ngay.Distinct().Count() != ngay.Count
            || ngay.Any(n => n < 1 || n > lenh.SoNgayChuKy))
            throw new LoiNghiepVuException(MaLoiCaLich.MauThieuNgay, "Mỗi ngày 1..N của chu kỳ phải có đúng một ca.");
        var caIds = chiTiet.Select(c => c.CaId).Distinct().ToList();
        var hopLe = await db.Ca.AsNoTracking()
            .Where(c => caIds.Contains(c.Id) && c.DangHoatDong && (c.BoPhanId == null || c.BoPhanId == x.BoPhanId))
            .Select(c => c.Id).ToListAsync(ct);
        if (hopLe.Count != caIds.Count)
            throw new LoiNghiepVuException(MaLoiCaLich.MauThieuNgay,
                "Ca không tồn tại, đã ngừng hoặc thuộc bộ phận khác.", [.. caIds.Except(hopLe).Select(i => i.ToString())]);
        if (await db.Ca.AsNoTracking().AnyAsync(c => caIds.Contains(c.Id) && c.LaCaHanhChinh, ct))
            throw new LoiNghiepVuException(MaLoiCaLich.MauCoCaHanhChinh, "Ca hành chính là ca cố định, không dùng trong mẫu xoay vòng.");

        x.Ten = KiemTra.BatBuoc(lenh.Ten, "tên mẫu", DoDaiTen);
        x.MoTa = KiemTra.TuyChon(lenh.MoTa, "mô tả", DoDaiMoTa);
        x.SoNgayChuKy = lenh.SoNgayChuKy;
        var cu = x.ChiTiet.Where(c => !c.DaXoa).ToDictionary(c => c.NgayThu);
        foreach (var c in chiTiet)
        {
            if (cu.Remove(c.NgayThu, out var dong)) dong.CaId = c.CaId;
            else x.ChiTiet.Add(new MauXoayVongChiTiet { NgayThu = c.NgayThu, CaId = c.CaId });
        }
        foreach (var thua in cu.Values) db.MauXoayVongChiTiet.Remove(thua);
    }

    private IQueryable<MauXoayVong> TruyVan() => db.MauXoayVong.AsNoTracking()
        .Include(x => x.BoPhan).Include(x => x.ChiTiet.Where(c => !c.DaXoa)).ThenInclude(c => c.Ca);

    private Task<MauXoayVong> TaiAsync(int id, CancellationToken ct) => TruyVan().FirstAsync(x => x.Id == id, ct);

    private async Task<IReadOnlyList<MauXoayVongDto>> SangDtoAsync(IReadOnlyList<MauXoayVong> ds, CancellationToken ct)
    {
        var ids = ds.Select(x => x.Id).ToList();
        var soKip = await db.Kip.AsNoTracking().Where(k => ids.Contains(k.MauXoayVongId))
            .GroupBy(k => k.MauXoayVongId).Select(g => new { g.Key, SoLuong = g.Count() })
            .ToDictionaryAsync(g => g.Key, g => g.SoLuong, ct);
        return [.. ds.Select(x => new MauXoayVongDto(x.Id, x.Ma, x.Ten, x.BoPhanId, x.BoPhan?.Ten, x.SoNgayChuKy, x.MoTa,
            [.. x.ChiTiet.OrderBy(c => c.NgayThu).Select(c => new NgayMauDto(c.NgayThu, CaTomTatDto.Tu(c.Ca)))],
            soKip.GetValueOrDefault(x.Id), DongThoi.MaHoa(x.RowVersion)))];
    }

    private static LoiNghiepVuException LoiTrungMa() => new(MaLoiCaLich.MauDaTonTai, "Mã mẫu xoay vòng đã tồn tại.");
}
