using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong;

/// <summary>
/// Biểu thuế TNCN theo phiên bản ngày hiệu lực (FR-CH-03 – M6-AN-01 CH-02/05). Phiên bản ghi đè cả bộ bậc;
/// chỉ thêm / sửa phiên bản hiệu lực sau kỳ lương đã khóa gần nhất.
/// </summary>
public interface IBieuThueService
{
    Task<IReadOnlyList<PhienBanBieuThueDto>> DanhSachAsync(CancellationToken ct = default);
    Task<PhienBanBieuThueDto> CapNhatAsync(DateOnly ngayHieuLuc, IReadOnlyList<BacThueLenh> bac, CancellationToken ct = default);
}

public sealed class BieuThueService(IAppDbContext db, TrangThaiKyLuongLuong trangThai) : IBieuThueService
{
    public const int SoBacToiDa = 10;

    public async Task<IReadOnlyList<PhienBanBieuThueDto>> DanhSachAsync(CancellationToken ct = default)
    {
        var ds = await db.BieuThueTNCN.AsNoTracking().OrderByDescending(x => x.NgayHieuLuc).ThenBy(x => x.Bac).ToListAsync(ct);
        var khoa = await trangThai.NgayCuoiKyDaKhoaAsync(ct);
        return [.. ds.GroupBy(x => x.NgayHieuLuc).Select(g => SangDto(g.Key, g, khoa))];
    }

    public async Task<PhienBanBieuThueDto> CapNhatAsync(DateOnly ngayHieuLuc, IReadOnlyList<BacThueLenh> bac,
        CancellationToken ct = default)
    {
        TrangThaiKyLuongLuong.DamBaoNgayDauThang(ngayHieuLuc);
        KiemTraLienTuc(bac);
        // Khóa + kiểm tra kỳ đã khóa + ghi trong cùng transaction: không lọt giá trị vào kỳ vừa khóa, hai người
        // lưu cùng phiên bản được tuần tự hóa (không vấp unique (NgayHieuLuc, Bac)).
        var khoa = await db.TrongTransactionAsync(async c =>
        {
            var khoaCuoi = await trangThai.KhoaCauHinhAsync(ngayHieuLuc,
                "Phiên bản biểu thuế phải hiệu lực sau kỳ lương đã khóa gần nhất.", c);
            var cu = await db.BieuThueTNCN.Where(x => x.NgayHieuLuc == ngayHieuLuc).ToListAsync(c);
            // Sửa tại chỗ theo số bậc để không vướng unique (NgayHieuLuc, Bac); bậc thừa xóa mềm.
            foreach (var b in bac.OrderBy(b => b.Bac))
            {
                var dong = cu.FirstOrDefault(x => x.Bac == b.Bac);
                if (dong is null)
                {
                    dong = new BieuThueTNCN { NgayHieuLuc = ngayHieuLuc, Bac = b.Bac };
                    db.BieuThueTNCN.Add(dong);
                }
                dong.ThuNhapTu = b.ThuNhapTu;
                dong.ThuNhapDen = b.ThuNhapDen;
                dong.ThueSuat = b.ThueSuat;
            }
            foreach (var thua in cu.Where(x => bac.All(b => b.Bac != x.Bac))) db.BieuThueTNCN.Remove(thua);
            await trangThai.DanhDauTinhLaiTuNgayAsync(ngayHieuLuc, c);
            await db.LuuCoKiemTraAsync(c);
            return khoaCuoi;
        }, ct);

        var moi = await db.BieuThueTNCN.AsNoTracking().Where(x => x.NgayHieuLuc == ngayHieuLuc).OrderBy(x => x.Bac).ToListAsync(ct);
        return SangDto(ngayHieuLuc, moi, khoa);
    }

    /// <summary>Bậc 1..n liên tục: bậc 1 từ 0, mỗi bậc bắt đầu tại trần bậc trước, chỉ bậc cuối không trần, thuế suất 0–100.</summary>
    public static void KiemTraLienTuc(IReadOnlyList<BacThueLenh> bac)
    {
        var ds = bac.OrderBy(b => b.Bac).ToList();
        var hopLe = ds.Count is > 0 and <= SoBacToiDa && ds[0].ThuNhapTu == 0;
        for (var i = 0; hopLe && i < ds.Count; i++)
        {
            var b = ds[i];
            var cuoi = i == ds.Count - 1;
            hopLe = b.Bac == i + 1 && b.ThueSuat is >= 0 and <= 100
                && (cuoi ? b.ThuNhapDen is null : b.ThuNhapDen is { } den && den > b.ThuNhapTu && ds[i + 1].ThuNhapTu == den);
        }
        if (!hopLe)
            throw new LoiNghiepVuException(MaLoiLuong.BieuThueKhongLienTuc,
                "Các bậc thuế phải liên tục từ 0, chỉ bậc cuối không có mức trần, thuế suất từ 0 đến 100%.");
    }

    private static PhienBanBieuThueDto SangDto(DateOnly ngay, IEnumerable<BieuThueTNCN> ds, DateOnly? khoa) =>
        new(ngay, [.. ds.OrderBy(x => x.Bac).Select(x => new BacThueDto(x.Bac, x.ThuNhapTu, x.ThuNhapDen, x.ThueSuat))],
            khoa is { } k && ngay <= k);
}
