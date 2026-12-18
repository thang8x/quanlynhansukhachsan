using HotelHR.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>
/// Danh sách con của hồ sơ (người phụ thuộc, chứng chỉ, tài liệu) theo lô Id nhân viên – nguồn của DataLoader nhóm.
/// Không kiểm phạm vi: chỉ gọi từ trường của type NhanVien, nơi hồ sơ cha đã qua <c>LocTheoPhamVi</c>.
/// </summary>
public interface IHoSoPhuTruyVanService
{
    Task<ILookup<int, NguoiPhuThuocDto>> NguoiPhuThuocAsync(IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default);
    Task<ILookup<int, ChungChiDto>> ChungChiAsync(IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default);
    Task<ILookup<int, TaiLieuDto>> TaiLieuAsync(IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default);
}

public sealed class HoSoPhuTruyVanService(IAppDbContext db, TimeProvider time) : IHoSoPhuTruyVanService
{
    public async Task<ILookup<int, NguoiPhuThuocDto>> NguoiPhuThuocAsync(
        IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default)
    {
        var ds = await db.NguoiPhuThuoc.AsNoTracking()
            .Where(x => dsNhanVienId.Contains(x.NhanVienId))
            .OrderBy(x => x.GiamTruTuNgay).ThenBy(x => x.Id)
            .ToListAsync(ct);
        return ds.Select(NguoiPhuThuocDto.Tu).ToLookup(x => x.NhanVienId);
    }

    public async Task<ILookup<int, ChungChiDto>> ChungChiAsync(
        IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        var ds = await db.ChungChi.AsNoTracking()
            .Where(x => dsNhanVienId.Contains(x.NhanVienId))
            .OrderBy(x => x.Loai).ThenByDescending(x => x.NgayCap)
            .ToListAsync(ct);
        return ds.Select(x => ChungChiDto.Tu(x, homNay)).ToLookup(x => x.NhanVienId);
    }

    public async Task<ILookup<int, TaiLieuDto>> TaiLieuAsync(
        IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default)
    {
        var ds = await db.TaiLieu.AsNoTracking()
            .Where(x => dsNhanVienId.Contains(x.NhanVienId))
            .OrderByDescending(x => x.NgayTao)
            .ToListAsync(ct);
        return ds.Select(TaiLieuDto.Tu).ToLookup(x => x.NhanVienId);
    }
}
