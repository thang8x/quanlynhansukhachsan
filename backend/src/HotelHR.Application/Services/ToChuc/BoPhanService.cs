using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ToChuc;

/// <summary>Cây bộ phận (FR-TC-01…04). Trưởng bộ phận chỉ đọc – gán qua QĐ bổ nhiệm (FR-TC-04).</summary>
public interface IBoPhanService
{
    /// <summary>Danh sách phẳng có <c>BoPhanChaId</c>, sắp theo mã – FE dựng cây.</summary>
    Task<IReadOnlyList<BoPhanDto>> DanhSachAsync(bool chiDangHoatDong, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, BoPhanDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);
    /// <summary>Id cha theo Id của mọi bộ phận (kể cả đã ngừng) – phục vụ BR-04, BR-06, phạm vi.</summary>
    Task<IReadOnlyDictionary<int, int?>> BangChaAsync(CancellationToken ct = default);
    Task<BoPhanDto> TaoAsync(TaoBoPhanLenh lenh, CancellationToken ct = default);
    Task<BoPhanDto> CapNhatAsync(CapNhatBoPhanLenh lenh, CancellationToken ct = default);
    Task<BoPhanDto> NgungAsync(int id, bool ngung, CancellationToken ct = default);
}

public sealed class BoPhanService(IAppDbContext db) : IBoPhanService
{
    public const int DoDaiMa = 20;
    public const int DoDaiTen = 200;

    public Task<IReadOnlyList<BoPhanDto>> DanhSachAsync(bool chiDangHoatDong, CancellationToken ct = default) =>
        DocDtoAsync(db.BoPhan.Where(b => !chiDangHoatDong || b.DangHoatDong), ct);

