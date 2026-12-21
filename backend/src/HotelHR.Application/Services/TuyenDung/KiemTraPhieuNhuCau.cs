using HotelHR.Application.Common;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Kiểm tra và gán nội dung phiếu nhu cầu (FR-TD-01, BR-06, BR-08, BR-19; module-2/01 §5.2).</summary>
public sealed class KiemTraPhieuNhuCau(
    IAppDbContext db, IPhamViDuLieuService phamVi, IChucDanhService chucDanh, IDanhMucService danhMuc,
    IBoPhanService boPhan)
{
    public const int SoLuongToiDa = 50;
    private const int DoDaiMoTa = 4000;
    private const int DoDaiYeuCau = 500;

    /// <summary>Bộ phận nằm trong phạm vi <c>TUYEN_DUNG.DE_XUAT</c> của người dùng (TBP: bộ phận mình + con).</summary>
    public async Task<bool> TrongPhamViDeXuatAsync(int boPhanId, CancellationToken ct) =>
        await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.TuyenDungDeXuat, ct) is not { } ds || ds.Contains(boPhanId);

    public async Task DamBaoTrongPhamViDeXuatAsync(int boPhanId, CancellationToken ct)
    {
        if (!await TrongPhamViDeXuatAsync(boPhanId, ct))
            throw new LoiNghiepVuException(MaLoiTuyenDung.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    public async Task GanAsync(PhieuNhuCauTuyenDung p, ThongTinPhieuNhuCauLenh l, CancellationToken ct)
    {
        await DamBaoTrongPhamViDeXuatAsync(l.BoPhanId, ct);
        if (!await db.BoPhan.AnyAsync(b => b.Id == l.BoPhanId && b.DangHoatDong, ct))
            throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận đã ngừng hoạt động.");
        if (l.ChucDanhId != p.ChucDanhId || l.BoPhanId != p.BoPhanId)
        {
            if (!await db.ChucDanh.AnyAsync(c => c.Id == l.ChucDanhId && c.DangHoatDong, ct))
                throw new LoiNghiepVuException("CHUC_DANH_KHONG_TON_TAI", "Chức danh không tồn tại.");
            await chucDanh.KiemTraThuocBoPhanAsync(l.ChucDanhId, l.BoPhanId, ct);
        }
        if (l.CapBacId is int cb && !await db.CapBac.AnyAsync(c => c.Id == cb, ct))
            throw new LoiNghiepVuException("CAP_BAC_KHONG_TON_TAI", "Cấp bậc không tồn tại.");
        if (l.SoLuong is < 1 or > SoLuongToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Số lượng phải từ 1 đến {SoLuongToiDa}.");
        await danhMuc.KiemTraThuocLoaiAsync(l.TrinhDoToiThieuId, MaLoaiDanhMuc.TrinhDoHocVan, p.TrinhDoToiThieuId, ct);
        KiemTraLuong(l.LuongDuKienTu, l.LuongDuKienDen);

        p.BoPhanId = l.BoPhanId;
        p.ChucDanhId = l.ChucDanhId;
        p.CapBacId = l.CapBacId;
        p.SoLuong = l.SoLuong;
        p.LoaiHinhLamViec = l.LoaiHinhLamViec;
        p.NhomLaoDong = l.NhomLaoDong;
        p.LyDo = l.LyDo;
        await GanLyDoAsync(p, l, ct);
        p.MoTaCongViec = KiemTra.BatBuoc(l.MoTaCongViec, "mô tả công việc", DoDaiMoTa);
        p.TrinhDoToiThieuId = l.TrinhDoToiThieuId;
        p.YeuCauKinhNghiem = KiemTra.TuyChon(l.YeuCauKinhNghiem, "yêu cầu kinh nghiệm", DoDaiYeuCau);
        p.YeuCauNgoaiNgu = KiemTra.TuyChon(l.YeuCauNgoaiNgu, "yêu cầu ngoại ngữ", DoDaiYeuCau);
        p.YeuCauChungChi = KiemTra.TuyChon(l.YeuCauChungChi, "yêu cầu chứng chỉ", DoDaiYeuCau);
        p.LuongDuKienTu = l.LuongDuKienTu;
        p.LuongDuKienDen = l.LuongDuKienDen;
        if (l.NgayCanCo < p.NgayLap)
            throw new LoiNghiepVuException(MaLoiTuyenDung.KhoangNgay, "Ngày cần có người phải từ ngày lập phiếu trở đi.");
        p.NgayCanCo = l.NgayCanCo;
    }

    /// <summary>BR-19: thay thế ⇒ bắt buộc NV được thay (thuộc bộ phận hoặc bộ phận con); thời vụ ⇒ bắt buộc khoảng thời gian.</summary>
    private async Task GanLyDoAsync(PhieuNhuCauTuyenDung p, ThongTinPhieuNhuCauLenh l, CancellationToken ct)
    {
        p.NhanVienThayTheId = null;
        p.ThoiVuTuNgay = null;
        p.ThoiVuDenNgay = null;
        if (l.LyDo == LyDoTuyenDung.ThayThe)
        {
            if (l.NhanVienThayTheId is not int nvId)
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng chọn nhân viên được thay thế.");
            var boPhanCon = CayBoPhan.HauDueVaChinhNo(l.BoPhanId, await boPhan.BangChaAsync(ct));
            if (!await db.NhanVien.AnyAsync(n => n.Id == nvId && boPhanCon.Contains(n.BoPhanId), ct))
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Nhân viên được thay thế không thuộc bộ phận đã chọn.");
            p.NhanVienThayTheId = nvId;
        }
        else if (l.LyDo == LyDoTuyenDung.ThoiVu)
        {
            if (l.ThoiVuTuNgay is not { } tu || l.ThoiVuDenNgay is not { } den)
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập thời gian thời vụ (từ – đến).");
            if (den < tu)
                throw new LoiNghiepVuException(MaLoiTuyenDung.KhoangNgay, "Ngày kết thúc phải sau ngày bắt đầu.");
            p.ThoiVuTuNgay = tu;
            p.ThoiVuDenNgay = den;
        }
    }

    private static void KiemTraLuong(decimal? tu, decimal? den)
    {
        if (tu < 0 || den < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Lương dự kiến không được âm.");
        if (tu is { } a && den is { } b && a > b)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Lương dự kiến từ phải nhỏ hơn hoặc bằng lương đến.");
    }
}
