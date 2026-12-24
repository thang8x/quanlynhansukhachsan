using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.VanBan;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Application.Services.HopDongLaoDong.InVanBan.DanhMucTruongTron;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>
/// Dữ liệu trộn phụ lục (Q-3D-13): dữ liệu HĐ (<see cref="DuLieuTronHopDong"/>) + nhóm <c>PL</c> – mức cũ là mức áp dụng
/// trước ngày hiệu lực phụ lục, "…Moi" trống khi không đổi (dùng điều kiện ẩn dòng) + lặp <c>PhuCapPL</c>.
/// </summary>
public sealed class DuLieuTronPhuLuc(IAppDbContext db, DuLieuTronHopDong duLieuHd, KiemTraPhuLuc kiemTra)
{
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    public async Task<DuLieuTron> DungAsync(int phuLucId, int nguoiKyId, ThongTinLanIn lanIn, CancellationToken ct)
    {
        var pl = await db.PhuLucHopDong.AsNoTracking().Include(p => p.HopDong).Include(p => p.ChucDanhMoi)
            .Include(p => p.PhuCapDeXuat).ThenInclude(p => p.LoaiPhuCap)
            .FirstAsync(p => p.Id == phuLucId, ct);
        var goc = await duLieuHd.DungAsync(pl.HopDongId, nguoiKyId, lanIn, ct);
        var cu = await kiemTra.MucHienTaiAsync(pl.HopDong, pl.NgayHieuLuc, ct);

        var t = new Dictionary<string, string?>(goc.Truong, StringComparer.Ordinal);
        t["PL.So"] = pl.SoPhuLuc;
        Ngay(t, "PL.NgayKy", pl.NgayKy);
        Ngay(t, "PL.NgayHieuLuc", pl.NgayHieuLuc);
        t["PL.NoiDung"] = string.IsNullOrWhiteSpace(pl.NoiDung) ? null : pl.NoiDung.Trim();
        t["PL.ChucDanhMoi"] = pl.ChucDanhMoi?.Ten;
        Tien(t, "PL.LuongCoBanCu", cu.LuongCoBan);
        Tien(t, "PL.LuongCoBanMoi", pl.LuongCoBanMoi);
        Tien(t, "PL.LuongHieuQuaCu", cu.LuongHieuQua);
        Tien(t, "PL.LuongHieuQuaMoi", pl.LuongHieuQuaMoi);
        Tien(t, "PL.LuongThoaThuanCu", cu.LuongCoBan + cu.LuongHieuQua);
        Tien(t, "PL.LuongThoaThuanMoi", pl.LuongCoBanMoi is null && pl.LuongHieuQuaMoi is null
            ? null : (pl.LuongCoBanMoi ?? cu.LuongCoBan) + (pl.LuongHieuQuaMoi ?? cu.LuongHieuQua));
        Tien(t, "PL.LuongDongBaoHiemCu", cu.LuongDongBaoHiem);
        Tien(t, "PL.LuongDongBaoHiemMoi", pl.LuongDongBaoHiemMoi);

        var dsPhuCap = pl.PhuCapDeXuat.OrderBy(p => p.LoaiPhuCapId).Select((p, i) =>
        {
            cu.PhuCap.TryGetValue(p.LoaiPhuCapId, out var c);
            var d = new Dictionary<string, string?>(StringComparer.Ordinal);
            void Gan(string ten, string? gt)
            {
                d[ten] = gt;
                d[$"{VongLapPhuCapPhuLuc}.{ten}"] = gt;
            }
            Gan("STT", (i + 1).ToString(Vi));
            Gan("Ten", p.LoaiPhuCap.Ten);
            Gan("MucCu", Muc(c.SoTien, c.TyLe));
            Gan("MucMoi", (p.SoTienMoi ?? 0) == 0 && (p.TyLeMoi ?? 0) == 0 ? "Bỏ phụ cấp" : Muc(p.SoTienMoi, p.TyLeMoi));
            return (IReadOnlyDictionary<string, string?>)d;
        }).ToList();
        var vongLap = new Dictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string?>>>(goc.VongLap)
        {
            [VongLapPhuCapPhuLuc] = dsPhuCap,
        };
        return new DuLieuTron(t, vongLap);
    }

    private static string? Muc(decimal? soTien, decimal? tyLe) =>
        tyLe is { } tl ? $"{tl.ToString("0.##", Vi)}%"
        : soTien is { } st ? DuLieuTronHopDong.DinhDangTien(st) : null;

    private static void Ngay(Dictionary<string, string?> t, string ma, DateOnly gt)
    {
        t[ma] = gt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        t[$"{ma}:{DinhDangNgayDai}"] = $"ngày {gt:dd} tháng {gt:MM} năm {gt:yyyy}";
    }

    private static void Tien(Dictionary<string, string?> t, string ma, decimal? gt)
    {
        t[ma] = gt is { } x ? DuLieuTronHopDong.DinhDangTien(x) : null;
        t[$"{ma}:{DinhDangChu}"] = gt is { } c ? SoTienBangChu.Doc(c) : null;
        t[$"{ma}:{DinhDangSo}"] = gt is { } s ? Math.Round(s, 0, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture) : null;
    }
}
