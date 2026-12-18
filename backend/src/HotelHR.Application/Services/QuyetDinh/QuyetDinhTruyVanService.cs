using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.QuyetDinh;

/// <summary>Đọc QĐ và nhiệm kỳ theo phạm vi <c>QUYET_DINH.XEM</c> (FR-QD-01, 08; D3).</summary>
public interface IQuyetDinhTruyVanService
{
    /// <summary>Đã lọc phạm vi + bộ lọc, sắp theo ngày hiệu lực giảm dần – GraphQL phân trang.</summary>
    Task<IQueryable<QuyetDinhDto>> DanhSachAsync(BoLocQuyetDinh boLoc, CancellationToken ct = default);

    /// <summary>Số QĐ theo trạng thái (đếm cho tab) – cùng bộ lọc trừ trạng thái.</summary>
    Task<IReadOnlyList<SoLuongQuyetDinhDto>> DemTheoTrangThaiAsync(BoLocQuyetDinh boLoc, CancellationToken ct = default);

    /// <summary>Ngoài phạm vi / không tồn tại ⇒ <c>KHONG_DU_QUYEN</c>.</summary>
    Task<QuyetDinhDto> ChiTietAsync(int id, CancellationToken ct = default);

    /// <summary>QĐ đã ký / đã áp dụng của NV liên kết tài khoản; chưa liên kết ⇒ rỗng.</summary>
    Task<IReadOnlyList<QuyetDinhDto>> CuaToiAsync(CancellationToken ct = default);

    Task<IReadOnlyList<BoNhiemChucVuDto>> NhiemKyAsync(int? boPhanId, int? nhanVienId, bool? dangMo, CancellationToken ct = default);

    /// <summary>Nhiệm kỳ chính (ưu tiên) hoặc kiêm nhiệm đang mở của từng NV – DataLoader <c>chucVuHienTai</c>.</summary>
    Task<IReadOnlyDictionary<int, BoNhiemChucVuDto>> ChucVuHienTaiAsync(IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default);

    /// <summary>Hành động người dùng làm được trên QĐ (FE bật/tắt nút – D10).</summary>
    IReadOnlyList<HanhDongQuyetDinh> HanhDongDuocPhep(QuyetDinhDto qd);

    Task<GiaTriCongTacDto?> GiaTriCuAsync(QuyetDinhDto qd, CancellationToken ct = default);
}

public sealed class QuyetDinhTruyVanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, TimeProvider time) : IQuyetDinhTruyVanService
{
    private const string Xem = DanhSachQuyen.QuyetDinhXem;

    public async Task<IQueryable<QuyetDinhDto>> DanhSachAsync(BoLocQuyetDinh boLoc, CancellationToken ct = default)
    {
        var q = Loc(await TheoPhamViAsync(ct), boLoc);
        if (boLoc.TrangThai is { Count: > 0 } tt) q = q.Where(x => tt.Contains(x.TrangThai));
        return q.OrderByDescending(x => x.NgayHieuLuc).ThenByDescending(x => x.Id).Select(QuyetDinhDto.ChieuTu);
    }

    public async Task<IReadOnlyList<SoLuongQuyetDinhDto>> DemTheoTrangThaiAsync(BoLocQuyetDinh boLoc, CancellationToken ct = default)
    {
        var dem = await Loc(await TheoPhamViAsync(ct), boLoc)
            .GroupBy(x => x.TrangThai).Select(g => new { g.Key, SoLuong = g.Count() }).ToListAsync(ct);
        return [.. Enum.GetValues<TrangThaiQuyetDinh>()
            .Select(t => new SoLuongQuyetDinhDto(t, dem.FirstOrDefault(d => d.Key == t)?.SoLuong ?? 0))];
    }

    public async Task<QuyetDinhDto> ChiTietAsync(int id, CancellationToken ct = default) =>
        await (await TheoPhamViAsync(ct)).Where(x => x.Id == id).Select(QuyetDinhDto.ChieuTu).FirstOrDefaultAsync(ct)
        ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");

