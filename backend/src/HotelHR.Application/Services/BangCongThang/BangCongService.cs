using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>Tự hủy xác nhận bộ phận khi dữ liệu công của NV trong kỳ mở thay đổi (module-5/02 §7.2).</summary>
public interface IHuyXacNhanBangCong
{
    Task HuyAsync(IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
}

/// <summary>Tổng hợp &amp; xác nhận bảng công tháng (module-5/02 §7.1–7.2, 04 §6).</summary>
public interface IBangCongService
{
    /// <summary>Tổng hợp lại bảng công (kỳ <c>Mo</c> – E7006); <c>BANG_CONG.XEM</c> T, hoặc B cho bộ phận mình.</summary>
    Task<int> TongHopAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default);
    /// <summary>TBP xác nhận bộ phận (E7006, E8053). Tổng hợp lại bộ phận trước khi ghi xác nhận.</summary>
    Task XacNhanAsync(int nam, int thang, int boPhanId, string? ghiChu, CancellationToken ct = default);
}

public sealed class BangCongService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, NapBangCong nap, KyLuongBangCong kyLuong,
    TimeProvider time) : IBangCongService, IHuyXacNhanBangCong
{
    private const int DoDaiGhiChu = 500;

    public async Task<int> TongHopAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default)
    {
        var dsBp = await BoPhanAsync(DanhSachQuyen.BangCongXem, boPhanId, ct);
        var ky = await kyLuong.LayHoacTaoAsync(nam, thang, ct);
        if (ky.TrangThai != TrangThaiKyLuong.Mo)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Kỳ đã chốt hoặc đã khóa.");
        var ds = await nap.TinhAsync(ky.TuNgay, ky.DenNgay, dsBp, null, ct);
        await GhiAsync(ky, ds, dsBp, ct);
        await db.SaveChangesAsync(ct);
        return ds.Count;
    }

    public async Task XacNhanAsync(int nam, int thang, int boPhanId, string? ghiChu, CancellationToken ct = default)
    {
        var dsBp = await BoPhanAsync(DanhSachQuyen.BangCongXacNhan, boPhanId, ct);
        var gc = string.IsNullOrWhiteSpace(ghiChu) ? null : KiemTra.BatBuoc(ghiChu, "ghi chú", DoDaiGhiChu);
        await db.TrongTransactionAsync(async c =>
        {
            await db.KhoaUngDungAsync($"KyDonTu:{nam}-{thang}", c);
            var ky = await kyLuong.LayHoacTaoAsync(nam, thang, c);
            if (ky.TrangThai != TrangThaiKyLuong.Mo)
                throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Kỳ đã chốt hoặc đã khóa.");
            if (await db.XacNhanBangCongBoPhan.AnyAsync(x => x.KyLuongId == ky.Id && x.BoPhanId == boPhanId, c))
                throw new LoiNghiepVuException(MaLoiBangCong.BangCongDaXacNhan, "Bộ phận đã xác nhận bảng công kỳ này.");
            var ds = await nap.TinhAsync(ky.TuNgay, ky.DenNgay, dsBp, null, c);
            var bang = await GhiAsync(ky, ds, dsBp, c);
            foreach (var b in bang) b.TrangThai = TrangThaiBangCong.DaXacNhan;
            db.XacNhanBangCongBoPhan.Add(new XacNhanBangCongBoPhan
            {
                KyLuongId = ky.Id, BoPhanId = boPhanId, GhiChu = gc,
                NguoiXacNhanId = user.Id ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Chưa đăng nhập."),
                ThoiDiem = time.GetUtcNow().UtcDateTime,
            });
            await db.LuuCoKiemTraAsync(c);
            return 0;
        }, ct);
    }

    public async Task HuyAsync(IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        if (nhanVienIds.Count == 0) return;
        var kyIds = await db.KyLuong.Where(k => k.TrangThai == TrangThaiKyLuong.Mo && k.TuNgay <= denNgay && k.DenNgay >= tuNgay)
            .Select(k => k.Id).ToListAsync(ct);
        if (kyIds.Count == 0) return;
        var bp = await db.NhanVien.Where(n => nhanVienIds.Contains(n.Id)).Select(n => n.BoPhanId).Distinct().ToListAsync(ct);
        var xacNhan = await db.XacNhanBangCongBoPhan
            .Where(x => kyIds.Contains(x.KyLuongId) && bp.Contains(x.BoPhanId)).ToListAsync(ct);
        if (xacNhan.Count == 0) return;
        foreach (var x in xacNhan)
        {
            db.XacNhanBangCongBoPhan.Remove(x);
            await db.BangCong.Where(b => b.KyLuongId == x.KyLuongId && b.BoPhanId == x.BoPhanId
                    && b.TrangThai == TrangThaiBangCong.DaXacNhan)
                .ForEachAsync(b => b.TrangThai = TrangThaiBangCong.Nhap, ct);
        }
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Ghi (thêm / cập nhật) dòng <c>BangCong</c> theo kết quả tính; xóa mềm dòng của NV không còn thuộc phạm vi.
    /// Không lưu – người gọi <c>SaveChanges</c>. Trả các dòng đã ghi.
    /// </summary>
    public async Task<IReadOnlyList<BangCong>> GhiAsync(KyLuong ky, IReadOnlyList<BangCongNhanVien> ds,
        IReadOnlySet<int>? dsBp, CancellationToken ct)
    {
        var bayGio = time.GetUtcNow().UtcDateTime;
        var ids = ds.Select(x => x.NhanVienId).ToList();
        var hienCo = await db.BangCong.Where(b => b.KyLuongId == ky.Id
                && (dsBp == null || (b.BoPhanId != null && dsBp.Contains(b.BoPhanId.Value)) || ids.Contains(b.NhanVienId)))
            .ToDictionaryAsync(b => b.NhanVienId, ct);
        var kq = new List<BangCong>();
        foreach (var x in ds)
        {
            if (!hienCo.Remove(x.NhanVienId, out var b))
            {
                b = new BangCong { KyLuongId = ky.Id, NhanVienId = x.NhanVienId };
                db.BangCong.Add(b);
            }
            GanSoLieu(b, x, bayGio);
            kq.Add(b);
        }
        foreach (var con in hienCo.Values) db.BangCong.Remove(con);
        return kq;
    }

    private static void GanSoLieu(BangCong b, BangCongNhanVien x, DateTime bayGio)
    {
        var s = x.SoLieu;
        b.BoPhanId = x.BoPhanId;
        b.NhomLaoDong = x.NhomLaoDong;
        (b.CongChuan, b.CongThucTe, b.CongPhepNam, b.CongNghiBu, b.CongNghiLe) =
            (s.CongChuan, s.CongThucTe, s.CongPhepNam, s.CongNghiBu, s.CongNghiLe);
        (b.CongViecRiengCoLuong, b.CongKhongLuong, b.CongOmDauThaiSan, b.CongVangKhongPhep) =
            (s.CongViecRiengCoLuong, s.CongKhongLuong, s.CongOmDauThaiSan, s.CongVangKhongPhep);
        (b.TongPhutDiMuon, b.TongPhutVeSom, b.GioLamThucTe, b.GioDem) = (s.TongPhutDiMuon, s.TongPhutVeSom, s.GioLamThucTe, s.GioDem);
        (b.GioOT150, b.GioOT200, b.GioOT300, b.GioOTDem) = (s.GioOT150, s.GioOT200, s.GioOT300, s.GioOTDem);
        (b.GioOTPhatSinhChuaPhieu, b.SoNgayThieuCham, b.ThoiDiemTongHop) = (s.GioOTPhatSinhChuaPhieu, s.SoNgayThieuCham, bayGio);
    }

    /// <summary>Bộ phận trong phạm vi quyền (null = toàn KS). Chỉ định <paramref name="boPhanId"/> ⇒ kiểm phạm vi, trả đúng bộ phận đó.</summary>
    private async Task<IReadOnlySet<int>?> BoPhanAsync(string quyen, int? boPhanId, CancellationToken ct)
    {
        var ds = await phamVi.LayBoPhanTrongPhamViAsync(quyen, ct);
        if (boPhanId is int id)
        {
            if (ds is not null && !ds.Contains(id))
                throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
            return new HashSet<int> { id };
        }
        return ds;
    }
}
