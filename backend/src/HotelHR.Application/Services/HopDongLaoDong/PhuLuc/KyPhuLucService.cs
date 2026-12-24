using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.PhuLuc;

/// <summary>Xác nhận đã ký và kích hoạt phụ lục (API-PL-007) – cùng quy tắc HĐ 3C.</summary>
public interface IKyPhuLucService
{
    /// <param name="lichSuInId">null ⇒ lần in mới nhất còn hiệu lực.</param>
    Task<KetQuaXacNhanKyPhuLucDto> XacNhanDaKyAsync(
        int id, string rowVersion, DateOnly ngayKyThucTe, int? lichSuInId, CancellationToken ct = default);

    Task<PhuLucDto> KichHoatAsync(int id, string rowVersion, CancellationToken ct = default);

    /// <summary>Job: phụ lục đã ký đến ngày hiệu lực.</summary>
    Task<IReadOnlyList<int>> DsDenHanKichHoatAsync(CancellationToken ct = default);

    /// <summary>Job: không kiểm quyền người dùng.</summary>
    Task KichHoatTuDongAsync(int id, CancellationToken ct = default);
}

public sealed class KyPhuLucService(
    IAppDbContext db, IPhamViDuLieuService phamVi, KichHoatPhuLuc kichHoat, LichSuHopDong lichSu,
    IPhuLucTruyVanService truyVan, TimeProvider time) : IKyPhuLucService
{
    public async Task<KetQuaXacNhanKyPhuLucDto> XacNhanDaKyAsync(
        int id, string rowVersion, DateOnly ngayKyThucTe, int? lichSuInId, CancellationToken ct = default)
    {
        var pl = await TaiAsync(id, rowVersion, ct);
        if (pl.TrangThai is TrangThaiHopDong.Nhap or TrangThaiHopDong.ChoDuyet)
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongChuaDuyet, "Phụ lục chưa được duyệt.");
        var truoc = pl.TrangThai;
        pl.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.XacNhanDaKy);

        var homNay = time.HomNay();
        var ngayDuyet = pl.NgayDuyet is { } d
            ? DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(d, DateTimeKind.Utc), time.LocalTimeZone))
            : (DateOnly?)null;
        if (ngayKyThucTe > homNay || ngayKyThucTe < ngayDuyet)
            throw new LoiNghiepVuException(MaLoiHopDong.NgayKyKhongHopLe, "Ngày ký thực tế phải từ ngày duyệt đến hôm nay.");

        var dsIn = db.LichSuInVanBan.Where(l => l.PhuLucHopDongId == pl.Id && l.ConHieuLuc);
        var lanIn = await (lichSuInId is int lsId ? dsIn.Where(l => l.Id == lsId) : dsIn.OrderByDescending(l => l.LanIn))
            .FirstOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.BanInKhongHopLe, "Không có bản in trình ký còn hiệu lực của phụ lục này.");

        var canhBao = new List<string>();
        if (ngayKyThucTe > pl.NgayHieuLuc) canhBao.Add(MaCanhBaoHopDong.KySauNgayHieuLuc);
        pl.NgayKy = ngayKyThucTe;
        pl.NgayXacNhanKy = time.GetUtcNow().UtcDateTime;
        pl.LichSuInDaKyId = lanIn.Id;
        pl.NguoiKyDaiDienId = lanIn.NguoiKyDaiDienId;
        lichSu.PhuLuc(pl, HanhDongHopDong.XacNhanDaKy, truoc, $"Lần in {lanIn.LanIn} – mã {lanIn.MaTraCuu}");
        await db.LuuCoKiemTraAsync(ct);

        var daKichHoat = false;
        if (pl.NgayHieuLuc <= homNay)
        {
            try
            {
                await kichHoat.ThucHienAsync(pl.Id, null, ct);
                daKichHoat = true;
            }
            catch (LoiNghiepVuException ex)
            {
                canhBao.Add(ex.Ma); // giữ DA_KY, HR xử lý rồi kích hoạt thủ công (Q-3C-07)
            }
        }
        return new KetQuaXacNhanKyPhuLucDto(await truyVan.ChiTietAsync(pl.Id, ct), daKichHoat, canhBao);
    }

    public async Task<PhuLucDto> KichHoatAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        var pl = await TaiAsync(id, rowVersion, ct);
        await kichHoat.ThucHienAsync(pl.Id, rowVersion, ct);
        return await truyVan.ChiTietAsync(pl.Id, ct);
    }

    public async Task<IReadOnlyList<int>> DsDenHanKichHoatAsync(CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        return await db.PhuLucHopDong.AsNoTracking()
            .Where(p => p.TrangThai == TrangThaiHopDong.DaKy && p.NgayHieuLuc <= homNay
                && p.HopDong.TrangThai == TrangThaiHopDong.HieuLuc)
            .OrderBy(p => p.NgayHieuLuc).ThenBy(p => p.Id).Select(p => p.Id).ToListAsync(ct);
    }

    public async Task KichHoatTuDongAsync(int id, CancellationToken ct = default)
    {
        var pl = await db.PhuLucHopDong.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        if (pl?.TrangThai == TrangThaiHopDong.DaKy) await kichHoat.ThucHienAsync(id, null, ct);
    }

    private async Task<PhuLucHopDong> TaiAsync(int id, string rowVersion, CancellationToken ct)
    {
        var pl = await db.PhuLucHopDong.Include(p => p.HopDong).FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Phụ lục không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(pl.HopDong.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        db.KiemTra(pl, rowVersion);
        return pl;
    }
}

