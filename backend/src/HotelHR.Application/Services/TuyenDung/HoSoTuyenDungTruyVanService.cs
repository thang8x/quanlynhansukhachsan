using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using H = HotelHR.Domain.Enums.TrangThaiHoSoTuyenDung;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>
/// Đọc hồ sơ ứng viên: phạm vi <c>TUYEN_DUNG.XEM</c> theo bộ phận của phiếu; người phỏng vấn được phân công xem được
/// hồ sơ mình phỏng vấn (không có thông tin nhận việc – D4).
/// </summary>
public interface IHoSoTuyenDungTruyVanService
{
    Task<IQueryable<HoSoTuyenDungDto>> DanhSachAsync(BoLocHoSoTuyenDung boLoc, CancellationToken ct = default);
    Task<HoSoTuyenDungDto> ChiTietAsync(int id, CancellationToken ct = default);
    /// <summary>DataLoader – không lọc phạm vi (chỉ gọi từ đối tượng đã được kiểm quyền, vd. lịch phỏng vấn của tôi).</summary>
    Task<IReadOnlyDictionary<int, HoSoTuyenDungDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);
    /// <summary>Không xem được ⇒ <c>KHONG_DU_QUYEN</c> (không lộ sự tồn tại).</summary>
    Task DamBaoXemDuocAsync(int hoSoId, CancellationToken ct = default);
    /// <summary>Chỉ HR (<c>TUYEN_DUNG.QUAN_LY</c>) – null với TBP / người phỏng vấn.</summary>
    bool XemDuocNhanViec { get; }
    IReadOnlyList<HanhDongTuyenDung> HanhDongDuocPhep(HoSoTuyenDungDto h);
    /// <summary>Trạng thái đích hợp lệ khi kéo thẻ kanban.</summary>
    IReadOnlyList<H> ChuyenSangDuoc(HoSoTuyenDungDto h);
    Task<IReadOnlyList<HoSoTuyenDungChungChiDto>> ChungChiAsync(int hoSoId, CancellationToken ct = default);
    Task<IReadOnlyList<HoSoTuyenDungTepDto>> TepAsync(int hoSoId, CancellationToken ct = default);
    Task<IReadOnlyList<LichSuXuLyTuyenDungDto>> LichSuAsync(int hoSoId, CancellationToken ct = default);
}

public sealed class HoSoTuyenDungTruyVanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi) : IHoSoTuyenDungTruyVanService
{
    public bool XemDuocNhanViec => user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy);

    private async Task<IQueryable<HoSoTuyenDung>> TheoPhamViAsync(CancellationToken ct)
    {
        var q = db.HoSoTuyenDung.AsNoTracking();
        if (!user.CoQuyen(DanhSachQuyen.TuyenDungXem)) return q.Where(_ => false);
        var ds = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.TuyenDungXem, ct);
        return ds is null ? q : q.Where(h => ds.Contains(h.PhieuNhuCauTuyenDung.BoPhanId));
    }

    public async Task<IQueryable<HoSoTuyenDungDto>> DanhSachAsync(BoLocHoSoTuyenDung boLoc, CancellationToken ct = default)
    {
        var q = await TheoPhamViAsync(ct);
        if (boLoc.PhieuNhuCauId is int p) q = q.Where(h => h.PhieuNhuCauTuyenDungId == p);
        if (boLoc.TrangThai is { Count: > 0 } tt) q = q.Where(h => tt.Contains(h.TrangThai));
        if (!string.IsNullOrWhiteSpace(boLoc.TimKiem))
        {
            var t = boLoc.TimKiem.Trim();
            var khoa = ChuoiTiengViet.TaoKhoaTimKiem(t);
            q = q.Where(h => h.MaHoSo.Contains(t) || h.TenKhongDau.Contains(khoa) || h.SoDienThoai!.Contains(t));
        }
        return q.OrderByDescending(h => h.NgayNop).ThenByDescending(h => h.Id).Select(HoSoTuyenDungDto.ChieuTu);
    }

    public async Task<HoSoTuyenDungDto> ChiTietAsync(int id, CancellationToken ct = default)
    {
        await DamBaoXemDuocAsync(id, ct);
        return await db.HoSoTuyenDung.AsNoTracking().Where(h => h.Id == id).Select(HoSoTuyenDungDto.ChieuTu).FirstAsync(ct);
    }

    public async Task<IReadOnlyDictionary<int, HoSoTuyenDungDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default) =>
        await db.HoSoTuyenDung.AsNoTracking().Where(h => dsId.Contains(h.Id)).Select(HoSoTuyenDungDto.ChieuTu)
            .ToDictionaryAsync(h => h.Id, ct);

    public async Task DamBaoXemDuocAsync(int hoSoId, CancellationToken ct = default)
    {
        var duoc = await (await TheoPhamViAsync(ct)).AnyAsync(h => h.Id == hoSoId, ct)
            || (user.NhanVienId is int nv && await db.PhongVanUngVien.AnyAsync(
                p => p.HoSoTuyenDungId == hoSoId && p.NguoiPhongVanId == nv, ct));
        if (!duoc)
            throw new LoiNghiepVuException(MaLoiTuyenDung.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    public IReadOnlyList<HanhDongTuyenDung> HanhDongDuocPhep(HoSoTuyenDungDto h)
    {
        if (!user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy) || h.DaAnDanh) return [];
        var ds = new List<HanhDongTuyenDung>();
        if (MayTrangThaiHoSoTuyenDung.DuocSua(h.TrangThai, h.DaAnDanh))
            ds.AddRange([HanhDongTuyenDung.CapNhat, HanhDongTuyenDung.SaoChep]);
        if (MayTrangThaiHoSoTuyenDung.ChuyenTay.HanhDongHopLe(h.TrangThai).Count > 0)
            ds.Add(HanhDongTuyenDung.ChuyenTrangThai);
        foreach (var hd in MayTrangThaiHoSoTuyenDung.NghiepVu.HanhDongHopLe(h.TrangThai))
            if (hd is HanhDongTuyenDung.DatLichPhongVan or HanhDongTuyenDung.TaoDeNghi or HanhDongTuyenDung.TiepNhan
                or HanhDongTuyenDung.HuyTiepNhan or HanhDongTuyenDung.AnDanh)
                ds.Add(hd);
        return ds;
    }

    public IReadOnlyList<H> ChuyenSangDuoc(HoSoTuyenDungDto h) =>
        user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy) && !h.DaAnDanh
            ? MayTrangThaiHoSoTuyenDung.ChuyenTay.HanhDongHopLe(h.TrangThai) : [];

    public async Task<IReadOnlyList<HoSoTuyenDungChungChiDto>> ChungChiAsync(int hoSoId, CancellationToken ct = default) =>
        await db.HoSoTuyenDungChungChi.AsNoTracking().Where(c => c.HoSoTuyenDungId == hoSoId).OrderBy(c => c.NgayCap)
            .Select(c => new HoSoTuyenDungChungChiDto(c.Id, c.Loai, c.Ten, c.SoHieu, c.NoiCap, c.NgayCap, c.NgayHetHan))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<HoSoTuyenDungTepDto>> TepAsync(int hoSoId, CancellationToken ct = default) =>
        await db.HoSoTuyenDungTep.AsNoTracking().Where(t => t.HoSoTuyenDungId == hoSoId).OrderBy(t => t.Id)
            .Select(t => new HoSoTuyenDungTepDto(t.Id, t.Loai, t.TenFile, t.KieuNoiDung, t.KichThuoc, t.NgayTao))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LichSuXuLyTuyenDungDto>> LichSuAsync(int hoSoId, CancellationToken ct = default)
    {
        // Lịch sử hồ sơ + các đề nghị của hồ sơ, theo thời gian.
        var dsDeNghi = db.DeNghiTuyenDung.Where(d => d.HoSoTuyenDungId == hoSoId).Select(d => d.Id);
        return await db.LichSuXuLyTuyenDung.AsNoTracking()
            .Where(l => l.HoSoTuyenDungId == hoSoId || (l.DeNghiTuyenDungId != null && dsDeNghi.Contains(l.DeNghiTuyenDungId.Value)))
            .OrderBy(l => l.ThoiDiem).ThenBy(l => l.Id)
            .Select(l => new LichSuXuLyTuyenDungDto(l.Id, l.DeNghiTuyenDungId, l.HanhDong, l.TrangThaiTruoc, l.TrangThaiSau, l.NguoiThucHienId,
                l.ThoiDiem, l.YKien))
            .ToListAsync(ct);
    }
}
