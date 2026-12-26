using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>
/// Dựng <see cref="NgayCongDto"/> theo lô (một truy vấn / bảng): NV, ca + đoạn, log (khi cần), giải trình gần nhất,
/// nút thao tác theo người xem (02 §8, §12).
/// </summary>
public sealed class DungNgayCongDto(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, IThamSoService thamSo,
    TimeProvider time)
{
    /// <summary>Trạng thái được gửi giải trình (02 §8 – E8023).</summary>
    public static readonly TrangThaiNgayCong[] DuocGiaiTrinh =
        [TrangThaiNgayCong.ThieuCham, TrangThaiNgayCong.DiMuon, TrangThaiNgayCong.VeSom, TrangThaiNgayCong.VangKhongPhep];

    public async Task<IReadOnlyList<NgayCongDto>> DungAsync(IReadOnlyList<NgayCong> ds, bool kemLog, CancellationToken ct)
    {
        if (ds.Count == 0) return [];
        var nvIds = ds.Select(n => n.NhanVienId).Distinct().ToList();
        var lichIds = ds.Select(n => n.LichLamViecId).ToList();
        var ncIds = ds.Select(n => n.Id).ToList();

        var nv = await db.NhanVien.AsNoTracking().Where(n => nvIds.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, n => (n.MaNhanVien, n.HoTen), ct);
        var caCuaLich = await db.LichLamViec.AsNoTracking().Where(l => lichIds.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, l => l.CaId, ct);
        var caIds = caCuaLich.Values.Distinct().ToList();
        var ca = (await db.Ca.AsNoTracking().Include(c => c.DoanGio).Where(c => caIds.Contains(c.Id)).ToListAsync(ct))
            .ToDictionary(c => c.Id);
        var giaiTrinh = (await db.DonGiaiTrinhChamCong.AsNoTracking().Where(g => ncIds.Contains(g.NgayCongId))
                .Select(g => new { g.Id, g.NgayCongId, g.TrangThai, g.GioVaoDeNghi, g.GioRaDeNghi, g.LyDo }).ToListAsync(ct))
            .GroupBy(g => g.NgayCongId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Id).Select(x =>
                new GiaiTrinhTomTatDto(x.Id, x.TrangThai, Utc(x.GioVaoDeNghi), Utc(x.GioRaDeNghi), x.LyDo)).First());
        var log = kemLog ? await LogAsync(ds, ct) : [];

        var homNay = time.HomNay();
        var han = await thamSo.LaySoNguyenAsync(MaThamSo.CcGiaiTrinhHanNgay, ct: ct);
        var kyChot = await db.KhoangDaChotAsync(ds.Min(n => n.Ngay), ds.Max(n => n.Ngay), ct);
        var suaDuoc = user.CoQuyen(DanhSachQuyen.ChamCongSua, PhamViDuLieu.BoPhan)
            ? (await (await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.ChamCongSua, ct))
                .Where(n => nvIds.Contains(n.Id)).Select(n => n.Id).ToListAsync(ct)).ToHashSet()
            : [];
        var lapOTHo = user.CoQuyen(DanhSachQuyen.DonTao, PhamViDuLieu.BoPhan);

        return [.. ds.Select(n =>
        {
            var c = ca[caCuaLich[n.LichLamViecId]];
            var gt = giaiTrinh.GetValueOrDefault(n.Id);
            var mo = !kyChot.ThuocKhoang(n.Ngay);
            var cuaToi = user.NhanVienId == n.NhanVienId;
            var canhBao = n.MaCanhBao is null ? [] : n.MaCanhBao.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var thaoTac = new ThaoTacNgayCongDto(
                GiaiTrinh: cuaToi && mo && DuocGiaiTrinh.Contains(n.TrangThai) && homNay <= n.Ngay.AddDays(han)
                    && gt?.TrangThai != TrangThaiDon.ChoDuyet,
                NhapTay: mo && suaDuoc.Contains(n.NhanVienId),
                LapPhieuOTLe: mo && canhBao.Contains(MaCanhBaoNgayCong.LamLeChuaPhieu) && (cuaToi || lapOTHo));
            return new NgayCongDto(n.Id, n.NhanVienId, nv[n.NhanVienId].MaNhanVien, nv[n.NhanVienId].HoTen, n.Ngay, c.Id, c.Ma,
                c.MauHienThi, KhungGio(c), Utc(n.GioVaoThucTe), Utc(n.GioRaThucTe), n.PhutDiMuon, n.PhutVeSom, n.GioLamThucTe,
                n.GioDem, n.GioOTPhatSinh, n.GioOTCongNhan, n.SoCong, n.SoCongNghi, n.TrangThai, n.LaNhapTay, n.LyDoDieuChinh,
                canhBao, log.GetValueOrDefault(n.Id) ?? [], gt, thaoTac, Utc(n.ThoiDiemTinh)!.Value);
        })];
    }

    /// <summary>"06:00–14:00, 17:00–21:00".</summary>
    public static string KhungGio(Ca c) => string.Join(", ", c.DoanGio.Where(d => !d.DaXoa).OrderBy(d => d.ThuTu)
        .Select(d => $"{d.GioBatDau:HH\\:mm}–{d.GioKetThuc:HH\\:mm}"));

    /// <summary>Log của từng ngày công: ghi nhận cho ngày đó, hoặc rơi trong cửa sổ [B − 6h, E + 8h] của ca.</summary>
    private async Task<Dictionary<int, IReadOnlyList<LogChamCongDto>>> LogAsync(IReadOnlyList<NgayCong> ds, CancellationToken ct)
    {
        var kq = new Dictionary<int, IReadOnlyList<LogChamCongDto>>();
        foreach (var n in ds)
        {
            var tu = time.SangUtc(n.Ngay.ToDateTime(TimeOnly.MinValue).AddHours(-6));
            var den = time.SangUtc(n.Ngay.AddDays(1).ToDateTime(TimeOnly.MinValue).AddHours(14));
            var log = await db.LogChamCong.AsNoTracking()
                .Where(l => l.NhanVienId == n.NhanVienId && (l.NgayGhiNhan == n.Ngay || (l.ThoiDiem >= tu && l.ThoiDiem <= den)))
                .OrderBy(l => l.ThoiDiem)
                .Select(l => new LogChamCongDto(l.Id, l.ThoiDiem, l.Nguon, l.NgayGhiNhan, l.LyDo, l.NguoiTao)).ToListAsync(ct);
            kq[n.Id] = [.. log.Select(l => l with { ThoiDiem = DateTime.SpecifyKind(l.ThoiDiem, DateTimeKind.Utc) })];
        }
        return kq;
    }

    private static DateTime? Utc(DateTime? d) => d is { } x ? DateTime.SpecifyKind(x, DateTimeKind.Utc) : null;
}
