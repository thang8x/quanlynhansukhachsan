using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>
/// Lịch hành chính cho NV nhóm BO (module-5/02 §3.3, D-M5-03): ngày làm việc theo lịch quy ước M4 ⇒ ca
/// <c>LICH_HC_MA_CA</c>; T7 / CN / lễ / nghỉ bù lễ ⇒ ca nghỉ dùng chung. Công bố luôn, không ghi đè dòng đã có.
/// </summary>
public interface ILichHanhChinhService
{
    /// <summary>Mutation <c>sinhLichHanhChinh</c> – chỉ phạm vi toàn KS của <c>LICH.QUAN_LY</c>.</summary>
    Task<int> SinhAsync(DateOnly tuNgay, DateOnly denNgay, int? boPhanId, CancellationToken ct = default);
    /// <summary>Job hằng ngày (bước 1) – không kiểm quyền; bỏ qua ngày thuộc kỳ đã chốt.</summary>
    Task<int> SinhChoJobAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
}

public sealed class LichHanhChinhService(
    IAppDbContext db, PhamViLich phamVi, LichQuyUocService quyUoc, IThamSoService thamSo, ChamCong.INgayCongService ngayCong,
    TimeProvider time) : ILichHanhChinhService
{
    public async Task<int> SinhAsync(DateOnly tuNgay, DateOnly denNgay, int? boPhanId, CancellationToken ct = default)
    {
        if (!phamVi.LaToanKs(PhamViLich.QuanLy))
            throw new LoiNghiepVuException(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        await phamVi.DamBaoKhoangAsync(tuNgay, denNgay, ct);
        await db.DamBaoKyMoAsync(tuNgay, denNgay, ct);
        var dem = await GhiAsync(tuNgay, denNgay, boPhanId, ct);
        // Sinh cho ngày đã qua ⇒ tính ngày công (TinhLai tự cắt đến hôm nay).
        if (dem > 0 && tuNgay <= time.HomNay()) await ngayCong.TinhLaiAsync(null, tuNgay, denNgay, ct);
        return dem;
    }

    public Task<int> SinhChoJobAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default) =>
        GhiAsync(tuNgay, denNgay, null, ct);

    private async Task<int> GhiAsync(DateOnly tuNgay, DateOnly denNgay, int? boPhanId, CancellationToken ct)
    {
        var maHc = await thamSo.LayGiaTriAsync(MaThamSo.LichHcMaCa, ct: ct) ?? "HC";
        var caHc = await db.Ca.AsNoTracking().Where(c => c.Ma == maHc && c.DangHoatDong && !c.LaCaNghi).Select(c => (int?)c.Id)
            .FirstOrDefaultAsync(ct);
        var caNghi = await db.Ca.AsNoTracking().Where(c => c.LaCaNghi && c.BoPhanId == null && c.DangHoatDong).OrderBy(c => c.Id)
            .Select(c => (int?)c.Id).FirstOrDefaultAsync(ct);
        if (caHc is not int hc || caNghi is not int off)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Chưa có ca hành chính hoặc ca nghỉ dùng chung đang hoạt động.");

        var qNv = db.NhanVien.AsNoTracking().Where(n => n.NhomLaoDong == NhomLaoDong.BO && n.TrangThai != TrangThaiNhanVien.DaNghiViec
            && n.NgayVaoLam <= denNgay && (n.NgayNghiViec == null || n.NgayNghiViec >= tuNgay));
        if (boPhanId is int bp) qNv = qNv.Where(n => n.BoPhanId == bp);
        var ids = await qNv.Select(n => n.Id).ToListAsync(ct);
        if (ids.Count == 0) return 0;

        var daCo = (await db.LichLamViec.AsNoTracking().Where(l => ids.Contains(l.NhanVienId) && l.Ngay >= tuNgay && l.Ngay <= denNgay)
            .Select(l => new { l.NhanVienId, l.Ngay }).ToListAsync(ct)).Select(l => (l.NhanVienId, l.Ngay)).ToHashSet();
        var kyChot = await db.KhoangDaChotAsync(tuNgay, denNgay, ct);
        var lich = await quyUoc.LayLichAsync(ids, tuNgay, denNgay, ct);
        var bayGio = time.GetUtcNow().UtcDateTime;
        var dem = 0;
        foreach (var (nv, ngays) in lich)
        {
            foreach (var n in ngays)
            {
                if (n.Loai == LoaiNgayLich.KhongThuocNhanSu || daCo.Contains((nv, n.Ngay)) || kyChot.ThuocKhoang(n.Ngay)) continue;
                db.LichLamViec.Add(new LichLamViec
                {
                    NhanVienId = nv, Ngay = n.Ngay, CaId = n.Loai == LoaiNgayLich.LamViec ? hc : off,
                    TrangThai = TrangThaiLich.DaCongBo, Nguon = NguonLich.HanhChinh, ThoiDiemCongBo = bayGio,
                });
                dem++;
            }
        }
        await db.LuuCoKiemTraAsync(ct);
        return dem;
    }
}
