using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.PhuLuc;

/// <summary>
/// Phụ lục sinh từ QĐ thay đổi lương / bổ nhiệm / miễn nhiệm / điều chuyển (FR-PL-04, Q-3D-01 – analyze/tich-hop
/// API-TH-001…004). Kiểm khi lập / sửa QĐ; sinh phụ lục <c>ChoKy</c> khi ký QĐ (cùng giao dịch, chưa lưu).
/// </summary>
public sealed class PhuLucTuQuyetDinh(IAppDbContext db, KiemTraPhuLuc kiemTra, SinhPhuLuc sinh)
{
    public static bool CoTheSinh(LoaiQuyetDinh loai) => loai is LoaiQuyetDinh.ThayDoiLuong or LoaiQuyetDinh.BoNhiem
        or LoaiQuyetDinh.MienNhiem or LoaiQuyetDinh.DieuChuyen;

    /// <summary>Kiểm nội dung lương của QĐ (lập / sửa / ký). Trả HĐ + nội dung phụ lục chuẩn hóa; null = không sinh.</summary>
    public async Task<(HopDong Hd, PhuLucLenh Lenh)?> KiemTraAsync(
        QuyetDinhNhanSu qd, IReadOnlyList<PhuCapLenh> phuCap, CancellationToken ct)
    {
        if (!CoTheSinh(qd.Loai)) return null;
        var coLuong = qd.LuongCoBanMoi is not null || qd.LuongHieuQuaMoi is not null || qd.LuongDongBaoHiemMoi is not null
            || phuCap.Count > 0;
        var ngay = qd.NgayHieuLuc;
        var hd = await db.HopDong.Where(h => h.NhanVienId == qd.NhanVienId
                && (h.TrangThai == TrangThaiHopDong.HieuLuc || h.TrangThai == TrangThaiHopDong.DaKy)
                && h.NgayHieuLuc <= ngay && (h.NgayHetHan == null || h.NgayHetHan >= ngay))
            .OrderByDescending(h => h.NgayHieuLuc).FirstOrDefaultAsync(ct);
        if (hd is null)
        {
            if (coLuong || qd.Loai == LoaiQuyetDinh.ThayDoiLuong)
                throw new LoiNghiepVuException(MaLoiHopDong.NhanVienChuaCoHopDong,
                    "Nhân viên chưa có hợp đồng hiệu lực tại ngày hiệu lực quyết định.");
            return null; // điều chuyển / bổ nhiệm không có HĐ: giữ hành vi M2
        }
        var lenh = new PhuLucLenh(qd.NgayKy ?? ngay, ngay, qd.LuongCoBanMoi, qd.LuongHieuQuaMoi, qd.LuongDongBaoHiemMoi,
            phuCap, null, qd.Loai == LoaiQuyetDinh.DieuChuyen ? qd.ChucDanhMoiId : null);
        if (!coLuong && lenh.ChucDanhMoiId is null) return null;
        try
        {
            var (_, chuan) = await kiemTra.KiemTraAsync(hd, null, lenh, ct);
            return (hd, chuan);
        }
        catch (LoiNghiepVuException ex) when (ex.Ma == MaLoiHopDong.PhuLucKhongCoThayDoi
                                              && qd.Loai != LoaiQuyetDinh.ThayDoiLuong)
        {
            return null; // điều chuyển giữ nguyên chức danh / lương ⇒ không sinh phụ lục
        }
    }

    /// <summary>Gọi khi ký QĐ (Q-3D-01 "khi ký"): sinh phụ lục chờ ký, liên kết hai chiều. Không lưu.</summary>
    public async Task SinhKhiKyAsync(QuyetDinhNhanSu qd, CancellationToken ct)
    {
        var phuCap = await db.QuyetDinhPhuCap.AsNoTracking().Where(p => p.QuyetDinhId == qd.Id)
            .Select(p => new PhuCapLenh(p.LoaiPhuCapId, p.SoTienMoi, p.TyLeMoi)).ToListAsync(ct);
        if (qd.Loai == LoaiQuyetDinh.ThayDoiLuong || phuCap.Count > 0 || qd.LuongCoBanMoi is not null
            || qd.LuongHieuQuaMoi is not null || qd.LuongDongBaoHiemMoi is not null || qd.Loai == LoaiQuyetDinh.DieuChuyen)
        {
            if (await KiemTraAsync(qd, phuCap, ct) is not var (hd, lenh)) return;
            var pl = await sinh.ThemAsync(hd, lenh with { NoiDung = $"Theo QĐ {qd.SoQuyetDinh}" },
                TrangThaiHopDong.ChoKy, NguonTaoHopDong.QuyetDinh, qd.Id, ct, luu: false);
            qd.PhuLucHopDong = pl;
        }
    }
}
