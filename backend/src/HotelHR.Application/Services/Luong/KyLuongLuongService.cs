using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong;

/// <summary>
/// Kỳ lương phía Lương (FR-BD-04..06 – M6-AN-02 BD-04..06): danh sách kỳ, quỹ service charge, hệ số lương hiệu quả tháng.
/// Kỳ do M5 tạo – ở đây chỉ đọc kỳ đã có.
/// </summary>
public interface IKyLuongLuongService
{
    /// <summary>Danh sách kỳ, lọc theo năm và / hoặc trạng thái kỳ (VD kỳ đã khóa làm kỳ gốc truy lĩnh).</summary>
    Task<IReadOnlyList<KyLuongLuongTomTatDto>> DanhSachKyLuongAsync(int? nam, TrangThaiKyLuong? trangThai = null,
        CancellationToken ct = default);
    /// <summary>Một kỳ theo id; null nếu không tồn tại.</summary>
    Task<KyLuongLuongTomTatDto?> KyLuongAsync(int kyLuongId, CancellationToken ct = default);
    Task<KyLuongLuongTomTatDto> CapNhatQuySVCAsync(int kyLuongId, decimal soTien, string rowVersion, CancellationToken ct = default);
    Task<IReadOnlyList<HeSoHieuQuaNhanVienDto>> HeSoHieuQuaAsync(int kyLuongId, int? boPhanId, CancellationToken ct = default);
    /// <summary>Ghi đè (upsert) hệ số của các NV gửi lên; trả số dòng đã ghi.</summary>
    Task<int> CapNhatHeSoHieuQuaAsync(int kyLuongId, IReadOnlyList<HeSoHieuQuaLenh> ds, CancellationToken ct = default);
}

