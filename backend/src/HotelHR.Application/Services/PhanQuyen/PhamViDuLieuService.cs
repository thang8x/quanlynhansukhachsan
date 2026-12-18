using HotelHR.Application.Common;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.PhanQuyen;

/// <summary>
/// Lọc dữ liệu theo phạm vi của quyền (D3, BR-12): toàn khách sạn · bộ phận của NV liên kết + mọi bộ phận con ·
/// cá nhân (chính NV liên kết). Người dùng có phạm vi hẹp nhưng chưa liên kết hồ sơ ⇒ không thấy gì (FR-PV-03).
/// Scoped: bảng cây bộ phận và bộ phận của người dùng được cache theo request.
/// </summary>
public interface IPhamViDuLieuService
{
    /// <summary>Phạm vi của quyền; null = không có quyền.</summary>
    PhamViDuLieu? PhamVi(string maQuyen);

    /// <summary>Phạm vi hẹp (bộ phận / cá nhân) nhưng tài khoản chưa liên kết hồ sơ NV (FR-PV-03).</summary>
    bool ChuaLienKetHoSo(string maQuyen);

    /// <summary>null = toàn khách sạn; rỗng = không có bộ phận nào; phạm vi cá nhân ⇒ bộ phận của chính NV.</summary>
    Task<IReadOnlySet<int>?> LayBoPhanTrongPhamViAsync(string maQuyen, CancellationToken ct = default);

    /// <summary>Áp phạm vi lên truy vấn nhân viên.</summary>
    Task<IQueryable<NhanVien>> LocTheoPhamViAsync(IQueryable<NhanVien> q, string maQuyen, CancellationToken ct = default);

    /// <summary>NV có nằm trong phạm vi quyền không (dùng cho chi tiết / ghi / tải tệp).</summary>
    Task<bool> CoTrongPhamViAsync(int nhanVienId, string maQuyen, CancellationToken ct = default);

    /// <summary>Ngoài phạm vi (hoặc không tồn tại) ⇒ <c>KHONG_DU_QUYEN</c> – không lộ sự tồn tại (FR-PV-02).</summary>
    Task DamBaoTrongPhamViAsync(int nhanVienId, string maQuyen, CancellationToken ct = default);

    /// <summary>
    /// Ghi hồ sơ (kèm NPT, chứng chỉ, tài liệu, ảnh): <c>NHAN_VIEN.SUA</c> phạm vi ≥ bộ phận và NV trong phạm vi.
    /// Phạm vi cá nhân ⇒ <c>TRUONG_KHONG_DUOC_TU_SUA</c> (chỉ tự sửa 5 trường qua hồ sơ của tôi – BR-13).
    /// </summary>
    Task DamBaoDuocSuaHoSoAsync(int nhanVienId, CancellationToken ct = default);
}

public sealed class PhamViDuLieuService(IAppDbContext db, ICurrentUser user, IBoPhanService boPhan) : IPhamViDuLieuService
{
    public const string MaLoiKhongDuQuyen = "KHONG_DU_QUYEN";

    private IReadOnlySet<int>? _boPhanCuaToiVaCon;
    private bool _daTaiBoPhan;

    public PhamViDuLieu? PhamVi(string maQuyen) => user.PhamVi(maQuyen);

    public bool ChuaLienKetHoSo(string maQuyen) =>
        PhamVi(maQuyen) is PhamViDuLieu.BoPhan or PhamViDuLieu.CaNhan && user.NhanVienId is null;

    public async Task<IReadOnlySet<int>?> LayBoPhanTrongPhamViAsync(string maQuyen, CancellationToken ct = default)
    {
        switch (PhamVi(maQuyen))
        {
            case PhamViDuLieu.ToanKhachSan:
                return null;
            case PhamViDuLieu.BoPhan:
                return await BoPhanCuaToiVaConAsync(ct);
            case PhamViDuLieu.CaNhan when user.NhanVienId is int id:
                var bp = await db.NhanVien.Where(nv => nv.Id == id).Select(nv => (int?)nv.BoPhanId).FirstOrDefaultAsync(ct);
                return bp is int b ? new HashSet<int> { b } : new HashSet<int>();
            default:
                return new HashSet<int>();
        }
    }

    public async Task<IQueryable<NhanVien>> LocTheoPhamViAsync(
        IQueryable<NhanVien> q, string maQuyen, CancellationToken ct = default)
    {
        switch (PhamVi(maQuyen))
        {
            case PhamViDuLieu.ToanKhachSan:
                return q;
            case PhamViDuLieu.BoPhan when user.NhanVienId is not null:
                var dsBoPhan = (await BoPhanCuaToiVaConAsync(ct)).ToList();
                return q.Where(nv => dsBoPhan.Contains(nv.BoPhanId));
            case PhamViDuLieu.CaNhan when user.NhanVienId is int id:
                return q.Where(nv => nv.Id == id);
            default:
                return q.Where(_ => false);
        }
    }

    public async Task<bool> CoTrongPhamViAsync(int nhanVienId, string maQuyen, CancellationToken ct = default) =>
        await (await LocTheoPhamViAsync(db.NhanVien, maQuyen, ct)).AnyAsync(nv => nv.Id == nhanVienId, ct);

    public async Task DamBaoTrongPhamViAsync(int nhanVienId, string maQuyen, CancellationToken ct = default)
    {
        if (!await CoTrongPhamViAsync(nhanVienId, maQuyen, ct))
            throw new LoiNghiepVuException(MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    public async Task DamBaoDuocSuaHoSoAsync(int nhanVienId, CancellationToken ct = default)
    {
        if (PhamVi(DanhSachQuyen.NhanVienSua) == PhamViDuLieu.CaNhan)
            throw new LoiNghiepVuException("TRUONG_KHONG_DUOC_TU_SUA",
                "Bạn không thể tự sửa thông tin này – liên hệ phòng Nhân sự.");
        await DamBaoTrongPhamViAsync(nhanVienId, DanhSachQuyen.NhanVienSua, ct);
    }

    /// <summary>Bộ phận của NV liên kết + mọi hậu duệ (BR-12); chưa liên kết ⇒ rỗng.</summary>
    private async Task<IReadOnlySet<int>> BoPhanCuaToiVaConAsync(CancellationToken ct)
    {
        if (_daTaiBoPhan) return _boPhanCuaToiVaCon ?? new HashSet<int>();
        _daTaiBoPhan = true;

        if (user.NhanVienId is not int id) return new HashSet<int>();
        var boPhanId = await db.NhanVien.Where(nv => nv.Id == id).Select(nv => (int?)nv.BoPhanId).FirstOrDefaultAsync(ct);
        _boPhanCuaToiVaCon = boPhanId is int bp
            ? CayBoPhan.HauDueVaChinhNo(bp, await boPhan.BangChaAsync(ct))
            : new HashSet<int>();
        return _boPhanCuaToiVaCon;
    }
}
