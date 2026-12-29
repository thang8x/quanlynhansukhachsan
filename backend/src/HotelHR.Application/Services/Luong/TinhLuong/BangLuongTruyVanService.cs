using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Đọc bảng lương (TL-02, TL-03 – module-6/04 §2). Quyền <c>BANG_LUONG.XEM</c>; lọc theo bộ phận snapshot của dòng.</summary>
public interface IBangLuongTruyVanService
{
    /// <summary>null = kỳ chưa tính (chưa có bảng).</summary>
    Task<BangLuongDto?> BangLuongAsync(int kyLuongId, CancellationToken ct = default);
    /// <summary>Dòng của bảng theo bộ lọc, thứ tự bộ phận → mã NV (ổn định cho phân trang).</summary>
    Task<IReadOnlyList<DongBangLuongDto>> DongAsync(int bangLuongId, LocBangLuong loc, CancellationToken ct = default);
    /// <summary>null = không tồn tại hoặc ngoài phạm vi.</summary>
    Task<ChiTietBangLuongDto?> ChiTietAsync(int id, CancellationToken ct = default);
}

public sealed class BangLuongTruyVanService(
    IAppDbContext db, IPhamViDuLieuService phamVi, ICurrentUser user, ITenNguoiDungService tenNguoiDung)
    : IBangLuongTruyVanService
{
    public async Task<BangLuongDto?> BangLuongAsync(int kyLuongId, CancellationToken ct = default)
    {
        var b = await db.BangLuong.AsNoTracking().FirstOrDefaultAsync(x => x.KyLuongId == kyLuongId, ct);
        if (b is null) return null;
        var dsBp = await BoPhanDuocXemAsync(ct);

        var q = db.BangLuongChiTiet.AsNoTracking().Where(x => x.BangLuongId == b.Id);
        if (dsBp is not null) q = q.Where(x => dsBp.Contains(x.BoPhanId));
        // ≤ vài trăm dòng – cộng trong bộ nhớ (SQLite test không SUM được decimal; cùng cách 6A).
        var dong = await q.Select(x => new
        {
            x.BoPhanId, x.BoPhan.Ten, x.TongThuNhap, x.ThucLinh, x.KhauTruBaoHiem, x.ThueTNCN, x.TienSVCChiRieng,
        }).ToListAsync(ct);
        var tong = dong.GroupBy(x => (x.BoPhanId, x.Ten)).Select(g => new
        {
            g.Key.BoPhanId, g.Key.Ten, So = g.Count(), ThuNhap = g.Sum(x => x.TongThuNhap), ThucLinh = g.Sum(x => x.ThucLinh),
            BH = g.Sum(x => x.KhauTruBaoHiem), Thue = g.Sum(x => x.ThueTNCN), SVC = g.Sum(x => x.TienSVCChiRieng),
        }).ToList();

        var ten = await tenNguoiDung.TheoIdAsync(
            [.. new[] { b.NguoiTrinhId, b.NguoiDuyetId, b.NguoiKhoaId }.OfType<int>().Distinct()], ct);
        string? Ten(int? id) => id is int i ? ten.GetValueOrDefault(i) : null;

        // Toàn KS ⇒ số tổng lưu ở bảng; phạm vi hẹp ⇒ cộng lại trên các dòng được xem.
        var toanBo = dsBp is null;
        return new BangLuongDto(
            b.Id, b.KyLuongId, b.TrangThai, b.CanTinhLai, b.LyDoTraLai,
            Utc(b.ThoiDiemTinh), Ten(b.NguoiTrinhId), Utc(b.ThoiDiemTrinh), Ten(b.NguoiDuyetId), Utc(b.ThoiDiemDuyet),
            Ten(b.NguoiKhoaId), Utc(b.ThoiDiemKhoa),
            toanBo ? b.SoNhanVien : tong.Sum(x => x.So),
            toanBo ? b.TongThuNhap : tong.Sum(x => x.ThuNhap),
            toanBo ? b.TongBaoHiemNLD : tong.Sum(x => x.BH),
            toanBo ? b.TongThueTNCN : tong.Sum(x => x.Thue),
            toanBo ? b.TongThucLinh : tong.Sum(x => x.ThucLinh),
            b.HinhThucChiSVC,
            toanBo ? b.TongSVCChiRieng : tong.Sum(x => x.SVC),
            [.. tong.OrderBy(x => x.Ten, StringComparer.CurrentCulture)
                .Select(x => new TongBoPhanDto(x.BoPhanId, x.Ten, x.So, x.ThuNhap, x.ThucLinh))],
            DocSnapshotBangLuong.CanhBaoCapBang(b.ThamSoSnapshot),
            HanhDong(b.TrangThai, b.CanTinhLai),
            DongThoi.MaHoa(b.RowVersion ?? []));
    }

    public async Task<IReadOnlyList<DongBangLuongDto>> DongAsync(int bangLuongId, LocBangLuong loc, CancellationToken ct = default)
    {
        var dsBp = await BoPhanDuocXemAsync(ct);
        if (loc.BoPhanId is int bp)
        {
            if (dsBp is not null && !dsBp.Contains(bp))
                throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
            dsBp = new HashSet<int> { bp };
        }
        var q = db.BangLuongChiTiet.AsNoTracking().Where(x => x.BangLuongId == bangLuongId);
        if (dsBp is not null) q = q.Where(x => dsBp.Contains(x.BoPhanId));
        if (loc.ChiCoCanhBao) q = q.Where(x => x.CanhBao != null);
        var ds = await q.Select(x => new
        {
            x.Id, x.NhanVienId, x.NhanVien.MaNhanVien, x.NhanVien.HoTen, x.BoPhanId, TenBoPhan = x.BoPhan.Ten, x.NhomLaoDong,
            x.CongChuan, x.CongHuongLuong, x.TongLuongThoiGian, x.TongOT, x.TongPhuCap, x.TongSVC, x.TongThuongKhac,
            x.TongThuNhap, x.KhauTruBaoHiem, x.ThueTNCN, x.DoanPhi, x.TongKhauTruKhac, x.ThucLinh, x.TienSVCChiRieng,
            x.ThucLinhLuong, x.CoCanhBaoChan, x.CanhBao,
        }).ToListAsync(ct);

        var tk = loc.TimKiem?.Trim();
        return [.. ds
            .Where(x => string.IsNullOrEmpty(tk) || x.MaNhanVien.Contains(tk, StringComparison.OrdinalIgnoreCase)
                || x.HoTen.Contains(tk, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.TenBoPhan, StringComparer.CurrentCulture).ThenBy(x => x.MaNhanVien, StringComparer.Ordinal)
            .Select(x => new DongBangLuongDto(x.Id, x.NhanVienId, x.MaNhanVien, x.HoTen, x.BoPhanId, x.TenBoPhan, x.NhomLaoDong,
                x.CongChuan, x.CongHuongLuong, x.TongLuongThoiGian, x.TongOT, x.TongPhuCap, x.TongSVC, x.TongThuongKhac,
                x.TongThuNhap, x.KhauTruBaoHiem, x.ThueTNCN, x.DoanPhi, x.TongKhauTruKhac, x.ThucLinh, x.TienSVCChiRieng,
                x.ThucLinhLuong, x.CoCanhBaoChan, DocSnapshotBangLuong.DemCanhBao(x.CanhBao)))];
    }

    public Task<ChiTietBangLuongDto?> ChiTietAsync(int id, CancellationToken ct = default) =>
        new DocChiTietBangLuong(db).DocAsync(id, BoPhanDuocXemAsync, ct);

    /// <summary>null = toàn KS. Phạm vi cá nhân không xem được bảng lương người khác ⇒ rỗng.</summary>
    internal async Task<IReadOnlySet<int>?> BoPhanDuocXemAsync(CancellationToken ct) =>
        phamVi.PhamVi(DanhSachQuyen.BangLuongXem) == PhamViDuLieu.CaNhan
            ? new HashSet<int>()
            : await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.BangLuongXem, ct);

    /// <summary>Hành động FE được bật: theo trạng thái bảng + quyền người gọi (DANH_DAU_TINH_LAI là thao tác hệ thống).</summary>
    private IReadOnlyList<HanhDongBangLuong> HanhDong(TrangThaiBangLuong tt, bool canTinhLai)
    {
        var ds = new List<HanhDongBangLuong>();
        switch (tt)
        {
            case TrangThaiBangLuong.Nhap when user.CoQuyen(DanhSachQuyen.BangLuongTinh):
                ds.Add(HanhDongBangLuong.Tinh);
                if (!canTinhLai) ds.Add(HanhDongBangLuong.Trinh);
                break;
            case TrangThaiBangLuong.ChoGMDuyet when user.CoQuyen(DanhSachQuyen.BangLuongDuyet):
                ds.Add(HanhDongBangLuong.Duyet);
                ds.Add(HanhDongBangLuong.TraLai);
                break;
            case TrangThaiBangLuong.DaDuyet when user.CoQuyen(DanhSachQuyen.BangLuongKhoa):
                ds.Add(HanhDongBangLuong.Khoa);
                break;
        }
        return ds;
    }

    private static DateTime? Utc(DateTime? t) => t is DateTime v ? DateTime.SpecifyKind(v, DateTimeKind.Utc) : null;
}
