using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.PhuLuc;

/// <summary>
/// Đọc phụ lục theo cùng phạm vi HĐ (API-PL-001): toàn KS thấy mọi trạng thái; bộ phận không thấy nháp / chờ duyệt;
/// cá nhân chỉ thấy phụ lục của mình từ chờ ký, trừ đã hủy. Che lương theo <c>HOP_DONG.XEM_LUONG</c> (BR-44).
/// </summary>
public interface IPhuLucTruyVanService
{
    /// <summary>Không tồn tại ⇒ <c>KHONG_TIM_THAY</c>; ngoài phạm vi ⇒ <c>KHONG_DU_QUYEN</c>.</summary>
    Task<PhuLucDto> ChiTietAsync(int id, CancellationToken ct = default);

    /// <summary>DataLoader <c>HopDong.phuLuc</c> – ngày hiệu lực giảm dần.</summary>
    Task<ILookup<int, PhuLucDto>> TheoHopDongAsync(IReadOnlyCollection<int> dsHopDongId, CancellationToken ct = default);

    Task<IReadOnlyDictionary<int, PhuLucDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);

    /// <summary>Phụ cấp đề xuất – type trả rỗng khi <c>anLuong</c>.</summary>
    Task<ILookup<int, PhuCapDeXuatDto>> PhuCapDeXuatAsync(IReadOnlyCollection<int> dsPhuLucId, CancellationToken ct = default);

    Task<IReadOnlyList<LichSuXuLyHopDongDto>> LichSuAsync(int phuLucId, CancellationToken ct = default);

    IReadOnlyList<HanhDongHopDong> HanhDongDuocPhep(PhuLucDto pl);
}

public sealed class PhuLucTruyVanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, TimeProvider time) : IPhuLucTruyVanService
{
    private const string Xem = DanhSachQuyen.HopDongXem;
    private static readonly TrangThaiHopDong[] TrangThaiTruocKy = [TrangThaiHopDong.Nhap, TrangThaiHopDong.ChoDuyet];

    private static readonly HanhDongHopDong[] HanhDongQuanLy =
        [HanhDongHopDong.CapNhat, HanhDongHopDong.TrinhDuyet, HanhDongHopDong.ThuHoi, HanhDongHopDong.Huy,
         HanhDongHopDong.InTrinhKy, HanhDongHopDong.XacNhanDaKy, HanhDongHopDong.KichHoat];

    private static readonly HanhDongHopDong[] HanhDongDuyet = [HanhDongHopDong.Duyet, HanhDongHopDong.TraLai];

    public async Task<PhuLucDto> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var pl = await (await ChieuAsync((await TheoPhamViAsync(ct)).Where(x => x.Id == id), ct)).FirstOrDefaultAsync(ct);
        if (pl is not null) return pl;
        if (!await db.PhuLucHopDong.AnyAsync(x => x.Id == id, ct))
            throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Phụ lục không tồn tại.");
        throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    public async Task<ILookup<int, PhuLucDto>> TheoHopDongAsync(
        IReadOnlyCollection<int> dsHopDongId, CancellationToken ct = default)
    {
        var q = (await TheoPhamViAsync(ct)).Where(x => dsHopDongId.Contains(x.HopDongId))
            .OrderByDescending(x => x.NgayHieuLuc).ThenByDescending(x => x.SoThuTu);
        return (await (await ChieuAsync(q, ct)).ToListAsync(ct)).ToLookup(x => x.HopDongId);
    }

