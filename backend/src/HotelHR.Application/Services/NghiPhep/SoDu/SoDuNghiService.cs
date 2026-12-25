using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.SoDu;

/// <summary>
/// Sổ cái số dư nghỉ (module-4/02 §3): tính khả dụng, phân bổ, ghi bút toán tạm giữ / trừ / hoàn.
/// Các hàm ghi chỉ thêm bút toán vào context – người gọi lưu trong <c>TrongTransactionAsync</c> và gọi
/// <see cref="KhoaNhanVienAsync"/> trước khi đọc số dư để tuần tự hóa theo NV.
/// </summary>
public interface ISoDuNghiService
{
    /// <summary>Hạn dùng tồn của năm phép: <c>KyPhepNam.HanTon</c>, chưa có kỳ ⇒ <c>PHEP_TON_HAN</c> năm sau.</summary>
    Task<DateOnly> HanTonAsync(int namPhep, CancellationToken ct = default);
    /// <summary><c>PHEP_TON_HAN</c> ("MM-dd") áp cho năm sau năm phép – hạn mặc định khi tạo kỳ.</summary>
    Task<DateOnly> HanTonMacDinhAsync(int namPhep, CancellationToken ct = default);
    Task KhoaNhanVienAsync(int nhanVienId, CancellationToken ct = default);
    /// <summary>Khả dụng phép theo năm phép (Σ bút toán, gồm tạm giữ). <paramref name="boQuaDonTuId"/>: cộng lại tạm giữ của đơn.</summary>
    Task<IReadOnlyDictionary<int, decimal>> KhaDungPhepAsync(int nhanVienId, int? boQuaDonTuId = null,
        CancellationToken ct = default);
    /// <summary>Các nguồn nghỉ bù còn lại &gt; 0 (BR-SD-01 – đã trừ tạm giữ).</summary>
    Task<IReadOnlyList<NguonBu>> NguonNghiBuAsync(int nhanVienId, int? boQuaDonTuId = null,
        CancellationToken ct = default);
    Task<IReadOnlyList<PhanBoPhep>> PhanBoPhepAsync(int nhanVienId, IReadOnlyList<NgayTru> ngay,
        int? boQuaDonTuId = null, CancellationToken ct = default);
    Task<IReadOnlyList<PhanBoBu>> PhanBoNghiBuAsync(int nhanVienId, DateOnly ngayCuoi, decimal gio,
        int? boQuaDonTuId = null, CancellationToken ct = default);
    /// <summary>Thêm bút toán nếu <c>MaNguon</c> chưa có (chống trùng job / nhập lại). Trả false khi đã có.</summary>
    Task<bool> GhiNeuChuaCoAsync(SoDuNghi butToan, CancellationToken ct = default);
    Task TamGiuAsync(int nhanVienId, int donTuId, LoaiQuyNghi quy, IReadOnlyList<NgayTru> ngay,
        CancellationToken ct = default);
    Task HoanTamGiuAsync(int donTuId, DateOnly ngayHieuLuc, CancellationToken ct = default);
    /// <summary>Duyệt: hoàn toàn bộ tạm giữ của đơn rồi phân bổ lại và ghi <c>Tru</c>.</summary>
    Task TruAsync(int nhanVienId, int donTuId, LoaiQuyNghi quy, IReadOnlyList<NgayTru> ngay, DateOnly ngayHieuLuc,
        CancellationToken ct = default);
    /// <summary>Hủy / rút ngắn sau duyệt: hoàn <paramref name="soLuong"/> từ phần đã trừ (năm / hạn muộn nhất trước).</summary>
    Task HoanLaiAsync(int donTuId, LoaiQuyNghi quy, decimal soLuong, DateOnly ngayHoan, CancellationToken ct = default);
}

public sealed class SoDuNghiService(IAppDbContext db, IThamSoService thamSo) : ISoDuNghiService
{
    private static readonly LoaiButToanNghi[] TamGiuVaHoan = [LoaiButToanNghi.TamGiu, LoaiButToanNghi.HoanTamGiu];

    public async Task<DateOnly> HanTonAsync(int namPhep, CancellationToken ct = default)
    {
        var ky = await db.KyPhepNam.AsNoTracking().Where(k => k.Nam == namPhep)
            .Select(k => (DateOnly?)k.HanTon).FirstOrDefaultAsync(ct);
        return ky ?? await HanTonMacDinhAsync(namPhep, ct);
    }

