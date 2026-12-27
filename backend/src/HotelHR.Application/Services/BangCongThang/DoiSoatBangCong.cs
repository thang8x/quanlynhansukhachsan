using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>
/// Đối soát bảng công (module-5/02 §7.5, analyze/chot-doi-soat-cong §6) – chỉ đọc. ĐS-01..03 chặn chốt (E8054),
/// ĐS-04..08 cảnh báo. So <b>bảng công đã lưu</b> với nguồn tại thời điểm kiểm (ĐS-02/03 lệch khi nguồn đổi mà chưa tổng hợp lại).
/// </summary>
public sealed class DoiSoatBangCong(IAppDbContext db, NapBangCong nap, IGioThucTeNguon gioThucTe, TimeProvider time)
{
    public const string DS01 = "DS-01", DS02 = "DS-02", DS03 = "DS-03", DS04 = "DS-04", DS05 = "DS-05", DS06 = "DS-06",
        DS07 = "DS-07", DS08 = "DS-08";
    public static readonly string[] MaChan = [DS01, DS02, DS03];
    public static readonly string[] TatCaMa = [DS01, DS02, DS03, DS04, DS05, DS06, DS07, DS08];
    private const string MaChanThongBao = "E8054";
    private const string W8042 = "W8042";

    /// <summary>ĐS-01: dòng lịch ca làm đã công bố (≤ hôm qua, trong khoảng làm việc) chưa có ngày công.</summary>
    public async Task<List<(int NhanVienId, DateOnly Ngay)>> ThieuNgayCongAsync(KyLuong ky, IReadOnlySet<int>? dsBp,
        CancellationToken ct)
    {
        var homQua = time.HomNay().AddDays(-1);
        var den = ky.DenNgay < homQua ? ky.DenNgay : homQua;
        return [.. (await db.LichLamViec.AsNoTracking()
            .Where(l => l.Ngay >= ky.TuNgay && l.Ngay <= den && !l.Ca.LaCaNghi
                && (l.TrangThai == TrangThaiLich.DaCongBo || l.TrangThai == TrangThaiLich.DaKhoa)
                && (dsBp == null || dsBp.Contains(l.NhanVien.BoPhanId))
                && l.NhanVien.NgayVaoLam <= l.Ngay && (l.NhanVien.NgayNghiViec == null || l.NhanVien.NgayNghiViec >= l.Ngay)
                && !db.NgayCong.Any(n => n.LichLamViecId == l.Id))
            .Select(l => new { l.NhanVienId, l.Ngay }).ToListAsync(ct)).Select(x => (x.NhanVienId, x.Ngay))];
    }

    /// <param name="tinh">Kết quả tính hiện tại (dùng cho ĐS-07/08 – cảnh báo dòng).</param>
    public async Task<List<DongDoiSoatDto>> KiemAsync(KyLuong ky, IReadOnlySet<int>? dsBp,
        IReadOnlyList<BangCongNhanVien> tinh, CancellationToken ct)
    {
        var kq = new List<DongDoiSoatDto>();
        kq.AddRange((await ThieuNgayCongAsync(ky, dsBp, ct))
            .Select(x => new DongDoiSoatDto(DS01, true, x.NhanVienId, x.Ngay, null, null, MaChanThongBao)));

        var ids = tinh.Select(x => x.NhanVienId).ToList();
        var luu = await db.BangCong.AsNoTracking().Where(b => b.KyLuongId == ky.Id && ids.Contains(b.NhanVienId))
            .ToDictionaryAsync(b => b.NhanVienId, ct);
        var nghi = (await nap.NghiAsync(ids, ky.TuNgay, ky.DenNgay, ct)).ToLookup(x => x.NhanVienId, x => x.N);
        var ot = (await nap.OTAsync(ids, ky.TuNgay, ky.DenNgay, ct)).ToLookup(x => x.NhanVienId, x => x.O);
        foreach (var id in ids)
        {
            luu.TryGetValue(id, out var b);
            var nguonNghi = TinhBangCong.TongCotNghi(nghi[id]);
            var bangNghi = b is null ? 0 : b.CongPhepNam + b.CongNghiBu + b.CongViecRiengCoLuong + b.CongKhongLuong + b.CongOmDauThaiSan;
            if (nguonNghi != bangNghi) kq.Add(new(DS02, true, id, null, bangNghi, nguonNghi, MaChanThongBao));
            var nguonOT = ot[id].Sum(x => x.SoGio);
            var bangOT = b is null ? 0 : b.GioOT150 + b.GioOT200 + b.GioOT300;
            if (nguonOT != bangOT || (b?.GioOTDem ?? 0) != ot[id].Where(x => x.LaDem).Sum(x => x.SoGio))
                kq.Add(new(DS03, true, id, null, bangOT, nguonOT, MaChanThongBao));
        }

        await PhepNamAsync(ky, ids, luu, kq, ct);
        await LechGioQuetAsync(ky, ids, kq, ct);
        kq.AddRange((await db.NgayCong.AsNoTracking()
            .Where(n => ids.Contains(n.NhanVienId) && n.Ngay >= ky.TuNgay && n.Ngay <= ky.DenNgay
                && n.MaCanhBao != null && n.MaCanhBao.Contains(W8042))
            .Select(n => new { n.NhanVienId, n.Ngay }).ToListAsync(ct))
            .Select(x => new DongDoiSoatDto(DS06, false, x.NhanVienId, x.Ngay, null, null, W8042)));
        foreach (var t in tinh)
            foreach (var (ma, ngay) in t.CanhBao)
                kq.Add(ma == CanhBaoBangCong.VuotCongChuan
                    ? new(DS08, false, t.NhanVienId, null, t.SoLieu.CongThucTe + t.SoLieu.TongNghi + t.SoLieu.CongNghiLe,
                        t.SoLieu.CongChuan, MaLoiBangCong.CanhBaoChung)
                    : new(DS07, false, t.NhanVienId, ngay, null, null,
                        ma == CanhBaoBangCong.LamLeChuaPhieu ? "W8040" : MaLoiBangCong.CanhBaoChung, ma));
        return kq;
    }

