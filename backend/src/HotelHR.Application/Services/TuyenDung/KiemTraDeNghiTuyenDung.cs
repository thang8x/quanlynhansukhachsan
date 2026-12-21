using HotelHR.Application.Common;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Kiểm tra / gán đề nghị và tính cần GM duyệt (FR-TD-08/09, BR-06, BR-23).</summary>
public sealed class KiemTraDeNghiTuyenDung(IAppDbContext db, IChucDanhService chucDanh, TimeProvider time)
{
    /// <summary>Lương thử việc tối thiểu 85% lương chính thức (BLLĐ 2019 Điều 26).</summary>
    public const decimal TyLeLuongThuViecToiThieu = 0.85m;
    private const int DoDaiGhiChu = 1000;

    public async Task GanAsync(DeNghiTuyenDung d, ThongTinDeNghiLenh l, CancellationToken ct)
    {
        var cd = await db.ChucDanh.AsNoTracking().FirstOrDefaultAsync(c => c.Id == l.ChucDanhId && c.DangHoatDong, ct)
            ?? throw new LoiNghiepVuException("CHUC_DANH_KHONG_TON_TAI", "Chức danh không tồn tại.");
        if (!await db.BoPhan.AnyAsync(b => b.Id == l.BoPhanId && b.DangHoatDong, ct))
            throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận đã ngừng hoạt động.");
        await chucDanh.KiemTraThuocBoPhanAsync(l.ChucDanhId, l.BoPhanId, ct);
        if (l.CapBacId is int cb && !await db.CapBac.AnyAsync(c => c.Id == cb, ct))
            throw new LoiNghiepVuException("CAP_BAC_KHONG_TON_TAI", "Cấp bậc không tồn tại.");

        if (l.LuongThuViec < 0 || l.LuongChinhThuc <= 0 || l.LuongThuViec > l.LuongChinhThuc)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Lương chính thức phải lớn hơn 0 và không nhỏ hơn lương thử việc.");
        if (l.SoNgayThuViec > 0 && l.LuongThuViec < l.LuongChinhThuc * TyLeLuongThuViecToiThieu)
            throw new LoiNghiepVuException(MaLoiTuyenDung.LuongThuViecDuoi85, "Lương thử việc phải ≥ 85% lương chính thức.");
        if (l.SoNgayThuViec < 0 || l.SoNgayThuViec > ThoiHanThuViec.SoNgayToiDa(cd.TrinhDoYeuCau))
            throw new LoiNghiepVuException(MaLoiTuyenDung.ThuViecVuotThoiHan, "Thời gian thử việc vượt mức cho phép của chức danh.");
        var homNay = time.HomNay();
        if (l.HanPhanHoi < homNay || l.NgayVaoLamDuKien < homNay)
            throw new LoiNghiepVuException(MaLoiTuyenDung.KhoangNgay, "Hạn phản hồi và ngày vào làm dự kiến phải từ hôm nay trở đi.");

        d.BoPhanId = l.BoPhanId;
        d.ChucDanhId = l.ChucDanhId;
        d.CapBacId = l.CapBacId;
        d.LoaiHinhLamViec = l.LoaiHinhLamViec;
        d.NhomLaoDong = l.NhomLaoDong;
        d.LuongThuViec = l.LuongThuViec;
        d.LuongChinhThuc = l.LuongChinhThuc;
        d.SoNgayThuViec = l.SoNgayThuViec;
        d.NgayVaoLamDuKien = l.NgayVaoLamDuKien;
        d.HanPhanHoi = l.HanPhanHoi;
        d.GhiChu = KiemTra.TuyChon(l.GhiChu, "ghi chú", DoDaiGhiChu);
        await TinhCanDuyetAsync(d, ct);
    }

    /// <summary>
    /// BR-23: cần GM duyệt khi lương chính thức ngoài khung cấp bậc đã cấu hình (khung 0–0 = chưa cấu hình ⇒ bỏ qua, BR-07)
    /// hoặc vượt lương dự kiến "đến" của phiếu. Tính lại mỗi lần lưu và khi gửi.
    /// </summary>
    public async Task TinhCanDuyetAsync(DeNghiTuyenDung d, CancellationToken ct)
    {
        var lyDo = new List<string>();
        if (d.CapBacId is int cb
            && await db.CapBac.AsNoTracking().Where(c => c.Id == cb).Select(c => new { c.LuongToiThieu, c.LuongToiDa })
                .FirstOrDefaultAsync(ct) is { } khung
            && !(khung.LuongToiThieu == 0 && khung.LuongToiDa == 0)
            && (d.LuongChinhThuc < khung.LuongToiThieu || d.LuongChinhThuc > khung.LuongToiDa))
            lyDo.Add(LyDoCanDuyetDeNghi.NgoaiKhungCapBac);
        var luongDen = await db.HoSoTuyenDung.Where(h => h.Id == d.HoSoTuyenDungId)
            .Select(h => h.PhieuNhuCauTuyenDung.LuongDuKienDen).FirstOrDefaultAsync(ct);
        if (luongDen is { } den && d.LuongChinhThuc > den)
            lyDo.Add(LyDoCanDuyetDeNghi.VuotLuongDuKien);
        d.CanDuyet = lyDo.Count > 0;
        d.LyDoCanDuyet = d.CanDuyet ? string.Join(',', lyDo) : null;
    }
}