/// <summary>
/// Kích hoạt phụ lục (FR-PL-05, 07, 08): phụ lục đã ký, đến ngày, HĐ cha hiệu lực ⇒ một giao dịch: phụ cấp đề xuất
/// thành <c>HopDongPhuCap</c> (ngày hiệu lực phụ lục), phụ lục → hiệu lực. Không đổi hồ sơ NV (phụ lục tay không đổi
/// chức danh; phụ lục từ QĐ – QĐ đã cập nhật NV, không ghi công tác lần 2). Điểm móc BHXH để đợt 3E.
/// </summary>
public sealed class KichHoatPhuLuc(
    IAppDbContext db, LichSuHopDong lichSu, BienDongBaoHiemTuHopDong baoHiem, TimeProvider time)
{
    public async Task ThucHienAsync(int phuLucId, string? rowVersion, CancellationToken ct)
    {
        await db.TrongTransactionAsync(async c =>
        {
            var pl = await db.PhuLucHopDong.Include(p => p.HopDong).Include(p => p.PhuCapDeXuat)
                .FirstAsync(p => p.Id == phuLucId, c);
            if (rowVersion is not null) db.KiemTra(pl, rowVersion);
            if (pl.TrangThai != TrangThaiHopDong.DaKy)
                throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                    "Thao tác không thực hiện được ở trạng thái hiện tại.");
            if (pl.NgayHieuLuc > time.HomNay())
                throw new LoiNghiepVuException(MaLoiHopDong.ChuaDenNgayHieuLuc, "Phụ lục chưa đến ngày hiệu lực.");
            if (pl.HopDong.TrangThai != TrangThaiHopDong.HieuLuc)
                throw new LoiNghiepVuException(MaLoiHopDong.HopDongChuaHieuLuc, "Hợp đồng của phụ lục chưa / không còn hiệu lực.");

            var cungNgay = await db.HopDongPhuCap
                .Where(p => p.HopDongId == pl.HopDongId && p.NgayHieuLuc == pl.NgayHieuLuc).ToListAsync(c);
            foreach (var dx in pl.PhuCapDeXuat)
            {
                var tyLe = dx.TyLeMoi is { } t ? Math.Round(t, 2, MidpointRounding.AwayFromZero) : (decimal?)null;
                // Phụ lục cùng ngày hiệu lực HĐ ⇒ thay mức gốc cùng ngày (unique HĐ + loại + ngày).
                if (cungNgay.FirstOrDefault(p => p.LoaiPhuCapId == dx.LoaiPhuCapId) is { } dong)
                {
                    dong.SoTien = dx.SoTienMoi;
                    dong.TyLe = tyLe;
                    dong.PhuLucHopDongId = pl.Id;
                }
                else db.HopDongPhuCap.Add(new HopDongPhuCap
                {
                    HopDongId = pl.HopDongId, PhuLucHopDongId = pl.Id, LoaiPhuCapId = dx.LoaiPhuCapId,
                    SoTien = dx.SoTienMoi, TyLe = tyLe, NgayHieuLuc = pl.NgayHieuLuc,
                });
            }
            var truoc = pl.TrangThai;
            pl.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.KichHoat);
            lichSu.PhuLuc(pl, HanhDongHopDong.KichHoat, truoc);
            await baoHiem.KhiKichHoatPhuLucAsync(pl, c); // 3E – FR-PL-07, FR-BH-02
            await db.LuuCoKiemTraAsync(c);
            return 0;
        }, ct);
    }
}
