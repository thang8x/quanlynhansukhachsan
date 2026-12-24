using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HotelHR.Application.Services.Dashboard;

/// <summary>
/// Khối "Cảnh báo hết hạn" (FR-CB-02, 03, PRD §4.4 v0.11, analyze/canh-bao-hop-dong API-CB-01): HĐ sắp hết hạn /
/// thử việc sắp kết thúc (chưa có HĐ kế tiếp đang xử lý), HĐ quá hạn, chứng chỉ sắp hết hạn – trong phạm vi
/// <c>DASHBOARD.XEM</c>. Tính trực tiếp bằng LINQ (không view – Q-3E-09).
/// </summary>
public sealed class CanhBaoHetHan(
    IOptions<DashboardOptions> options, IAppDbContext db, IPhamViDuLieuService phamVi, ICurrentUser user,
    IThamSoService thamSo, TimeProvider time)
{
    private static readonly TrangThaiHopDong[] KeTiepDangXuLy =
        [TrangThaiHopDong.Nhap, TrangThaiHopDong.ChoDuyet, TrangThaiHopDong.ChoKy, TrangThaiHopDong.DaKy];

    private readonly DashboardOptions _options = options.Value;

    public async Task<CanhBaoHopDong> LayAsync(TongQuanDashboard tongQuan, CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        var soNgayHd = await SoNgayAsync(MaThamSo.HdCanhBaoHetHanNgay, ct);
        var soNgayCc = await SoNgayAsync(MaThamSo.ChungChiCanhBaoNgay, ct);
        var nv = await LocPhamViAsync(tongQuan, ct);
        var toiDa = Math.Max(0, _options.SoMucToiDa);

        var ds = new List<MucCanhBao>();
        ds.AddRange(await HopDongAsync(nv, homNay, homNay.AddDays(soNgayHd), toiDa, ct));
        ds.AddRange(await ChungChiAsync(nv, homNay, homNay.AddDays(soNgayCc), toiDa, ct));
        return new CanhBaoHopDong(true, soNgayHd,
        [
            .. ds.OrderBy(x => x.MucDo == MucDoCanhBao.DaHetHan ? 0 : 1).ThenBy(x => x.NgayHetHan)
                .ThenBy(x => x.NhanVienId).Take(toiDa)
        ]);
    }

    private async Task<List<MucCanhBao>> HopDongAsync(
        IQueryable<NhanVien> nv, DateOnly homNay, DateOnly denNgay, int toiDa, CancellationToken ct)
    {
        var hd = db.HopDong.AsNoTracking()
            .Where(h => h.NgayHetHan != null && nv.Any(n => n.Id == h.NhanVienId));
        // Sắp hết hạn / thử việc + quá hạn khi job chưa chạy: HĐ hiệu lực có ngày hết hạn ≤ ngưỡng.
        var hieuLuc = hd.Where(h => h.TrangThai == TrangThaiHopDong.HieuLuc && h.NgayHetHan <= denNgay
            && (h.NgayHetHan < homNay
                || !db.HopDong.Any(k => k.HopDongTruocId == h.Id && KeTiepDangXuLy.Contains(k.TrangThai))));
        // Quá hạn: HĐ hết hạn là HĐ mới nhất của NV, NV không còn HĐ hiệu lực (Q-3E-08).
        var hetHan = hd.Where(h => h.TrangThai == TrangThaiHopDong.HetHan
            && !db.HopDong.Any(k => k.NhanVienId == h.NhanVienId && k.Id != h.Id
                && (k.TrangThai == TrangThaiHopDong.HieuLuc
                    || ((k.TrangThai == TrangThaiHopDong.HetHan || k.TrangThai == TrangThaiHopDong.ChamDut)
                        && k.NgayHieuLuc > h.NgayHieuLuc))));

        var dong = (await ChieuAsync(hieuLuc, toiDa, ct)).Concat(await ChieuAsync(hetHan, toiDa, ct));
        return [.. dong.Select(x =>
        {
            var quaHan = x.NgayHetHan < homNay;
            var loai = quaHan ? LoaiCanhBao.HopDongQuaHan
                : x.Loai == LoaiHopDong.ThuViec ? LoaiCanhBao.ThuViecSapKetThuc : LoaiCanhBao.HopDongSapHetHan;
            return new MucCanhBao(loai, quaHan ? MucDoCanhBao.DaHetHan : MucDoCanhBao.SapHetHan,
                x.NhanVienId, x.HoTen, x.TenBoPhan, x.SoHopDong, x.NgayHetHan, x.Id);
        })];
    }

    private static Task<List<DongHopDong>> ChieuAsync(IQueryable<HopDong> q, int toiDa, CancellationToken ct) =>
        q.OrderBy(h => h.NgayHetHan).ThenBy(h => h.Id).Take(toiDa)
            .Select(h => new DongHopDong(h.Id, h.SoHopDong, h.Loai, h.NhanVienId, h.NhanVien.HoTen,
                h.NhanVien.BoPhan.Ten, h.NgayHetHan!.Value))
            .ToListAsync(ct);

    private sealed record DongHopDong(
        int Id, string SoHopDong, LoaiHopDong Loai, int NhanVienId, string HoTen, string? TenBoPhan, DateOnly NgayHetHan);

    private async Task<List<MucCanhBao>> ChungChiAsync(
        IQueryable<NhanVien> nv, DateOnly homNay, DateOnly denNgay, int toiDa, CancellationToken ct)
    {
        var ds = await db.ChungChi.AsNoTracking()
            .Where(x => x.NgayHetHan != null && x.NgayHetHan <= denNgay && nv.Any(n => n.Id == x.NhanVienId))
            .OrderBy(x => x.NgayHetHan).ThenBy(x => x.Id).Take(toiDa)
            .Select(x => new
            {
                x.NhanVienId, x.NhanVien.HoTen, TenBoPhan = x.NhanVien.BoPhan.Ten, x.Ten,
                NgayHetHan = x.NgayHetHan!.Value,
            })
            .ToListAsync(ct);
        return [.. ds.Select(x => new MucCanhBao(LoaiCanhBao.ChungChiSapHetHan,
            x.NgayHetHan < homNay ? MucDoCanhBao.DaHetHan : MucDoCanhBao.SapHetHan,
            x.NhanVienId, x.HoTen, x.TenBoPhan, x.Ten, x.NgayHetHan))];
    }

    /// <summary>NV chưa nghỉ việc trong phạm vi <c>DASHBOARD.XEM</c> (cá nhân ⇒ chính NV của người dùng).</summary>
    private async Task<IQueryable<NhanVien>> LocPhamViAsync(TongQuanDashboard tongQuan, CancellationToken ct)
    {
        var q = db.NhanVien.AsNoTracking().Where(n => n.TrangThai != TrangThaiNhanVien.DaNghiViec);
        if (tongQuan.PhamVi == PhamViDuLieu.CaNhan)
            return user.NhanVienId is int id ? q.Where(n => n.Id == id) : q.Where(_ => false);
        var dsBoPhan = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.DashboardXem, ct);
        return dsBoPhan is null ? q : q.Where(n => dsBoPhan.Contains(n.BoPhanId));
    }

    /// <summary>Ngưỡng theo tham số; thiếu / sai tham số ⇒ <c>Dashboard:SoNgayCanhBaoHetHan</c> (NK-M3-02).</summary>
    private async Task<int> SoNgayAsync(string ma, CancellationToken ct) =>
        int.TryParse(await thamSo.LayGiaTriAsync(ma, ct: ct), out var n) && n >= 0 ? n : _options.SoNgayCanhBaoHetHan;
}
