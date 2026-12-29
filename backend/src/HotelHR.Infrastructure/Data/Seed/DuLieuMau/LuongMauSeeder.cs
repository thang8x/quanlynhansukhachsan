using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Infrastructure.Data.Seed.DuLieuMau;

/// <summary>
/// Dữ liệu mẫu tính lương (đợt 6B – E2E-M6-05..07): kỳ lương <b>hai tháng trước</b> ở trạng thái Đã chốt công, kèm bảng công
/// đã chốt (26 / 26 công) cho NV DEMO có hợp đồng giao kỳ. Idempotent: kỳ đó đã tồn tại ⇒ bỏ qua (không đụng kỳ người dùng tạo).
/// Ghi trạng thái cuối, không qua quy trình chốt công M5.
/// </summary>
public sealed class LuongMauSeeder(AppDbContext db, TimeProvider time, ILogger<LuongMauSeeder> logger)
{
    public const decimal CongMau = 26m;

    public async Task SeedAsync(CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        var tu = new DateOnly(homNay.Year, homNay.Month, 1).AddMonths(-2);
        var den = tu.AddMonths(1).AddDays(-1);
        if (await db.KyLuong.IgnoreQueryFilters().AnyAsync(k => k.Nam == tu.Year && k.Thang == tu.Month, ct)) return;

        var nv = await db.HopDong.AsNoTracking()
            .Where(h => h.NhanVien.MaNhanVien.StartsWith(KichBanDuLieuMau.TienTo)
                && (h.TrangThai == TrangThaiHopDong.HieuLuc || h.TrangThai == TrangThaiHopDong.HetHan || h.TrangThai == TrangThaiHopDong.ChamDut)
                && h.NgayHieuLuc <= den
                && (h.NgayChamDut != null ? h.NgayChamDut >= tu : h.NgayHetHan == null || h.NgayHetHan >= tu))
            .Select(h => new { h.NhanVienId, h.NhanVien.NhomLaoDong, h.NhanVien.BoPhanId })
            .Distinct().ToListAsync(ct);

        var ky = new KyLuong
        {
            Nam = tu.Year, Thang = tu.Month, TuNgay = tu, DenNgay = den, TrangThai = TrangThaiKyLuong.DaChotCong,
            ThoiDiemChotCong = time.GetUtcNow().UtcDateTime,
        };
        db.KyLuong.Add(ky);
        await db.SaveChangesAsync(ct);
        db.BangCong.AddRange(nv.Select(x => new BangCong
        {
            KyLuongId = ky.Id, NhanVienId = x.NhanVienId, NhomLaoDong = x.NhomLaoDong, TrangThai = TrangThaiBangCong.DaChot,
            CongChuan = CongMau, CongThucTe = CongMau, GioLamThucTe = CongMau * 8, BoPhanId = x.BoPhanId,
            ThoiDiemTongHop = ky.ThoiDiemChotCong,
        }));
        await db.SaveChangesAsync(ct);
        logger.LogInformation("Đã seed kỳ lương mẫu {Thang}/{Nam} (đã chốt công) cho {SoNhanVien} NV DEMO.", tu.Month, tu.Year, nv.Count);
    }
}
