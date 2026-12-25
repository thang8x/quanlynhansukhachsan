using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.NghiBu;

/// <summary>
/// Quỹ nghỉ bù (module-4/02 §3.1, §6, §9 bước 5–6): quy đổi giờ OT, đảo khi hủy phiếu, dự kiến, cộng lễ trùng nghỉ tuần,
/// chuyển tiền phần hết hạn. Hàm ghi theo phiếu chỉ thêm bút toán – người gọi lưu trong giao dịch đã khóa NV.
/// </summary>
public interface INghiBuService
{
    /// <summary>Phiếu chọn nghỉ bù vừa xác nhận giờ ⇒ <c>QuyDoiOT</c> (+) = giờ công nhận × hệ số, hạn = NgayOT + n tháng.</summary>
    Task GhiQuyDoiOTAsync(PhieuOT phieu, CancellationToken ct = default);
    /// <summary>Hủy phiếu đã quy đổi: nguồn đã bị tiêu / tạm giữ / hết hạn ⇒ E7020; còn nguyên ⇒ <c>DieuChinh</c> (−) đảo nguồn.</summary>
    Task DaoQuyDoiOTAsync(PhieuOT phieu, DateOnly ngayDao, CancellationToken ct = default);
    /// <summary>Σ giờ phiếu DaDuyet chọn nghỉ bù chưa xác nhận × hệ số (hiển thị, không ghi sổ).</summary>
    Task<IReadOnlyDictionary<int, decimal>> DuKienAsync(IReadOnlyCollection<int> nhanVienIds, CancellationToken ct = default);
    /// <summary>Job bước 5: lễ theo luật ≤ hôm nay trùng ngày nghỉ tuần của NV Xoay ca ⇒ +8h, khóa <c>LE:{ngày}</c>.</summary>
    Task<int> CongLeTrungNghiTuanAsync(DateOnly homNay, CancellationToken ct = default);
    /// <summary>Job bước 6: nguồn có hạn &lt; hôm nay còn lại &gt; 0 ⇒ <c>ChuyenTienHetHan</c>, khóa <c>HH:{id}</c>.</summary>
    Task<int> ChuyenTienHetHanAsync(DateOnly homNay, CancellationToken ct = default);
}

public sealed class NghiBuService(IAppDbContext db, ISoDuNghiService soDu, IThamSoService thamSo) : INghiBuService
{
    public static string MaNguonOT(int phieuId) => $"OT:{phieuId.ToString(CultureInfo.InvariantCulture)}";
    public static string MaNguonLe(DateOnly ngay) => $"LE:{ngay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
    public static string MaNguonHetHan(int butToanId) => $"HH:{butToanId.ToString(CultureInfo.InvariantCulture)}";

    public async Task GhiQuyDoiOTAsync(PhieuOT phieu, CancellationToken ct = default)
    {
        if (phieu.HinhThucBu != HinhThucBuOT.NghiBu || !phieu.DaXacNhanGio) return;
        var heSo = await thamSo.LaySoThapPhanAsync(MaThamSo.NghiBuHeSoQuyDoi, phieu.NgayOT, ct);
        var thang = await thamSo.LaySoNguyenAsync(MaThamSo.NghiBuHanThang, phieu.NgayOT, ct);
        var gio = Math.Round((phieu.GioCongNhan ?? phieu.SoGio) * heSo, 2);
        if (gio <= 0) return;
        await soDu.GhiNeuChuaCoAsync(new SoDuNghi
        {
            NhanVienId = phieu.NhanVienId, LoaiQuy = LoaiQuyNghi.NghiBu, LoaiButToan = LoaiButToanNghi.QuyDoiOT,
            SoLuong = gio, NgayHieuLuc = phieu.NgayOT, NgayHetHan = phieu.NgayOT.AddMonths(thang), DonTuId = phieu.Id,
            MaNguon = MaNguonOT(phieu.Id), GhiChu = "Quy đổi giờ OT sang nghỉ bù",
        }, ct);
    }

