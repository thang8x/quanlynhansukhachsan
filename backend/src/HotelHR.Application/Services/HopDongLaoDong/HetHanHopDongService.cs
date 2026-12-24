using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Bước "hết hạn" của job hằng ngày (FR-CB-01, 02 §9 v0.11, analyze/job-hop-dong-hang-ngay JOB-HD-04):
/// HĐ hiệu lực có ngày hết hạn trước hôm nay ⇒ <c>HetHan</c>. Không đổi hồ sơ NV, không sinh biến động BH,
/// không hủy phụ lục chưa hiệu lực (Q-3E-01, 02, 15b).
/// </summary>
public interface IHetHanHopDongService
{
    /// <summary>Id HĐ đến hạn chuyển hết hạn, ngày hết hạn tăng dần.</summary>
    Task<IReadOnlyList<int>> DsDenHanHetHanAsync(CancellationToken ct = default);

    /// <summary>Chuyển một HĐ sang hết hạn – kiểm tra lại điều kiện (idempotent). Mỗi HĐ nên chạy trong scope DI riêng.</summary>
    Task HetHanTuDongAsync(int id, CancellationToken ct = default);
}

public sealed class HetHanHopDongService(IAppDbContext db, LichSuHopDong lichSu, TimeProvider time) : IHetHanHopDongService
{
    public async Task<IReadOnlyList<int>> DsDenHanHetHanAsync(CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        return await db.HopDong.AsNoTracking()
            .Where(h => h.TrangThai == TrangThaiHopDong.HieuLuc && h.NgayHetHan != null && h.NgayHetHan < homNay)
            .OrderBy(h => h.NgayHetHan).ThenBy(h => h.Id).Select(h => h.Id).ToListAsync(ct);
    }

    public async Task HetHanTuDongAsync(int id, CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        var hd = await db.HopDong.FirstOrDefaultAsync(h => h.Id == id, ct);
        if (hd is not { TrangThai: TrangThaiHopDong.HieuLuc, NgayHetHan: { } het } || het >= homNay) return;

        var truoc = hd.TrangThai;
        hd.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.HetHan);
        lichSu.HopDong(hd, HanhDongHopDong.HetHan, truoc, "Hết thời hạn hợp đồng");
        await db.LuuCoKiemTraAsync(ct);
    }
}
