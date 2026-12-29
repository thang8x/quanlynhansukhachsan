using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong;

/// <summary>
/// Biến động lương của kỳ (FR-BD-01..03, FR-BD-07 – M6-AN-02 BD-01..03). Ghi trong khóa <c>BangLuong:{kyLuongId}</c>,
/// chặn khi bảng đã trình; bảng Nháp ⇒ cần tính lại.
/// </summary>
public interface IBienDongLuongService
{
    Task<IReadOnlyList<BienDongLuongDto>> DanhSachAsync(int kyLuongId, LocBienDong loc, CancellationToken ct = default);
    Task<IReadOnlyList<TongBienDongTheoKhoanDto>> TongTheoKhoanAsync(int kyLuongId, CancellationToken ct = default);
    Task<BienDongLuongDto> NhapAsync(NhapBienDongLenh lenh, CancellationToken ct = default);
    /// <summary>Xóa mềm; trả id đã xóa.</summary>
    Task<int> XoaAsync(int id, string rowVersion, CancellationToken ct = default);
}

public sealed class BienDongLuongService(IAppDbContext db, TrangThaiKyLuongLuong trangThai) : IBienDongLuongService
{
    public const int DoDaiGhiChu = 500;

    public async Task<IReadOnlyList<BienDongLuongDto>> DanhSachAsync(int kyLuongId, LocBienDong loc, CancellationToken ct = default)
    {
        var q = db.BienDongLuong.AsNoTracking().Where(b => b.KyLuongId == kyLuongId);
        if (loc.BoPhanId is { } bp) q = q.Where(b => b.NhanVien.BoPhanId == bp);
        if (loc.KhoanLuongId is { } kl) q = q.Where(b => b.KhoanLuongId == kl);
        if (loc.Nguon is { } ng) q = q.Where(b => b.Nguon == ng);
        var ds = await ChieuAsync(q, ct);
        var tk = loc.TimKiem?.Trim();
        return string.IsNullOrEmpty(tk) ? ds
            : [.. ds.Where(x => x.HoTen.Contains(tk, StringComparison.OrdinalIgnoreCase)
                || x.MaNhanVien.Contains(tk, StringComparison.OrdinalIgnoreCase))];
    }

    public async Task<IReadOnlyList<TongBienDongTheoKhoanDto>> TongTheoKhoanAsync(int kyLuongId, CancellationToken ct = default)
    {
        var tong = await db.BienDongLuong.AsNoTracking().Where(b => b.KyLuongId == kyLuongId)
            .Select(b => new { b.KhoanLuongId, b.SoTien }).ToListAsync(ct);
        var ids = tong.Select(t => t.KhoanLuongId).Distinct().ToList();
        var khoan = await db.KhoanLuong.AsNoTracking().Where(k => ids.Contains(k.Id)).ToDictionaryAsync(k => k.Id, ct);
        return [.. tong.GroupBy(t => t.KhoanLuongId).Select(g => (k: khoan[g.Key], g))
            .OrderBy(x => x.k.ThuTuHienThi).ThenBy(x => x.k.Ma)
            .Select(x => new TongBienDongTheoKhoanDto(x.k.Id, x.k.Ma, x.k.Ten, x.k.Loai, x.g.Count(), x.g.Sum(t => t.SoTien)))];
    }

    public async Task<BienDongLuongDto> NhapAsync(NhapBienDongLenh lenh, CancellationToken ct = default)
    {
        var ghiChu = KiemTra.TuyChon(lenh.GhiChu, "ghi chú", DoDaiGhiChu);
        var id = await db.TrongTransactionAsync(async c =>
        {
            await db.KhoaUngDungAsync(TrangThaiKyLuongLuong.TaiNguyenKhoa(lenh.KyLuongId), c);
            var ky = await trangThai.DamBaoNhapLieuAsync(lenh.KyLuongId, c);
            var khoan = await db.KhoanLuong.FirstOrDefaultAsync(k => k.Id == lenh.KhoanLuongId, c);
            Nem(KiemTraBienDong.Khoan(khoan), "Khoản không tồn tại, đã ngừng hoặc không cho nhập tay.");
            Nem(KiemTraBienDong.SoTien(lenh.SoTien), "Số tiền phải là số nguyên đồng, lớn hơn 0 và không quá 1 tỷ.");
            var nv = await db.NhanVien.AsNoTracking().Where(n => n.Id == lenh.NhanVienId)
                .Select(n => new NhanVienBienDong(n.Id, n.NgayVaoLam, n.NgayNghiViec)).FirstOrDefaultAsync(c);
            Nem(KiemTraBienDong.NhanVien(nv, khoan!, ky), "Nhân viên không thuộc kỳ lương.");
            var kyGoc = lenh.KyGocId is { } g
                ? await db.KyLuong.AsNoTracking().Where(k => k.Id == g)
                    .Select(k => new KyGocBienDong(k.Id, k.DenNgay, k.TrangThai)).FirstOrDefaultAsync(c)
                : null;
            Nem(KiemTraBienDong.KyGoc(khoan!, kyGoc, lenh.KyGocId, ky),
                "Truy thu / truy lĩnh cần kỳ gốc đã khóa trước kỳ này; khoản khác không có kỳ gốc.");

            var x = await TimHoacTaoAsync(lenh, c);
            x.NhanVienId = lenh.NhanVienId;
            x.KhoanLuongId = lenh.KhoanLuongId;
            x.SoTien = lenh.SoTien;
            x.KyGocId = lenh.KyGocId;
            x.GhiChu = ghiChu;
            await trangThai.DanhDauTinhLaiAsync(lenh.KyLuongId, c);
            await db.LuuCoKiemTraAsync(c);
            return x.Id;
        }, ct);
        return (await ChieuAsync(db.BienDongLuong.AsNoTracking().Where(b => b.Id == id), ct))[0];
    }

