using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>
/// Tín hiệu BHXH từ đơn nghỉ (module-4/02 §4.5, M3 sổ <c>BienDongBaoHiem</c>): tháng có ≥ ngưỡng ngày làm việc nghỉ
/// nhóm BHXH / không lương (đơn đã duyệt) ⇒ biến động tạm dừng; tháng sau đó dưới ngưỡng ⇒ tăng lại.
/// Hủy / rút ngắn làm tháng xuống dưới ngưỡng ⇒ hủy biến động chờ kê khai (đã kê khai ⇒ chỉ cảnh báo).
/// Gọi trong transaction của duyệt / hủy / rút ngắn sau khi đã lưu trạng thái đơn.
/// </summary>
public sealed class TinHieuBaoHiemDonNghi(IAppDbContext db, ILichLamViecNguon lich, IThamSoService thamSo)
{
    private static readonly LoaiNghi[] NhomTamDung = [LoaiNghi.ThaiSan, LoaiNghi.OmDau, LoaiNghi.KhongLuong];
    private static readonly PhuongAnBaoHiem[] TamDung =
        [PhuongAnBaoHiem.TamDungThaiSan, PhuongAnBaoHiem.TamDungOmDau, PhuongAnBaoHiem.TamDungKhongLuong];

    /// <returns>true nếu phát sinh / hủy biến động (⇒ cảnh báo W7007).</returns>
    public async Task<bool> CapNhatAsync(int nhanVienId, int donTuId, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct)
    {
        var nguong = await thamSo.LaySoNguyenAsync(MaThamSo.BhNguongTamDungNgay, ct: ct);
        var coThayDoi = false;
        var thang = DauThang(tuNgay);
        // Xét cả tháng liền sau tháng cuối (tăng lại).
        for (var m = thang; m <= DauThang(denNgay).AddMonths(1); m = m.AddMonths(1))
        {
            var (soNgay, nhom) = await DemAsync(nhanVienId, m, ct);
            var dungThangTruoc = (await DemAsync(nhanVienId, m.AddMonths(-1), ct)).SoNgay >= nguong;
            if (soNgay >= nguong)
            {
                coThayDoi |= await ThemAsync(nhanVienId, donTuId, m, PhuongAn(nhom), ct);
                coThayDoi |= await HuyAsync(nhanVienId, m, [PhuongAnBaoHiem.TangLai], ct);
            }
            else
            {
                coThayDoi |= await HuyAsync(nhanVienId, m, TamDung, ct);
                coThayDoi |= dungThangTruoc
                    ? await ThemAsync(nhanVienId, donTuId, m, PhuongAnBaoHiem.TangLai, ct)
                    : await HuyAsync(nhanVienId, m, [PhuongAnBaoHiem.TangLai], ct);
            }
        }
        return coThayDoi;
    }

    /// <summary>Σ ngày làm việc (lịch quy ước) nghỉ theo đơn đã duyệt nhóm tạm dừng trong tháng; nhóm nhiều ngày nhất.</summary>
    private async Task<(decimal SoNgay, LoaiNghi Nhom)> DemAsync(int nhanVienId, DateOnly thang, CancellationToken ct)
    {
        var cuoi = thang.AddMonths(1).AddDays(-1);
        var ngay = await db.DonNghiPhepNgay.AsNoTracking()
            .Where(x => x.DonTu.NhanVienId == nhanVienId && x.DonTu.TrangThai == TrangThaiDon.DaDuyet
                && NhomTamDung.Contains(x.DonTu.LoaiNghi) && x.Ngay >= thang && x.Ngay <= cuoi)
            .Select(x => new { x.Ngay, x.SoNgay, x.DonTu.LoaiNghi })
            .ToListAsync(ct);
        if (ngay.Count == 0) return (0, LoaiNghi.KhongLuong);
        var lamViec = ((await lich.LayLichAsync([nhanVienId], thang, cuoi, ct)).GetValueOrDefault(nhanVienId) ?? [])
            .Where(x => x.Loai == LoaiNgayLich.LamViec).Select(x => x.Ngay).ToHashSet();
        var tinh = ngay.Where(x => lamViec.Contains(x.Ngay)).ToList();
        var nhom = tinh.GroupBy(x => x.LoaiNghi)
            .OrderByDescending(g => g.Sum(x => x.SoNgay)).ThenBy(g => Array.IndexOf(NhomTamDung, g.Key))
            .Select(g => g.Key).FirstOrDefault(LoaiNghi.KhongLuong);
        return (tinh.Sum(x => x.SoNgay), nhom);
    }

    private static PhuongAnBaoHiem PhuongAn(LoaiNghi nhom) => nhom switch
    {
        LoaiNghi.ThaiSan => PhuongAnBaoHiem.TamDungThaiSan,
        LoaiNghi.OmDau => PhuongAnBaoHiem.TamDungOmDau,
        _ => PhuongAnBaoHiem.TamDungKhongLuong,
    };

    /// <summary>Thêm nếu tháng chưa có biến động cùng nhóm (tạm dừng / tăng lại) khác <c>DaHuy</c>.</summary>
    private async Task<bool> ThemAsync(int nhanVienId, int donTuId, DateOnly thang, PhuongAnBaoHiem phuongAn,
        CancellationToken ct)
    {
        var cungNhom = phuongAn == PhuongAnBaoHiem.TangLai ? [PhuongAnBaoHiem.TangLai] : TamDung;
        if (await db.BienDongBaoHiem.AnyAsync(b => b.NhanVienId == nhanVienId && b.TuThang == thang
                && cungNhom.Contains(b.PhuongAn) && b.TrangThai != TrangThaiBienDongBH.DaHuy, ct)) return false;
        db.BienDongBaoHiem.Add(new BienDongBaoHiem
        {
            NhanVienId = nhanVienId, PhuongAn = phuongAn, TuThang = thang, DonTuId = donTuId,
            TrangThai = TrangThaiBienDongBH.ChoKeKhai, GhiChu = $"Theo đơn nghỉ #{donTuId}",
        });
        return true;
    }

    /// <summary>Hủy biến động chờ kê khai do đơn nghỉ sinh ra; đã kê khai ⇒ giữ nguyên nhưng vẫn báo (W7007).</summary>
    private async Task<bool> HuyAsync(int nhanVienId, DateOnly thang, PhuongAnBaoHiem[] phuongAn, CancellationToken ct)
    {
        var ds = await db.BienDongBaoHiem.Where(b => b.NhanVienId == nhanVienId && b.TuThang == thang
                && b.DonTuId != null && phuongAn.Contains(b.PhuongAn) && b.TrangThai != TrangThaiBienDongBH.DaHuy)
            .ToListAsync(ct);
        foreach (var b in ds.Where(b => b.TrangThai == TrangThaiBienDongBH.ChoKeKhai)) b.TrangThai = TrangThaiBienDongBH.DaHuy;
        return ds.Count > 0;
    }

    private static DateOnly DauThang(DateOnly d) => new(d.Year, d.Month, 1);
}
