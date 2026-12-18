using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ToChuc;

/// <summary>Cấp bậc (FR-TC-06, BR-07). Khung lương chỉ lộ cho người được xem lương (D4).</summary>
public interface ICapBacService
{
    Task<IReadOnlyList<CapBacDto>> DanhSachAsync(CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, CapBacDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);
    Task<CapBacDto> TaoAsync(TaoCapBacLenh lenh, CancellationToken ct = default);
    Task<CapBacDto> CapNhatAsync(CapNhatCapBacLenh lenh, CancellationToken ct = default);
}

public sealed class CapBacService(IAppDbContext db, ICurrentUser user) : ICapBacService
{
    public const int DoDaiMa = 20;
    public const int DoDaiTen = 100;

    /// <summary>Có <c>TO_CHUC.QUAN_LY</c> hoặc <c>BANG_LUONG.XEM</c> ⇒ thấy số tiền thật.</summary>
    private bool DuocXemLuong => user.CoQuyen(DanhSachQuyen.ToChucQuanLy) || user.CoQuyen(DanhSachQuyen.BangLuongXem);

    public async Task<IReadOnlyList<CapBacDto>> DanhSachAsync(CancellationToken ct = default)
    {
        var ds = await db.CapBac.AsNoTracking().OrderBy(c => c.Bac).ToListAsync(ct);
        return [.. ds.Select(ChuyenDto)];
    }

    public async Task<IReadOnlyDictionary<int, CapBacDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default)
    {
        var ds = await db.CapBac.AsNoTracking().Where(c => dsId.Contains(c.Id)).ToListAsync(ct);
        return ds.ToDictionary(c => c.Id, ChuyenDto);
    }

    public async Task<CapBacDto> TaoAsync(TaoCapBacLenh lenh, CancellationToken ct = default)
    {
        var cb = new CapBac { Ma = "", Ten = "" };
        await GanVaKiemTraAsync(cb, lenh.Ma, lenh.Ten, lenh.Bac, lenh.LuongToiThieu, lenh.LuongToiDa, lenh.HeSoDiemSVC, ct);
        db.CapBac.Add(cb);
        await db.SaveChangesAsync(ct);
        return ChuyenDto(cb);
    }

    public async Task<CapBacDto> CapNhatAsync(CapNhatCapBacLenh lenh, CancellationToken ct = default)
    {
        var cb = await db.CapBac.FirstOrDefaultAsync(c => c.Id == lenh.Id, ct)
            ?? throw new LoiNghiepVuException("CAP_BAC_KHONG_TON_TAI", "Cấp bậc không tồn tại.");
        db.KiemTra(cb, lenh.RowVersion);
        await GanVaKiemTraAsync(cb, lenh.Ma, lenh.Ten, lenh.Bac, lenh.LuongToiThieu, lenh.LuongToiDa, lenh.HeSoDiemSVC, ct);
        await db.LuuCoKiemTraAsync(ct);
        return ChuyenDto(cb);
    }


    /// <summary>BR-07: bậc ≥ 1 duy nhất; 0 ≤ min ≤ max (0–0 = chưa cấu hình); hệ số SVC ≥ 0.</summary>
    private async Task GanVaKiemTraAsync(
        CapBac cb, string ma, string ten, int bac, decimal luongToiThieu, decimal luongToiDa, decimal heSo,
        CancellationToken ct)
    {
        var maHopLe = KiemTra.BatBuoc(ma, "mã cấp bậc", DoDaiMa);
        var tenHopLe = KiemTra.BatBuoc(ten, "tên cấp bậc", DoDaiTen);
        if (bac < 1)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Bậc phải từ 1 trở lên.");
        if (luongToiThieu < 0 || luongToiDa < luongToiThieu)
            throw new LoiNghiepVuException("KHUNG_LUONG_KHONG_HOP_LE", "Lương tối thiểu phải ≤ lương tối đa.");
        if (heSo < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Hệ số điểm service charge không được âm.");
        if (await db.CapBac.AnyAsync(c => c.Bac == bac && c.Id != cb.Id, ct))
            throw new LoiNghiepVuException("BAC_DA_TON_TAI", "Bậc đã tồn tại.");
        if (await db.CapBac.AnyAsync(c => c.Ma == maHopLe && c.Id != cb.Id, ct))
            throw new LoiNghiepVuException("MA_CAP_BAC_DA_TON_TAI", "Mã cấp bậc đã tồn tại.");

        cb.Ma = maHopLe;
        cb.Ten = tenHopLe;
        cb.Bac = bac;
        cb.LuongToiThieu = luongToiThieu;
        cb.LuongToiDa = luongToiDa;
        cb.HeSoDiemSVC = heSo;
    }

    private CapBacDto ChuyenDto(CapBac c)
    {
        var xemLuong = DuocXemLuong;
        return new CapBacDto(
            c.Id, c.Ma, c.Ten, c.Bac,
            xemLuong ? c.LuongToiThieu : 0, xemLuong ? c.LuongToiDa : 0, c.HeSoDiemSVC,
            xemLuong && c.LuongToiDa > 0, DongThoi.MaHoa(c.RowVersion));
    }
}
