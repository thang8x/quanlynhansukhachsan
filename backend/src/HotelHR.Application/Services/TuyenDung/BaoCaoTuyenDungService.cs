using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.TuyenDung;

public sealed record PheuTuyenDungDto(int SoMoi, int SoSangLoc, int SoPhongVan, int SoDeNghi, int SoNhanViec, int SoKhongTuyen);

public sealed record TienDoPhieuDto(
    int PhieuNhuCauTuyenDungId, string SoPhieu, string TenBoPhan, string TenChucDanh, TrangThaiPhieuNhuCau TrangThai,
    int SoLuong, int SoDaTiepNhan, DateOnly NgayCanCo)
{
    public int SoConThieu => SoLuong - SoDaTiepNhan;
}

public sealed record NguonTuyenDungThongKeDto(int NguonUngTuyenId, int SoHoSo, int SoTiepNhan);

/// <param name="ThoiGianTuyenTrungBinhNgay">Từ ngày duyệt phiếu (hoặc ngày lập) tới ngày tiếp nhận; null khi chưa có ai được tiếp nhận.</param>
public sealed record BaoCaoTuyenDungDto(
    IReadOnlyList<TienDoPhieuDto> PhieuDangTuyen, PheuTuyenDungDto Pheu, double? ThoiGianTuyenTrungBinhNgay,
    IReadOnlyList<NguonTuyenDungThongKeDto> TheoNguon);

/// <summary>Báo cáo tuyển dụng (FR-TD-16) – đọc <c>vw_TienDoTuyenDung</c> + hồ sơ, lọc phạm vi <c>TUYEN_DUNG.XEM</c>.</summary>
public interface IBaoCaoTuyenDungService
{
    /// <summary>Phễu & theo nguồn: hồ sơ nộp trong khoảng; thời gian tuyển: tiếp nhận trong khoảng; phiếu đang tuyển: hiện tại.</summary>
    Task<BaoCaoTuyenDungDto> BaoCaoAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
}

public sealed class BaoCaoTuyenDungService(IAppDbContext db, IPhamViDuLieuService phamVi) : IBaoCaoTuyenDungService
{
    public async Task<BaoCaoTuyenDungDto> BaoCaoAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        if (denNgay < tuNgay)
            throw new LoiNghiepVuException(MaLoiTuyenDung.KhoangNgay, "Ngày kết thúc phải sau ngày bắt đầu.");
        var dsBoPhan = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.TuyenDungXem, ct);

        var view = db.TienDoTuyenDung.AsNoTracking();
        if (dsBoPhan is not null) view = view.Where(v => dsBoPhan.Contains(v.BoPhanId));
        var dangTuyen = await view
            .Where(v => v.TrangThai == TrangThaiPhieuNhuCau.DangTuyen || v.TrangThai == TrangThaiPhieuNhuCau.TamDung)
            .OrderBy(v => v.NgayCanCo)
            .Select(v => new TienDoPhieuDto(v.PhieuNhuCauTuyenDungId, v.SoPhieu, v.TenBoPhan, v.TenChucDanh, v.TrangThai,
                v.SoLuong, v.SoDaTiepNhan, v.NgayCanCo))
            .ToListAsync(ct);

        var hoSo = db.HoSoTuyenDung.AsNoTracking();
        if (dsBoPhan is not null) hoSo = hoSo.Where(h => dsBoPhan.Contains(h.PhieuNhuCauTuyenDung.BoPhanId));
        var trongKy = hoSo.Where(h => h.NgayNop >= tuNgay && h.NgayNop <= denNgay);

        var demTrangThai = await trongKy.GroupBy(h => h.TrangThai).Select(g => new { g.Key, So = g.Count() }).ToListAsync(ct);
        int Dem(params TrangThaiHoSoTuyenDung[] tt) => demTrangThai.Where(d => tt.Contains(d.Key)).Sum(d => d.So);
        var pheu = new PheuTuyenDungDto(Dem(TrangThaiHoSoTuyenDung.Moi), Dem(TrangThaiHoSoTuyenDung.SangLoc),
            Dem(TrangThaiHoSoTuyenDung.PhongVan), Dem(TrangThaiHoSoTuyenDung.DeNghi),
            Dem(TrangThaiHoSoTuyenDung.NhanViec, TrangThaiHoSoTuyenDung.DaTiepNhan), Dem(TrangThaiHoSoTuyenDung.KhongTuyen));

        var theoNguon = await trongKy.GroupBy(h => h.NguonUngTuyenId)
            .Select(g => new NguonTuyenDungThongKeDto(g.Key, g.Count(), g.Count(h => h.TrangThai == TrangThaiHoSoTuyenDung.DaTiepNhan)))
            .ToListAsync(ct);

        var tiepNhan = await hoSo
            .Where(h => h.TrangThai == TrangThaiHoSoTuyenDung.DaTiepNhan && h.NgayKetThuc >= tuNgay && h.NgayKetThuc <= denNgay)
            .Select(h => new { h.NgayKetThuc, h.PhieuNhuCauTuyenDung.NgayDuyet, h.PhieuNhuCauTuyenDung.NgayLap })
            .ToListAsync(ct);
        double? trungBinh = tiepNhan.Count == 0 ? null : Math.Round(tiepNhan.Average(x =>
            x.NgayKetThuc!.Value.DayNumber - (x.NgayDuyet is { } d ? DateOnly.FromDateTime(d) : x.NgayLap).DayNumber), 1);

        return new BaoCaoTuyenDungDto(dangTuyen, pheu, trungBinh,
            [.. theoNguon.OrderByDescending(x => x.SoHoSo)]);
    }
}
