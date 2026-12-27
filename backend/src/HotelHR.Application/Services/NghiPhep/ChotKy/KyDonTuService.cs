using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.BangCongThang;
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

public sealed class KyDonTuService(IAppDbContext db, ICurrentUser user, IChotKyService chot) : IKyDonTuService
{
    private static readonly TrangThaiDon[] ChoDuyet = [TrangThaiDon.ChoDuyet, TrangThaiDon.ChoGMDuyet];

    public async Task<TrangThaiKyDonTuDto> TrangThaiAsync(int nam, int thang, CancellationToken ct = default)
    {
        DamBaoXemToanKs(user);
        var (tu, den) = Khoang(nam, thang);
        var ky = await db.KyLuong.AsNoTracking().FirstOrDefaultAsync(k => k.Nam == nam && k.Thang == thang, ct);
        return await TaoDtoAsync(nam, thang, ky?.TuNgay ?? tu, ky?.DenNgay ?? den, ky?.TrangThai ?? TrangThaiKyLuong.Mo,
            ky?.ThoiDiemChotCong, ct);
    }

    /// <summary>Từ 5D gọi chốt hợp nhất (module-5/02 §7.3) với <c>xacNhanCanhBao = true</c>; giữ hợp đồng M4 (cảnh báo W7004).</summary>
    public async Task<KetQuaChotKyDonTuDto> ChotAsync(int nam, int thang, CancellationToken ct = default)
    {
        var canhBao = await chot.ChotAsync(nam, thang, null, true, ct);
        var ky = await db.KyLuong.AsNoTracking().FirstAsync(k => k.Nam == nam && k.Thang == thang, ct);
        var dto = await TaoDtoAsync(nam, thang, ky.TuNgay, ky.DenNgay, ky.TrangThai, ky.ThoiDiemChotCong, ct);
        return new KetQuaChotKyDonTuDto(dto, canhBao.Contains(MaLoiNghiPhep.CanhBaoThieuGiayTo) ? [MaLoiNghiPhep.CanhBaoThieuGiayTo] : []);
    }

    /// <summary>Từ 5D gọi mở khóa hợp nhất (module-5/02 §7.4).</summary>
    public async Task<TrangThaiKyDonTuDto> MoKhoaAsync(int nam, int thang, string? lyDo, CancellationToken ct = default)
    {
        await chot.MoKhoaAsync(nam, thang, lyDo, ct);
        var ky = await db.KyLuong.AsNoTracking().FirstAsync(k => k.Nam == nam && k.Thang == thang, ct);
        return await TaoDtoAsync(nam, thang, ky.TuNgay, ky.DenNgay, ky.TrangThai, null, ct);
    }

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
    private Task<(int ChoDuyet, int ChuaXacNhan, int ThieuGiayTo)> DemAsync(DateOnly tu, DateOnly den, CancellationToken ct) =>
        DemViecDoAsync(db, tu, den, ct);

    /// <summary>Dùng chung cho chốt hợp nhất (module-5/02 §7.3 điều kiện 2 và W7004).</summary>
    public static async Task<(int ChoDuyet, int ChuaXacNhan, int ThieuGiayTo)> DemViecDoAsync(IAppDbContext db, DateOnly tu,
        DateOnly den, CancellationToken ct)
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
}
