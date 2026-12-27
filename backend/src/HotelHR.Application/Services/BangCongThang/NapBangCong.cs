using HotelHR.Application.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>
/// Nạp dữ liệu nguồn bảng công theo lô (module-5/02 §7.1, 03 §7 – LINQ group-by, không view): NV có thời gian làm việc
/// giao kỳ, ngày công, lịch, ngày lễ, ngày nghỉ của đơn đã duyệt, phân đoạn OT đã xác nhận giờ.
/// </summary>
public sealed class NapBangCong(IAppDbContext db, TimeProvider time)
{
    /// <param name="boPhanIds">null = mọi bộ phận; lọc theo bộ phận hiện tại của NV.</param>
    /// <param name="nhanVienIds">null = mọi NV.</param>
    public async Task<IReadOnlyList<BangCongNhanVien>> TinhAsync(DateOnly tu, DateOnly den, IReadOnlySet<int>? boPhanIds,
        IReadOnlyCollection<int>? nhanVienIds, CancellationToken ct)
    {
        var qNv = db.NhanVien.AsNoTracking()
            .Where(n => n.NgayVaoLam <= den && (n.NgayNghiViec == null || n.NgayNghiViec >= tu));
        if (boPhanIds is not null) qNv = qNv.Where(n => boPhanIds.Contains(n.BoPhanId));
        if (nhanVienIds is not null) qNv = qNv.Where(n => nhanVienIds.Contains(n.Id));
        var nv = await qNv.Select(n => new { n.Id, n.BoPhanId, n.NhomLaoDong, n.NgayVaoLam, n.NgayNghiViec }).ToListAsync(ct);
        if (nv.Count == 0) return [];
        var ids = nv.Select(n => n.Id).ToList();

        var ngayCong = (await db.NgayCong.AsNoTracking()
            .Where(x => ids.Contains(x.NhanVienId) && x.Ngay >= tu && x.Ngay <= den)
            .Select(x => new
            {
                x.NhanVienId, N = new NgayCongNguon(x.Ngay, x.SoCong, x.TrangThai, x.PhutDiMuon, x.PhutVeSom, x.GioLamThucTe,
                    x.GioDem, x.GioOTPhatSinh, x.GioOTCongNhan, x.MaCanhBao),
            }).ToListAsync(ct)).ToLookup(x => x.NhanVienId, x => x.N);
        var lich = (await db.LichLamViec.AsNoTracking()
            .Where(l => ids.Contains(l.NhanVienId) && l.Ngay >= tu && l.Ngay <= den)
            .Select(l => new { l.NhanVienId, l.Ngay, l.Ca.LaCaNghi }).ToListAsync(ct)).ToLookup(x => x.NhanVienId);
        var nghi = (await NghiAsync(ids, tu, den, ct)).ToLookup(x => x.NhanVienId, x => x.N);
        var ot = (await OTAsync(ids, tu, den, ct)).ToLookup(x => x.NhanVienId, x => x.O);
        var ngayLe = (await db.NgayLe.AsNoTracking().Where(x => x.Ngay >= tu && x.Ngay <= den).Select(x => x.Ngay)
            .ToListAsync(ct)).ToHashSet();
        var homNay = time.HomNay();

        return [.. nv.Select(n => TinhBangCong.Tinh(new DuLieuBangCongNv(n.Id, n.BoPhanId,
            n.NhomLaoDong == NhomLaoDong.BO ? NhomLaoDong.BO : NhomLaoDong.XoayCa, n.NgayVaoLam,
            n.NgayNghiViec, [.. ngayCong[n.Id]], lich[n.Id].GroupBy(x => x.Ngay).ToDictionary(g => g.Key, g => g.All(x => x.LaCaNghi)),
            [.. nghi[n.Id]], [.. ot[n.Id]]), tu, den, homNay, ngayLe))];
    }

    public async Task<List<(int NhanVienId, NghiNguon N)>> NghiAsync(IReadOnlyCollection<int>? ids, DateOnly tu, DateOnly den,
        CancellationToken ct) =>
        [.. (await db.DonNghiPhepNgay.AsNoTracking()
            .Where(x => x.DonTu.TrangThai == TrangThaiDon.DaDuyet && x.Ngay >= tu && x.Ngay <= den
                && (ids == null || ids.Contains(x.DonTu.NhanVienId)))
            .Select(x => new { x.DonTu.NhanVienId, x.Ngay, x.DonTu.LoaiNghiPhep!.Nhom, x.SoNgay, x.SoGio })
            .ToListAsync(ct)).Select(x => (x.NhanVienId, new NghiNguon(x.Ngay, x.Nhom, x.SoNgay, x.SoGio)))];

    public async Task<List<(int NhanVienId, OTNguon O)>> OTAsync(IReadOnlyCollection<int>? ids, DateOnly tu, DateOnly den,
        CancellationToken ct) =>
        [.. (await db.PhieuOTPhanDoan.AsNoTracking()
            .Where(d => d.PhieuOT.TrangThai == TrangThaiDon.DaDuyet && d.PhieuOT.DaXacNhanGio
                && d.NgayLich >= tu && d.NgayLich <= den && (ids == null || ids.Contains(d.PhieuOT.NhanVienId)))
            .Select(d => new { d.PhieuOT.NhanVienId, d.LoaiNgay, d.LaDem, d.SoGio })
            .ToListAsync(ct)).Select(x => (x.NhanVienId, new OTNguon(x.LoaiNgay, x.LaDem, x.SoGio)))];
}