    /// <summary>ĐS-04: công phép năm bảng công so với sổ bút toán Trừ − Hoàn lại của đơn có ngày hiệu lực trong kỳ.</summary>
    private async Task PhepNamAsync(KyLuong ky, List<int> ids, Dictionary<int, BangCong> luu, List<DongDoiSoatDto> kq,
        CancellationToken ct)
    {
        var so = await db.SoDuNghi.AsNoTracking()
            .Where(x => ids.Contains(x.NhanVienId) && x.LoaiQuy == LoaiQuyNghi.PhepNam && x.DonTuId != null
                && (x.LoaiButToan == LoaiButToanNghi.Tru || x.LoaiButToan == LoaiButToanNghi.HoanLai)
                && x.NgayHieuLuc >= ky.TuNgay && x.NgayHieuLuc <= ky.DenNgay)
            .GroupBy(x => x.NhanVienId).Select(g => new { g.Key, Tong = g.Sum(x => x.SoLuong) })
            .ToDictionaryAsync(x => x.Key, x => Math.Abs(x.Tong), ct);
        foreach (var id in ids)
        {
            var bang = luu.TryGetValue(id, out var b) ? b.CongPhepNam : 0;
            var nguon = so.GetValueOrDefault(id);
            if (bang != nguon) kq.Add(new(DS04, false, id, null, bang, nguon, MaLoiBangCong.CanhBaoChung));
        }
    }

    /// <summary>ĐS-05: phiếu OT đã xác nhận mà giờ xác nhận lệch giờ quét &gt; 5' (W8020).</summary>
    private async Task LechGioQuetAsync(KyLuong ky, List<int> ids, List<DongDoiSoatDto> kq, CancellationToken ct)
    {
        var phieu = await db.PhieuOT.AsNoTracking()
            .Where(p => p.DaXacNhanGio && p.TrangThai == TrangThaiDon.DaDuyet && ids.Contains(p.NhanVienId)
                && p.NgayOT >= ky.TuNgay && p.NgayOT <= ky.DenNgay
                && p.ThoiDiemBatDauThucTe != null && p.ThoiDiemKetThucThucTe != null)
            .Select(p => new { p.NhanVienId, p.NgayOT, Tu = p.ThoiDiemBatDauThucTe!.Value, Den = p.ThoiDiemKetThucThucTe!.Value })
            .ToListAsync(ct);
        foreach (var p in phieu)
        {
            var q = await gioThucTe.LayGioThucTeAsync(p.NhanVienId, p.NgayOT, ct);
            if (DoiChieuGioOT.CanhBao(time.SangDiaPhuong(p.Tu), time.SangDiaPhuong(p.Den), q) == DoiChieuGioOT.LechGioQuet)
                kq.Add(new(DS05, false, p.NhanVienId, p.NgayOT, null, null, DoiChieuGioOT.LechGioQuet));
        }
    }

    /// <summary>Tổng hợp theo mã cho <c>dieuKienChot</c> / <c>tongTheoMa</c>.</summary>
    public static IReadOnlyList<SoLuongTheoMaDoiSoatDto> TongTheoMa(IEnumerable<DongDoiSoatDto> ds)
    {
        var dem = ds.GroupBy(x => x.Ma).ToDictionary(g => g.Key, g => g.Count());
        return [.. TatCaMa.Select(m => new SoLuongTheoMaDoiSoatDto(m, dem.GetValueOrDefault(m)))];
    }
}
