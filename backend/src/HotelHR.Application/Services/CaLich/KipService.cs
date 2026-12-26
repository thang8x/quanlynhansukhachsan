using System.Text.RegularExpressions;
using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Kíp – nhóm NV dùng chung mẫu và pha chu kỳ (FR-MX-03/04, BR-MX-02/03, module-5/04 §3).</summary>
public interface IKipService
{
    Task<IReadOnlyList<KipDto>> DanhSachAsync(int? boPhanId, CancellationToken ct = default);
    Task<KipDto> TaoAsync(string ma, int boPhanId, ThongTinKipLenh lenh, CancellationToken ct = default);
    Task<KipDto> CapNhatAsync(int id, string rowVersion, ThongTinKipLenh lenh, CancellationToken ct = default);
    /// <summary>Thay toàn bộ danh sách NV của kíp; NV đang ở kíp khác được chuyển sang.</summary>
    Task<KipDto> GanNhanVienAsync(int kipId, IReadOnlyList<int> nhanVienIds, CancellationToken ct = default);
}

public sealed partial class KipService(IAppDbContext db, PhamViCaLich phamVi, INhanVienTomTatService tomTat) : IKipService
{
    public const int DoDaiTen = 100;

    [GeneratedRegex("^[A-Z0-9_-]{1,20}$")]
    private static partial Regex MaHopLe();

    public async Task<IReadOnlyList<KipDto>> DanhSachAsync(int? boPhanId, CancellationToken ct = default)
    {
        var xem = await phamVi.BoPhanXemAsync(ct);
        var q = db.Kip.AsNoTracking().Include(k => k.BoPhan).Include(k => k.MauXoayVong).AsQueryable();
        if (boPhanId is int bp) q = q.Where(k => k.BoPhanId == bp);
        if (xem is not null)
        {
            var ds = xem.ToList();
            q = q.Where(k => ds.Contains(k.BoPhanId));
        }
        return await SangDtoAsync(await q.OrderBy(k => k.BoPhanId).ThenBy(k => k.Ma).ToListAsync(ct), ct);
    }

    public async Task<KipDto> TaoAsync(string ma, int boPhanId, ThongTinKipLenh lenh, CancellationToken ct = default)
    {
        var maChuan = (ma ?? "").Trim().ToUpperInvariant();
        if (!MaHopLe().IsMatch(maChuan))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mã kíp gồm 1–20 ký tự chữ in hoa, số, gạch ngang hoặc gạch dưới.");
        await phamVi.DamBaoQuanLyAsync(boPhanId, ct);
        if (!await db.BoPhan.AnyAsync(b => b.Id == boPhanId, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Bộ phận không tồn tại.");
        if (await db.Kip.AnyAsync(k => k.BoPhanId == boPhanId && k.Ma == maChuan, ct)) throw LoiTrungMa();

        var k = new Kip { Ma = maChuan, Ten = "", BoPhanId = boPhanId };
        await GanAsync(k, lenh, ct);
        db.Kip.Add(k);
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrungMa();
        }
        return await TaiDtoAsync(k.Id, ct);
    }

    public async Task<KipDto> CapNhatAsync(int id, string rowVersion, ThongTinKipLenh lenh, CancellationToken ct = default)
    {
        var k = await TimAsync(id, ct);
        await phamVi.DamBaoQuanLyAsync(k.BoPhanId, ct);
        db.KiemTra(k, rowVersion);
        await GanAsync(k, lenh, ct);
        await db.LuuCoKiemTraAsync(ct);
        return await TaiDtoAsync(k.Id, ct);
    }

    public async Task<KipDto> GanNhanVienAsync(int kipId, IReadOnlyList<int> nhanVienIds, CancellationToken ct = default)
    {
        var k = await TimAsync(kipId, ct);
        await phamVi.DamBaoQuanLyAsync(k.BoPhanId, ct);
        var ids = (nhanVienIds ?? []).Distinct().ToList();
        var nv = await db.NhanVien.Where(n => ids.Contains(n.Id)).ToListAsync(ct);
        var sai = nv.Where(n => n.BoPhanId != k.BoPhanId || n.NhomLaoDong != NhomLaoDong.XoayCa
                || n.TrangThai == TrangThaiNhanVien.DaNghiViec)
            .Select(n => n.MaNhanVien).ToList();
        if (nv.Count != ids.Count || sai.Count > 0)
            throw new LoiNghiepVuException(MaLoiCaLich.NhanVienKhongHopLeChoKip,
                "Chỉ gán NV xoay ca, đang làm việc, cùng bộ phận với kíp.", sai);

        foreach (var n in nv) n.KipId = k.Id;
        var bo = await db.NhanVien.Where(n => n.KipId == k.Id && !ids.Contains(n.Id)).ToListAsync(ct);
        foreach (var n in bo) n.KipId = null;
        await db.LuuCoKiemTraAsync(ct);
        return await TaiDtoAsync(k.Id, ct);
    }

    /// <summary>Mẫu phải tồn tại, dùng chung hoặc cùng bộ phận với kíp (BR-MX-02).</summary>
    private async Task GanAsync(Kip k, ThongTinKipLenh lenh, CancellationToken ct)
    {
        var hopLe = await db.MauXoayVong.AnyAsync(
            m => m.Id == lenh.MauXoayVongId && (m.BoPhanId == null || m.BoPhanId == k.BoPhanId), ct);
        if (!hopLe)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mẫu xoay vòng không tồn tại hoặc thuộc bộ phận khác.");
        k.Ten = KiemTra.BatBuoc(lenh.Ten, "tên kíp", DoDaiTen);
        k.MauXoayVongId = lenh.MauXoayVongId;
        k.NgayBatDauChuKy = lenh.NgayBatDauChuKy;
    }

    private async Task<Kip> TimAsync(int id, CancellationToken ct) =>
        await db.Kip.FirstOrDefaultAsync(k => k.Id == id, ct)
        ?? throw new LoiNghiepVuException(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");

    private async Task<KipDto> TaiDtoAsync(int id, CancellationToken ct)
    {
        var k = await db.Kip.AsNoTracking().Include(x => x.BoPhan).Include(x => x.MauXoayVong).FirstAsync(x => x.Id == id, ct);
        return (await SangDtoAsync([k], ct))[0];
    }

    private async Task<IReadOnlyList<KipDto>> SangDtoAsync(IReadOnlyList<Kip> ds, CancellationToken ct)
    {
        var ids = ds.Select(k => k.Id).ToList();
        var thanhVien = await db.NhanVien.AsNoTracking().Where(n => n.KipId != null && ids.Contains(n.KipId.Value))
            .OrderBy(n => n.MaNhanVien).Select(n => new { n.Id, KipId = n.KipId!.Value }).ToListAsync(ct);
        var the = await tomTat.TheoIdAsync([.. thanhVien.Select(t => t.Id)], ct);
        return [.. ds.Select(k => new KipDto(k.Id, k.Ma, k.Ten, k.BoPhanId, k.BoPhan.Ten, k.MauXoayVongId,
            k.MauXoayVong.Ma, k.MauXoayVong.Ten, k.MauXoayVong.SoNgayChuKy, k.NgayBatDauChuKy,
            [.. thanhVien.Where(t => t.KipId == k.Id && the.ContainsKey(t.Id)).Select(t => the[t.Id])],
            DongThoi.MaHoa(k.RowVersion)))];
    }

    private static LoiNghiepVuException LoiTrungMa() => new(MaLoiCaLich.KipDaTonTai, "Mã kíp đã tồn tại trong bộ phận.");
}
