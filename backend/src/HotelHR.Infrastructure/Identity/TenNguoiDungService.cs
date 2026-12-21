using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Infrastructure.Identity;

public sealed class TenNguoiDungService(AppDbContext db) : ITenNguoiDungService
{
    public async Task<IReadOnlyDictionary<int, string>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default) =>
        await db.Users.AsNoTracking().Where(u => dsId.Contains(u.Id))
            .Select(u => new { u.Id, Ten = u.HoTen != "" ? u.HoTen : u.UserName ?? "" })
            .ToDictionaryAsync(x => x.Id, x => x.Ten, ct);
}