    public async Task DaoQuyDoiOTAsync(PhieuOT phieu, DateOnly ngayDao, CancellationToken ct = default)
    {
        var ma = MaNguonOT(phieu.Id);
        var goc = await db.SoDuNghi.FirstOrDefaultAsync(x => x.NhanVienId == phieu.NhanVienId && x.MaNguon == ma, ct);
        if (goc is null) return;
        var nguon = await soDu.NguonNghiBuAsync(phieu.NhanVienId, ct: ct);
        var conLai = nguon.FirstOrDefault(n => n.ButToanId == goc.Id)?.ConLai ?? 0m;
        if (conLai < goc.SoLuong)
            throw new LoiNghiepVuException(MaLoiNghiPhep.NghiBuDaSuDung, "Giờ nghỉ bù quy đổi từ phiếu đã được sử dụng.",
                [(goc.SoLuong - conLai).ToString(CultureInfo.InvariantCulture)]);
        db.SoDuNghi.Add(new SoDuNghi
        {
            NhanVienId = phieu.NhanVienId, LoaiQuy = LoaiQuyNghi.NghiBu, LoaiButToan = LoaiButToanNghi.DieuChinh,
            SoLuong = -goc.SoLuong, NgayHieuLuc = ngayDao < goc.NgayHieuLuc ? goc.NgayHieuLuc : ngayDao,
            DonTuId = phieu.Id, ButToanGocId = goc.Id, GhiChu = "Hủy phiếu OT đã quy đổi nghỉ bù",
        });
    }

    public async Task<IReadOnlyDictionary<int, decimal>> DuKienAsync(IReadOnlyCollection<int> nhanVienIds,
        CancellationToken ct = default)
    {
        var ids = nhanVienIds.Distinct().ToList();
        if (ids.Count == 0) return new Dictionary<int, decimal>();
        var ds = await db.PhieuOT.AsNoTracking()
            .Where(p => ids.Contains(p.NhanVienId) && p.TrangThai == TrangThaiDon.DaDuyet && !p.DaXacNhanGio
                && p.HinhThucBu == HinhThucBuOT.NghiBu)
            .Select(p => new { p.NhanVienId, p.NgayOT, p.SoGio })
            .ToListAsync(ct);
        var heSo = new Dictionary<DateOnly, decimal>();
        foreach (var ngay in ds.Select(x => x.NgayOT).Distinct())
            heSo[ngay] = await thamSo.LaySoThapPhanAsync(MaThamSo.NghiBuHeSoQuyDoi, ngay, ct);
        return ds.GroupBy(x => x.NhanVienId)
            .ToDictionary(g => g.Key, g => Math.Round(g.Sum(x => x.SoGio * heSo[x.NgayOT]), 2));
    }

