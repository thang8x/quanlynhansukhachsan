using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep;

/// <summary>
/// Lịch quy ước khi chưa có module Ca &amp; Chấm công (module-4/02 §2): ngày lễ + quy ước nghỉ tuần theo nhóm lao động
/// + khai báo ngày nghỉ tuần của NV Xoay ca. Một lượt truy vấn cho cả khoảng ngày.
/// </summary>
public sealed class LichQuyUocService(IAppDbContext db, IThamSoService thamSo) : ILichLamViecNguon
{
    public async Task<IReadOnlyDictionary<int, IReadOnlyList<NgayLich>>> LayLichAsync(
        IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        if (nhanVienIds.Count == 0 || denNgay < tuNgay) return new Dictionary<int, IReadOnlyList<NgayLich>>();

        var ids = nhanVienIds.Distinct().ToList();
        var dsNv = await db.NhanVien.AsNoTracking().Where(nv => ids.Contains(nv.Id))
            .Select(nv => new { nv.Id, nv.NhomLaoDong, nv.NgayVaoLam, nv.NgayNghiViec })
            .ToListAsync(ct);

        var ngayLe = await db.NgayLe.AsNoTracking().Where(x => x.Ngay >= tuNgay && x.Ngay <= denNgay)
            .Select(x => new { x.Ngay, x.Loai }).ToDictionaryAsync(x => x.Ngay, x => x.Loai, ct);

        var idsXoayCa = dsNv.Where(nv => nv.NhomLaoDong == NhomLaoDong.XoayCa).Select(nv => nv.Id).ToList();
        var khaiBao = idsXoayCa.Count == 0
            ? []
            : await db.NgayNghiTuanKhaiBao.AsNoTracking()
                .Where(x => idsXoayCa.Contains(x.NhanVienId) && x.Ngay >= tuNgay && x.Ngay <= denNgay)
                .Select(x => new { x.NhanVienId, x.Ngay, x.LaNgayNghi })
                .ToListAsync(ct);
        var khaiBaoTheoKhoa = khaiBao.ToDictionary(x => (x.NhanVienId, x.Ngay), x => x.LaNgayNghi);

        var gioChuan = await thamSo.LaySoThapPhanAsync(MaThamSo.OtGioChuanNgay, tuNgay, ct);

        var ketQua = new Dictionary<int, IReadOnlyList<NgayLich>>(dsNv.Count);
        foreach (var nv in dsNv)
        {
            var lich = new List<NgayLich>(denNgay.DayNumber - tuNgay.DayNumber + 1);
            for (var d = tuNgay; d <= denNgay; d = d.AddDays(1))
            {
                LoaiNgayLe? le = ngayLe.TryGetValue(d, out var l) ? l : null;
                bool? kb = khaiBaoTheoKhoa.TryGetValue((nv.Id, d), out var k) ? k : null;
                var loai = LichQuyUoc.PhanLoai(nv.NhomLaoDong, nv.NgayVaoLam, nv.NgayNghiViec, d, le, kb);
                lich.Add(new NgayLich(d, loai, loai == LoaiNgayLich.LamViec ? gioChuan : 0m));
            }
            ketQua[nv.Id] = lich;
        }
        return ketQua;
    }
}
