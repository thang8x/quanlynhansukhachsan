using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Thẻ nhân viên rút gọn dùng ở nhiều nơi (trưởng bộ phận, quản lý trực tiếp, người phỏng vấn…).</summary>
public sealed record NhanVienTomTatDto(
    int Id, string MaNhanVien, string HoTen, string? AnhDaiDienUrl, string TenBoPhan, string TenChucDanh);

public interface INhanVienTomTatService
{
    Task<IReadOnlyDictionary<int, NhanVienTomTatDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);
}

public sealed class NhanVienTomTatService(IAppDbContext db) : INhanVienTomTatService
{
    public async Task<IReadOnlyDictionary<int, NhanVienTomTatDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default)
    {
        var ds = await db.NhanVien.AsNoTracking()
            .Where(nv => dsId.Contains(nv.Id))
            .Select(nv => new { nv.Id, nv.MaNhanVien, nv.HoTen, CoAnh = nv.AnhDaiDien != null, BoPhan = nv.BoPhan.Ten, ChucDanh = nv.ChucDanh.Ten })
            .ToListAsync(ct);
        return ds.ToDictionary(x => x.Id, x => new NhanVienTomTatDto(
            x.Id, x.MaNhanVien, x.HoTen, x.CoAnh ? DuongDanTep.AnhDaiDien(x.Id) : null, x.BoPhan, x.ChucDanh));
    }
}
