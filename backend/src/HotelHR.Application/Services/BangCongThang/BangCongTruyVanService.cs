using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.ChotKy;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>Đọc bảng công tháng, trạng thái kỳ, đối soát (module-5/04 §2.4). Quyền <c>BANG_CONG.XEM</c> B / T.</summary>
public interface IBangCongTruyVanService
{
    Task<IReadOnlyList<DongBangCongDto>> DanhSachAsync(int nam, int thang, int? boPhanId, string? timKiem, bool chiCoCanhBao,
        CancellationToken ct = default);
    Task<TrangThaiBangCongKyDto> TrangThaiAsync(int nam, int thang, CancellationToken ct = default);
    Task<IReadOnlyList<DongDoiSoatDto>> DoiSoatAsync(int nam, int thang, int? boPhanId, bool chiChan, CancellationToken ct = default);
}

public sealed class BangCongTruyVanService(
    IAppDbContext db, IPhamViDuLieuService phamVi, NapBangCong nap, DoiSoatBangCong doiSoat, KyLuongBangCong kyLuong,
    ITenNguoiDungService tenNguoiDung, IThamSoService thamSo, TimeProvider time) : IBangCongTruyVanService
{
    public async Task<IReadOnlyList<DongBangCongDto>> DanhSachAsync(int nam, int thang, int? boPhanId, string? timKiem,
        bool chiCoCanhBao, CancellationToken ct = default)
    {
        var (ky, dsBp) = await KyVaPhamViAsync(nam, thang, boPhanId, ct);
        var tinh = await nap.TinhAsync(ky.TuNgay, ky.DenNgay, dsBp, null, ct);
        var luu = ky.Id == 0 ? new Dictionary<int, BangCong>() : await db.BangCong.AsNoTracking().Where(b => b.KyLuongId == ky.Id)
            .ToDictionaryAsync(b => b.NhanVienId, ct);
        var ids = tinh.Select(x => x.NhanVienId).ToList();
        var nv = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id))
            .Select(n => new { n.Id, n.MaNhanVien, n.HoTen }).ToDictionaryAsync(n => n.Id, ct);
        var tk = timKiem?.Trim();
        var daChot = ky.TrangThai != TrangThaiKyLuong.Mo;
        return [.. tinh
            .Where(x => string.IsNullOrEmpty(tk) || nv[x.NhanVienId].HoTen.Contains(tk, StringComparison.OrdinalIgnoreCase)
                || nv[x.NhanVienId].MaNhanVien.Contains(tk, StringComparison.OrdinalIgnoreCase))
            .Where(x => !chiCoCanhBao || x.CanhBao.Count > 0)
            .OrderBy(x => nv[x.NhanVienId].MaNhanVien, StringComparer.Ordinal)
            .Select(x =>
            {
                luu.TryGetValue(x.NhanVienId, out var b);
                // Kỳ đã chốt ⇒ hiển thị snapshot đã lưu; kỳ mở ⇒ số liệu tính tại thời điểm xem.
                var s = daChot && b is not null ? SoLieu(b) : x.SoLieu;
                return new DongBangCongDto(x.NhanVienId, nv[x.NhanVienId].MaNhanVien, nv[x.NhanVienId].HoTen,
                    b?.BoPhanId ?? x.BoPhanId ?? 0, x.NhomLaoDong, b?.TrangThai ?? TrangThaiBangCong.Nhap,
                    s.CongChuan, s.CongThucTe, s.CongPhepNam, s.CongNghiBu, s.CongNghiLe, s.CongViecRiengCoLuong, s.CongKhongLuong,
                    s.CongOmDauThaiSan, s.CongVangKhongPhep, s.TongPhutDiMuon, s.TongPhutVeSom, s.GioLamThucTe, s.GioDem,
                    s.GioOT150, s.GioOT200, s.GioOT300, s.GioOTDem, s.GioOTPhatSinhChuaPhieu, s.SoNgayThieuCham,
                    [.. x.CanhBao.Select(c => c.Ma).Distinct()]);
            })];
    }

    public async Task<TrangThaiBangCongKyDto> TrangThaiAsync(int nam, int thang, CancellationToken ct = default)
    {
        var (ky, dsBp) = await KyVaPhamViAsync(nam, thang, null, ct);
        var tinh = await nap.TinhAsync(ky.TuNgay, ky.DenNgay, dsBp, null, ct);
        var xacNhan = ky.Id == 0 ? new Dictionary<int, XacNhanBangCongBoPhan>() : await db.XacNhanBangCongBoPhan.AsNoTracking().Where(x => x.KyLuongId == ky.Id)
            .ToDictionaryAsync(x => x.BoPhanId, ct);
        var ten = await tenNguoiDung.TheoIdAsync([.. xacNhan.Values.Select(x => x.NguoiXacNhanId).Distinct()], ct);
        var bpIds = tinh.Select(x => x.BoPhanId ?? 0).Distinct().ToList();
        var bp = await db.BoPhan.AsNoTracking().Where(b => bpIds.Contains(b.Id))
            .Select(b => new BoPhanTomTatDto(b.Id, b.Ma, b.Ten)).ToListAsync(ct);
        var boPhan = bp.OrderBy(b => b.Ma, StringComparer.Ordinal).Select(b =>
        {
            var nvBp = tinh.Where(x => x.BoPhanId == b.Id).ToList();
            var x = xacNhan.GetValueOrDefault(b.Id);
            return new TrangThaiBoPhanBangCongDto(b, nvBp.Count, x is not null,
                x is null ? null : ten.GetValueOrDefault(x.NguoiXacNhanId), x?.ThoiDiem, x?.GhiChu,
                nvBp.Sum(n => n.CanhBao.Count), x is null ? null : DongThoi.MaHoa(x.RowVersion));
        }).ToList();

        var dieuKien = new List<DieuKienChotDto>();
        if (ky.TrangThai == TrangThaiKyLuong.Mo)
            dieuKien = await DieuKienChotAsync(ky, dsBp, tinh, boPhan, ct);
        var tongHop = ky.Id == 0 ? null : await db.BangCong.AsNoTracking().Where(b => b.KyLuongId == ky.Id)
            .MaxAsync(b => b.ThoiDiemTongHop, ct);
        return new TrangThaiBangCongKyDto(nam, thang, ky.TrangThai, ky.HanXacNhanCong, tongHop, boPhan, dieuKien);
    }

    public async Task<IReadOnlyList<DongDoiSoatDto>> DoiSoatAsync(int nam, int thang, int? boPhanId, bool chiChan,
        CancellationToken ct = default)
    {
        var (ky, dsBp) = await KyVaPhamViAsync(nam, thang, boPhanId, ct);
        var tinh = await nap.TinhAsync(ky.TuNgay, ky.DenNgay, dsBp, null, ct);
        var ds = await doiSoat.KiemAsync(ky, dsBp, tinh, ct);
        return [.. ds.Where(x => !chiChan || x.Chan).OrderBy(x => x.Ma).ThenBy(x => x.NhanVienId).ThenBy(x => x.Ngay)];
    }

    /// <summary>Điều kiện chốt (02 §7.3): việc dở M4, đơn ca / giải trình chờ, xác nhận bộ phận, ĐS-01..08, hạn phiếu OT, giấy tờ.</summary>
    private async Task<List<DieuKienChotDto>> DieuKienChotAsync(KyLuong ky, IReadOnlySet<int>? dsBp,
        IReadOnlyList<BangCongNhanVien> tinh, IReadOnlyList<TrangThaiBoPhanBangCongDto> boPhan, CancellationToken ct)
    {
        var viecDo = await KyDonTuService.DemViecDoAsync(db, ky.TuNgay, ky.DenNgay, ct);
        var (doiCa, giaiTrinh) = await ChotKyService.DemDonCaChamCongChoAsync(db, ky.TuNgay, ky.DenNgay, ct);
        var chuaXn = boPhan.Count(b => !b.DaXacNhan);
        var homNay = time.HomNay();
        var ds = DoiSoatBangCong.TongTheoMa(await doiSoat.KiemAsync(ky, dsBp, tinh, ct));
        var hanOT = await ChotKyService.ConHanPhieuOTAsync(thamSo, ky.DenNgay, homNay, ct);
        var conHanXn = ky.HanXacNhanCong is not DateOnly h || homNay <= h;
        return [
            new("E7021", viecDo.ChoDuyet + viecDo.ChuaXacNhan == 0, true, viecDo.ChoDuyet + viecDo.ChuaXacNhan),
            new("E8050", doiCa + giaiTrinh == 0, true, doiCa + giaiTrinh),
            new("E8051", chuaXn == 0, conHanXn, chuaXn),
            .. ds.Select(x => new DieuKienChotDto(x.Ma, x.SoLuong == 0, DoiSoatBangCong.MaChan.Contains(x.Ma), x.SoLuong)),
            new("W8055", !hanOT, false, hanOT ? 1 : 0),
            new("W7004", viecDo.ThieuGiayTo == 0, false, viecDo.ThieuGiayTo),
        ];
    }

    /// <summary>Kỳ (chưa có ⇒ kỳ ảo Id 0, trạng thái Mo, hạn tính theo tham số) và phạm vi bộ phận.</summary>
    private async Task<(KyLuong Ky, IReadOnlySet<int>? DsBp)> KyVaPhamViAsync(int nam, int thang, int? boPhanId, CancellationToken ct)
    {
        var dsBp = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.BangCongXem, ct);
        if (boPhanId is int id)
        {
            if (dsBp is not null && !dsBp.Contains(id))
                throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
            dsBp = new HashSet<int> { id };
        }
        var (tu, den) = KyDonTuService.Khoang(nam, thang);
        var ky = await kyLuong.TimAsync(nam, thang, ct) ?? new KyLuong
        {
            Nam = nam, Thang = thang, TuNgay = tu, DenNgay = den, HanXacNhanCong = await kyLuong.HanAsync(den, ct),
        };
        return (ky, dsBp);
    }

    private static SoLieuBangCong SoLieu(BangCong b) => new(b.CongChuan, b.CongThucTe, b.CongPhepNam, b.CongNghiBu,
        b.CongNghiLe, b.CongViecRiengCoLuong, b.CongKhongLuong, b.CongOmDauThaiSan, b.CongVangKhongPhep, b.TongPhutDiMuon,
        b.TongPhutVeSom, b.GioLamThucTe, b.GioDem, b.GioOT150, b.GioOT200, b.GioOT300, b.GioOTDem, b.GioOTPhatSinhChuaPhieu,
        b.SoNgayThieuCham);
}
