using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.DinhBienMua;

/// <summary>
/// Báo cáo hiệu chỉnh định mức (BR-DM-01..03, API-DB-08): năng suất thực = chỉ số thực tế × tỉ lệ ca ÷ người-ca có công;
/// mặc định N tuần gần nhất (tham số), trung vị; hồi quy khi ≥ 60 ngày dữ liệu. Chỉ gợi ý – không tự áp.
/// </summary>
public interface IHieuChinhDinhMucService
{
    Task<BaoCaoHieuChinhDto> BaoCaoAsync(int boPhanId, DateOnly? tuNgay, DateOnly? denNgay, CancellationToken ct = default);
}

public sealed class HieuChinhDinhMucService(IAppDbContext db, PhamViCaLich phamVi, IThamSoService thamSo, TimeProvider time)
    : IHieuChinhDinhMucService
{
    public const int SoNgayToiThieuHoiQuy = 60;

    public async Task<BaoCaoHieuChinhDto> BaoCaoAsync(int boPhanId, DateOnly? tuNgay, DateOnly? denNgay, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(boPhanId, ct);
        var den = denNgay ?? time.HomNay().AddDays(-1);
        var tuan = await thamSo.LaySoNguyenAsync(MaThamSo.HieuChinhSoTuan, ct: ct);
        var tu = tuNgay ?? den.AddDays(-7 * Math.Clamp(tuan, 1, 52) + 1);
        if (den < tu || den.DayNumber - tu.DayNumber >= KeHoachCongSuatService.SoNgayToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Khoảng ngày tối đa 366 ngày.");
        var dinhMuc = await DinhMucNangSuatService.TaiAsync(db, boPhanId, den, ct);
        if (dinhMuc is null) return new BaoCaoHieuChinhDto(boPhanId, tu, den, null, null, 0, null, null, null, []);

        var thucTe = await db.KeHoachCongSuat.AsNoTracking().Where(k => k.LaThucTe && k.Ngay >= tu && k.Ngay <= den).ToListAsync(ct);
        var caIds = dinhMuc.Ca.Select(c => c.Ca.Id).ToList();
        var nguoiCa = await db.NgayCong.AsNoTracking()
            .Where(n => n.Ngay >= tu && n.Ngay <= den && n.SoCong > 0 && n.NhanVien.BoPhanId == boPhanId && caIds.Contains(n.LichLamViec.CaId))
            .GroupBy(n => new { n.Ngay, n.LichLamViec.CaId }).Select(g => new { g.Key.Ngay, g.Key.CaId, So = g.Count() })
            .ToListAsync(ct);
        var dem = nguoiCa.ToDictionary(x => (x.Ngay, x.CaId), x => x.So);

        var diem = new List<DiemNangSuatDto>();
        foreach (var k in thucTe.OrderBy(k => k.Ngay))
        {
            if (DeXuatDinhBienService.ChiSo(k, dinhMuc.ChiSoDan) is not int chiSo) continue;
            foreach (var c in dinhMuc.Ca.Where(c => c.TyLePhanBo > 0))
                if (dem.TryGetValue((k.Ngay, c.Ca.Id), out var so) && so > 0)
                    diem.Add(new DiemNangSuatDto(k.Ngay, c.Ca.Id, chiSo, so, Math.Round(chiSo * c.TyLePhanBo / 100m / so, 2)));
        }
        var soNgay = diem.Select(d => d.Ngay).Distinct().Count();
        var trungVi = TinhDinhBienMua.TrungVi([.. diem.Select(d => d.NangSuat)]);
        // Hồi quy trên tổng ngày: x = chỉ số, y = tổng người-ca các ca trong định mức.
        var hq = soNgay >= SoNgayToiThieuHoiQuy
            ? TinhDinhBienMua.HoiQuy([.. diem.GroupBy(d => d.Ngay).Select(g => ((decimal)g.First().ChiSo, (decimal)g.Sum(x => x.SoNguoi)))])
            : null;
        return new BaoCaoHieuChinhDto(boPhanId, tu, den, dinhMuc.NangSuatMoiNguoiCa, trungVi is decimal t ? Math.Round(t, 2) : null,
            soNgay, hq?.A, hq?.B, hq?.R2, diem);
    }
}
