using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>
/// Xác nhận đã ký và kích hoạt HĐ (FR-IN-05 phần ngày ký, FR-HD-11, 12, D2 – analyze/xac-nhan-ky API-KY-401, 403, JOB-KY-407).
/// Bản cơ bản 3C <b>chưa nhận bản scan</b> (quyết định 2026-12-23 – phương án lưu scan đang chờ chốt).
/// </summary>
public interface IKyHopDongService
{
    /// <param name="lichSuInId">null ⇒ lần in mới nhất còn hiệu lực.</param>
    Task<KetQuaXacNhanKyDto> XacNhanDaKyAsync(
        int id, string rowVersion, DateOnly ngayKyThucTe, int? lichSuInId, CancellationToken ct = default);

    Task<HopDongDto> KichHoatAsync(int id, string rowVersion, CancellationToken ct = default);

    /// <summary>Job: Id HĐ đã ký đến ngày hiệu lực, ngày hiệu lực tăng dần.</summary>
    Task<IReadOnlyList<int>> DsDenHanKichHoatAsync(CancellationToken ct = default);

    /// <summary>Job: kích hoạt một HĐ (không kiểm quyền người dùng). Mỗi HĐ nên chạy trong scope DI riêng.</summary>
    Task KichHoatTuDongAsync(int id, CancellationToken ct = default);
}

public sealed class KyHopDongService(
    IAppDbContext db, IPhamViDuLieuService phamVi, KichHoatHopDong kichHoat, LichSuHopDong lichSu,
    IHopDongTruyVanService truyVan, TimeProvider time) : IKyHopDongService
{
    public async Task<KetQuaXacNhanKyDto> XacNhanDaKyAsync(
        int id, string rowVersion, DateOnly ngayKyThucTe, int? lichSuInId, CancellationToken ct = default)
    {
        var hd = await TaiAsync(id, rowVersion, ct);
        if (hd.TrangThai is TrangThaiHopDong.Nhap or TrangThaiHopDong.ChoDuyet)
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongChuaDuyet, "Hợp đồng chưa được duyệt.");
        var truoc = hd.TrangThai;
        hd.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.XacNhanDaKy);

        var homNay = time.HomNay();
        var ngayDuyet = hd.NgayDuyet is { } d
            ? DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(d, DateTimeKind.Utc), time.LocalTimeZone))
            : (DateOnly?)null;
        if (ngayKyThucTe > homNay || ngayKyThucTe < ngayDuyet)
            throw new LoiNghiepVuException(MaLoiHopDong.NgayKyKhongHopLe,
                "Ngày ký thực tế phải từ ngày duyệt đến hôm nay.");

        var dsIn = db.LichSuInVanBan.Where(l => l.HopDongId == hd.Id && l.ConHieuLuc);
        var lanIn = await (lichSuInId is int lsId ? dsIn.Where(l => l.Id == lsId) : dsIn.OrderByDescending(l => l.LanIn))
            .FirstOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.BanInKhongHopLe,
                "Không có bản in trình ký còn hiệu lực của hợp đồng này.");

        var canhBao = new List<string>();
        if (ngayKyThucTe > hd.NgayHieuLuc) canhBao.Add(MaCanhBaoHopDong.KySauNgayHieuLuc); // Q-KY-02: cho ký trễ

        hd.NgayKy = ngayKyThucTe;
        hd.NgayXacNhanKy = time.GetUtcNow().UtcDateTime;
        hd.LichSuInDaKyId = lanIn.Id;
        hd.NguoiKyDaiDienId = lanIn.NguoiKyDaiDienId;
        lichSu.HopDong(hd, HanhDongHopDong.XacNhanDaKy, truoc, $"Lần in {lanIn.LanIn} – mã {lanIn.MaTraCuu}");
        await db.LuuCoKiemTraAsync(ct);

        var daKichHoat = false;
        if (hd.NgayHieuLuc <= homNay)
        {
            try
            {
                await kichHoat.ThucHienAsync(hd.Id, null, ct);
                daKichHoat = true;
            }
            catch (LoiNghiepVuException ex)
            {
                // Q-3C-07: giữ DA_KY, HR xử lý nguyên nhân rồi kích hoạt thủ công.
                canhBao.Add(ex.Ma);
            }
        }
        return new KetQuaXacNhanKyDto(await truyVan.ChiTietAsync(hd.Id, ct), daKichHoat, canhBao);
    }

    public async Task<HopDongDto> KichHoatAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        var hd = await TaiAsync(id, rowVersion, ct);
        await kichHoat.ThucHienAsync(hd.Id, rowVersion, ct);
        return await truyVan.ChiTietAsync(hd.Id, ct);
    }

    public async Task<IReadOnlyList<int>> DsDenHanKichHoatAsync(CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        return await db.HopDong.AsNoTracking()
            .Where(h => h.TrangThai == TrangThaiHopDong.DaKy && h.NgayHieuLuc <= homNay)
            .OrderBy(h => h.NgayHieuLuc).ThenBy(h => h.Id).Select(h => h.Id).ToListAsync(ct);
    }

    public async Task KichHoatTuDongAsync(int id, CancellationToken ct = default)
    {
        var hd = await db.HopDong.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id, ct);
        if (hd?.TrangThai == TrangThaiHopDong.DaKy) await kichHoat.ThucHienAsync(id, null, ct);
    }

    private async Task<HopDong> TaiAsync(int id, string rowVersion, CancellationToken ct)
    {
        var hd = await db.HopDong.FirstOrDefaultAsync(h => h.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Hợp đồng không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(hd.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        db.KiemTra(hd, rowVersion);
        return hd;
    }
}
