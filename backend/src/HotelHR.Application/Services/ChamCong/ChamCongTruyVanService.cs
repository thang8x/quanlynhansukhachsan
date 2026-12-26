using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Đọc chấm công (module-5/04 §2.3): bảng ngày, chi tiết ngày công, công của tôi.</summary>
public interface IChamCongTruyVanService
{
    Task<BangChamCongNgayDto> BangNgayAsync(DateOnly ngay, int? boPhanId, IReadOnlyList<TrangThaiNgayCong>? trangThai,
        string? timKiem, CancellationToken ct = default);
    Task<NgayCongDto?> ChiTietAsync(int id, CancellationToken ct = default);
    Task<CongThangCuaToiDto> CuaToiAsync(int nam, int thang, CancellationToken ct = default);
}

public sealed class ChamCongTruyVanService(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi,
    DungNgayCongDto dung, TimeProvider time) : IChamCongTruyVanService
{
    public async Task<BangChamCongNgayDto> BangNgayAsync(DateOnly ngay, int? boPhanId, IReadOnlyList<TrangThaiNgayCong>? trangThai,
        string? timKiem, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.ChamCongXem, PhamViDuLieu.BoPhan)) throw KhongDuQuyen();
        var qNv = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.ChamCongXem, ct);
        if (boPhanId is int bp) qNv = qNv.Where(n => n.BoPhanId == bp);
        if (!string.IsNullOrWhiteSpace(timKiem))
        {
            var tk = timKiem.Trim();
            qNv = qNv.Where(n => n.HoTen.Contains(tk) || n.MaNhanVien.Contains(tk));
        }
        var nvIds = await qNv.Select(n => n.Id).ToListAsync(ct);

        var tatCa = await db.NgayCong.AsNoTracking().Where(n => n.Ngay == ngay && nvIds.Contains(n.NhanVienId)).ToListAsync(ct);
        var tong = tatCa.GroupBy(n => n.TrangThai).OrderBy(g => g.Key).Select(g => new SoLuongTrangThaiDto(g.Key, g.Count())).ToList();
        var loc = trangThai is { Count: > 0 } ? [.. tatCa.Where(n => trangThai.Contains(n.TrangThai))] : tatCa;
        var dong = await dung.DungAsync(loc, kemLog: false, ct);

        // Lịch có ca làm nhưng chưa có ngày công (hôm nay, chưa hết cửa sổ ra) ⇒ "Đang trong ca".
        var coNgayCong = tatCa.Select(n => n.NhanVienId).ToHashSet();
        var lichNgay = await db.LichLamViec.AsNoTracking()
            .Where(l => l.Ngay == ngay && nvIds.Contains(l.NhanVienId) && l.TrangThai != TrangThaiLich.Nhap)
            .Select(l => new { l.NhanVienId, l.Ca.LaCaNghi }).ToListAsync(ct);
        var soDangTrongCa = ngay == time.HomNay() ? lichNgay.Count(l => !l.LaCaNghi && !coNgayCong.Contains(l.NhanVienId)) : 0;
        var coCaLam = lichNgay.Where(l => !l.LaCaNghi).Select(l => l.NhanVienId).ToHashSet();
        return new BangChamCongNgayDto([.. dong.OrderBy(d => d.MaNhanVien)], tong,
            await CoMatNgayNghiAsync(ngay, nvIds, coCaLam, ct), soDangTrongCa);
    }

    public async Task<NgayCongDto?> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var nc = await db.NgayCong.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id, ct);
        if (nc is null) return null;
        if (user.NhanVienId != nc.NhanVienId && !await phamVi.CoTrongPhamViAsync(nc.NhanVienId, DanhSachQuyen.ChamCongXem, ct))
            return null;
        return (await dung.DungAsync([nc], kemLog: true, ct))[0];
    }

    public async Task<CongThangCuaToiDto> CuaToiAsync(int nam, int thang, CancellationToken ct = default)
    {
        if (nam is < 2000 or > 2100 || thang is < 1 or > 12) throw new LoiNghiepVuException(KiemTra.MaLoi, "Tháng không hợp lệ.");
        var tu = new DateOnly(nam, thang, 1);
        var den = tu.AddMonths(1).AddDays(-1);
        if (user.NhanVienId is not int me) return new CongThangCuaToiDto(nam, thang, [], TongRong);
        var ds = await db.NgayCong.AsNoTracking().Where(n => n.NhanVienId == me && n.Ngay >= tu && n.Ngay <= den)
            .OrderBy(n => n.Ngay).ToListAsync(ct);
        var dto = await dung.DungAsync(ds, kemLog: false, ct);
        var tong = new TongCongThangDto(ds.Sum(n => n.SoCong), ds.Sum(n => n.SoCongNghi), ds.Sum(n => n.PhutDiMuon),
            ds.Sum(n => n.PhutVeSom), ds.Count(n => n.TrangThai == TrangThaiNgayCong.ThieuCham),
            ds.Count(n => n.TrangThai == TrangThaiNgayCong.VangKhongPhep), ds.Sum(n => n.GioOTCongNhan), ds.Sum(n => n.GioOTPhatSinh));
        return new CongThangCuaToiDto(nam, thang, dto, tong);
    }

    private static readonly TongCongThangDto TongRong = new(0, 0, 0, 0, 0, 0, 0, 0);

    /// <summary>W8041: NV có log ghi nhận cho ngày nhưng không có ca làm (không lịch / ca nghỉ).</summary>
    private async Task<IReadOnlyList<CoMatNgayNghiDto>> CoMatNgayNghiAsync(DateOnly ngay, IReadOnlyList<int> nvIds,
        IReadOnlySet<int> coCaLam, CancellationToken ct)
    {
        var tu = time.SangUtc(ngay.ToDateTime(TimeOnly.MinValue));
        var den = time.SangUtc(ngay.AddDays(1).ToDateTime(TimeOnly.MinValue));
        var log = await db.LogChamCong.AsNoTracking()
            .Where(l => nvIds.Contains(l.NhanVienId) && (l.NgayGhiNhan == ngay || (l.NgayGhiNhan == null && l.ThoiDiem >= tu && l.ThoiDiem < den)))
            .Select(l => new { l.NhanVienId, l.ThoiDiem }).ToListAsync(ct);
        var nhom = log.Where(l => !coCaLam.Contains(l.NhanVienId)).GroupBy(l => l.NhanVienId).ToList();
        if (nhom.Count == 0) return [];
        var ids = nhom.Select(g => g.Key).ToList();
        var nv = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id)).ToDictionaryAsync(n => n.Id, ct);
        return [.. nhom.Select(g =>
        {
            var (min, max) = (g.Min(x => x.ThoiDiem), g.Max(x => x.ThoiDiem));
            return new CoMatNgayNghiDto(g.Key, nv[g.Key].MaNhanVien, nv[g.Key].HoTen, Utc(min), max > min ? Utc(max) : null);
        }).OrderBy(x => x.MaNhanVien)];
    }

    private static DateTime Utc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc);
    private static LoiNghiepVuException KhongDuQuyen() => new(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
}
