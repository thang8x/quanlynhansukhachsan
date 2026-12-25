using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

public sealed record BoLocLichNghi(DateOnly TuNgay, DateOnly DenNgay, int? BoPhanId, IReadOnlyList<int>? LoaiNghiPhepIds,
    IReadOnlyList<TrangThaiDon>? TrangThai, string? TimKiem, bool ChiCuaToi);

public sealed record NgayKhongLamViecDto(DateOnly Ngay, LoaiNgayLich Loai);

public sealed record DonTrenLichDto(int Id, int LoaiNghiPhepId, DateOnly TuNgay, DateOnly DenNgay, BuoiNghi BuoiBatDau,
    BuoiNghi BuoiKetThuc, decimal SoNgay, decimal? SoGio, TrangThaiDon TrangThai, bool DoiThoiGian, byte[] RowVersionGoc);

public sealed record HangLichNghiDto(int NhanVienId, NhomLaoDong NhomLaoDong, decimal? PhepConLai,
    IReadOnlyList<NgayKhongLamViecDto> NgayKhongLamViec, IReadOnlyList<DonTrenLichDto> Don);

public sealed record SoNguoiNghiNgayDto(DateOnly Ngay, int SoNguoi, bool VuotNguong);

/// <summary>Lịch nghỉ phép (module-4/05 §3.11): <see cref="Hang"/> phân trang ở tầng GraphQL; tổng theo ngày tính trên toàn bộ lọc.</summary>
public sealed record LichNghiPhepDto(IReadOnlyList<HangLichNghiDto> Hang, IReadOnlyList<SoNguoiNghiNgayDto> TongNghiTheoNgay,
    IReadOnlyList<NgayLeDto> NgayLe);

/// <summary>Truy vấn <c>lichNghiPhep</c> (FR-NP-11, 04 §2) – DON.XEM C / B / T; C hoặc <c>chiCuaToi</c> ⇒ chỉ hàng của mình.</summary>
public interface ILichNghiPhepService
{
    Task<LichNghiPhepDto> LayAsync(BoLocLichNghi loc, CancellationToken ct = default);
}

