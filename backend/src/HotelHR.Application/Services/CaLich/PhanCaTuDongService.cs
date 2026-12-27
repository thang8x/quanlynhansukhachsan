using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Phân ca tự động (M5-AN-06, API-TD-01/02): xem trước không ghi; ghi bản nháp <c>Nguon = TuDong</c> trong một giao dịch.</summary>
public interface IPhanCaTuDongService
{
    Task<KetQuaPhanCaTuDongDto> XemTruocAsync(PhanCaTuDongLenh lenh, CancellationToken ct = default);
    Task<KetQuaPhanCaTuDongDto> GhiAsync(PhanCaTuDongLenh lenh, CancellationToken ct = default);
}

public sealed class PhanCaTuDongService(IAppDbContext db, PhamViLich phamVi, NapRangBuocLich nap, IThamSoService thamSo)
    : IPhanCaTuDongService
{
    public Task<KetQuaPhanCaTuDongDto> XemTruocAsync(PhanCaTuDongLenh lenh, CancellationToken ct = default) => ChayAsync(lenh, false, ct);

    public Task<KetQuaPhanCaTuDongDto> GhiAsync(PhanCaTuDongLenh lenh, CancellationToken ct = default) =>
        db.TrongTransactionAsync(c => ChayAsync(lenh, true, c), ct);

    private async Task<KetQuaPhanCaTuDongDto> ChayAsync(PhanCaTuDongLenh l, bool ghi, CancellationToken ct)
    {
        await phamVi.DamBaoBoPhanAsync(l.BoPhanId, PhamViLich.QuanLy, ct);
        await phamVi.DamBaoKhoangAsync(l.TuNgay, l.DenNgay, ct);

        var nvGoc = await db.NhanVien.AsNoTracking()
            .Where(n => n.BoPhanId == l.BoPhanId && n.NhomLaoDong == NhomLaoDong.XoayCa && n.TrangThai != TrangThaiNhanVien.DaNghiViec
                && n.NgayVaoLam <= l.DenNgay && (n.NgayNghiViec == null || n.NgayNghiViec >= l.TuNgay))
            .OrderBy(n => n.MaNhanVien).Select(n => new { n.Id, n.MaNhanVien, n.NgayVaoLam, n.NgayNghiViec, n.KipId }).ToListAsync(ct);
        var caHoatDong = await db.Ca.AsNoTracking().Where(c => c.DangHoatDong && (c.BoPhanId == null || c.BoPhanId == l.BoPhanId))
            .Select(c => new { c.Id, c.Ma, c.LaCaNghi, c.LaCaHanhChinh, c.BoPhanId }).ToListAsync(ct);
        var caLam = caHoatDong.Where(c => !c.LaCaNghi && !c.LaCaHanhChinh).Select(c => c.Id).ToList();
        var caOff = caHoatDong.Where(c => c.LaCaNghi).OrderBy(c => c.BoPhanId == null ? 0 : 1).ThenBy(c => c.Id).Select(c => (int?)c.Id).FirstOrDefault();
        var ids = nvGoc.Select(n => n.Id).ToList();
        var duLieu = await nap.NapAsync([l.BoPhanId], ids, l.TuNgay, l.DenNgay, ct);
        if (ids.Count == 0 || caOff is null || caLam.Count == 0 || !CoDinhBien(duLieu, l, caLam))
            throw new LoiNghiepVuException(MaLoiCaLich.KhongDuDuLieuPhanCaTuDong, "Bộ phận không có nhân viên xoay ca hoặc chưa có định biên.");

        var q = db.LichLamViec.Where(x => ids.Contains(x.NhanVienId) && x.Ngay >= l.TuNgay && x.Ngay <= l.DenNgay);
        var hienCo = (ghi ? await q.ToListAsync(ct) : await q.AsNoTracking().ToListAsync(ct)).ToDictionary(x => (x.NhanVienId, x.Ngay));
        var khoa = hienCo.Where(x => !ChoGhi(x.Value, l.GhiDeNhapTuDong)).Select(x => x.Key).ToHashSet();
        foreach (var k in duLieu.KyDaChot)
            foreach (var n in ids)
                for (var ngay = Max(k.Tu, l.TuNgay); ngay <= Min(k.Den, l.DenNgay); ngay = ngay.AddDays(1)) khoa.Add((n, ngay));

        var caNen = l.DungKipLamNen ? await CaNenAsync(nvGoc.Where(n => n.KipId != null).Select(n => (n.Id, n.KipId!.Value)).ToList(), l, ct) : [];
        var kq = PhanCaTuDong.Giai(new DauVaoPhanCaTuDong(l.BoPhanId, l.TuNgay, l.DenNgay,
            [.. nvGoc.Select(n => new NhanVienPhanCa(n.Id, n.MaNhanVien, n.NgayVaoLam, n.NgayNghiViec))], caLam, caOff.Value, duLieu,
            khoa, caNen, await thamSo.LaySoNguyenAsync(MaThamSo.PhanCaTuDongGioiHanGiay, ct: ct) * 1000));

        var o = kq.O.OrderBy(x => x.Key.Item1).ThenBy(x => x.Key.Item2)
            .Select(x => new OLichDeXuatDto(x.Key.Item1, x.Key.Item2, x.Value,
                !hienCo.TryGetValue(x.Key, out var cu) || cu.CaId != x.Value || cu.Nguon != NguonLich.TuDong)).ToList();
        // Xem trước và ghi cùng trả số ô sẽ / đã ghi (ô đổi so với hiện có).
        var soGhi = o.Count(x => x.LaThayDoi);
        if (ghi)
        {
            foreach (var x in o.Where(x => x.LaThayDoi))
            {
                if (hienCo.TryGetValue((x.NhanVienId, x.Ngay), out var dong)) (dong.CaId, dong.Nguon, dong.KipId) = (x.CaId, NguonLich.TuDong, null);
                else db.LichLamViec.Add(new LichLamViec
                {
                    NhanVienId = x.NhanVienId, Ngay = x.Ngay, CaId = x.CaId, TrangThai = TrangThaiLich.Nhap, Nguon = NguonLich.TuDong,
                });
            }
            await db.LuuCoKiemTraAsync(ct);
        }
        return new KetQuaPhanCaTuDongDto(o, kq.TyLeLapDinhBien, kq.Thieu, kq.CanhBao, kq.CongBang, soGhi, khoa.Count);
    }

    /// <summary>BR-TD-01: chỉ ghi đè nháp do hệ thống sinh (mẫu xoay vòng; nháp tự động khi được phép).</summary>
    public static bool ChoGhi(LichLamViec x, bool ghiDeNhapTuDong) => x.TrangThai == TrangThaiLich.Nhap
        && (x.Nguon == NguonLich.MauXoayVong || (x.Nguon == NguonLich.TuDong && ghiDeNhapTuDong));

    private static bool CoDinhBien(DuLieuRangBuoc d, PhanCaTuDongLenh l, List<int> caLam)
    {
        for (var ngay = l.TuNgay; ngay <= l.DenNgay; ngay = ngay.AddDays(1))
            if (d.DinhBien.TheoNgay(ngay, d.NgayLe, l.BoPhanId).Any(x => caLam.Contains(x.CaId))) return true;
        return false;
    }

    private async Task<Dictionary<(int, DateOnly), int>> CaNenAsync(List<(int NvId, int KipId)> nvKip, PhanCaTuDongLenh l,
        CancellationToken ct)
    {
        var kipIds = nvKip.Select(x => x.KipId).Distinct().ToList();
        var kips = (await db.Kip.AsNoTracking().Include(k => k.MauXoayVong).ThenInclude(m => m.ChiTiet)
                .Where(k => kipIds.Contains(k.Id)).ToListAsync(ct))
            .Select(k => new KipSinhLich(k.Id, k.NgayBatDauChuKy,
                [.. k.MauXoayVong.ChiTiet.Where(c => !c.DaXoa).OrderBy(c => c.NgayThu).Select(c => c.CaId)]))
            .Where(k => k.CaTheoNgay.Count > 0).ToDictionary(k => k.KipId);
        var kq = new Dictionary<(int, DateOnly), int>();
        foreach (var (nvId, kipId) in nvKip)
            if (kips.TryGetValue(kipId, out var kip))
                for (var ngay = l.TuNgay; ngay <= l.DenNgay; ngay = ngay.AddDays(1)) kq[(nvId, ngay)] = SinhLich.CaCuaNgay(kip, ngay);
        return kq;
    }

    private static DateOnly Max(DateOnly a, DateOnly b) => a > b ? a : b;
    private static DateOnly Min(DateOnly a, DateOnly b) => a < b ? a : b;
}
