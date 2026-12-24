using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.LuongApDung;

/// <summary>
/// Lương áp dụng theo ngày / khoảng (FR-LG-01, 02 – analyze/luong-ap-dung API-LG-001…003). Nguồn: <c>vw_LuongApDung</c>
/// (đoạn lương HĐ + phụ lục hiệu lực) và <c>HopDongPhuCap</c> (phụ cấp theo ngày).
/// </summary>
public interface ILuongApDungService
{
    /// <summary>Có kiểm quyền: chính NV, hoặc <c>HOP_DONG.XEM_LUONG</c> trong phạm vi.</summary>
    Task<LuongApDungDto?> TheoNgayAsync(int nhanVienId, DateOnly ngay, CancellationToken ct = default);

    /// <summary>Có kiểm quyền; khoảng ≤ 366 ngày; đoạn liền kề cùng mức được gộp.</summary>
    Task<IReadOnlyList<DoanLuongApDungDto>> TheoKhoangAsync(
        int nhanVienId, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);

    /// <summary>Nội bộ (form phụ lục, gợi ý tái ký, M5) – không kiểm quyền.</summary>
    Task<LuongApDungDto?> TinhTheoNgayAsync(int nhanVienId, DateOnly ngay, CancellationToken ct = default);

    /// <summary>Nội bộ – không kiểm quyền.</summary>
    Task<IReadOnlyList<DoanLuongApDungDto>> TinhTheoKhoangAsync(
        int nhanVienId, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
}

public sealed class LuongApDungService(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi)
    : ILuongApDungService
{
    public const int SoNgayToiDa = 366;

    public async Task<LuongApDungDto?> TheoNgayAsync(int nhanVienId, DateOnly ngay, CancellationToken ct = default)
    {
        await DamBaoQuyenAsync(nhanVienId, ct);
        return await TinhTheoNgayAsync(nhanVienId, ngay, ct);
    }

    public async Task<IReadOnlyList<DoanLuongApDungDto>> TheoKhoangAsync(
        int nhanVienId, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        KiemTraKhoang(tuNgay, denNgay);
        await DamBaoQuyenAsync(nhanVienId, ct);
        return await TinhTheoKhoangAsync(nhanVienId, tuNgay, denNgay, ct);
    }

    public async Task<LuongApDungDto?> TinhTheoNgayAsync(int nhanVienId, DateOnly ngay, CancellationToken ct = default) =>
        (await TaiAsync(nhanVienId, ct)).TaiNgay(ngay);

    public async Task<IReadOnlyList<DoanLuongApDungDto>> TinhTheoKhoangAsync(
        int nhanVienId, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        KiemTraKhoang(tuNgay, denNgay);
        return (await TaiAsync(nhanVienId, ct)).TheoKhoang(tuNgay, denNgay);
    }

    private static void KiemTraKhoang(DateOnly tu, DateOnly den)
    {
        if (tu > den || den.DayNumber - tu.DayNumber + 1 > SoNgayToiDa)
            throw new LoiNghiepVuException(MaLoiHopDong.KhoangNgay,
                $"Khoảng ngày không hợp lệ (từ ngày ≤ đến ngày, tối đa {SoNgayToiDa} ngày).");
    }

    /// <summary>Chính NV luôn xem được; người khác cần XEM_LUONG với NV đó (thiếu ⇒ KHONG_DU_QUYEN, không trả null).</summary>
    private async Task DamBaoQuyenAsync(int nhanVienId, CancellationToken ct)
    {
        if (user.NhanVienId == nhanVienId) return;
        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, DanhSachQuyen.HopDongXemLuong, ct);
    }

    private async Task<BangLuongApDung> TaiAsync(int nhanVienId, CancellationToken ct)
    {
        var doan = await db.LuongApDung.AsNoTracking().Where(v => v.NhanVienId == nhanVienId).ToListAsync(ct);
        var dsHd = doan.Select(d => d.HopDongId).Distinct().ToList();
        var phuCap = await db.HopDongPhuCap.AsNoTracking().Include(p => p.LoaiPhuCap)
            .Where(p => dsHd.Contains(p.HopDongId)).ToListAsync(ct);
        return new BangLuongApDung(doan, phuCap);
    }
}