public sealed class LichNghiPhepService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, ILichLamViecNguon lich, INgayLeService ngayLe,
    ISoDuNghiTruyVanService soDu, QuyenDonNghi quyen, IThamSoService thamSo) : ILichNghiPhepService
{
    public const int SoNgayToiDa = 93;
    private static readonly TrangThaiDon[] MacDinh = [TrangThaiDon.ChoDuyet, TrangThaiDon.ChoGMDuyet, TrangThaiDon.DaDuyet];

    public async Task<LichNghiPhepDto> LayAsync(BoLocLichNghi loc, CancellationToken ct = default)
    {
        if (loc.TuNgay > loc.DenNgay || loc.DenNgay.DayNumber - loc.TuNgay.DayNumber + 1 > SoNgayToiDa)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe, $"Khoảng ngày tối đa {SoNgayToiDa} ngày.");

        var q = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.DonXem, ct);
        if (loc.ChiCuaToi) q = q.Where(n => n.Id == user.NhanVienId);
        if (loc.BoPhanId is int bp) q = q.Where(n => n.BoPhanId == bp);
        if (!string.IsNullOrWhiteSpace(loc.TimKiem))
        {
            var tk = loc.TimKiem.Trim();
            q = q.Where(n => n.HoTen.Contains(tk) || n.MaNhanVien.Contains(tk));
        }
        var nv = await q.Where(n => n.NgayVaoLam <= loc.DenNgay && (n.NgayNghiViec == null || n.NgayNghiViec >= loc.TuNgay))
            .OrderBy(n => n.BoPhanId).ThenBy(n => n.HoTen).ThenBy(n => n.Id)
            .Select(n => new { n.Id, n.NhomLaoDong }).ToListAsync(ct);
        var ids = nv.Select(n => n.Id).ToList();

        var trangThai = loc.TrangThai is { Count: > 0 } tt ? tt : MacDinh;
        var donQ = db.DonNghiPhep.AsNoTracking()
            .Where(d => ids.Contains(d.NhanVienId) && trangThai.Contains(d.TrangThai)
                && d.TuNgay <= loc.DenNgay && d.DenNgay >= loc.TuNgay);
        if (loc.LoaiNghiPhepIds is { Count: > 0 } loai) donQ = donQ.Where(d => d.LoaiNghiPhepId != null && loai.Contains(d.LoaiNghiPhepId.Value));
        var don = await donQ.OrderBy(d => d.TuNgay).ThenBy(d => d.Id).ToListAsync(ct);
        var bc = await quyen.TaiAsync([.. don.Select(DonNghiAnhXa.ThongTin)], ct);

        var lichNv = ids.Count == 0 ? new Dictionary<int, IReadOnlyList<NgayLich>>()
            : await lich.LayLichAsync(ids, loc.TuNgay, loc.DenNgay, ct);
        var soDuNv = ids.Count == 0 ? new Dictionary<int, SoDuNghiDto>() : await soDu.TinhAsync(ids, loc.TuNgay.Year, ct);
        var hang = nv.Select(n => new HangLichNghiDto(n.Id, n.NhomLaoDong,
            soDuNv.TryGetValue(n.Id, out var sd) ? sd.ConLai : null,
            [.. (lichNv.GetValueOrDefault(n.Id) ?? []).Where(x => x.Loai is LoaiNgayLich.NghiTuan or LoaiNgayLich.Le)
                .Select(x => new NgayKhongLamViecDto(x.Ngay, x.Loai))],
            [.. don.Where(d => d.NhanVienId == n.Id).Select(d => new DonTrenLichDto(d.Id, d.LoaiNghiPhepId ?? 0, d.TuNgay,
                d.DenNgay, d.BuoiBatDau, d.BuoiKetThuc, d.SoNgay, d.SoGio, d.TrangThai,
                bc.Tinh(DonNghiAnhXa.ThongTin(d)).DoiThoiGian, d.RowVersion))])).ToList();

        var ngayLeDs = new List<NgayLeDto>();
        for (var nam = loc.TuNgay.Year; nam <= loc.DenNgay.Year; nam++)
            ngayLeDs.AddRange((await ngayLe.DanhSachAsync(nam, ct)).Where(x => x.Ngay >= loc.TuNgay && x.Ngay <= loc.DenNgay));

        return new LichNghiPhepDto(hang, await TongTheoNgayAsync(ids, loc, ct), ngayLeDs);
    }

    /// <summary>Số NV nghỉ mỗi ngày (đơn đã duyệt + chờ duyệt); ngưỡng = tỷ lệ × số NV trong bộ lọc (tạm thay định biên đến M5).</summary>
    private async Task<IReadOnlyList<SoNguoiNghiNgayDto>> TongTheoNgayAsync(List<int> ids, BoLocLichNghi loc,
        CancellationToken ct)
    {
        var ngay = ids.Count == 0 ? []
            : await db.DonNghiPhepNgay.AsNoTracking()
                .Where(x => ids.Contains(x.DonTu.NhanVienId) && MacDinh.Contains(x.DonTu.TrangThai)
                    && x.Ngay >= loc.TuNgay && x.Ngay <= loc.DenNgay)
                .Select(x => new { x.Ngay, x.DonTu.NhanVienId }).ToListAsync(ct);
        var tyLe = await thamSo.LaySoThapPhanAsync(MaThamSo.LichNghiCanhBaoTyLe, ct: ct);
        var nguong = Math.Max(1, (int)Math.Ceiling(tyLe * ids.Count));
        var dem = ngay.GroupBy(x => x.Ngay).ToDictionary(g => g.Key, g => g.Select(x => x.NhanVienId).Distinct().Count());
        var ketQua = new List<SoNguoiNghiNgayDto>();
        for (var d = loc.TuNgay; d <= loc.DenNgay; d = d.AddDays(1))
        {
            var so = dem.GetValueOrDefault(d);
            ketQua.Add(new SoNguoiNghiNgayDto(d, so, so > 0 && so >= nguong));
        }
        return ketQua;
    }
}
