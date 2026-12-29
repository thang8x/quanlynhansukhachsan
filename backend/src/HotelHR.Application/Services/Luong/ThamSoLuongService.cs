using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong;

/// <summary>
/// Tham số lương / BH / thuế theo ngày hiệu lực (FR-CH-04 – M6-AN-01 CH-06/07). Không có API sửa tham số chung:
/// chỉ mã thuộc <see cref="ThamSoLuongDinhNghia"/>. Giá trị mới phải hiệu lực sau kỳ lương đã khóa gần nhất.
/// </summary>
public interface IThamSoLuongService
{
    Task<IReadOnlyList<ThamSoLuongDto>> DanhSachAsync(CancellationToken ct = default);
    /// <summary>Cùng (mã, ngày hiệu lực) ⇒ sửa giá trị; khác ⇒ thêm mốc mới.</summary>
    Task<ThamSoLuongDto> CapNhatAsync(string ma, string giaTri, DateOnly ngayHieuLuc, CancellationToken ct = default);
}

public sealed class ThamSoLuongService(IAppDbContext db, TrangThaiKyLuongLuong trangThai, TimeProvider time) : IThamSoLuongService
{
    public async Task<IReadOnlyList<ThamSoLuongDto>> DanhSachAsync(CancellationToken ct = default)
    {
        var ma = ThamSoLuongDinhNghia.TatCa.Select(x => x.Ma).ToList();
        var ds = await db.ThamSoHeThong.AsNoTracking().Where(t => ma.Contains(t.Ma)).ToListAsync(ct);
        var khoa = await trangThai.NgayCuoiKyDaKhoaAsync(ct);
        var homNay = time.HomNay();
        return [.. ThamSoLuongDinhNghia.TatCa.Select(d => SangDto(d, ds.Where(t => t.Ma == d.Ma), khoa, homNay))];
    }

    public async Task<ThamSoLuongDto> CapNhatAsync(string ma, string giaTri, DateOnly ngayHieuLuc, CancellationToken ct = default)
    {
        var d = ThamSoLuongDinhNghia.Tim((ma ?? "").Trim().ToUpperInvariant());
        var chuan = ThamSoLuongDinhNghia.ChuanHoa(d, giaTri);
        TrangThaiKyLuongLuong.DamBaoNgayDauThang(ngayHieuLuc);
        // Khóa + kiểm tra kỳ đã khóa + ghi trong cùng transaction (xem BieuThueService.CapNhatAsync).
        var khoa = await db.TrongTransactionAsync(async c =>
        {
            var khoaCuoi = await trangThai.KhoaCauHinhAsync(ngayHieuLuc,
                "Giá trị mới phải hiệu lực sau kỳ lương đã khóa gần nhất.", c);
            var dong = await db.ThamSoHeThong.FirstOrDefaultAsync(t => t.Ma == d.Ma && t.NgayHieuLuc == ngayHieuLuc, c);
            if (dong is null)
            {
                var moTa = await db.ThamSoHeThong.AsNoTracking().Where(t => t.Ma == d.Ma)
                    .OrderByDescending(t => t.NgayHieuLuc).Select(t => t.MoTa).FirstOrDefaultAsync(c);
                db.ThamSoHeThong.Add(new ThamSoHeThong { Ma = d.Ma, GiaTri = chuan, NgayHieuLuc = ngayHieuLuc, MoTa = moTa ?? d.Ten });
            }
            else
            {
                dong.GiaTri = chuan;
            }
            await trangThai.DanhDauTinhLaiTuNgayAsync(ngayHieuLuc, c);
            await db.LuuCoKiemTraAsync(c);
            return khoaCuoi;
        }, ct);

        var ds = await db.ThamSoHeThong.AsNoTracking().Where(t => t.Ma == d.Ma).ToListAsync(ct);
        return SangDto(d, ds, khoa, time.HomNay());
    }

    private static ThamSoLuongDto SangDto(DinhNghiaThamSo d, IEnumerable<ThamSoHeThong> ds, DateOnly? khoa, DateOnly homNay)
    {
        var lichSu = ds.OrderByDescending(t => t.NgayHieuLuc).ToList();
        var hienHanh = lichSu.FirstOrDefault(t => t.NgayHieuLuc <= homNay);
        return new ThamSoLuongDto(d.Ma, d.Ten, d.Kieu, d.ToiThieu, d.ToiDa, d.LuaChon ?? [], hienHanh?.GiaTri, hienHanh?.NgayHieuLuc,
            [.. lichSu.Select(t => new GiaTriThamSoDto(t.Id, t.GiaTri, t.NgayHieuLuc, khoa is { } k && t.NgayHieuLuc <= k))]);
    }
}
