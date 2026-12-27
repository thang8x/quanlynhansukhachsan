using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.ChotKy;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>
/// Lấy / tạo <c>KyLuong</c> của tháng (kỳ = tháng dương lịch, M4 BR-KY-01) và đặt hạn xác nhận công
/// = ngày <c>BANG_CONG_HAN_XAC_NHAN_NGAY</c> của tháng sau (module-5/02 §7.2) nếu chưa có.
/// </summary>
public sealed class KyLuongBangCong(IAppDbContext db, IThamSoService thamSo)
{
    public async Task<KyLuong> LayHoacTaoAsync(int nam, int thang, CancellationToken ct)
    {
        var (tu, den) = KyDonTuService.Khoang(nam, thang);
        var ky = await db.KyLuong.FirstOrDefaultAsync(k => k.Nam == nam && k.Thang == thang, ct);
        if (ky is null)
        {
            ky = new KyLuong { Nam = nam, Thang = thang, TuNgay = tu, DenNgay = den, TrangThai = TrangThaiKyLuong.Mo };
            db.KyLuong.Add(ky);
        }
        if (ky.HanXacNhanCong is null)
        {
            ky.HanXacNhanCong = await HanAsync(den, ct);
            await db.SaveChangesAsync(ct);
        }
        return ky;
    }

    /// <summary>Hạn xác nhận của kỳ kết thúc <paramref name="denNgay"/> (ngày cấu hình, kẹp theo số ngày tháng sau).</summary>
    public async Task<DateOnly> HanAsync(DateOnly denNgay, CancellationToken ct)
    {
        var ngay = await thamSo.LaySoNguyenAsync(MaThamSo.BangCongHanXacNhanNgay, denNgay, ct);
        var dau = denNgay.AddDays(1);
        return new DateOnly(dau.Year, dau.Month, Math.Clamp(ngay, 1, DateTime.DaysInMonth(dau.Year, dau.Month)));
    }

    /// <summary>Đọc kỳ (không tạo); chưa có ⇒ null.</summary>
    public Task<KyLuong?> TimAsync(int nam, int thang, CancellationToken ct) =>
        db.KyLuong.AsNoTracking().FirstOrDefaultAsync(k => k.Nam == nam && k.Thang == thang, ct);
}