    public async Task<int> CongLeTrungNghiTuanAsync(DateOnly homNay, CancellationToken ct = default)
    {
        var thang = await thamSo.LaySoNguyenAsync(MaThamSo.NghiBuHanThang, homNay, ct);
        // Chỉ lễ mà phần cộng còn hạn tại hôm nay (chạy bù ngày bỏ lỡ; lễ cũ đã quá hạn không cộng rồi chuyển tiền ngay).
        var tuNgay = homNay.AddMonths(-thang);
        var dsLe = await db.NgayLe.AsNoTracking()
            .Where(l => l.Loai == LoaiNgayLe.TheoLuat && l.Ngay <= homNay && l.Ngay >= tuNgay)
            .Select(l => new { l.Ngay, l.Ten }).ToListAsync(ct);
        var soMoi = 0;
        foreach (var le in dsLe.OrderBy(l => l.Ngay))
        {
            var gio = await thamSo.LaySoThapPhanAsync(MaThamSo.NghiBuLeTrungGio, le.Ngay, ct);
            var han = le.Ngay.AddMonths(await thamSo.LaySoNguyenAsync(MaThamSo.NghiBuHanThang, le.Ngay, ct));
            var dsNv = await db.NhanVien.AsNoTracking()
                .Where(n => n.NhomLaoDong == NhomLaoDong.XoayCa && n.NgayVaoLam <= le.Ngay
                    && (n.NgayNghiViec == null || n.NgayNghiViec >= le.Ngay))
                .Select(n => new
                {
                    n.Id, n.NgayVaoLam, n.NgayNghiViec,
                    KhaiBao = db.NgayNghiTuanKhaiBao.Where(k => k.NhanVienId == n.Id && k.Ngay == le.Ngay)
                        .Select(k => (bool?)k.LaNgayNghi).FirstOrDefault(),
                })
                .ToListAsync(ct);
            var ma = MaNguonLe(le.Ngay);
            foreach (var nv in dsNv.Where(n => LichQuyUoc.PhanLoai(NhomLaoDong.XoayCa, n.NgayVaoLam, n.NgayNghiViec,
                         le.Ngay, null, n.KhaiBao) == LoaiNgayLich.NghiTuan))
            {
                var moi = await db.TrongTransactionAsync(async c =>
                {
                    await soDu.KhoaNhanVienAsync(nv.Id, c);
                    var ghi = await soDu.GhiNeuChuaCoAsync(new SoDuNghi
                    {
                        NhanVienId = nv.Id, LoaiQuy = LoaiQuyNghi.NghiBu, LoaiButToan = LoaiButToanNghi.QuyDoiOT,
                        SoLuong = gio, NgayHieuLuc = le.Ngay, NgayHetHan = han, MaNguon = ma,
                        GhiChu = $"Lễ {le.Ten} trùng ngày nghỉ tuần",
                    }, c);
                    if (ghi) await db.SaveChangesAsync(c);
                    return ghi;
                }, ct);
                if (moi) soMoi++;
            }
        }
        return soMoi;
    }

    public async Task<int> ChuyenTienHetHanAsync(DateOnly homNay, CancellationToken ct = default)
    {
        var nvIds = await db.SoDuNghi.AsNoTracking()
            .Where(x => x.LoaiQuy == LoaiQuyNghi.NghiBu && x.ButToanGocId == null && x.SoLuong > 0
                && x.NgayHetHan != null && x.NgayHetHan < homNay)
            .Select(x => x.NhanVienId).Distinct().ToListAsync(ct);
        var khoaChot = await db.KhoangDaChotAsync(homNay.AddYears(-2), homNay, ct);
        var soMoi = 0;
        foreach (var nvId in nvIds)
        {
            soMoi += await db.TrongTransactionAsync(async c =>
            {
                await soDu.KhoaNhanVienAsync(nvId, c);
                var dem = 0;
                foreach (var n in (await soDu.NguonNghiBuAsync(nvId, ct: c)).Where(n => n.HanDung < homNay))
                {
                    var ngay = n.HanDung.AddDays(1);
                    if (khoaChot.ThuocKhoang(ngay)) ngay = homNay; // kỳ của ngày hết hạn đã chốt ⇒ ghi vào hôm nay
                    if (await soDu.GhiNeuChuaCoAsync(new SoDuNghi
                        {
                            NhanVienId = nvId, LoaiQuy = LoaiQuyNghi.NghiBu, LoaiButToan = LoaiButToanNghi.ChuyenTienHetHan,
                            SoLuong = -n.ConLai, NgayHieuLuc = ngay, ButToanGocId = n.ButToanId,
                            DonTuId = n.DonTuId, MaNguon = MaNguonHetHan(n.ButToanId), GhiChu = "Nghỉ bù hết hạn – chuyển trả tiền",
                        }, c))
                        dem++;
                }
                if (dem > 0) await db.SaveChangesAsync(c);
                return dem;
            }, ct);
        }
        return soMoi;
    }
}
