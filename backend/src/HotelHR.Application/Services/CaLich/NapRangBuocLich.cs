using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>
/// Nạp <see cref="DuLieuRangBuoc"/> một lượt cho NV của các bộ phận + NV chỉ định × [tu − 7, den + 7] (02 §3.5):
/// lịch (mọi trạng thái), ca + đoạn, đơn nghỉ đã duyệt, HĐ, chứng chỉ, giờ OT tháng, định biên, ngày lễ, kỳ đã chốt.
/// </summary>
public sealed class NapRangBuocLich(IAppDbContext db, IThamSoService thamSo)
{
    private const int NgayDem = 7;
    private static readonly TrangThaiHopDong[] HopDongCoHieuLuc =
        [TrangThaiHopDong.HieuLuc, TrangThaiHopDong.DaKy, TrangThaiHopDong.HetHan, TrangThaiHopDong.ChamDut];
    private static readonly TrangThaiDon[] OTDaDuyet = [TrangThaiDon.ChoDuyet, TrangThaiDon.ChoGMDuyet, TrangThaiDon.DaDuyet];

    public async Task<DuLieuRangBuoc> NapAsync(IReadOnlyCollection<int> boPhanIds, IReadOnlyCollection<int> nhanVienIds,
        DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        var tu = tuNgay.AddDays(-NgayDem);
        var den = denNgay.AddDays(NgayDem);
        var bp = boPhanIds.ToList();
        var chiDinh = nhanVienIds.ToList();

        var nv = await db.NhanVien.AsNoTracking()
            .Where(n => chiDinh.Contains(n.Id) || bp.Contains(n.BoPhanId))
            .Select(n => new NhanVienRangBuoc(n.Id, n.BoPhanId, n.NgayVaoLam, n.NgayNghiViec, n.NhomLaoDong))
            .ToDictionaryAsync(n => n.Id, ct);
        var ids = nv.Keys.ToList();

        var lich = await db.LichLamViec.AsNoTracking()
            .Where(l => l.Ngay >= tu && l.Ngay <= den && (ids.Contains(l.NhanVienId) || (l.BoPhanLamViecId != null && bp.Contains(l.BoPhanLamViecId.Value))))
            .Select(l => new { l.NhanVienId, l.Ngay, l.CaId, l.BoPhanLamViecId }).ToListAsync(ct);
        var ca = (await db.Ca.AsNoTracking().Include(c => c.DoanGio).ToListAsync(ct))
            .ToDictionary(c => c.Id, c => new CaRangBuoc(c.Id, c.BoPhanId, c.LaCaNghi, CaDto.DuLieu(c), c.LaCaHanhChinh));

        var nghi = await db.DonNghiPhepNgay.AsNoTracking()
            .Where(x => ids.Contains(x.DonTu.NhanVienId) && x.DonTu.TrangThai == TrangThaiDon.DaDuyet && x.Ngay >= tu && x.Ngay <= den)
            .Select(x => new { x.DonTu.NhanVienId, x.Ngay, x.Buoi }).ToListAsync(ct);
        var hopDong = await db.HopDong.AsNoTracking()
            .Where(h => ids.Contains(h.NhanVienId) && HopDongCoHieuLuc.Contains(h.TrangThai) && h.NgayHieuLuc <= den)
            .Select(h => new { h.NhanVienId, h.NgayHieuLuc, Den = h.NgayChamDut ?? h.NgayHetHan }).ToListAsync(ct);
        var chungChi = await db.ChungChi.AsNoTracking()
            .Where(c => ids.Contains(c.NhanVienId) && c.NgayHetHan != null && c.NgayHetHan <= den)
            .GroupBy(c => c.NhanVienId).Select(g => new { g.Key, HetHan = g.Min(c => c.NgayHetHan!.Value) }).ToListAsync(ct);

        var dauThang = new DateOnly(tu.Year, tu.Month, 1);
        var gioOT = (await db.PhieuOTPhanDoan.AsNoTracking()
                .Where(p => ids.Contains(p.PhieuOT.NhanVienId) && OTDaDuyet.Contains(p.PhieuOT.TrangThai)
                    && p.NgayLich >= dauThang && p.NgayLich <= den)
                .Select(p => new { p.PhieuOT.NhanVienId, p.NgayLich, p.TuLuc, p.DenLuc }).ToListAsync(ct))
            .GroupBy(p => (p.NhanVienId, p.NgayLich.Year, p.NgayLich.Month))
            .ToDictionary(g => g.Key, g => (decimal)g.Sum(p => (p.DenLuc - p.TuLuc).TotalHours));

        var dinhBien = await NapDinhBienAsync(db, bp, ct);
        var ngayLe = (await db.NgayLe.AsNoTracking().Where(x => x.Ngay >= tu && x.Ngay <= den).Select(x => x.Ngay).ToListAsync(ct)).ToHashSet();

        return new DuLieuRangBuoc(
            nv, ca,
            lich.GroupBy(l => (l.NhanVienId, l.Ngay)).ToDictionary(g => g.Key, g => new OLichCo(g.First().CaId, g.First().BoPhanLamViecId)),
            nghi.GroupBy(x => (x.NhanVienId, x.Ngay)).ToDictionary(g => g.Key, g => g.Any(x => x.Buoi == BuoiNghi.CaNgay) || g.Select(x => x.Buoi).Distinct().Count() > 1 ? BuoiNghi.CaNgay : g.First().Buoi),
            [.. hopDong.Select(h => (h.NhanVienId, h.NgayHieuLuc, h.Den))],
            chungChi.ToDictionary(c => c.Key, c => c.HetHan),
            gioOT,
            dinhBien,
            ngayLe,
            await db.KhoangDaChotAsync(tu, den, ct),
            new ThamSoRangBuoc(
                await thamSo.LaySoThapPhanAsync(MaThamSo.LichNghiGiuaCaToiThieuGio, ct: ct),
                await thamSo.LaySoThapPhanAsync(MaThamSo.LichNghiTuanToiThieuGio, ct: ct),
                await thamSo.LaySoThapPhanAsync(MaThamSo.OtTranThang, ct: ct)));
    }

    /// <summary>Nạp định biên mặc định + theo mùa của các bộ phận và mùa đang hoạt động (BR-MUA-02).</summary>
    public static async Task<BangDinhBien> NapDinhBienAsync(IAppDbContext db, IReadOnlyCollection<int> boPhanIds, CancellationToken ct)
    {
        var dong = await db.DinhBien.AsNoTracking().Where(x => boPhanIds.Contains(x.BoPhanId))
            .Select(x => new { x.BoPhanId, x.CaId, x.LoaiNgay, x.MuaKinhDoanhId, x.SoNguoiToiThieu }).ToListAsync(ct);
        if (dong.Count == 0) return BangDinhBien.Rong;
        var mua = await db.MuaKinhDoanh.AsNoTracking().Where(m => m.DangHoatDong)
            .Select(m => new MuaTra(m.Id, m.TuNgay, m.DenNgay, m.UuTien, m.LapHangNam)).ToListAsync(ct);
        return new BangDinhBien(dong.ToDictionary(x => (x.BoPhanId, x.CaId, x.LoaiNgay, x.MuaKinhDoanhId), x => x.SoNguoiToiThieu), mua);
    }
}