    public async Task<IReadOnlyDictionary<int, PhuLucDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default) =>
        await (await ChieuAsync((await TheoPhamViAsync(ct)).Where(x => dsId.Contains(x.Id)), ct))
            .ToDictionaryAsync(x => x.Id, ct);

    public async Task<ILookup<int, PhuCapDeXuatDto>> PhuCapDeXuatAsync(
        IReadOnlyCollection<int> dsPhuLucId, CancellationToken ct = default) =>
        (await db.PhuLucPhuCapDeXuat.AsNoTracking().Where(p => dsPhuLucId.Contains(p.PhuLucHopDongId))
            .OrderBy(p => p.LoaiPhuCapId)
            .Select(p => new { p.PhuLucHopDongId, Dto = new PhuCapDeXuatDto(p.LoaiPhuCapId, p.LoaiPhuCap.Ten, p.SoTienMoi,
                p.TyLeMoi, p.LoaiPhuCap.DonViTinh, p.LoaiPhuCap.CoSoTinh) })
            .ToListAsync(ct))
        .ToLookup(x => x.PhuLucHopDongId, x => x.Dto);

    public async Task<IReadOnlyList<LichSuXuLyHopDongDto>> LichSuAsync(int phuLucId, CancellationToken ct = default) =>
        await db.LichSuXuLyHopDong.AsNoTracking().Where(l => l.PhuLucHopDongId == phuLucId)
            .OrderBy(l => l.ThoiDiem).ThenBy(l => l.Id)
            .Select(l => new LichSuXuLyHopDongDto(
                l.Id, l.HanhDong, l.TuTrangThai, l.DenTrangThai, l.NguoiThucHienId, l.ThoiDiem, l.YKien))
            .ToListAsync(ct);

    public IReadOnlyList<HanhDongHopDong> HanhDongDuocPhep(PhuLucDto pl)
    {
        var quanLy = user.CoQuyen(DanhSachQuyen.HopDongQuanLy);
        var duyet = user.CoQuyen(DanhSachQuyen.HopDongDuyet);
        var tuQuyetDinh = pl.NguonTao == NguonTaoHopDong.QuyetDinh;
        return [.. MayTrangThaiHopDong.May.HanhDongHopLe(pl.TrangThai)
            .Where(h => (quanLy && HanhDongQuanLy.Contains(h)) || (duyet && HanhDongDuyet.Contains(h)))
            .Where(h => h != HanhDongHopDong.InTrinhKy || pl.TrangThai == TrangThaiHopDong.ChoKy)
            .Where(h => h != HanhDongHopDong.KichHoat || pl.NgayHieuLuc <= time.HomNay())
            .Where(h => !(tuQuyetDinh && h == HanhDongHopDong.ThuHoi))];
    }

    private async Task<IQueryable<PhuLucHopDong>> TheoPhamViAsync(CancellationToken ct)
    {
        var q = db.PhuLucHopDong.AsNoTracking();
        var phamViXem = phamVi.PhamVi(Xem);
        if (phamViXem == PhamViDuLieu.ToanKhachSan) return q;
        var dsNv = (await phamVi.LocTheoPhamViAsync(db.NhanVien, Xem, ct)).Select(nv => nv.Id);
        q = q.Where(x => dsNv.Contains(x.HopDong.NhanVienId) && !TrangThaiTruocKy.Contains(x.TrangThai));
        return phamViXem == PhamViDuLieu.CaNhan ? q.Where(x => x.TrangThai != TrangThaiHopDong.DaHuy) : q;
    }

    private async Task<IQueryable<PhuLucDto>> ChieuAsync(IQueryable<PhuLucHopDong> q, CancellationToken ct)
    {
        var phamViLuong = phamVi.PhamVi(DanhSachQuyen.HopDongXemLuong);
        var tatCa = phamViLuong == PhamViDuLieu.ToanKhachSan;
        var boPhan = phamViLuong == PhamViDuLieu.BoPhan
            ? (await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.HopDongXemLuong, ct))?.ToList() ?? []
            : [];
        var nvId = user.NhanVienId ?? -1;
        return q.Select(x => new PhuLucCoAnLuong
        {
            X = x,
            An = !(tatCa || boPhan.Contains(x.HopDong.NhanVien.BoPhanId) || x.HopDong.NhanVienId == nvId),
        }).Select(PhuLucDto.ChieuTu);
    }
}