    public async Task<int> XoaAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        var kyLuongId = await db.BienDongLuong.AsNoTracking().Where(b => b.Id == id).Select(b => (int?)b.KyLuongId)
            .FirstOrDefaultAsync(ct) ?? throw KhongTimThay();
        return await db.TrongTransactionAsync(async c =>
        {
            await db.KhoaUngDungAsync(TrangThaiKyLuongLuong.TaiNguyenKhoa(kyLuongId), c);
            await trangThai.DamBaoNhapLieuAsync(kyLuongId, c);
            var x = await db.BienDongLuong.FirstOrDefaultAsync(b => b.Id == id, c) ?? throw KhongTimThay();
            db.KiemTra(x, rowVersion);
            db.BienDongLuong.Remove(x);
            await trangThai.DanhDauTinhLaiAsync(kyLuongId, c);
            await db.LuuCoKiemTraAsync(c);
            return id;
        }, ct);
    }

    private async Task<BienDongLuong> TimHoacTaoAsync(NhapBienDongLenh lenh, CancellationToken ct)
    {
        if (lenh.Id is not { } id)
        {
            var moi = new BienDongLuong { KyLuongId = lenh.KyLuongId, Nguon = NguonBienDong.NhapTay };
            db.BienDongLuong.Add(moi);
            return moi;
        }
        var x = await db.BienDongLuong.FirstOrDefaultAsync(b => b.Id == id && b.KyLuongId == lenh.KyLuongId, ct)
            ?? throw KhongTimThay();
        db.KiemTra(x, lenh.RowVersion ?? throw new LoiNghiepVuException(DongThoi.MaLoi, "Thiếu phiên bản dữ liệu."));
        return x;
    }

    /// <summary>Chiếu dòng biến động – một truy vấn có join NV / bộ phận / khoản / kỳ gốc.</summary>
    internal static async Task<IReadOnlyList<BienDongLuongDto>> ChieuAsync(IQueryable<BienDongLuong> q, CancellationToken ct)
    {
        var ds = await q.OrderBy(b => b.NhanVien.MaNhanVien).ThenBy(b => b.KhoanLuong.ThuTuHienThi).ThenBy(b => b.Id)
            .Select(b => new
            {
                b.Id, b.NhanVienId, b.NhanVien.MaNhanVien, b.NhanVien.HoTen, TenBoPhan = b.NhanVien.BoPhan.Ten,
                b.KhoanLuongId, MaKhoan = b.KhoanLuong.Ma, TenKhoan = b.KhoanLuong.Ten, b.KhoanLuong.Loai, b.SoTien,
                b.KyGocId, KyGocNam = (int?)b.KyGoc!.Nam, KyGocThang = (int?)b.KyGoc!.Thang, b.Nguon, b.GhiChu,
                b.NguoiTao, b.NgayTao, b.RowVersion,
            }).ToListAsync(ct);
        return [.. ds.Select(b => new BienDongLuongDto(b.Id, b.NhanVienId, b.MaNhanVien, b.HoTen, b.TenBoPhan, b.KhoanLuongId,
            b.MaKhoan, b.TenKhoan, b.Loai, b.SoTien, b.KyGocId,
            b.KyGocNam is { } n ? string.Create(CultureInfo.InvariantCulture, $"{b.KyGocThang:D2}/{n}") : null,
            b.Nguon, b.GhiChu, b.NguoiTao, DateTime.SpecifyKind(b.NgayTao, DateTimeKind.Utc), DongThoi.MaHoa(b.RowVersion)))];
    }

    private static void Nem(string? ma, string thongDiep)
    {
        if (ma is not null) throw new LoiNghiepVuException(ma, thongDiep);
    }

    private static LoiNghiepVuException KhongTimThay() => new(MaLoiLuong.KhongTimThay, "Biến động không tồn tại.");
}
