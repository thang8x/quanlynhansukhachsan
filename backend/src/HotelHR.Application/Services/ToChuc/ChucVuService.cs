using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ToChuc;

/// <summary>Danh mục chức vụ quản lý (FR-QD-09). Mức phụ cấp mặc định chỉ lộ cho người được xem lương (D4).</summary>
public interface IChucVuService
{
    Task<IReadOnlyList<ChucVuDto>> DanhSachAsync(CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, ChucVuDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);
    Task<ChucVuDto> TaoAsync(TaoChucVuLenh lenh, CancellationToken ct = default);
    Task<ChucVuDto> CapNhatAsync(CapNhatChucVuLenh lenh, CancellationToken ct = default);

    /// <summary>Ngừng ⇒ không bổ nhiệm mới được; nhiệm kỳ đang mở giữ nguyên.</summary>
    Task<ChucVuDto> NgungAsync(int id, bool ngung, CancellationToken ct = default);
}

public sealed class ChucVuService(IAppDbContext db, ICurrentUser user) : IChucVuService
{
    public const int DoDaiMa = 30;
    public const int DoDaiTen = 200;

    private bool DuocXemLuong => user.CoQuyen(DanhSachQuyen.ToChucQuanLy) || user.CoQuyen(DanhSachQuyen.BangLuongXem);

    public async Task<IReadOnlyList<ChucVuDto>> DanhSachAsync(CancellationToken ct = default)
    {
        var ds = await db.ChucVu.AsNoTracking().OrderBy(c => c.CapQuanLy).ThenBy(c => c.Ma).ToListAsync(ct);
        return [.. ds.Select(ChuyenDto)];
    }

    public async Task<IReadOnlyDictionary<int, ChucVuDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default)
    {
        var ds = await db.ChucVu.AsNoTracking().Where(c => dsId.Contains(c.Id)).ToListAsync(ct);
        return ds.ToDictionary(c => c.Id, ChuyenDto);
    }

    public async Task<ChucVuDto> TaoAsync(TaoChucVuLenh lenh, CancellationToken ct = default)
    {
        var cv = new ChucVu { Ma = "", Ten = "" };
        await GanAsync(cv, lenh.Ma, lenh.Ten, lenh.CapQuanLy, lenh.MucPhuCapMacDinh, ct);
        db.ChucVu.Add(cv);
        await LuuAsync(ct);
        return ChuyenDto(cv);
    }

    public async Task<ChucVuDto> CapNhatAsync(CapNhatChucVuLenh lenh, CancellationToken ct = default)
    {
        var cv = await TimAsync(lenh.Id, ct);
        db.KiemTra(cv, lenh.RowVersion);
        await GanAsync(cv, lenh.Ma, lenh.Ten, lenh.CapQuanLy, lenh.MucPhuCapMacDinh, ct);
        await LuuAsync(ct);
        return ChuyenDto(cv);
    }

    public async Task<ChucVuDto> NgungAsync(int id, bool ngung, CancellationToken ct = default)
    {
        var cv = await TimAsync(id, ct);
        cv.DangHoatDong = !ngung;
        await db.SaveChangesAsync(ct);
        return ChuyenDto(cv);
    }

    private async Task GanAsync(ChucVu cv, string ma, string ten, int capQuanLy, decimal? mucPhuCap, CancellationToken ct)
    {
        var maChuan = KiemTra.BatBuoc(ma, "mã chức vụ", DoDaiMa).ToUpperInvariant();
        if (cv.Id != 0 && cv.Ma == ChucVuHeThong.TruongBoPhan && maChuan != cv.Ma)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Không đổi mã chức vụ Trưởng bộ phận (dùng để cập nhật trưởng bộ phận).");
        if (capQuanLy < 1)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Cấp quản lý phải từ 1 trở lên.");
        if (mucPhuCap is < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mức phụ cấp không được âm.");
        if (await db.ChucVu.AnyAsync(c => c.Ma == maChuan && c.Id != cv.Id, ct))
            throw LoiTrungMa();

        cv.Ma = maChuan;
        cv.Ten = KiemTra.BatBuoc(ten, "tên chức vụ", DoDaiTen);
        cv.CapQuanLy = capQuanLy;
        // Người không xem được lương nhận null khi đọc ⇒ không ghi đè mức thật bằng null (D4).
        if (DuocXemLuong) cv.MucPhuCapMacDinh = mucPhuCap;
    }

    private async Task<ChucVu> TimAsync(int id, CancellationToken ct) =>
        await db.ChucVu.FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new LoiNghiepVuException("CHUC_VU_KHONG_TON_TAI", "Chức vụ không tồn tại.");

    private async Task LuuAsync(CancellationToken ct)
    {
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrungMa();
        }
    }

    private static LoiNghiepVuException LoiTrungMa() => new("MA_CHUC_VU_DA_TON_TAI", "Mã chức vụ đã tồn tại.");

    private ChucVuDto ChuyenDto(ChucVu c) => new(
        c.Id, c.Ma, c.Ten, c.CapQuanLy, DuocXemLuong ? c.MucPhuCapMacDinh : null, c.DangHoatDong,
        DongThoi.MaHoa(c.RowVersion));
}
