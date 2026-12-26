using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>
/// Nguồn lịch M5 cho nghiệp vụ M4 (module-5/02 §6.1, D-M5-02): theo từng NV × ngày – có lịch đã công bố / khóa thì dùng
/// lịch (ca nghỉ ⇒ nghỉ tuần, ngày lễ luôn là lễ, ca làm ⇒ giờ chuẩn của ca), không có thì giữ lịch quy ước M4.
/// Đơn / phiếu đã lưu giữ ảnh chụp (<c>DonNghiPhepNgay</c>, <c>PhieuOTPhanDoan</c>) nên số dư đã trừ không đổi.
/// </summary>
public sealed class LichPhanCaNguon(IAppDbContext db, LichQuyUocService quyUoc) : ILichLamViecNguon
{
    private static readonly TrangThaiLich[] DaCongBo = [TrangThaiLich.DaCongBo, TrangThaiLich.DaKhoa];

    public async Task<IReadOnlyDictionary<int, IReadOnlyList<NgayLich>>> LayLichAsync(
        IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        var goc = await quyUoc.LayLichAsync(nhanVienIds, tuNgay, denNgay, ct);
        if (goc.Count == 0) return goc;

        var ids = goc.Keys.ToList();
        var dong = await db.LichLamViec.AsNoTracking()
            .Where(l => ids.Contains(l.NhanVienId) && l.Ngay >= tuNgay && l.Ngay <= denNgay && DaCongBo.Contains(l.TrangThai))
            .Select(l => new { l.NhanVienId, l.Ngay, l.CaId }).ToListAsync(ct);
        if (dong.Count == 0) return goc;

        var caIds = dong.Select(l => l.CaId).Distinct().ToList();
        var ca = (await db.Ca.AsNoTracking().Include(c => c.DoanGio).Where(c => caIds.Contains(c.Id)).ToListAsync(ct))
            .ToDictionary(c => c.Id, c => (c.LaCaNghi, GioChuan: GioCa.GioChuan(CaDto.DuLieu(c))));
        var theoO = dong.ToDictionary(l => (l.NhanVienId, l.Ngay), l => l.CaId);

        var kq = new Dictionary<int, IReadOnlyList<NgayLich>>(goc.Count);
        foreach (var (nv, ngays) in goc)
            kq[nv] = [.. ngays.Select(n => GopNgay(n, theoO.TryGetValue((nv, n.Ngay), out var c) && ca.TryGetValue(c, out var x) ? x : null))];
        return kq;
    }

    /// <summary>Quy tắc gộp 02 §6.1 – tách để test riêng.</summary>
    public static NgayLich GopNgay(NgayLich quyUoc, (bool LaCaNghi, decimal GioChuan)? ca)
    {
        if (ca is not { } c || quyUoc.Loai is LoaiNgayLich.KhongThuocNhanSu or LoaiNgayLich.Le) return quyUoc;
        return c.LaCaNghi
            ? new NgayLich(quyUoc.Ngay, LoaiNgayLich.NghiTuan, 0m)
            : new NgayLich(quyUoc.Ngay, LoaiNgayLich.LamViec, c.GioChuan);
    }
}