/// <summary>Tính thuần trên dữ liệu đã nạp của một NV (tách để test không cần CSDL).</summary>
public sealed class BangLuongApDung(IReadOnlyList<LuongApDungView> doan, IReadOnlyList<HopDongPhuCap> phuCap)
{
    public LuongApDungDto? TaiNgay(DateOnly d)
    {
        var x = doan.Where(v => v.TuNgay <= d && (v.TuNgayKeTiep is not { } k || d < k)
                && (v.NgayKetThucHopDong is not { } kt || d <= kt))
            .OrderByDescending(v => v.TuNgay).ThenByDescending(v => v.HopDongId).FirstOrDefault();
        if (x is null) return null;
        var pc = phuCap.Where(p => p.HopDongId == x.HopDongId && p.NgayHieuLuc <= d)
            .GroupBy(p => p.LoaiPhuCapId)
            .Select(g => g.OrderByDescending(p => p.NgayHieuLuc).First())
            .Where(p => (p.SoTien ?? 0) != 0 || (p.TyLe ?? 0) != 0) // mức 0 = bỏ phụ cấp
            .OrderBy(p => p.LoaiPhuCapId)
            .Select(p => new PhuCapApDungDto(p.LoaiPhuCapId, p.LoaiPhuCap.Ten, p.SoTien, p.TyLe,
                p.LoaiPhuCap.DonViTinh, p.LoaiPhuCap.CoSoTinh, p.LoaiPhuCap.CachTinh, p.LoaiPhuCap.TinhBaoHiem, p.NgayHieuLuc,
                p.PhuLucHopDongId))
            .ToList();
        var nguon = doan.Where(v => v.HopDongId == x.HopDongId && v.PhuLucHopDongId != null && v.TuNgay <= d)
            .OrderByDescending(v => v.TuNgay).FirstOrDefault()?.PhuLucHopDongId;
        return new LuongApDungDto(d, x.NhanVienId, x.HopDongId, nguon, x.LuongCoBan, x.LuongHieuQua,
            x.LuongDongBaoHiem, x.HinhThucTraLuong, x.ChucDanhId, pc);
    }

    /// <summary>Ranh giới đoạn: đầu khoảng, ngày hiệu lực HĐ / phụ lục / dòng phụ cấp, ngày sau khi HĐ kết thúc.</summary>
    public IReadOnlyList<DoanLuongApDungDto> TheoKhoang(DateOnly tu, DateOnly den)
    {
        var moc = new SortedSet<DateOnly> { tu };
        foreach (var v in doan)
        {
            moc.Add(v.TuNgay);
            if (v.TuNgayKeTiep is { } k) moc.Add(k);
            if (v.NgayKetThucHopDong is { } kt && kt < DateOnly.MaxValue) moc.Add(kt.AddDays(1));
        }
        foreach (var p in phuCap) moc.Add(p.NgayHieuLuc);
        var dsMoc = moc.Where(m => m >= tu && m <= den).ToList();

        var kq = new List<DoanLuongApDungDto>();
        for (var i = 0; i < dsMoc.Count; i++)
        {
            var denDoan = i + 1 < dsMoc.Count ? dsMoc[i + 1].AddDays(-1) : den;
            if (TaiNgay(dsMoc[i]) is not { } luong) continue; // ngày không có HĐ ⇒ không có đoạn
            if (kq.Count > 0 && kq[^1].DenNgay.AddDays(1) == dsMoc[i] && kq[^1].Luong.CungMuc(luong))
                kq[^1] = kq[^1] with { DenNgay = denDoan };
            else kq.Add(new DoanLuongApDungDto(dsMoc[i], denDoan, luong));
        }
        return kq;
    }
}