    public async Task<IReadOnlyList<QuyetDinhDto>> CuaToiAsync(CancellationToken ct = default)
    {
        if (user.NhanVienId is not int id) return [];
        return await db.QuyetDinhNhanSu.AsNoTracking()
            .Where(x => x.NhanVienId == id
                && (x.TrangThai == TrangThaiQuyetDinh.DaKy || x.TrangThai == TrangThaiQuyetDinh.DaApDung))
            .OrderByDescending(x => x.NgayHieuLuc).ThenByDescending(x => x.Id)
            .Select(QuyetDinhDto.ChieuTu).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<BoNhiemChucVuDto>> NhiemKyAsync(
        int? boPhanId, int? nhanVienId, bool? dangMo, CancellationToken ct = default)
    {
        var dsNv = (await phamVi.LocTheoPhamViAsync(db.NhanVien, Xem, ct)).Select(nv => nv.Id);
        var q = db.BoNhiemChucVu.AsNoTracking().Where(n => dsNv.Contains(n.NhanVienId));
        if (boPhanId is int bp) q = q.Where(n => n.BoPhanId == bp);
        if (nhanVienId is int nvId) q = q.Where(n => n.NhanVienId == nvId);
        var homNay = time.HomNay();
        if (dangMo is bool mo)
            q = mo ? q.Where(n => n.DenNgay == null || n.DenNgay >= homNay) : q.Where(n => n.DenNgay < homNay);
        return await Chieu(q.OrderByDescending(n => n.TuNgay).ThenByDescending(n => n.Id), homNay).ToListAsync(ct);
    }

    public async Task<IReadOnlyDictionary<int, BoNhiemChucVuDto>> ChucVuHienTaiAsync(
        IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        var ds = await Chieu(db.BoNhiemChucVu.AsNoTracking()
            .Where(n => dsNhanVienId.Contains(n.NhanVienId) && (n.DenNgay == null || n.DenNgay >= homNay)), homNay)
            .ToListAsync(ct);
        return ds.GroupBy(n => n.NhanVienId)
            .ToDictionary(g => g.Key, g => g.OrderBy(n => n.LaKiemNhiem).ThenByDescending(n => n.TuNgay).First());
    }

    public IReadOnlyList<HanhDongQuyetDinh> HanhDongDuocPhep(QuyetDinhDto qd)
    {
        var quanLy = user.CoQuyen(DanhSachQuyen.QuyetDinhQuanLy);
        var ky = user.CoQuyen(DanhSachQuyen.QuyetDinhKy);
        return [.. MayTrangThaiQuyetDinh.May.HanhDongHopLe(qd.TrangThai).Where(h => h switch
        {
            HanhDongQuyetDinh.Ky => ky,
            HanhDongQuyetDinh.ApDung => quanLy && qd.NgayHieuLuc <= time.HomNay(),
            _ => quanLy,
        })];
    }

    public async Task<GiaTriCongTacDto?> GiaTriCuAsync(QuyetDinhDto qd, CancellationToken ct = default)
    {
        if (qd.Loai is not (LoaiQuyetDinh.TiepNhan or LoaiQuyetDinh.DieuChuyen or LoaiQuyetDinh.ThoiViec)) return null;
        if (qd.TrangThai == TrangThaiQuyetDinh.DaApDung)
        {
            return await db.LichSuCongTac.AsNoTracking().Where(l => l.QuyetDinhId == qd.Id)
                .Select(l => new GiaTriCongTacDto(
                    l.BoPhanCu != null ? l.BoPhanCu.Ten : null, l.ChucDanhCu != null ? l.ChucDanhCu.Ten : null,
                    l.CapBacCu != null ? l.CapBacCu.Ten : null, l.NhomLaoDongCu))
                .FirstOrDefaultAsync(ct);
        }
        return await db.NhanVien.AsNoTracking().Where(nv => nv.Id == qd.NhanVienId)
            .Select(nv => new GiaTriCongTacDto(
                nv.BoPhan.Ten, nv.ChucDanh.Ten, nv.CapBac != null ? nv.CapBac.Ten : null, nv.NhomLaoDong))
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>QĐ của NV trong phạm vi; phạm vi cá nhân chỉ thấy QĐ đã ký / đã áp dụng (không thấy nháp, đã hủy).</summary>
    private async Task<IQueryable<QuyetDinhNhanSu>> TheoPhamViAsync(CancellationToken ct)
    {
        var q = db.QuyetDinhNhanSu.AsNoTracking();
        var phamViXem = phamVi.PhamVi(Xem);
        if (phamViXem == PhamViDuLieu.ToanKhachSan) return q;
        var dsNv = (await phamVi.LocTheoPhamViAsync(db.NhanVien, Xem, ct)).Select(nv => nv.Id);
        q = q.Where(x => dsNv.Contains(x.NhanVienId));
        return phamViXem == PhamViDuLieu.CaNhan
            ? q.Where(x => x.TrangThai == TrangThaiQuyetDinh.DaKy || x.TrangThai == TrangThaiQuyetDinh.DaApDung)
            : q;
    }

    private static IQueryable<QuyetDinhNhanSu> Loc(IQueryable<QuyetDinhNhanSu> q, BoLocQuyetDinh b)
    {
        if (b.Loai is { Count: > 0 } loai) q = q.Where(x => loai.Contains(x.Loai));
        if (b.NhanVienId is int nvId) q = q.Where(x => x.NhanVienId == nvId);
        if (b.TuNgay is DateOnly tu) q = q.Where(x => x.NgayHieuLuc >= tu);
        if (b.DenNgay is DateOnly den) q = q.Where(x => x.NgayHieuLuc <= den);
        var khoa = ChuoiTiengViet.TaoKhoaTimKiem(b.TimKiem);
        if (khoa.Length > 0)
        {
            var ma = khoa.ToUpperInvariant();
            var so = b.TimKiem!.Trim();
            q = q.Where(x => (x.SoQuyetDinh != null && x.SoQuyetDinh.Contains(so))
                || x.NhanVien.TenKhongDau.Contains(khoa) || x.NhanVien.MaNhanVien.Contains(ma));
        }
        return q;
    }

    private static IQueryable<BoNhiemChucVuDto> Chieu(IQueryable<BoNhiemChucVu> q, DateOnly homNay) =>
        q.Select(n => new BoNhiemChucVuDto(
            n.Id, n.NhanVienId, n.ChucVuId, n.ChucVu.Ten, n.BoPhanId, n.BoPhan.Ten, n.TuNgay, n.DenNgay, n.LaKiemNhiem,
            n.QuyetDinhBoNhiemId, n.QuyetDinhBoNhiem.SoQuyetDinh, n.QuyetDinhMienNhiemId,
            n.QuyetDinhMienNhiem != null ? n.QuyetDinhMienNhiem.SoQuyetDinh : null,
            n.DenNgay == null || n.DenNgay >= homNay));
}
