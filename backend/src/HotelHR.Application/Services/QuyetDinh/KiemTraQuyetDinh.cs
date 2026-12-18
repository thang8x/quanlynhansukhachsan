using HotelHR.Application.Common;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.QuyetDinh;

/// <summary>
/// Gán nội dung QĐ theo loại và kiểm tra (FR-QD-02, BR-14/16; 04 §7): trường thiếu ⇒ <c>THIEU_THONG_TIN_QUYET_DINH</c>
/// kèm tên trường; trường không thuộc loại ⇒ bỏ (null). Dùng chung cho lập, sửa và tiện ích điều chuyển / nghỉ việc.
/// </summary>
public sealed class KiemTraQuyetDinh(
    IAppDbContext db, IChucDanhService chucDanh, IDanhMucService danhMuc, TimeProvider time)
{
    public const int DoDaiSo = 50;
    public const int DoDaiNoiDung = 4000;
    public const int DoDaiNguoiKy = 200;
    public const int DoDaiLyDo = 1000;

    public async Task GanAsync(QuyetDinhNhanSu qd, NhanVien nv, ThongTinQuyetDinhLenh l, CancellationToken ct)
    {
        if (qd.Loai == LoaiQuyetDinh.ThayDoiLuong)
            throw new LoiNghiepVuException(MaLoiQuyetDinh.LoaiChuaHoTro,
                "Quyết định thay đổi lương sẽ hỗ trợ cùng phân hệ Hợp đồng (M3).");
        if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw new LoiNghiepVuException(MaLoiQuyetDinh.NhanVienDaNghiViec, "Nhân viên đã nghỉ việc.");
        if (l.NgayHetHieuLuc is { } het && het < l.NgayHieuLuc)
            throw new LoiNghiepVuException(MaLoiQuyetDinh.KhoangNgay, "Ngày hết hiệu lực phải sau ngày hiệu lực.");

        qd.NgayHieuLuc = l.NgayHieuLuc;
        qd.NgayHetHieuLuc = l.NgayHetHieuLuc;
        qd.NoiDung = KiemTra.TuyChon(l.NoiDung, "nội dung", DoDaiNoiDung);
        qd.SoQuyetDinh = await SoQuyetDinhAsync(l.SoQuyetDinh, qd.Id, batBuoc: false, ct);
        var lyDoCu = qd.LyDoNghiViecId; // mục danh mục đã ngừng vẫn giữ được nếu là giá trị cũ (BR-08)
        qd.BoPhanMoiId = qd.ChucDanhMoiId = qd.CapBacMoiId = qd.ChucVuId = qd.LyDoNghiViecId = null;
        qd.NhomLaoDongMoi = null;
        qd.LaKiemNhiem = false;
        qd.SoTien = null;

        var thieu = new List<string>();
        switch (qd.Loai)
        {
            case LoaiQuyetDinh.TiepNhan or LoaiQuyetDinh.DieuChuyen:
                await CongTacAsync(qd, nv, l, thieu, ct);
                break;
            case LoaiQuyetDinh.BoNhiem or LoaiQuyetDinh.MienNhiem:
                await ChucVuAsync(qd, nv, l, thieu, ct);
                break;
            case LoaiQuyetDinh.ThoiViec:
                await ThoiViecAsync(qd, nv, l, lyDoCu, thieu, ct);
                break;
            case LoaiQuyetDinh.KhenThuong or LoaiQuyetDinh.KyLuat:
                if (qd.NoiDung is null) thieu.Add("nội dung");
                if (l.SoTien is < 0) throw new LoiNghiepVuException(KiemTra.MaLoi, "Số tiền không được âm.");
                qd.SoTien = l.SoTien;
                break;
        }
        if (thieu.Count > 0)
            throw new LoiNghiepVuException(MaLoiQuyetDinh.ThieuThongTin, $"Còn thiếu: {string.Join(", ", thieu)}.");
    }

    /// <summary>Số QĐ trim, ≤ 50 ký tự, duy nhất (BR-14) – bỏ qua chính QĐ <paramref name="boQuaId"/>.</summary>
    public async Task<string?> SoQuyetDinhAsync(string? so, int boQuaId, bool batBuoc, CancellationToken ct)
    {
        var s = batBuoc ? KiemTra.BatBuoc(so, "số quyết định", DoDaiSo) : KiemTra.TuyChon(so, "số quyết định", DoDaiSo);
        if (s is not null && await db.QuyetDinhNhanSu.AnyAsync(x => x.SoQuyetDinh == s && x.Id != boQuaId, ct))
            throw LoiTrungSo();
        return s;
    }

    public static LoiNghiepVuException LoiTrungSo() =>
        new(MaLoiQuyetDinh.SoDaTonTai, "Số quyết định đã tồn tại.");

    /// <summary>Chức vụ đang mở tại ngày: chưa kết thúc hoặc kết thúc từ ngày đó trở đi.</summary>
    public IQueryable<BoNhiemChucVu> NhiemKyMo(DateOnly ngay) =>
        db.BoNhiemChucVu.Where(n => n.DenNgay == null || n.DenNgay >= ngay);

    private async Task CongTacAsync(
        QuyetDinhNhanSu qd, NhanVien nv, ThongTinQuyetDinhLenh l, List<string> thieu, CancellationToken ct)
    {
        if (l.BoPhanMoiId is null) thieu.Add("bộ phận mới");
        if (l.ChucDanhMoiId is null) thieu.Add("chức danh mới");
        if (l.BoPhanMoiId is not int boPhanId || l.ChucDanhMoiId is not int chucDanhId) return;

        if (!await db.BoPhan.AnyAsync(b => b.Id == boPhanId && b.DangHoatDong, ct))
            throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận không tồn tại hoặc đã ngừng hoạt động.");
        if (!await db.ChucDanh.AnyAsync(c => c.Id == chucDanhId && c.DangHoatDong, ct))
            throw new LoiNghiepVuException("CHUC_DANH_KHONG_TON_TAI", "Chức danh không tồn tại hoặc đã ngừng.");
        await chucDanh.KiemTraThuocBoPhanAsync(chucDanhId, boPhanId, ct); // BR-06
        if (l.CapBacMoiId is int capBacId && !await db.CapBac.AnyAsync(c => c.Id == capBacId, ct))
            throw new LoiNghiepVuException("CAP_BAC_KHONG_TON_TAI", "Cấp bậc không tồn tại.");

        if (qd.Loai == LoaiQuyetDinh.DieuChuyen
            && boPhanId == nv.BoPhanId && chucDanhId == nv.ChucDanhId
            && (l.CapBacMoiId is null || l.CapBacMoiId == nv.CapBacId)
            && (l.NhomLaoDongMoi is null || l.NhomLaoDongMoi == nv.NhomLaoDong))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Quyết định điều chuyển chưa có thay đổi nào so với hiện tại.");

        qd.BoPhanMoiId = boPhanId;
        qd.ChucDanhMoiId = chucDanhId;
        qd.CapBacMoiId = l.CapBacMoiId;
        qd.NhomLaoDongMoi = l.NhomLaoDongMoi;
    }

    private async Task ChucVuAsync(
        QuyetDinhNhanSu qd, NhanVien nv, ThongTinQuyetDinhLenh l, List<string> thieu, CancellationToken ct)
    {
        if (l.ChucVuId is null) thieu.Add("chức vụ");
        if (l.BoPhanChucVuId is null) thieu.Add("bộ phận của chức vụ");
        if (l.ChucVuId is not int chucVuId || l.BoPhanChucVuId is not int boPhanId) return;

        if (qd.Loai == LoaiQuyetDinh.BoNhiem)
        {
            if (!await db.ChucVu.AnyAsync(c => c.Id == chucVuId && c.DangHoatDong, ct))
                throw new LoiNghiepVuException(MaLoiQuyetDinh.ChucVuKhongTonTai, "Chức vụ không tồn tại hoặc đã ngừng.");
            if (!await db.BoPhan.AnyAsync(b => b.Id == boPhanId && b.DangHoatDong, ct))
                throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận không tồn tại hoặc đã ngừng hoạt động.");
        }
        else if (!await NhiemKyMo(l.NgayHieuLuc).AnyAsync(
                     n => n.NhanVienId == nv.Id && n.ChucVuId == chucVuId && n.BoPhanId == boPhanId, ct))
        {
            throw new LoiNghiepVuException(MaLoiQuyetDinh.KhongGiuChucVu,
                "Nhân viên không giữ chức vụ này tại bộ phận đã chọn.");
        }

        qd.ChucVuId = chucVuId;
        qd.BoPhanMoiId = boPhanId;
        qd.LaKiemNhiem = qd.Loai == LoaiQuyetDinh.BoNhiem && l.LaKiemNhiem;
    }

    private async Task ThoiViecAsync(
        QuyetDinhNhanSu qd, NhanVien nv, ThongTinQuyetDinhLenh l, int? lyDoCu, List<string> thieu, CancellationToken ct)
    {
        if (l.LyDoNghiViecId is null) thieu.Add("lý do nghỉ việc");
        await danhMuc.KiemTraThuocLoaiAsync(l.LyDoNghiViecId, MaLoaiDanhMuc.LyDoNghiViec, lyDoCu, ct);
        if (l.NgayHieuLuc < nv.NgayVaoLam) // BR-16
            throw new LoiNghiepVuException(MaLoiQuyetDinh.KhoangNgay, "Ngày nghỉ việc phải từ ngày vào làm trở đi.");
        if (await db.QuyetDinhNhanSu.AnyAsync(x => x.NhanVienId == nv.Id && x.Id != qd.Id
                && x.Loai == LoaiQuyetDinh.ThoiViec
                && (x.TrangThai == TrangThaiQuyetDinh.Nhap || x.TrangThai == TrangThaiQuyetDinh.DaKy), ct))
            throw new LoiNghiepVuException(MaLoiQuyetDinh.DaCoChoXuLy,
                "Nhân viên đã có quyết định thôi việc đang chờ xử lý.");
        // TODO(M4): hiển thị phép tồn / nghỉ bù cần chốt trước khi nghỉ việc.
        qd.LyDoNghiViecId = l.LyDoNghiViecId;
    }

    /// <summary>Ngày ký không ở tương lai.</summary>
    public void KiemTraNgayKy(DateOnly ngayKy)
    {
        if (ngayKy > time.HomNay())
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Ngày ký không được sau hôm nay.");
    }
}