    public async Task<IReadOnlyDictionary<int, BoPhanDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default) =>
        (await DocDtoAsync(db.BoPhan.Where(b => dsId.Contains(b.Id)), ct)).ToDictionary(b => b.Id);

    public async Task<IReadOnlyDictionary<int, int?>> BangChaAsync(CancellationToken ct = default) =>
        await db.BoPhan.AsNoTracking().ToDictionaryAsync(b => b.Id, b => b.BoPhanChaId, ct);

    public async Task<BoPhanDto> TaoAsync(TaoBoPhanLenh lenh, CancellationToken ct = default)
    {
        var ma = KiemTra.BatBuoc(lenh.Ma, "mã bộ phận", DoDaiMa);
        await DamBaoMaChuaDungAsync(ma, null, ct);
        if (lenh.BoPhanChaId is int chaId) await DamBaoChaHopLeAsync(null, chaId, ct);

        var bp = new BoPhan
        {
            Ma = ma,
            Ten = KiemTra.BatBuoc(lenh.Ten, "tên bộ phận", DoDaiTen),
            BoPhanChaId = lenh.BoPhanChaId,
            VanHanh24x7 = lenh.VanHanh24x7,
            NhomLaoDongMacDinh = lenh.NhomLaoDongMacDinh,
            HuongServiceCharge = lenh.HuongServiceCharge,
        };
        db.BoPhan.Add(bp);
        await db.SaveChangesAsync(ct);
        return BoPhanDto.Tu(bp, 0);
    }

    public async Task<BoPhanDto> CapNhatAsync(CapNhatBoPhanLenh lenh, CancellationToken ct = default)
    {
        var bp = await TimAsync(lenh.Id, ct);
        db.KiemTra(bp, lenh.RowVersion);

        var ma = KiemTra.BatBuoc(lenh.Ma, "mã bộ phận", DoDaiMa);
        await DamBaoMaChuaDungAsync(ma, bp.Id, ct);
        if (lenh.BoPhanChaId is int chaId && chaId != bp.BoPhanChaId) await DamBaoChaHopLeAsync(bp.Id, chaId, ct);

        bp.Ma = ma;
        bp.Ten = KiemTra.BatBuoc(lenh.Ten, "tên bộ phận", DoDaiTen);
        bp.BoPhanChaId = lenh.BoPhanChaId;
        bp.VanHanh24x7 = lenh.VanHanh24x7;
        bp.NhomLaoDongMacDinh = lenh.NhomLaoDongMacDinh;
        bp.HuongServiceCharge = lenh.HuongServiceCharge;
        await db.LuuCoKiemTraAsync(ct);
        return BoPhanDto.Tu(bp, await DemNhanVienDangLamAsync(bp.Id, ct));
    }

    /// <summary>Ngừng (BR-05) hoặc kích hoạt lại (bộ phận cha phải đang hoạt động – BR-04).</summary>
    public async Task<BoPhanDto> NgungAsync(int id, bool ngung, CancellationToken ct = default)
    {
        var bp = await TimAsync(id, ct);
        var soNhanVien = await DemNhanVienDangLamAsync(bp.Id, ct);
        if (ngung)
        {
            if (soNhanVien > 0)
                throw new LoiNghiepVuException("BO_PHAN_CON_NHAN_VIEN", "Bộ phận còn nhân viên đang làm.");
            if (await db.BoPhan.AnyAsync(b => b.BoPhanChaId == bp.Id && b.DangHoatDong, ct))
                throw new LoiNghiepVuException("BO_PHAN_CON_BO_PHAN_CON", "Bộ phận còn bộ phận con đang hoạt động.");
        }
        else if (bp.BoPhanChaId is int chaId && !await db.BoPhan.AnyAsync(b => b.Id == chaId && b.DangHoatDong, ct))
        {
            throw new LoiNghiepVuException("BO_PHAN_CHA_NGUNG", "Bộ phận cha đã ngừng hoạt động.");
        }

        bp.DangHoatDong = !ngung;
        await db.SaveChangesAsync(ct);
        return BoPhanDto.Tu(bp, soNhanVien);
    }

    private static async Task<IReadOnlyList<BoPhanDto>> DocDtoAsync(IQueryable<BoPhan> nguon, CancellationToken ct)
    {
        var ds = await nguon.AsNoTracking()
            .OrderBy(b => b.Ma)
            .Select(b => new { BoPhan = b, SoNhanVien = b.NhanVien.Count(nv => nv.TrangThai != TrangThaiNhanVien.DaNghiViec) })
            .ToListAsync(ct);
        return [.. ds.Select(x => BoPhanDto.Tu(x.BoPhan, x.SoNhanVien))];
    }

    private async Task<BoPhan> TimAsync(int id, CancellationToken ct) =>
        await db.BoPhan.FirstOrDefaultAsync(b => b.Id == id, ct)
        ?? throw new LoiNghiepVuException("BO_PHAN_KHONG_TON_TAI", "Bộ phận không tồn tại.");

    private Task<int> DemNhanVienDangLamAsync(int boPhanId, CancellationToken ct) =>
        db.NhanVien.CountAsync(nv => nv.BoPhanId == boPhanId && nv.TrangThai != TrangThaiNhanVien.DaNghiViec, ct);

    private async Task DamBaoMaChuaDungAsync(string ma, int? boQuaId, CancellationToken ct)
    {
        if (await db.BoPhan.AnyAsync(b => b.Ma == ma && b.Id != boQuaId, ct))
            throw new LoiNghiepVuException("MA_BO_PHAN_DA_TON_TAI", "Mã bộ phận đã tồn tại.");
    }

    /// <summary>BR-04: cha tồn tại, đang hoạt động, không phải chính nó hoặc hậu duệ của nó.</summary>
    private async Task DamBaoChaHopLeAsync(int? boPhanId, int chaId, CancellationToken ct)
    {
        var cha = await db.BoPhan.AsNoTracking().FirstOrDefaultAsync(b => b.Id == chaId, ct)
            ?? throw new LoiNghiepVuException("BO_PHAN_KHONG_TON_TAI", "Bộ phận cha không tồn tại.");
        if (boPhanId is int id && CayBoPhan.TaoVongLap(id, chaId, await BangChaAsync(ct)))
            throw new LoiNghiepVuException("BO_PHAN_VONG_LAP", "Không thể chọn bộ phận con làm bộ phận cha.");
        if (!cha.DangHoatDong)
            throw new LoiNghiepVuException("BO_PHAN_CHA_NGUNG", "Bộ phận cha đã ngừng hoạt động.");
    }
}
