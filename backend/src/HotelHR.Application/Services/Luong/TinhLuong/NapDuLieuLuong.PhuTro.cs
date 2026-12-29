using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong.TinhLuong;

public sealed partial class NapDuLieuLuong
{
    /// <summary>Một dòng <c>vw_LuongApDung</c> chưa cắt theo kỳ.</summary>
    private sealed record DoanGoc(int NhanVienId, int HopDongId, DateOnly TuNgay, DateOnly? TuNgayKeTiep, DateOnly? NgayKetThucHopDong,
        decimal LuongCoBan, decimal LuongHieuQua, decimal LuongDongBaoHiem, HinhThucTraLuong HinhThucTraLuong, int ChucDanhId);

    /// <summary>
    /// Bút toán thanh toán nghỉ của kỳ – cùng điều kiện M5 <c>TongHopThangService</c> (số lượng âm ⇒ lấy trị tuyệt đối):
    /// thanh toán nghỉ việc / chuyển tiền hết hạn / quy đổi phép tồn thủ công trong kỳ, hoặc quy đổi phép tồn
    /// của năm phép có <c>KyPhepNam.KyLuongQuyDoiId</c> = kỳ này.
    /// </summary>
    private async Task<Dictionary<int, ThanhToanNghiTinh>> NapThanhToanNghiAsync(int kyId, DateOnly tu, DateOnly den, CancellationToken ct)
    {
        var namQuyDoi = await db.KyPhepNam.AsNoTracking().Where(k => k.KyLuongQuyDoiId == kyId).Select(k => k.Nam).ToListAsync(ct);
        var butToan = await db.SoDuNghi.AsNoTracking()
            .Where(x => x.NgayHieuLuc >= tu && x.NgayHieuLuc <= den
                    && (x.LoaiButToan == LoaiButToanNghi.ChuyenTienHetHan || x.LoaiButToan == LoaiButToanNghi.ThanhToanNghiViec
                        || x.LoaiButToan == LoaiButToanNghi.QuyDoiTienPhepTon && x.MaNguon == null)
                || x.LoaiButToan == LoaiButToanNghi.QuyDoiTienPhepTon && x.MaNguon != null && x.NamPhep != null
                    && namQuyDoi.Contains(x.NamPhep.Value))
            .Select(x => new { x.NhanVienId, x.LoaiQuy, x.LoaiButToan, x.SoLuong })
            .ToListAsync(ct);

        return butToan.GroupBy(x => x.NhanVienId).ToDictionary(g => g.Key, g =>
        {
            decimal Tong(LoaiQuyNghi quy, LoaiButToanNghi loai) =>
                Math.Abs(g.Where(x => x.LoaiQuy == quy && x.LoaiButToan == loai).Sum(x => x.SoLuong));
            return new ThanhToanNghiTinh(
                Tong(LoaiQuyNghi.PhepNam, LoaiButToanNghi.ThanhToanNghiViec),
                Tong(LoaiQuyNghi.NghiBu, LoaiButToanNghi.ThanhToanNghiViec),
                Tong(LoaiQuyNghi.NghiBu, LoaiButToanNghi.ChuyenTienHetHan),
                Tong(LoaiQuyNghi.PhepNam, LoaiButToanNghi.QuyDoiTienPhepTon));
        });
    }

    /// <summary>
    /// Cắt đoạn lương theo kỳ: [max(TuNgay, đầu kỳ), min(TuNgayKeTiep − 1, ngày kết thúc HĐ, cuối kỳ)].
    /// Không có đoạn nào giao kỳ (NV đã nghỉ chỉ có thanh toán) ⇒ lấy đoạn mới nhất để có đơn giá.
    /// </summary>
    private static List<DoanLuongTinh> CatDoan(IEnumerable<DoanGoc> doan, IEnumerable<HopDongTinh> hopDong, DateOnly tu, DateOnly den)
    {
        var hdIds = hopDong.Select(h => h.Id).ToHashSet();
        var ds = doan.Where(o => hdIds.Contains(o.HopDongId)).Select(o =>
        {
            var ketThuc = new[] { o.TuNgayKeTiep?.AddDays(-1), o.NgayKetThucHopDong }.Where(x => x.HasValue).Select(x => x!.Value)
                .DefaultIfEmpty(DateOnly.MaxValue).Min();
            return new DoanLuongTinh(o.TuNgay, ketThuc, o.LuongCoBan, o.LuongHieuQua, o.LuongDongBaoHiem, o.HinhThucTraLuong, o.ChucDanhId);
        }).OrderBy(x => x.TuNgay).ToList();

        var trongKy = ds.Where(x => x.TuNgay <= den && x.DenNgay >= tu)
            .Select(x => x with { TuNgay = x.TuNgay < tu ? tu : x.TuNgay, DenNgay = x.DenNgay > den ? den : x.DenNgay })
            .ToList();
        return trongKy.Count > 0 ? trongKy : ds.Count > 0 ? [ds[^1]] : [];
    }
}
