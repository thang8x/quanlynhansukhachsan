using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Đọc hồ sơ nhân viên theo phạm vi (FR-NV-01, 03, 08; FR-PV-01/02; FR-CN-01).</summary>
public interface INhanVienTruyVanService
{
    /// <summary>
    /// Truy vấn đã lọc phạm vi <c>NHAN_VIEN.XEM</c>, bộ phận và từ khóa – GraphQL áp tiếp where/order/phân trang.
    /// Chưa sắp xếp: mặc định theo mã NV do tầng GraphQL thêm khi client không truyền <c>order</c>.
    /// </summary>
    Task<IQueryable<NhanVien>> DanhSachAsync(TieuChiNhanVien tieuChi, CancellationToken ct = default);

    /// <summary>Ngoài phạm vi hoặc không tồn tại ⇒ <c>KHONG_DU_QUYEN</c> (FR-PV-02).</summary>
    Task<NhanVien> ChiTietAsync(int id, CancellationToken ct = default);

    /// <summary>Hồ sơ liên kết với tài khoản; null khi chưa liên kết (FR-CN-01).</summary>
    Task<NhanVien?> HoSoCuaToiAsync(CancellationToken ct = default);

    Task<IReadOnlyList<LichSuCongTacDto>> LichSuCongTacAsync(int nhanVienId, CancellationToken ct = default);

    /// <summary>Xem nguyên CCCD/MST/BHXH/STK: phạm vi toàn KS hoặc hồ sơ của chính mình (D4).</summary>
    bool DuocXemNhayCam(int nhanVienId);

    /// <summary>BR-09: NV tạo trực tiếp và chưa có lịch sử công tác ⇒ được sửa trường công việc.</summary>
    Task<IReadOnlyDictionary<int, bool>> DuocSuaTruongCongViecAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);
}

public sealed class NhanVienTruyVanService(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, IBoPhanService boPhan)
    : INhanVienTruyVanService
{
    private const string Xem = DanhSachQuyen.NhanVienXem;

    public async Task<IQueryable<NhanVien>> DanhSachAsync(TieuChiNhanVien tieuChi, CancellationToken ct = default)
    {
        var q = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), Xem, ct);

        if (tieuChi.BoPhanId is int boPhanId)
        {
            var dsBoPhan = tieuChi.GomBoPhanCon
                ? CayBoPhan.HauDueVaChinhNo(boPhanId, await boPhan.BangChaAsync(ct)).ToList()
                : [boPhanId];
            q = q.Where(nv => dsBoPhan.Contains(nv.BoPhanId));
        }

        var khoa = ChuoiTiengViet.TaoKhoaTimKiem(tieuChi.TimKiem);
        if (khoa.Length > 0)
        {
            var ma = khoa.ToUpperInvariant();
            var so = new string([.. khoa.Where(char.IsDigit)]);
            // CCCD chỉ dùng để tìm khi người xem không bị che (04 §5) – tránh dò số qua kết quả tìm kiếm.
            var timCccd = so.Length >= 4 && user.CoQuyen(Xem, PhamViDuLieu.ToanKhachSan);
            var timSdt = so.Length >= 3;
            q = q.Where(nv => nv.TenKhongDau.Contains(khoa)
                || nv.MaNhanVien.Contains(ma)
                || (timSdt && nv.SoDienThoai != null && nv.SoDienThoai.Contains(so))
                || (timCccd && nv.SoCCCD != null && nv.SoCCCD.Contains(so)));
        }
        return q;
    }

    public async Task<NhanVien> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var q = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), Xem, ct);
        return await q.FirstOrDefaultAsync(nv => nv.Id == id, ct)
            ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    public async Task<NhanVien?> HoSoCuaToiAsync(CancellationToken ct = default) =>
        user.NhanVienId is int id
            ? await db.NhanVien.AsNoTracking().FirstOrDefaultAsync(nv => nv.Id == id, ct)
            : null;

    public async Task<IReadOnlyList<LichSuCongTacDto>> LichSuCongTacAsync(int nhanVienId, CancellationToken ct = default)
    {
        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, Xem, ct);
        return await db.LichSuCongTac.AsNoTracking()
            .Where(l => l.NhanVienId == nhanVienId)
            .OrderByDescending(l => l.NgayHieuLuc).ThenByDescending(l => l.Id)
            .Select(l => new LichSuCongTacDto(
                l.Id, l.LoaiThayDoi, l.NgayHieuLuc, l.QuyetDinhId, l.QuyetDinh != null ? l.QuyetDinh.SoQuyetDinh : null,
                l.BoPhanCu != null ? l.BoPhanCu.Ten : null, l.BoPhanMoi != null ? l.BoPhanMoi.Ten : null,
                l.ChucDanhCu != null ? l.ChucDanhCu.Ten : null, l.ChucDanhMoi != null ? l.ChucDanhMoi.Ten : null,
                l.CapBacCu != null ? l.CapBacCu.Ten : null, l.CapBacMoi != null ? l.CapBacMoi.Ten : null,
                l.NhomLaoDongCu, l.NhomLaoDongMoi, l.GhiChu))
            .ToListAsync(ct);
    }

    public bool DuocXemNhayCam(int nhanVienId) =>
        user.CoQuyen(Xem, PhamViDuLieu.ToanKhachSan) || user.NhanVienId == nhanVienId;

    public async Task<IReadOnlyDictionary<int, bool>> DuocSuaTruongCongViecAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default)
    {
        // BR-09: khóa khi đã có lịch sử công tác hoặc NV đến từ tuyển dụng (không phải tạo trực tiếp).
        var coLichSu = await db.LichSuCongTac.AsNoTracking()
            .Where(l => dsId.Contains(l.NhanVienId))
            .Select(l => l.NhanVienId)
            .Union(db.NhanVien.Where(n => dsId.Contains(n.Id) && n.HoSoTuyenDungId != null).Select(n => n.Id))
            .Distinct().ToListAsync(ct);
        return dsId.Distinct().ToDictionary(id => id, id => !coLichSu.Contains(id));
    }
}