public sealed class KyLuongLuongService(IAppDbContext db, IThamSoService thamSo, TrangThaiKyLuongLuong trangThai)
    : IKyLuongLuongService
{
    public const int SoDongHeSoToiDa = 500;
    public const decimal HeSoToiDa = 2m;
    public const decimal BuocHeSo = 0.05m;
    public const decimal QuySVCToiDa = 100_000_000_000m;

    /// <summary>3 truy vấn cố định (kỳ, bảng lương, lịch sử tham số SVC) – không tăng theo số kỳ (review 6A M-03).</summary>
    public async Task<IReadOnlyList<KyLuongLuongTomTatDto>> DanhSachKyLuongAsync(int? nam, TrangThaiKyLuong? trangThai = null,
        CancellationToken ct = default)
    {
        var q = db.KyLuong.AsNoTracking();
        if (nam is { } n) q = q.Where(k => k.Nam == n);
        if (trangThai is { } tt) q = q.Where(k => k.TrangThai == tt);
        var ky = await q.OrderByDescending(k => k.Nam).ThenByDescending(k => k.Thang).ToListAsync(ct);
        if (ky.Count == 0) return [];
        var ids = ky.Select(k => k.Id).ToList();
        var bang = await db.BangLuong.AsNoTracking().Where(b => ids.Contains(b.KyLuongId))
            .Select(b => new { b.KyLuongId, Dto = new BangLuongTomTatDto(b.Id, b.TrangThai, b.CanTinhLai, b.TongThucLinh, b.ChiTiet.Count) })
            .ToDictionaryAsync(b => b.KyLuongId, b => b.Dto, ct);
        var svc = await LichSuHinhThucSVCAsync(ct);
        return [.. ky.Select(k => TomTat(k, bang.GetValueOrDefault(k.Id), HinhThucSVC(svc, k.DenNgay)))];
    }

    public async Task<KyLuongLuongTomTatDto?> KyLuongAsync(int kyLuongId, CancellationToken ct = default) =>
        await db.KyLuong.AsNoTracking().AnyAsync(k => k.Id == kyLuongId, ct) ? await DanhSachTheoIdAsync(kyLuongId, ct) : null;

    public async Task<KyLuongLuongTomTatDto> CapNhatQuySVCAsync(int kyLuongId, decimal soTien, string rowVersion, CancellationToken ct = default)
    {
        if (soTien < 0 || soTien > QuySVCToiDa || soTien != decimal.Truncate(soTien))
            throw new LoiNghiepVuException(MaLoiLuong.QuySvcKhongHopLe, "Quỹ service charge phải là số nguyên đồng, từ 0 đến 100 tỷ.");
        await db.TrongTransactionAsync(async c =>
        {
            await db.KhoaUngDungAsync(TrangThaiKyLuongLuong.TaiNguyenKhoa(kyLuongId), c);
            var ky = await trangThai.DamBaoNhapLieuAsync(kyLuongId, c);
            db.KiemTra(ky, rowVersion);
            if (ky.QuyServiceCharge == soTien) return 0;
            ky.QuyServiceCharge = soTien;
            await trangThai.DanhDauTinhLaiAsync(kyLuongId, c);
            await db.LuuCoKiemTraAsync(c);
            return 0;
        }, ct);
        return await DanhSachTheoIdAsync(kyLuongId, ct);
    }

    public async Task<IReadOnlyList<HeSoHieuQuaNhanVienDto>> HeSoHieuQuaAsync(int kyLuongId, int? boPhanId, CancellationToken ct = default)
    {
        var ky = await db.KyLuong.AsNoTracking().FirstOrDefaultAsync(k => k.Id == kyLuongId, ct)
            ?? throw new LoiNghiepVuException(MaLoiLuong.KhongTimThay, "Kỳ lương không tồn tại.");
        var luong = await LuongHieuQuaTrongKyAsync(ky, ct);
        if (luong.Count == 0) return [];
        var nvIds = luong.Keys.ToList();
        var qNv = db.NhanVien.AsNoTracking().Where(n => nvIds.Contains(n.Id));
        if (boPhanId is { } bp) qNv = qNv.Where(n => n.BoPhanId == bp);
        var nv = await qNv.Select(n => new { n.Id, n.MaNhanVien, n.HoTen, TenBoPhan = n.BoPhan.Ten }).ToListAsync(ct);
        var heSo = await db.HeSoHieuQuaThang.AsNoTracking().Where(h => h.KyLuongId == kyLuongId)
            .ToDictionaryAsync(h => h.NhanVienId, ct);
        return [.. nv.OrderBy(n => n.MaNhanVien).Select(n =>
        {
            var h = heSo.GetValueOrDefault(n.Id);
            return new HeSoHieuQuaNhanVienDto(n.Id, n.MaNhanVien, n.HoTen, n.TenBoPhan, luong[n.Id], h?.HeSo ?? 1m, h is null, h?.GhiChu);
        })];
    }

    public async Task<int> CapNhatHeSoHieuQuaAsync(int kyLuongId, IReadOnlyList<HeSoHieuQuaLenh> ds, CancellationToken ct = default)
    {
        if (ds.Count == 0) return 0;
        if (ds.Count > SoDongHeSoToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Tối đa {SoDongHeSoToiDa} dòng mỗi lần lưu.");
        if (ds.Select(d => d.NhanVienId).Distinct().Count() != ds.Count)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Danh sách hệ số trùng nhân viên.");
        foreach (var d in ds)
        {
            if (!HeSoHopLe(d.HeSo))
                throw new LoiNghiepVuException(MaLoiLuong.HeSoKhongHopLe, "Hệ số từ 0 đến 2, bước 0,05.", [d.NhanVienId.ToString()]);
            KiemTra.TuyChon(d.GhiChu, "ghi chú", 500);
        }
        return await db.TrongTransactionAsync(async c =>
        {
            await db.KhoaUngDungAsync(TrangThaiKyLuongLuong.TaiNguyenKhoa(kyLuongId), c);
            var ky = await trangThai.DamBaoNhapLieuAsync(kyLuongId, c);
            var luong = await LuongHieuQuaTrongKyAsync(ky, c);
            var ngoai = ds.FirstOrDefault(d => !luong.ContainsKey(d.NhanVienId));
            if (ngoai is not null)
                throw new LoiNghiepVuException(MaLoiLuong.NhanVienKhongThuocKy,
                    "Nhân viên không có lương hiệu quả trong kỳ.", [ngoai.NhanVienId.ToString()]);
            var ids = ds.Select(d => d.NhanVienId).ToList();
            var cu = await db.HeSoHieuQuaThang.Where(h => h.KyLuongId == kyLuongId && ids.Contains(h.NhanVienId))
                .ToDictionaryAsync(h => h.NhanVienId, c);
            var doi = 0;
            foreach (var d in ds)
            {
                var ghiChu = KiemTra.TuyChon(d.GhiChu, "ghi chú", 500);
                if (!cu.TryGetValue(d.NhanVienId, out var h))
                {
                    db.HeSoHieuQuaThang.Add(new HeSoHieuQuaThang { KyLuongId = kyLuongId, NhanVienId = d.NhanVienId, HeSo = d.HeSo, GhiChu = ghiChu });
                    doi++;
                }
                else if (h.HeSo != d.HeSo || h.GhiChu != ghiChu)
                {
                    (h.HeSo, h.GhiChu) = (d.HeSo, ghiChu);
                    doi++;
                }
            }
            if (doi > 0) await trangThai.DanhDauTinhLaiAsync(kyLuongId, c);
            await db.LuuCoKiemTraAsync(c);
            return doi;
        }, ct);
    }

    /// <summary>Hệ số 0–2, bước 0,05 (FR-BD-06).</summary>
    public static bool HeSoHopLe(decimal heSo) =>
        heSo >= 0 && heSo <= HeSoToiDa && heSo / BuocHeSo == decimal.Truncate(heSo / BuocHeSo);

    /// <summary>
    /// Lương hiệu quả của NV trong kỳ – đoạn lương áp dụng muộn nhất giao với kỳ (đổi lương giữa kỳ lấy mức sau).
    /// Chỉ NV có lương hiệu quả &gt; 0.
    /// </summary>
    private async Task<Dictionary<int, decimal>> LuongHieuQuaTrongKyAsync(KyLuong ky, CancellationToken ct)
    {
        var doan = await db.LuongApDung.AsNoTracking()
            .Where(l => l.TuNgay <= ky.DenNgay
                && (l.TuNgayKeTiep == null || l.TuNgayKeTiep > ky.TuNgay)
                && (l.NgayKetThucHopDong == null || l.NgayKetThucHopDong >= ky.TuNgay))
            .Select(l => new { l.NhanVienId, l.TuNgay, l.LuongHieuQua }).ToListAsync(ct);
        return doan.GroupBy(d => d.NhanVienId)
            .Select(g => g.OrderByDescending(d => d.TuNgay).First())
            .Where(d => d.LuongHieuQua > 0)
            .ToDictionary(d => d.NhanVienId, d => d.LuongHieuQua);
    }

    private async Task<KyLuongLuongTomTatDto> DanhSachTheoIdAsync(int kyLuongId, CancellationToken ct)
    {
        var k = await db.KyLuong.AsNoTracking().FirstAsync(x => x.Id == kyLuongId, ct);
        var bang = await db.BangLuong.AsNoTracking().Where(b => b.KyLuongId == kyLuongId)
            .Select(b => new BangLuongTomTatDto(b.Id, b.TrangThai, b.CanTinhLai, b.TongThucLinh, b.ChiTiet.Count))
            .FirstOrDefaultAsync(ct);
        var hinhThuc = await thamSo.LayGiaTriAsync(MaThamSo.SvcHinhThucChiTra, k.DenNgay, ct) ?? ThamSoLuongDinhNghia.SvcGopKyLuong;
        return TomTat(k, bang, hinhThuc);
    }

    /// <summary>Toàn bộ lịch sử tham số hình thức chi SVC, ngày hiệu lực giảm dần (vài dòng).</summary>
    private async Task<List<(DateOnly NgayHieuLuc, string GiaTri)>> LichSuHinhThucSVCAsync(CancellationToken ct) =>
        (await db.ThamSoHeThong.AsNoTracking().Where(t => t.Ma == MaThamSo.SvcHinhThucChiTra)
            .OrderByDescending(t => t.NgayHieuLuc).Select(t => new { t.NgayHieuLuc, t.GiaTri }).ToListAsync(ct))
        .Select(t => (t.NgayHieuLuc, t.GiaTri)).ToList();

    /// <summary>Cùng quy tắc <see cref="IThamSoService.LayGiaTriAsync"/>: giá trị có ngày hiệu lực muộn nhất ≤ ngày áp dụng.</summary>
    internal static string HinhThucSVC(IEnumerable<(DateOnly NgayHieuLuc, string GiaTri)> lichSuGiam, DateOnly ngay) =>
        lichSuGiam.Where(t => t.NgayHieuLuc <= ngay).Select(t => t.GiaTri).FirstOrDefault() ?? ThamSoLuongDinhNghia.SvcGopKyLuong;

    private static KyLuongLuongTomTatDto TomTat(KyLuong k, BangLuongTomTatDto? bang, string hinhThuc)
    {
        var choPhep = k.TrangThai != Domain.Enums.TrangThaiKyLuong.DaKhoa
            && (bang is null || bang.TrangThai == Domain.Enums.TrangThaiBangLuong.Nhap);
        return new KyLuongLuongTomTatDto(k.Id, k.Nam, k.Thang, k.TuNgay, k.DenNgay, k.TrangThai, k.QuyServiceCharge, hinhThuc,
            choPhep, bang, DongThoi.MaHoa(k.RowVersion));
    }
}
