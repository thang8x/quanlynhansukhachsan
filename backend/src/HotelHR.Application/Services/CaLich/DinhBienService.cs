using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Định biên bộ phận × ca × loại ngày (FR-DB-01/02, BR-DB-01..03, module-5/04 §2–§3).</summary>
public interface IDinhBienService
{
    /// <summary>Định biên của bộ phận theo mùa (null = mặc định).</summary>
    Task<IReadOnlyList<DinhBienDto>> DanhSachAsync(int boPhanId, int? muaKinhDoanhId = null, CancellationToken ct = default);
    /// <summary>Thay toàn bộ định biên của bộ phận trong một mùa (null = mặc định); mùa khác không đổi.</summary>
    Task<IReadOnlyList<DinhBienDto>> LuuAsync(int boPhanId, IReadOnlyList<DongDinhBienLenh> dong, int? muaKinhDoanhId = null,
        CancellationToken ct = default);
    /// <summary>Các ngày × ca có số người theo lịch thấp hơn định biên.</summary>
    Task<IReadOnlyList<DinhBienNgayDto>> KiemTraAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
}

public sealed class DinhBienService(IAppDbContext db, PhamViCaLich phamVi, IPhamViDuLieuService phamViDuLieu,
    IThamSoService thamSo) : IDinhBienService
{
    public const int SoNguoiToiDa = 999;

    public async Task<IReadOnlyList<DinhBienDto>> DanhSachAsync(int boPhanId, int? muaKinhDoanhId = null, CancellationToken ct = default)
    {
        if (!PhamViCaLich.XemDuoc(await phamVi.BoPhanXemAsync(ct), boPhanId)) return [];
        return await TaiAsync(boPhanId, muaKinhDoanhId, ct);
    }

    public async Task<IReadOnlyList<DinhBienDto>> LuuAsync(int boPhanId, IReadOnlyList<DongDinhBienLenh> dong,
        int? muaKinhDoanhId = null, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(boPhanId, ct);
        if (muaKinhDoanhId is int mua && !await db.MuaKinhDoanh.AnyAsync(m => m.Id == mua, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mùa kinh doanh không tồn tại.");
        var ds = dong ?? [];
        if (ds.Any(d => !Enum.IsDefined(d.LoaiNgay) || d.SoNguoiToiThieu is < 0 or > SoNguoiToiDa))
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Số người tối thiểu từ 0 đến {SoNguoiToiDa}.");
        if (ds.GroupBy(d => (d.CaId, d.LoaiNgay)).Any(g => g.Count() > 1))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mỗi ca × loại ngày chỉ khai báo một lần.");
        var caIds = ds.Select(d => d.CaId).Distinct().ToList();
        var soCaHopLe = await db.Ca.CountAsync(c => caIds.Contains(c.Id) && !c.LaCaNghi
            && (c.BoPhanId == null || c.BoPhanId == boPhanId), ct);
        if (soCaHopLe != caIds.Count)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Ca không tồn tại, là ca nghỉ hoặc thuộc bộ phận khác.");

        var cu = (await db.DinhBien.Where(d => d.BoPhanId == boPhanId && d.MuaKinhDoanhId == muaKinhDoanhId).ToListAsync(ct))
            .ToDictionary(d => (d.CaId, d.LoaiNgay));
        foreach (var d in ds)
        {
            if (cu.Remove((d.CaId, d.LoaiNgay), out var x)) x.SoNguoiToiThieu = d.SoNguoiToiThieu;
            else db.DinhBien.Add(new DinhBien
            {
                BoPhanId = boPhanId, CaId = d.CaId, LoaiNgay = d.LoaiNgay, SoNguoiToiThieu = d.SoNguoiToiThieu,
                MuaKinhDoanhId = muaKinhDoanhId,
            });
        }
        foreach (var thua in cu.Values) db.DinhBien.Remove(thua);
        await db.LuuCoKiemTraAsync(ct);
        return await TaiAsync(boPhanId, muaKinhDoanhId, ct);
    }

    public async Task<IReadOnlyList<DinhBienNgayDto>> KiemTraAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay,
        CancellationToken ct = default)
    {
        var xem = await phamViDuLieu.LayBoPhanTrongPhamViAsync(DanhSachQuyen.LichXem, ct);
        if (xem is not null && !xem.Contains(boPhanId))
            throw new LoiNghiepVuException(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        var toiDa = await thamSo.LaySoNguyenAsync(MaThamSo.LichSinhToiDaNgay, ct: ct);
        if (denNgay < tuNgay || denNgay.DayNumber - tuNgay.DayNumber + 1 > toiDa)
            throw new LoiNghiepVuException(MaLoiCaLich.KhoangNgayQuaDai, $"Khoảng ngày tối đa {toiDa} ngày.", [$"{toiDa}"]);

        var dinhBien = await NapRangBuocLich.NapDinhBienAsync(db, [boPhanId], ct);
        if (dinhBien.LaRong) return [];
        var le = (await db.NgayLe.AsNoTracking().Where(n => n.Ngay >= tuNgay && n.Ngay <= denNgay).Select(n => n.Ngay)
            .ToListAsync(ct)).ToHashSet();
        var soNguoi = (await db.LichLamViec.AsNoTracking()
                .Where(l => l.Ngay >= tuNgay && l.Ngay <= denNgay
                    && (l.BoPhanLamViecId ?? l.NhanVien.BoPhanId) == boPhanId)
                .GroupBy(l => new { l.Ngay, l.CaId }).Select(g => new { g.Key.Ngay, g.Key.CaId, SoLuong = g.Count() })
                .ToListAsync(ct))
            .ToDictionary(x => (x.Ngay, x.CaId), x => x.SoLuong);

        var kq = new List<DinhBienNgayDto>();
        for (var ngay = tuNgay; ngay <= denNgay; ngay = ngay.AddDays(1))
        {
            foreach (var (_, caId, toiThieu) in dinhBien.TheoNgay(ngay, le, boPhanId))
            {
                var co = soNguoi.GetValueOrDefault((ngay, caId));
                if (co < toiThieu) kq.Add(new DinhBienNgayDto(ngay, caId, co, toiThieu));
            }
        }
        return kq;
    }

    /// <summary>Ngày lễ (danh mục M4) &gt; cuối tuần (T7 / CN) &gt; ngày thường.</summary>
    public static LoaiNgay LoaiCuaNgay(DateOnly ngay, IReadOnlySet<DateOnly> ngayLe) =>
        ngayLe.Contains(ngay) ? LoaiNgay.NgayLe
        : ngay.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? LoaiNgay.CuoiTuan
        : LoaiNgay.NgayThuong;

    private async Task<IReadOnlyList<DinhBienDto>> TaiAsync(int boPhanId, int? muaKinhDoanhId, CancellationToken ct) =>
        [.. (await db.DinhBien.AsNoTracking().Include(d => d.Ca).Where(d => d.BoPhanId == boPhanId && d.MuaKinhDoanhId == muaKinhDoanhId)
                .OrderBy(d => d.Ca.Ma).ThenBy(d => d.LoaiNgay).ToListAsync(ct))
            .Select(d => new DinhBienDto(d.Id, d.BoPhanId, CaTomTatDto.Tu(d.Ca), d.LoaiNgay, d.SoNguoiToiThieu,
                DongThoi.MaHoa(d.RowVersion), d.MuaKinhDoanhId))];
}
