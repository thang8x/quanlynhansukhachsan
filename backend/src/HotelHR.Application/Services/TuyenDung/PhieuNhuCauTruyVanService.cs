using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using A = HotelHR.Domain.Enums.HanhDongTuyenDung;
using P = HotelHR.Domain.Enums.TrangThaiPhieuNhuCau;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Đọc phiếu nhu cầu theo phạm vi <c>TUYEN_DUNG.XEM</c> (bộ phận của phiếu – D3, BR-12).</summary>
public interface IPhieuNhuCauTruyVanService
{
    /// <summary>Ngày lập mới nhất trước – GraphQL phân trang.</summary>
    Task<IQueryable<PhieuNhuCauDto>> DanhSachAsync(BoLocPhieuNhuCau boLoc, CancellationToken ct = default);
    Task<SoLuongPhieuNhuCauDto> DemAsync(string? timKiem, int? boPhanId, CancellationToken ct = default);
    /// <summary>Ngoài phạm vi / không tồn tại ⇒ <c>KHONG_DU_QUYEN</c>.</summary>
    Task<PhieuNhuCauDto> ChiTietAsync(int id, CancellationToken ct = default);
    /// <summary>Phiếu đang tuyển trong phạm vi – ô chọn khi lập hồ sơ / sao chép.</summary>
    Task<IReadOnlyList<PhieuNhuCauDto>> DangTuyenAsync(CancellationToken ct = default);
    Task<IReadOnlyList<A>> HanhDongDuocPhepAsync(PhieuNhuCauDto p, CancellationToken ct = default);
    /// <summary>Chỉ người thẩm định / duyệt thấy (null với người đề xuất).</summary>
    Task<ThongTinThamDinhPhieuDto?> ThongTinThamDinhAsync(PhieuNhuCauDto p, CancellationToken ct = default);
    Task<TienDoTuyenDungDto> TienDoAsync(PhieuNhuCauDto p, CancellationToken ct = default);
    Task<IReadOnlyList<LichSuXuLyTuyenDungDto>> LichSuPhieuAsync(int phieuId, CancellationToken ct = default);
    /// <summary>DataLoader – không lọc phạm vi (chỉ gọi từ đối tượng đã được kiểm quyền, vd. hồ sơ).</summary>
    Task<IReadOnlyDictionary<int, PhieuNhuCauDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);
    /// <summary>Lọc truy vấn phiếu theo phạm vi xem (dùng chung cho hồ sơ, báo cáo).</summary>
    Task<IQueryable<PhieuNhuCauTuyenDung>> TheoPhamViAsync(CancellationToken ct = default);
}

public sealed class PhieuNhuCauTruyVanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, KiemTraPhieuNhuCau kiemTra,
    IQuyTrinhDuyetTuyenDung quyTrinh) : IPhieuNhuCauTruyVanService
{
    public async Task<IQueryable<PhieuNhuCauTuyenDung>> TheoPhamViAsync(CancellationToken ct = default)
    {
        var q = db.PhieuNhuCauTuyenDung.AsNoTracking();
        var ds = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.TuyenDungXem, ct);
        return ds is null ? q : q.Where(p => ds.Contains(p.BoPhanId));
    }

    public async Task<IReadOnlyDictionary<int, PhieuNhuCauDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default) =>
        await db.PhieuNhuCauTuyenDung.AsNoTracking().Where(p => dsId.Contains(p.Id)).Select(PhieuNhuCauDto.ChieuTu)
            .ToDictionaryAsync(p => p.Id, ct);

    public async Task<IQueryable<PhieuNhuCauDto>> DanhSachAsync(BoLocPhieuNhuCau boLoc, CancellationToken ct = default)
    {
        var q = Loc(await TheoPhamViAsync(ct), boLoc.TimKiem, boLoc.BoPhanId);
        if (boLoc.TrangThai is { Count: > 0 } tt) q = q.Where(p => tt.Contains(p.TrangThai));
        if (boLoc.CanToiXuLy) q = CanToiXuLy(q);
        return q.OrderByDescending(p => p.NgayLap).ThenByDescending(p => p.Id).Select(PhieuNhuCauDto.ChieuTu);
    }

    public async Task<SoLuongPhieuNhuCauDto> DemAsync(string? timKiem, int? boPhanId, CancellationToken ct = default)
    {
        var q = Loc(await TheoPhamViAsync(ct), timKiem, boPhanId);
        var dem = await q.GroupBy(p => p.TrangThai).Select(g => new { g.Key, SoLuong = g.Count() }).ToListAsync(ct);
        return new SoLuongPhieuNhuCauDto(
            await CanToiXuLy(q).CountAsync(ct),
            [.. Enum.GetValues<P>().Select(t => new SoLuongTheoTrangThaiPhieuDto(t, dem.FirstOrDefault(d => d.Key == t)?.SoLuong ?? 0))]);
    }

    public async Task<PhieuNhuCauDto> ChiTietAsync(int id, CancellationToken ct = default) =>
        await (await TheoPhamViAsync(ct)).Where(p => p.Id == id).Select(PhieuNhuCauDto.ChieuTu).FirstOrDefaultAsync(ct)
        ?? throw new LoiNghiepVuException(MaLoiTuyenDung.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");

    public async Task<IReadOnlyList<PhieuNhuCauDto>> DangTuyenAsync(CancellationToken ct = default) =>
        await (await TheoPhamViAsync(ct)).Where(p => p.TrangThai == P.DangTuyen)
            .OrderBy(p => p.SoPhieu).Select(PhieuNhuCauDto.ChieuTu).ToListAsync(ct);

    public async Task<IReadOnlyList<A>> HanhDongDuocPhepAsync(PhieuNhuCauDto p, CancellationToken ct = default)
    {
        var trongPhamVi = await kiemTra.TrongPhamViDeXuatAsync(p.BoPhanId, ct);
        // FE chỉ biết "Gửi": GuiDuyet là nhánh nội bộ của cùng nút.
        return [.. MayTrangThaiPhieuNhuCau.May.HanhDongHopLe(p.TrangThai)
            .Where(h => quyTrinh.DuocThucHien(p.TrangThai, h, trongPhamVi, p.SoDaTiepNhan))
            .Select(h => h == A.GuiDuyet ? A.Gui : h)
            .Distinct()];
    }

    public async Task<ThongTinThamDinhPhieuDto?> ThongTinThamDinhAsync(PhieuNhuCauDto p, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy) && !user.CoQuyen(DanhSachQuyen.TuyenDungDuyet)) return null;
        var cungViTri = db.NhanVien.Where(n => n.BoPhanId == p.BoPhanId && n.ChucDanhId == p.ChucDanhId
            && n.TrangThai != TrangThaiNhanVien.DaNghiViec);
        var soDangLam = await cungViTri.CountAsync(ct);
        var soDangTuyen = await db.PhieuNhuCauTuyenDung
            .Where(x => x.Id != p.Id && x.BoPhanId == p.BoPhanId && x.ChucDanhId == p.ChucDanhId
                && (x.TrangThai == P.ChoThamDinh || x.TrangThai == P.ChoDuyet || x.TrangThai == P.DangTuyen || x.TrangThai == P.TamDung))
            .SumAsync(x => x.SoLuong - x.SoDaTiepNhan, ct);
        var soSapNghi = await cungViTri.CountAsync(n => db.QuyetDinhNhanSu.Any(q => q.NhanVienId == n.Id
            && q.Loai == LoaiQuyetDinh.ThoiViec
            && (q.TrangThai == TrangThaiQuyetDinh.Nhap || q.TrangThai == TrangThaiQuyetDinh.DaKy)), ct);
        return new ThongTinThamDinhPhieuDto(soDangLam, soDangTuyen, soSapNghi);
    }

    public async Task<TienDoTuyenDungDto> TienDoAsync(PhieuNhuCauDto p, CancellationToken ct = default)
    {
        var v = await db.TienDoTuyenDung.AsNoTracking().FirstOrDefaultAsync(x => x.PhieuNhuCauTuyenDungId == p.Id, ct);
        return v is null
            ? new TienDoTuyenDungDto(p.SoLuong, p.SoDaTiepNhan, 0, 0, 0, 0, 0, 0)
            : new TienDoTuyenDungDto(v.SoLuong, v.SoDaTiepNhan, v.SoMoi, v.SoSangLoc, v.SoPhongVan, v.SoDeNghi,
                v.SoNhanViec, v.SoKhongTuyen);
    }

    public async Task<IReadOnlyList<LichSuXuLyTuyenDungDto>> LichSuPhieuAsync(int phieuId, CancellationToken ct = default) =>
        await db.LichSuXuLyTuyenDung.AsNoTracking().Where(l => l.PhieuNhuCauTuyenDungId == phieuId)
            .OrderBy(l => l.ThoiDiem).ThenBy(l => l.Id)
            .Select(l => new LichSuXuLyTuyenDungDto(l.Id, l.DeNghiTuyenDungId, l.HanhDong, l.TrangThaiTruoc, l.TrangThaiSau, l.NguoiThucHienId,
                l.ThoiDiem, l.YKien))
            .ToListAsync(ct);

    private static IQueryable<PhieuNhuCauTuyenDung> Loc(IQueryable<PhieuNhuCauTuyenDung> q, string? timKiem, int? boPhanId)
    {
        if (boPhanId is int bp) q = q.Where(p => p.BoPhanId == bp);
        if (!string.IsNullOrWhiteSpace(timKiem))
        {
            var t = timKiem.Trim();
            q = q.Where(p => p.SoPhieu.Contains(t) || p.ChucDanh.Ten.Contains(t) || p.BoPhan.Ten.Contains(t));
        }
        return q;
    }

    /// <summary>HR: chờ thẩm định · GM: chờ duyệt · người đề xuất: phiếu nháp của mình đã bị trả lại.</summary>
    private IQueryable<PhieuNhuCauTuyenDung> CanToiXuLy(IQueryable<PhieuNhuCauTuyenDung> q)
    {
        var quanLy = user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy);
        var duyet = user.CoQuyen(DanhSachQuyen.TuyenDungDuyet);
        var uid = user.Id ?? 0;
        return q.Where(p => (quanLy && p.TrangThai == P.ChoThamDinh)
            || (duyet && p.TrangThai == P.ChoDuyet)
            || (p.TrangThai == P.Nhap && p.NguoiDeXuatId == uid
                && db.LichSuXuLyTuyenDung.Any(l => l.PhieuNhuCauTuyenDungId == p.Id && l.HanhDong == A.TraLai)));
    }
}
