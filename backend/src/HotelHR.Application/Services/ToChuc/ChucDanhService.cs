using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ToChuc;

/// <summary>Chức danh gắn bộ phận (FR-TC-05). Chức danh của bộ phận tổ tiên dùng được cho bộ phận con (BR-06).</summary>
public interface IChucDanhService
{
    /// <param name="boPhanId">null ⇒ mọi chức danh; có ⇒ chức danh của bộ phận đó và các bộ phận tổ tiên.</param>
    Task<IReadOnlyList<ChucDanhDto>> DanhSachAsync(int? boPhanId, bool chiDangHoatDong, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, ChucDanhDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);

    /// <summary>BR-06 – dùng chung cho NV, phiếu nhu cầu, đề nghị tuyển dụng.</summary>
    /// <exception cref="LoiNghiepVuException"><c>CHUC_DANH_KHONG_THUOC_BO_PHAN</c>.</exception>
    Task KiemTraThuocBoPhanAsync(int chucDanhId, int boPhanId, CancellationToken ct = default);

    Task<ChucDanhDto> TaoAsync(TaoChucDanhLenh lenh, CancellationToken ct = default);
    Task<ChucDanhDto> CapNhatAsync(CapNhatChucDanhLenh lenh, CancellationToken ct = default);
    Task<ChucDanhDto> NgungAsync(int id, bool ngung, CancellationToken ct = default);
}

public sealed class ChucDanhService(IAppDbContext db, IBoPhanService boPhan) : IChucDanhService
{
    public const int DoDaiMa = 20;
    public const int DoDaiTen = 200;

    public async Task<IReadOnlyList<ChucDanhDto>> DanhSachAsync(
        int? boPhanId, bool chiDangHoatDong, CancellationToken ct = default)
    {
        var q = db.ChucDanh.AsNoTracking().Where(c => !chiDangHoatDong || c.DangHoatDong);
        if (boPhanId is int id)
        {
            var dsBoPhan = CayBoPhan.ToTienVaChinhNo(id, await boPhan.BangChaAsync(ct));
            q = q.Where(c => dsBoPhan.Contains(c.BoPhanId));
        }
        var ds = await q.OrderBy(c => c.BoPhanId).ThenBy(c => c.Ma).ToListAsync(ct);
        return [.. ds.Select(ChucDanhDto.Tu)];
    }

    public async Task<IReadOnlyDictionary<int, ChucDanhDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default)
    {
        var ds = await db.ChucDanh.AsNoTracking().Where(c => dsId.Contains(c.Id)).ToListAsync(ct);
        return ds.ToDictionary(c => c.Id, ChucDanhDto.Tu);
    }

    public async Task KiemTraThuocBoPhanAsync(int chucDanhId, int boPhanId, CancellationToken ct = default)
    {
        var boPhanCuaChucDanh = await db.ChucDanh.Where(c => c.Id == chucDanhId).Select(c => (int?)c.BoPhanId)
            .FirstOrDefaultAsync(ct);
        var hopLe = boPhanCuaChucDanh is int bp
            && CayBoPhan.ToTienVaChinhNo(boPhanId, await boPhan.BangChaAsync(ct)).Contains(bp);
        if (!hopLe)
            throw new LoiNghiepVuException("CHUC_DANH_KHONG_THUOC_BO_PHAN", "Chức danh không thuộc bộ phận đã chọn.");
    }

    public async Task<ChucDanhDto> TaoAsync(TaoChucDanhLenh lenh, CancellationToken ct = default)
    {
        var ma = KiemTra.BatBuoc(lenh.Ma, "mã chức danh", DoDaiMa);
        await DamBaoMaChuaDungAsync(ma, null, ct);
        await DamBaoBoPhanHoatDongAsync(lenh.BoPhanId, ct);

        var cd = new ChucDanh
        {
            Ma = ma,
            Ten = KiemTra.BatBuoc(lenh.Ten, "tên chức danh", DoDaiTen),
            BoPhanId = lenh.BoPhanId,
            TrinhDoYeuCau = lenh.TrinhDoYeuCau,
        };
        db.ChucDanh.Add(cd);
        await db.SaveChangesAsync(ct);
        return ChucDanhDto.Tu(cd);
    }

    /// <summary>Đổi bộ phận/trình độ chỉ ảnh hưởng dữ liệu mới; NV hiện có giữ nguyên (đổi qua QĐ).</summary>
    public async Task<ChucDanhDto> CapNhatAsync(CapNhatChucDanhLenh lenh, CancellationToken ct = default)
    {
        var cd = await TimAsync(lenh.Id, ct);
        db.KiemTra(cd, lenh.RowVersion);

        var ma = KiemTra.BatBuoc(lenh.Ma, "mã chức danh", DoDaiMa);
        await DamBaoMaChuaDungAsync(ma, cd.Id, ct);
        if (lenh.BoPhanId != cd.BoPhanId) await DamBaoBoPhanHoatDongAsync(lenh.BoPhanId, ct);

        cd.Ma = ma;
        cd.Ten = KiemTra.BatBuoc(lenh.Ten, "tên chức danh", DoDaiTen);
        cd.BoPhanId = lenh.BoPhanId;
        cd.TrinhDoYeuCau = lenh.TrinhDoYeuCau;
        await db.LuuCoKiemTraAsync(ct);
        return ChucDanhDto.Tu(cd);
    }

    /// <summary>Ngừng: ẩn khỏi ô chọn cho dữ liệu mới; NV đang giữ chức danh không đổi (BR-08).</summary>
    public async Task<ChucDanhDto> NgungAsync(int id, bool ngung, CancellationToken ct = default)
    {
        var cd = await TimAsync(id, ct);
        if (!ngung) await DamBaoBoPhanHoatDongAsync(cd.BoPhanId, ct);
        cd.DangHoatDong = !ngung;
        await db.SaveChangesAsync(ct);
        return ChucDanhDto.Tu(cd);
    }

    private async Task<ChucDanh> TimAsync(int id, CancellationToken ct) =>
        await db.ChucDanh.FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new LoiNghiepVuException("CHUC_DANH_KHONG_TON_TAI", "Chức danh không tồn tại.");

    private async Task DamBaoMaChuaDungAsync(string ma, int? boQuaId, CancellationToken ct)
    {
        if (await db.ChucDanh.AnyAsync(c => c.Ma == ma && c.Id != boQuaId, ct))
            throw new LoiNghiepVuException("MA_CHUC_DANH_DA_TON_TAI", "Mã chức danh đã tồn tại.");
    }

    private async Task DamBaoBoPhanHoatDongAsync(int boPhanId, CancellationToken ct)
    {
        var dangHoatDong = await db.BoPhan.Where(b => b.Id == boPhanId).Select(b => (bool?)b.DangHoatDong)
            .FirstOrDefaultAsync(ct);
        if (dangHoatDong is null)
            throw new LoiNghiepVuException("BO_PHAN_KHONG_TON_TAI", "Bộ phận không tồn tại.");
        if (dangHoatDong == false)
            throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận đã ngừng hoạt động.");
    }
}
