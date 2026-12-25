using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.ChotKy;

/// <summary>Chốt / mở khóa kỳ đơn từ tháng (module-4/02 §8, FR-KY-01, BR-KY-01…03). Kỳ = <c>KyLuong</c> của tháng.</summary>
public interface IKyDonTuService
{
    Task<TrangThaiKyDonTuDto> TrangThaiAsync(int nam, int thang, CancellationToken ct = default);
    /// <summary>Còn đơn / phiếu chờ duyệt hoặc phiếu chưa xác nhận ⇒ E7021 (chiTiet = [số chờ duyệt, số chưa xác nhận]).</summary>
    Task<KetQuaChotKyDonTuDto> ChotAsync(int nam, int thang, CancellationToken ct = default);
    /// <summary>Chỉ từ <c>DaChotCong</c> (E7006), lý do bắt buộc (E7026), ghi nhật ký kiểm toán.</summary>
    Task<TrangThaiKyDonTuDto> MoKhoaAsync(int nam, int thang, string? lyDo, CancellationToken ct = default);
}

public sealed class KyDonTuService(IAppDbContext db, ICurrentUser user, TimeProvider time) : IKyDonTuService
{
    private const int DoDaiLyDo = 500;
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static readonly TrangThaiDon[] ChoDuyet = [TrangThaiDon.ChoDuyet, TrangThaiDon.ChoGMDuyet];

    public async Task<TrangThaiKyDonTuDto> TrangThaiAsync(int nam, int thang, CancellationToken ct = default)
    {
        DamBaoXemToanKs(user);
        var (tu, den) = Khoang(nam, thang);
        var ky = await db.KyLuong.AsNoTracking().FirstOrDefaultAsync(k => k.Nam == nam && k.Thang == thang, ct);
        return await TaoDtoAsync(nam, thang, ky?.TuNgay ?? tu, ky?.DenNgay ?? den, ky?.TrangThai ?? TrangThaiKyLuong.Mo,
            ky?.ThoiDiemChotCong, ct);
    }

