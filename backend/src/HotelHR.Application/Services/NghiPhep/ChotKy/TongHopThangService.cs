using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.ChotKy;

/// <summary>
/// Tổng hợp nghỉ & OT tháng theo NV (module-4/02 §8, FR-KY-02, BR-KY-04): đơn <c>DaDuyet</c> (ngày tách theo tháng) và
/// phiếu đã xác nhận giờ, cộng các bút toán nghỉ bù / thanh toán có ngày hiệu lực trong tháng. Quyền <c>DON.XEM</c> toàn KS.
/// </summary>
public interface ITongHopThangService
{
    Task<IReadOnlyList<DongTongHopThangDto>> TongHopAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default);
    Task<TepXuatDto> XuatAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default);
}

public sealed class TongHopThangService(IAppDbContext db, ICurrentUser user, KhoTepXuat kho) : ITongHopThangService
{
    public async Task<IReadOnlyList<DongTongHopThangDto>> TongHopAsync(int nam, int thang, int? boPhanId,
        CancellationToken ct = default)
    {
        KyDonTuService.DamBaoXemToanKs(user);
        var (tu, den) = KyDonTuService.Khoang(nam, thang);
        var nvQ = db.NhanVien.AsNoTracking().Where(n => boPhanId == null || n.BoPhanId == boPhanId).Select(n => n.Id);

        var ngayNghi = await db.DonNghiPhepNgay.AsNoTracking()
            .Where(x => x.DonTu.TrangThai == TrangThaiDon.DaDuyet && x.Ngay >= tu && x.Ngay <= den
                && nvQ.Contains(x.DonTu.NhanVienId))
            .Select(x => new { x.DonTu.NhanVienId, Ma = x.DonTu.LoaiNghiPhep!.Ma, x.SoNgay })
            .ToListAsync(ct);
        var doan = await db.PhieuOTPhanDoan.AsNoTracking()
            .Where(d => d.PhieuOT.TrangThai == TrangThaiDon.DaDuyet && d.PhieuOT.DaXacNhanGio
                && d.NgayLich >= tu && d.NgayLich <= den && nvQ.Contains(d.PhieuOT.NhanVienId))
            .Select(d => new { d.PhieuOT.NhanVienId, d.LoaiNgay, d.LaDem, d.SoGio, d.HeSo, d.PhieuOT.HinhThucBu })
            .ToListAsync(ct);
        var kyQdt = await db.KyPhepNam.AsNoTracking()
            .Where(k => k.KyLuongQuyDoi != null && k.KyLuongQuyDoi.Nam == nam && k.KyLuongQuyDoi.Thang == thang)
            .Select(k => k.Nam).ToListAsync(ct);
        var butToan = await db.SoDuNghi.AsNoTracking()
            .Where(x => nvQ.Contains(x.NhanVienId) && (
                (x.NgayHieuLuc >= tu && x.NgayHieuLuc <= den && (x.LoaiButToan == LoaiButToanNghi.QuyDoiOT
                    || x.LoaiButToan == LoaiButToanNghi.ChuyenTienHetHan || x.LoaiButToan == LoaiButToanNghi.ThanhToanNghiViec
                    || x.LoaiButToan == LoaiButToanNghi.QuyDoiTienPhepTon && x.MaNguon == null))
                || x.LoaiButToan == LoaiButToanNghi.QuyDoiTienPhepTon && x.MaNguon != null && x.NamPhep != null
                    && kyQdt.Contains(x.NamPhep.Value)))
            .Select(x => new { x.NhanVienId, x.LoaiQuy, x.LoaiButToan, x.SoLuong })
            .ToListAsync(ct);
        var thieu = await db.DonNghiPhep.AsNoTracking()
            .Where(d => (d.TrangThai == TrangThaiDon.DaDuyet || d.TrangThai == TrangThaiDon.ChoDuyet
                    || d.TrangThai == TrangThaiDon.ChoGMDuyet)
                && d.TuNgay <= den && d.DenNgay >= tu && d.TaiLieuId == null && nvQ.Contains(d.NhanVienId)
                && db.LoaiNghiPhep.Any(l => l.Id == d.LoaiNghiPhepId && l.CanGiayTo))
            .GroupBy(d => d.NhanVienId).Select(g => new { NhanVienId = g.Key, SoDon = g.Count() })
            .ToDictionaryAsync(x => x.NhanVienId, x => x.SoDon, ct);

        var ids = ngayNghi.Select(x => x.NhanVienId).Concat(doan.Select(x => x.NhanVienId))
            .Concat(butToan.Select(x => x.NhanVienId)).Concat(thieu.Keys).Distinct().ToList();
        var thuTu = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id))
            .OrderBy(n => n.MaNhanVien).Select(n => n.Id).ToListAsync(ct);

        return [.. thuTu.Select(id =>
        {
            var bt = butToan.Where(x => x.NhanVienId == id).ToList();
            decimal Tong(LoaiQuyNghi quy, LoaiButToanNghi loai) =>
                Math.Abs(bt.Where(x => x.LoaiQuy == quy && x.LoaiButToan == loai).Sum(x => x.SoLuong));
            var d = doan.Where(x => x.NhanVienId == id).ToList();
            return new DongTongHopThangDto(id,
                [.. ngayNghi.Where(x => x.NhanVienId == id).GroupBy(x => x.Ma).OrderBy(g => g.Key)
                    .Select(g => new SoLuongTheoMaDto(g.Key, g.Sum(x => x.SoNgay)))],
                [.. d.GroupBy(x => (x.LoaiNgay, x.LaDem)).OrderBy(g => g.Key.LoaiNgay).ThenBy(g => g.Key.LaDem)
                    .Select(g => new GioOTTheoLoaiDto(g.Key.LoaiNgay, g.Key.LaDem, g.Sum(x => x.SoGio),
                        g.Sum(x => Math.Round(x.SoGio * x.HeSo, 2))))],
                GioNghiBuQuyDoi: Tong(LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT),
                GioPhanChenh: d.Where(x => x.HinhThucBu == HinhThucBuOT.NghiBu)
                    .Sum(x => Math.Round(x.SoGio * Math.Max(0, x.HeSo - 1), 2)),
                GioHetHanChuyenTien: Tong(LoaiQuyNghi.NghiBu, LoaiButToanNghi.ChuyenTienHetHan),
                NgayPhepThanhToan: Tong(LoaiQuyNghi.PhepNam, LoaiButToanNghi.ThanhToanNghiViec),
                GioBuThanhToan: Tong(LoaiQuyNghi.NghiBu, LoaiButToanNghi.ThanhToanNghiViec),
                NgayPhepTonQuyDoi: Tong(LoaiQuyNghi.PhepNam, LoaiButToanNghi.QuyDoiTienPhepTon),
                ThieuGiayTo: thieu.GetValueOrDefault(id));
        })];
    }

    public async Task<TepXuatDto> XuatAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default)
    {
        var ds = await TongHopAsync(nam, thang, boPhanId, ct);
        var ids = ds.Select(d => d.NhanVienId).ToList();
        var nv = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, n => (n.MaNhanVien, n.HoTen), ct);
        var maNghi = ds.SelectMany(d => d.NgayNghiTheoLoai.Select(x => x.Ma)).Distinct().Order().ToList();
        var loaiOT = ds.SelectMany(d => d.GioOT.Select(x => (x.LoaiNgay, x.LaDem))).Distinct()
            .OrderBy(x => x.LoaiNgay).ThenBy(x => x.LaDem).ToList();
        static string S(decimal v) => v == 0 ? "" : v.ToString("0.##", CultureInfo.InvariantCulture);
        IReadOnlyList<string> tieuDe = [
            "Mã NV", "Họ tên", .. maNghi.Select(m => $"Nghỉ {m} (ngày)"),
            .. loaiOT.Select(x => $"OT {TenLoai(x.LoaiNgay)}{(x.LaDem ? " đêm" : "")} (giờ)"),
            "Giờ OT quy đổi", "Bù quy đổi (giờ)", "Phần chênh (giờ)", "Bù hết hạn (giờ)", "Phép thanh toán NV (ngày)",
            "Bù thanh toán NV (giờ)", "Phép tồn quy đổi (ngày)", "Đơn thiếu giấy tờ"];
        var bytes = XlsxDonGian.Tao($"TongHop{thang:D2}-{nam}", tieuDe, ds.Select(d => (IReadOnlyList<string?>)[
            nv[d.NhanVienId].MaNhanVien, nv[d.NhanVienId].HoTen,
            .. maNghi.Select(m => S(d.NgayNghiTheoLoai.Where(x => x.Ma == m).Sum(x => x.SoLuong))),
            .. loaiOT.Select(k => S(d.GioOT.Where(x => x.LoaiNgay == k.LoaiNgay && x.LaDem == k.LaDem).Sum(x => x.SoGio))),
            S(d.GioOT.Sum(x => x.GioQuyDoi)), S(d.GioNghiBuQuyDoi), S(d.GioPhanChenh), S(d.GioHetHanChuyenTien),
            S(d.NgayPhepThanhToan), S(d.GioBuThanhToan), S(d.NgayPhepTonQuyDoi),
            d.ThieuGiayTo == 0 ? "" : d.ThieuGiayTo.ToString(CultureInfo.InvariantCulture)]));
        var nguoi = user.Id ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Chưa đăng nhập.");
        return kho.Luu(nguoi, $"TongHopNghiOT_{nam}-{thang:D2}.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    private static string TenLoai(LoaiOT loai) => loai switch
    {
        LoaiOT.NgayThuong => "ngày thường",
        LoaiOT.NgayNghiTuan => "nghỉ tuần",
        _ => "lễ",
    };
}
