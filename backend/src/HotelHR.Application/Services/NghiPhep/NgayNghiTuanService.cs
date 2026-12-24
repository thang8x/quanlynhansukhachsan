using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep;

/// <summary>
/// Lịch nghỉ tuần NV Xoay ca (FR-CH-02, BR-CH-02): xem lưới quy ước + khai báo, TBP / HR khai báo đổi ngày nghỉ.
/// Quyền <c>DON.DUYET</c> phạm vi bộ phận / toàn KS. M5 thay bằng lịch phân ca.
/// </summary>
public interface INgayNghiTuanService
{
    Task<IReadOnlyList<NgayNghiTuanNhanVienDto>> LichAsync(int? boPhanId, DateOnly tuNgay, DateOnly denNgay,
        CancellationToken ct = default);
    Task<NgayNghiTuanNhanVienDto> KhaiBaoAsync(int nhanVienId, IReadOnlyList<KhaiBaoNgayNghiTuanMuc> dsNgay,
        CancellationToken ct = default);
}

public sealed class NgayNghiTuanService(IAppDbContext db, IPhamViDuLieuService phamVi, ILichLamViecNguon lich)
    : INgayNghiTuanService
{
    public const int SoNgayToiDa = 62;
    private const string Quyen = DanhSachQuyen.DonDuyet;

    public async Task<IReadOnlyList<NgayNghiTuanNhanVienDto>> LichAsync(int? boPhanId, DateOnly tuNgay, DateOnly denNgay,
        CancellationToken ct = default)
    {
        KiemTraKhoang(tuNgay, denNgay);
        var trongPhamVi = await phamVi.LayBoPhanTrongPhamViAsync(Quyen, ct);
        if (boPhanId is int bp && trongPhamVi is not null && !trongPhamVi.Contains(bp))
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Bạn không có quyền với bộ phận này.");

        var q = db.NhanVien.AsNoTracking().Where(nv => nv.NhomLaoDong == NhomLaoDong.XoayCa
            && nv.NgayVaoLam <= denNgay && (nv.NgayNghiViec == null || nv.NgayNghiViec >= tuNgay));
        if (boPhanId is int b) q = q.Where(nv => nv.BoPhanId == b);
        else if (trongPhamVi is not null)
        {
            var ds = trongPhamVi.ToList();
            q = q.Where(nv => ds.Contains(nv.BoPhanId));
        }
        var dsNv = await q.OrderBy(nv => nv.MaNhanVien)
            .Select(nv => new { nv.Id, nv.MaNhanVien, nv.HoTen, nv.BoPhanId }).ToListAsync(ct);
        if (dsNv.Count == 0) return [];

        var ids = dsNv.Select(nv => nv.Id).ToList();
        var lichNv = await lich.LayLichAsync(ids, tuNgay, denNgay, ct);
        var daKhaiBao = (await db.NgayNghiTuanKhaiBao.AsNoTracking()
                .Where(x => ids.Contains(x.NhanVienId) && x.Ngay >= tuNgay && x.Ngay <= denNgay)
                .Select(x => new { x.NhanVienId, x.Ngay }).ToListAsync(ct))
            .Select(x => (x.NhanVienId, x.Ngay)).ToHashSet();
        var chot = await db.KhoangDaChotAsync(tuNgay, denNgay, ct);

        return [.. dsNv.Select(nv => new NgayNghiTuanNhanVienDto(nv.Id, nv.MaNhanVien, nv.HoTen, nv.BoPhanId,
            [.. lichNv[nv.Id].Select(d => new NgayNghiTuanONgay(d.Ngay, d.Loai,
                d.Loai != LoaiNgayLich.Le && daKhaiBao.Contains((nv.Id, d.Ngay)), chot.ThuocKhoang(d.Ngay)))]))];
    }

    public async Task<NgayNghiTuanNhanVienDto> KhaiBaoAsync(int nhanVienId, IReadOnlyList<KhaiBaoNgayNghiTuanMuc> dsNgay,
        CancellationToken ct = default)
    {
        if (dsNgay.Count == 0 || dsNgay.Count > SoNgayToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Khai báo từ 1 đến {SoNgayToiDa} ngày mỗi lần.");
        if (dsNgay.Select(x => x.Ngay).Distinct().Count() != dsNgay.Count)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Danh sách ngày bị trùng.");
        var tu = dsNgay.Min(x => x.Ngay);
        var den = dsNgay.Max(x => x.Ngay);
        KiemTraKhoang(tu, den);

        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, Quyen, ct);
        var nv = await db.NhanVien.AsNoTracking().Where(n => n.Id == nhanVienId)
            .Select(n => new { n.NhomLaoDong, n.BoPhanId, n.MaNhanVien, n.HoTen }).FirstAsync(ct);
        if (nv.NhomLaoDong != NhomLaoDong.XoayCa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Chỉ khai báo ngày nghỉ tuần cho nhân viên nhóm Xoay ca.");
        await db.DamBaoKyMoAsync(tu, den, ct);

        var ngay = dsNgay.Select(x => x.Ngay).ToList();
        var hienCo = await db.NgayNghiTuanKhaiBao
            .Where(x => x.NhanVienId == nhanVienId && ngay.Contains(x.Ngay)).ToDictionaryAsync(x => x.Ngay, ct);
        foreach (var muc in dsNgay)
        {
            if (hienCo.TryGetValue(muc.Ngay, out var x)) x.LaNgayNghi = muc.LaNgayNghi;
            else db.NgayNghiTuanKhaiBao.Add(new NgayNghiTuanKhaiBao
            {
                NhanVienId = nhanVienId, Ngay = muc.Ngay, LaNgayNghi = muc.LaNgayNghi,
            });
        }
        await db.LuuCoKiemTraAsync(ct);

        return (await LichAsync(nv.BoPhanId, tu, den, ct)).FirstOrDefault(r => r.NhanVienId == nhanVienId)
            ?? new NgayNghiTuanNhanVienDto(nhanVienId, nv.MaNhanVien, nv.HoTen, nv.BoPhanId, []);
    }

    private static void KiemTraKhoang(DateOnly tuNgay, DateOnly denNgay)
    {
        if (denNgay < tuNgay || denNgay.DayNumber - tuNgay.DayNumber + 1 > SoNgayToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Khoảng ngày không hợp lệ (tối đa {SoNgayToiDa} ngày).");
    }
}