    public Task<KetQuaChotKyDonTuDto> ChotAsync(int nam, int thang, CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            var (tu, den) = Khoang(nam, thang);
            await db.KhoaUngDungAsync($"KyDonTu:{nam}-{thang}", c);
            var ky = await db.KyLuong.FirstOrDefaultAsync(k => k.Nam == nam && k.Thang == thang, c);
            if (ky is null)
            {
                ky = new KyLuong { Nam = nam, Thang = thang, TuNgay = tu, DenNgay = den, TrangThai = TrangThaiKyLuong.Mo };
                db.KyLuong.Add(ky);
                await db.SaveChangesAsync(c); // cần Id cho nhật ký kiểm toán
            }
            if (ky.TrangThai != TrangThaiKyLuong.Mo)
                throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Kỳ đã chốt hoặc đã khóa.");
            var dem = await DemAsync(ky.TuNgay, ky.DenNgay, c);
            if (dem.ChoDuyet > 0 || dem.ChuaXacNhan > 0)
                throw new LoiNghiepVuException(MaLoiNghiPhep.KyDonTuConViecDo, "Kỳ còn đơn / phiếu chưa xử lý xong.",
                    [dem.ChoDuyet.ToString(CultureInfo.InvariantCulture), dem.ChuaXacNhan.ToString(CultureInfo.InvariantCulture)]);
            var bayGio = time.GetUtcNow().UtcDateTime;
            ky.TrangThai = TrangThaiKyLuong.DaChotCong;
            ky.ThoiDiemChotCong = bayGio;
            GhiAudit(ky, "ChotKyDonTu", null);
            await db.LuuCoKiemTraAsync(c);
            var dto = new TrangThaiKyDonTuDto(nam, thang, ky.TuNgay, ky.DenNgay, ky.TrangThai, bayGio, 0, 0, dem.ThieuGiayTo);
            return new KetQuaChotKyDonTuDto(dto, dem.ThieuGiayTo > 0 ? [MaLoiNghiPhep.CanhBaoThieuGiayTo] : []);
        }, ct);

    public Task<TrangThaiKyDonTuDto> MoKhoaAsync(int nam, int thang, string? lyDo, CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            Khoang(nam, thang);
            if (string.IsNullOrWhiteSpace(lyDo))
                throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phải nhập lý do mở khóa.");
            var ly = KiemTra.BatBuoc(lyDo, "lý do", DoDaiLyDo);
            await db.KhoaUngDungAsync($"KyDonTu:{nam}-{thang}", c);
            var ky = await db.KyLuong.FirstOrDefaultAsync(k => k.Nam == nam && k.Thang == thang, c);
            if (ky is not { TrangThai: TrangThaiKyLuong.DaChotCong })
                throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Chỉ mở khóa được kỳ đã chốt, chưa khóa lương.");
            ky.TrangThai = TrangThaiKyLuong.Mo;
            ky.ThoiDiemChotCong = null;
            GhiAudit(ky, "MoKhoaKyDonTu", ly);
            await db.LuuCoKiemTraAsync(c);
            return await TaoDtoAsync(nam, thang, ky.TuNgay, ky.DenNgay, ky.TrangThai, null, c);
        }, ct);

    /// <summary>Query kỳ / tổng hợp: <c>DON.XEM</c> phạm vi toàn KS (04 §2).</summary>
    public static void DamBaoXemToanKs(ICurrentUser user)
    {
        if (!user.CoQuyen(DanhSachQuyen.DonXem, PhamViDuLieu.ToanKhachSan))
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Cần quyền xem đơn toàn khách sạn.");
    }

    /// <summary>Kỳ mặc định: 01 → cuối tháng (BR-KY-01). Năm / tháng ngoài miền ⇒ DU_LIEU_KHONG_HOP_LE.</summary>
    public static (DateOnly Tu, DateOnly Den) Khoang(int nam, int thang)
    {
        if (nam is < 2000 or > 2100 || thang is < 1 or > 12)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe, "Kỳ không hợp lệ.");
        var tu = new DateOnly(nam, thang, 1);
        return (tu, tu.AddMonths(1).AddDays(-1));
    }

    private async Task<TrangThaiKyDonTuDto> TaoDtoAsync(int nam, int thang, DateOnly tu, DateOnly den,
        TrangThaiKyLuong trangThai, DateTime? thoiDiem, CancellationToken ct)
    {
        var dem = await DemAsync(tu, den, ct);
        return new TrangThaiKyDonTuDto(nam, thang, tu, den, trangThai, thoiDiem, dem.ChoDuyet, dem.ChuaXacNhan, dem.ThieuGiayTo);
    }

    /// <summary>Việc dở trong kỳ: đơn / phiếu chờ duyệt, phiếu đã duyệt chưa xác nhận giờ, đơn thiếu giấy tờ.</summary>
    private async Task<(int ChoDuyet, int ChuaXacNhan, int ThieuGiayTo)> DemAsync(DateOnly tu, DateOnly den,
        CancellationToken ct)
    {
        var donCho = await db.DonNghiPhep.AsNoTracking()
            .CountAsync(d => ChoDuyet.Contains(d.TrangThai) && d.TuNgay <= den && d.DenNgay >= tu, ct);
        var phieuCho = await db.PhieuOT.AsNoTracking()
            .CountAsync(p => ChoDuyet.Contains(p.TrangThai) && p.NgayOT >= tu && p.NgayOT <= den, ct);
        var chuaXn = await db.PhieuOT.AsNoTracking()
            .CountAsync(p => p.TrangThai == TrangThaiDon.DaDuyet && !p.DaXacNhanGio && p.NgayOT >= tu && p.NgayOT <= den, ct);
        var thieu = await db.DonNghiPhep.AsNoTracking()
            .CountAsync(d => (d.TrangThai == TrangThaiDon.DaDuyet || ChoDuyet.Contains(d.TrangThai))
                && d.TuNgay <= den && d.DenNgay >= tu && d.TaiLieuId == null
                && db.LoaiNghiPhep.Any(l => l.Id == d.LoaiNghiPhepId && l.CanGiayTo), ct);
        return (donCho + phieuCho, chuaXn, thieu);
    }

    private void GhiAudit(KyLuong ky, string hanhDong, string? lyDo) => db.AuditLog.Add(new AuditLog
    {
        ThoiDiem = time.GetUtcNow().UtcDateTime, NguoiThucHien = user.TenDangNhap, TenBang = nameof(KyLuong),
        KhoaChinh = ky.Id.ToString(CultureInfo.InvariantCulture), HanhDong = HanhDongAudit.Sua,
        GiaTriMoi = JsonSerializer.Serialize(new { HanhDong = hanhDong, ky.Nam, ky.Thang, LyDo = lyDo }, JsonOptions),
    });
}