    public async Task<DateOnly> HanTonMacDinhAsync(int namPhep, CancellationToken ct = default)
    {
        var giaTri = await thamSo.LayGiaTriAsync(MaThamSo.PhepTonHan, ct: ct) ?? "03-31";
        return DateOnly.ParseExact($"{namPhep + 1:D4}-{giaTri}", "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    public Task KhoaNhanVienAsync(int nhanVienId, CancellationToken ct = default) =>
        db.KhoaUngDungAsync($"SoDuNghi:{nhanVienId}", ct);

    public async Task<IReadOnlyDictionary<int, decimal>> KhaDungPhepAsync(int nhanVienId, int? boQuaDonTuId = null,
        CancellationToken ct = default)
    {
        var ds = await db.SoDuNghi.AsNoTracking()
            .Where(x => x.NhanVienId == nhanVienId && x.LoaiQuy == LoaiQuyNghi.PhepNam && x.NamPhep != null)
            .Where(x => boQuaDonTuId == null || x.DonTuId != boQuaDonTuId || !TamGiuVaHoan.Contains(x.LoaiButToan))
            .Select(x => new { NamPhep = x.NamPhep!.Value, x.SoLuong })
            .ToListAsync(ct);
        return ds.GroupBy(x => x.NamPhep).ToDictionary(g => g.Key, g => g.Sum(x => x.SoLuong));
    }

    public async Task<IReadOnlyList<NguonBu>> NguonNghiBuAsync(int nhanVienId, int? boQuaDonTuId = null,
        CancellationToken ct = default)
    {
        var ds = await db.SoDuNghi.AsNoTracking()
            .Where(x => x.NhanVienId == nhanVienId && x.LoaiQuy == LoaiQuyNghi.NghiBu)
            .Select(x => new { x.Id, x.SoLuong, x.ButToanGocId, x.NgayHieuLuc, x.NgayHetHan, x.DonTuId, x.LoaiButToan })
            .ToListAsync(ct);
        var theoId = ds.ToDictionary(x => x.Id);
        var nguon = ds.Where(x => x.ButToanGocId == null && x.SoLuong > 0).ToDictionary(x => x.Id, x => x.SoLuong);
        foreach (var x in ds.Where(x => x.ButToanGocId != null))
        {
            if (boQuaDonTuId != null && x.DonTuId == boQuaDonTuId && TamGiuVaHoan.Contains(x.LoaiButToan)) continue;
            // Gốc = nguồn cộng (trừ trỏ nguồn; hoàn trỏ bút toán trừ ⇒ lần ngược tối đa vài bước).
            var goc = x.ButToanGocId!.Value;
            for (var i = 0; i < 4 && theoId.TryGetValue(goc, out var cha) && cha.ButToanGocId is int tiep; i++) goc = tiep;
            if (nguon.ContainsKey(goc)) nguon[goc] += x.SoLuong;
        }
        return [.. nguon.Where(n => n.Value > 0).Select(n => theoId[n.Key])
            .Select(x => new NguonBu(x.Id, x.NgayHieuLuc, x.NgayHetHan ?? DateOnly.MaxValue, nguon[x.Id], x.DonTuId))
            .OrderBy(x => x.HanDung).ThenBy(x => x.ButToanId)];
    }

    public async Task<IReadOnlyList<PhanBoPhep>> PhanBoPhepAsync(int nhanVienId, IReadOnlyList<NgayTru> ngay,
        int? boQuaDonTuId = null, CancellationToken ct = default)
    {
        if (ngay.Count == 0) return [];
        var khaDung = await KhaDungPhepAsync(nhanVienId, boQuaDonTuId, ct);
        var namCo = await db.SoDuNghi.AsNoTracking()
            .Where(x => x.NhanVienId == nhanVienId && x.LoaiQuy == LoaiQuyNghi.PhepNam
                && x.LoaiButToan == LoaiButToanNghi.CapPhep && x.NamPhep != null)
            .Select(x => x.NamPhep!.Value).Distinct().ToListAsync(ct);
        var hanTon = new Dictionary<int, DateOnly>();
        foreach (var nam in ngay.Select(d => d.Ngay.Year - 1).Distinct())
            hanTon[nam] = await HanTonAsync(nam, ct);
        var phanBo = PhanBoSoDu.PhanBoPhepNam(ngay, khaDung, n => hanTon[n],
            n => namCo.Contains(n) || khaDung.ContainsKey(n));
        return [.. phanBo.Select(p => p with { NgayHetHan = p.NamPhep < ngay.Min(d => d.Ngay).Year ? hanTon[p.NamPhep] : null })];
    }

    public async Task<IReadOnlyList<PhanBoBu>> PhanBoNghiBuAsync(int nhanVienId, DateOnly ngayCuoi, decimal gio,
        int? boQuaDonTuId = null, CancellationToken ct = default) =>
        PhanBoSoDu.PhanBoNghiBu(await NguonNghiBuAsync(nhanVienId, boQuaDonTuId, ct), ngayCuoi, gio);

    public async Task<bool> GhiNeuChuaCoAsync(SoDuNghi butToan, CancellationToken ct = default)
    {
        if (butToan.MaNguon is { } ma)
        {
            if (db.SoDuNghi.Local.Any(x => x.NhanVienId == butToan.NhanVienId && x.MaNguon == ma)) return false;
            if (await db.SoDuNghi.AnyAsync(x => x.NhanVienId == butToan.NhanVienId && x.MaNguon == ma, ct)) return false;
        }
        db.SoDuNghi.Add(butToan);
        return true;
    }

    public async Task TamGiuAsync(int nhanVienId, int donTuId, LoaiQuyNghi quy, IReadOnlyList<NgayTru> ngay,
        CancellationToken ct = default)
    {
        await KhoaNhanVienAsync(nhanVienId, ct);
        await GhiPhanBoAsync(nhanVienId, donTuId, quy, ngay, LoaiButToanNghi.TamGiu, ngay.Min(d => d.Ngay),
            boQuaDonTuId: null, ct);
    }

    public async Task HoanTamGiuAsync(int donTuId, DateOnly ngayHieuLuc, CancellationToken ct = default)
    {
        var tamGiu = await db.SoDuNghi.Where(x => x.DonTuId == donTuId && x.LoaiButToan == LoaiButToanNghi.TamGiu)
            .ToListAsync(ct);
        var daHoan = await db.SoDuNghi.Where(x => x.DonTuId == donTuId && x.LoaiButToan == LoaiButToanNghi.HoanTamGiu)
            .Select(x => x.ButToanGocId).ToListAsync(ct);
        foreach (var tg in tamGiu.Where(t => !daHoan.Contains(t.Id)))
            db.SoDuNghi.Add(new SoDuNghi
            {
                NhanVienId = tg.NhanVienId, LoaiQuy = tg.LoaiQuy, LoaiButToan = LoaiButToanNghi.HoanTamGiu,
                SoLuong = -tg.SoLuong, NamPhep = tg.NamPhep, NgayHieuLuc = ngayHieuLuc, NgayHetHan = Han(tg.NgayHetHan, ngayHieuLuc),
                DonTuId = donTuId, ButToanGoc = tg,
            });
    }

    public async Task TruAsync(int nhanVienId, int donTuId, LoaiQuyNghi quy, IReadOnlyList<NgayTru> ngay,
        DateOnly ngayHieuLuc, CancellationToken ct = default)
    {
        await KhoaNhanVienAsync(nhanVienId, ct);
        await HoanTamGiuAsync(donTuId, ngayHieuLuc, ct);
        await GhiPhanBoAsync(nhanVienId, donTuId, quy, ngay, LoaiButToanNghi.Tru, ngayHieuLuc, donTuId, ct);
    }

    public async Task HoanLaiAsync(int donTuId, LoaiQuyNghi quy, decimal soLuong, DateOnly ngayHoan,
        CancellationToken ct = default)
    {
        var ds = await db.SoDuNghi
            .Where(x => x.DonTuId == donTuId && x.LoaiQuy == quy
                && (x.LoaiButToan == LoaiButToanNghi.Tru || x.LoaiButToan == LoaiButToanNghi.HoanLai))
            .ToListAsync(ct);
        if (ds.Count == 0) return;
        await KhoaNhanVienAsync(ds[0].NhanVienId, ct);
        var tru = ds.Where(x => x.LoaiButToan == LoaiButToanNghi.Tru)
            .Select(t => (ButToan: t, Con: -t.SoLuong - ds.Where(h => h.ButToanGocId == t.Id).Sum(h => h.SoLuong)))
            .Where(x => x.Con > 0)
            .OrderByDescending(x => x.ButToan.NamPhep ?? 0).ThenByDescending(x => x.ButToan.NgayHetHan)
            .ThenByDescending(x => x.ButToan.Id)
            .ToList();
        var can = soLuong;
        foreach (var (t, con) in tru)
        {
            if (can <= 0) break;
            var lay = Math.Min(can, con);
            can -= lay;
            db.SoDuNghi.Add(new SoDuNghi
            {
                NhanVienId = t.NhanVienId, LoaiQuy = quy, LoaiButToan = LoaiButToanNghi.HoanLai, SoLuong = lay,
                NamPhep = t.NamPhep, NgayHieuLuc = ngayHoan, NgayHetHan = Han(t.NgayHetHan, ngayHoan), DonTuId = donTuId, ButToanGoc = t,
            });
            if (quy == LoaiQuyNghi.PhepNam && t.NamPhep is int nam && await DaChotTonAsync(nam, ct))
                // BR-CN-03 (v0.13): hoàn vào tồn đã chốt ⇒ quy đổi tiền bổ sung, ghi vào ngày hoàn (kỳ lương đang mở).
                db.SoDuNghi.Add(new SoDuNghi
                {
                    NhanVienId = t.NhanVienId, LoaiQuy = quy, LoaiButToan = LoaiButToanNghi.QuyDoiTienPhepTon,
                    SoLuong = -lay, NamPhep = nam, NgayHieuLuc = ngayHoan, DonTuId = donTuId,
                    GhiChu = $"Hoàn vào phép tồn {nam} đã chốt tồn",
                });
        }
    }

    /// <summary>
    /// Hạn của bút toán đối ứng (tạm giữ / trừ / hoàn): giữ hạn nguồn để nhận biết phần dùng tồn, nhưng không trước ngày hiệu lực
    /// (CK_SoDuNghi_NgayHetHan) khi bút toán ghi sau hạn (duyệt / hoàn muộn).
    /// </summary>
    private static DateOnly? Han(DateOnly? han, DateOnly ngayHieuLuc) => han is DateOnly h && h < ngayHieuLuc ? ngayHieuLuc : han;

    private Task<bool> DaChotTonAsync(int nam, CancellationToken ct) =>
        db.KyPhepNam.AnyAsync(k => k.Nam == nam && k.TrangThai == TrangThaiKyPhep.DaChotTon, ct);

    private async Task GhiPhanBoAsync(int nhanVienId, int donTuId, LoaiQuyNghi quy, IReadOnlyList<NgayTru> ngay,
        LoaiButToanNghi loai, DateOnly ngayHieuLuc, int? boQuaDonTuId, CancellationToken ct)
    {
        if (quy == LoaiQuyNghi.PhepNam)
        {
            foreach (var p in await PhanBoPhepAsync(nhanVienId, ngay, boQuaDonTuId, ct))
                db.SoDuNghi.Add(new SoDuNghi
                {
                    NhanVienId = nhanVienId, LoaiQuy = quy, LoaiButToan = loai, SoLuong = -p.SoLuong,
                    NamPhep = p.NamPhep, NgayHieuLuc = ngayHieuLuc, NgayHetHan = Han(p.NgayHetHan, ngayHieuLuc), DonTuId = donTuId,
                });
            return;
        }
        var gio = ngay.Sum(d => d.SoLuong);
        foreach (var p in await PhanBoNghiBuAsync(nhanVienId, ngay.Max(d => d.Ngay), gio, boQuaDonTuId, ct))
            db.SoDuNghi.Add(new SoDuNghi
            {
                NhanVienId = nhanVienId, LoaiQuy = quy, LoaiButToan = loai, SoLuong = -p.SoGio,
                NgayHieuLuc = ngayHieuLuc, NgayHetHan = Han(p.HanDung, ngayHieuLuc), DonTuId = donTuId, ButToanGocId = p.ButToanGocId,
            });
    }
}
