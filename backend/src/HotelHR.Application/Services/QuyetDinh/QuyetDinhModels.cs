using System.Linq.Expressions;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.QuyetDinh;

// Hậu tố "Dto" bỏ khi đặt tên type GraphQL (QuyetDinhDto → QuyetDinh); "Lenh" → "…Input".

/// <summary>Mã lỗi nghiệp vụ quyết định (04 §10).</summary>
public static class MaLoiQuyetDinh
{
    public const string KhongTonTai = "QUYET_DINH_KHONG_TON_TAI";
    public const string SoDaTonTai = "SO_QUYET_DINH_DA_TON_TAI";
    public const string ChuaKy = "QUYET_DINH_CHUA_KY";
    public const string ChuaDenHieuLuc = "QUYET_DINH_CHUA_DEN_HIEU_LUC";
    public const string TrungNhiemKy = "TRUNG_NHIEM_KY_CHUC_VU";
    public const string TbpKhongThuocBoPhan = "TBP_KHONG_THUOC_BO_PHAN";
    public const string DaCoChoXuLy = "DA_CO_QUYET_DINH_CHO_XU_LY";
    public const string ThieuThongTin = "THIEU_THONG_TIN_QUYET_DINH";
    public const string LoaiChuaHoTro = "LOAI_QUYET_DINH_CHUA_HO_TRO";
    public const string NhanVienDaNghiViec = "NHAN_VIEN_DA_NGHI_VIEC";
    public const string KhongGiuChucVu = "KHONG_GIU_CHUC_VU";
    public const string ChucVuKhongTonTai = "CHUC_VU_KHONG_TON_TAI";
    public const string KhoangNgay = "KHOANG_NGAY_KHONG_HOP_LE";
}

/// <summary>
/// Nội dung QĐ dùng chung cho lập / sửa. Trường không thuộc loại QĐ bị bỏ qua (lưu null).
/// <paramref name="BoPhanChucVuId"/>: bộ phận của chức vụ (bổ nhiệm / miễn nhiệm) – lưu vào cột <c>BoPhanMoiId</c>.
/// Thôi việc: <paramref name="NgayHieuLuc"/> là ngày nghỉ việc.
/// </summary>
public sealed record ThongTinQuyetDinhLenh(
    DateOnly NgayHieuLuc, DateOnly? NgayHetHieuLuc, string? SoQuyetDinh, string? NoiDung,
    int? BoPhanMoiId, int? ChucDanhMoiId, int? CapBacMoiId, NhomLaoDong? NhomLaoDongMoi,
    int? ChucVuId, int? BoPhanChucVuId, bool LaKiemNhiem, int? LyDoNghiViecId, decimal? SoTien,
    decimal? LuongCoBanMoi = null, decimal? LuongHieuQuaMoi = null, decimal? LuongDongBaoHiemMoi = null,
    IReadOnlyList<HopDongLaoDong.PhuCapLenh>? PhuCap = null);

public sealed record TaoQuyetDinhLenh(LoaiQuyetDinh Loai, int NhanVienId, ThongTinQuyetDinhLenh ThongTin);

public sealed record CapNhatQuyetDinhLenh(int Id, string RowVersion, ThongTinQuyetDinhLenh ThongTin);

public sealed record KyQuyetDinhLenh(
    int Id, string SoQuyetDinh, DateOnly NgayKy, string NguoiKy, string ChucVuNguoiKy, string RowVersion);

public sealed record HuyQuyetDinhLenh(int Id, string LyDo, string RowVersion);

/// <summary>Tiện ích sinh QĐ điều chuyển nháp (D2, FR-QD-06).</summary>
public sealed record DieuChuyenNhanVienLenh(
    int NhanVienId, int BoPhanMoiId, int ChucDanhMoiId, int? CapBacMoiId, NhomLaoDong? NhomLaoDongMoi,
    DateOnly NgayHieuLuc, string? SoQuyetDinh, string? NoiDung);

/// <summary>Tiện ích sinh QĐ thôi việc nháp (FR-QD-06/07).</summary>
public sealed record ChoNghiViecLenh(
    int NhanVienId, DateOnly NgayNghiViec, int LyDoNghiViecId, string? GhiChu, string? SoQuyetDinh);

/// <summary>Bộ lọc danh sách QĐ (FR-QD-01) – tham số tường minh như danh sách NV / tài khoản.</summary>
public sealed record BoLocQuyetDinh(
    string? TimKiem, IReadOnlyList<LoaiQuyetDinh>? Loai, IReadOnlyList<TrangThaiQuyetDinh>? TrangThai,
    int? NhanVienId, DateOnly? TuNgay, DateOnly? DenNgay);

/// <param name="BoPhanMoiId">Bộ phận chuyển đến (tiếp nhận / điều chuyển).</param>
/// <param name="BoPhanChucVuId">Bộ phận của chức vụ (bổ nhiệm / miễn nhiệm).</param>
public sealed record QuyetDinhDto(
    int Id, string? SoQuyetDinh, LoaiQuyetDinh Loai, TrangThaiQuyetDinh TrangThai, int NhanVienId,
    DateOnly? NgayKy, DateOnly NgayHieuLuc, DateOnly? NgayHetHieuLuc, string? NguoiKy, string? ChucVuNguoiKy,
    string? NoiDung, int? BoPhanMoiId, int? ChucDanhMoiId, int? CapBacMoiId, NhomLaoDong? NhomLaoDongMoi,
    int? ChucVuId, int? BoPhanChucVuId, bool LaKiemNhiem, int? LyDoNghiViecId, decimal? SoTien, string? LyDoHuy,
    string? LoiApDung, DateTime? ThoiDiemApDung, string? TenFileBanScan, DateTime NgayTao, string? NguoiTao,
    byte[] RowVersionGoc, decimal? LuongCoBanMoi, decimal? LuongHieuQuaMoi, decimal? LuongDongBaoHiemMoi,
    int? PhuLucHopDongId)
{
    public bool CoBanScan => TenFileBanScan is not null;

    private static bool LaChucVu(LoaiQuyetDinh l) => l is LoaiQuyetDinh.BoNhiem or LoaiQuyetDinh.MienNhiem;

    /// <summary>Chiếu từ entity – dùng được trong IQueryable (EF dịch được).</summary>
    public static readonly Expression<Func<QuyetDinhNhanSu, QuyetDinhDto>> ChieuTu = x => new QuyetDinhDto(
        x.Id, x.SoQuyetDinh, x.Loai, x.TrangThai, x.NhanVienId, x.NgayKy, x.NgayHieuLuc, x.NgayHetHieuLuc,
        x.NguoiKy, x.ChucVuNguoiKy, x.NoiDung,
        x.Loai == LoaiQuyetDinh.BoNhiem || x.Loai == LoaiQuyetDinh.MienNhiem ? null : x.BoPhanMoiId,
        x.ChucDanhMoiId, x.CapBacMoiId, x.NhomLaoDongMoi, x.ChucVuId,
        x.Loai == LoaiQuyetDinh.BoNhiem || x.Loai == LoaiQuyetDinh.MienNhiem ? x.BoPhanMoiId : null,
        x.LaKiemNhiem, x.LyDoNghiViecId, x.SoTien, x.LyDoHuy, x.LoiApDung, x.ThoiDiemApDung, x.TenFileBanScan,
        x.NgayTao, x.NguoiTao, x.RowVersion, x.LuongCoBanMoi, x.LuongHieuQuaMoi, x.LuongDongBaoHiemMoi, x.PhuLucHopDongId);

    public static QuyetDinhDto Tu(QuyetDinhNhanSu x) => new(
        x.Id, x.SoQuyetDinh, x.Loai, x.TrangThai, x.NhanVienId, x.NgayKy, x.NgayHieuLuc, x.NgayHetHieuLuc,
        x.NguoiKy, x.ChucVuNguoiKy, x.NoiDung, LaChucVu(x.Loai) ? null : x.BoPhanMoiId, x.ChucDanhMoiId,
        x.CapBacMoiId, x.NhomLaoDongMoi, x.ChucVuId, LaChucVu(x.Loai) ? x.BoPhanMoiId : null, x.LaKiemNhiem,
        x.LyDoNghiViecId, x.SoTien, x.LyDoHuy, x.LoiApDung, x.ThoiDiemApDung, x.TenFileBanScan, x.NgayTao,
        x.NguoiTao, x.RowVersion, x.LuongCoBanMoi, x.LuongHieuQuaMoi, x.LuongDongBaoHiemMoi, x.PhuLucHopDongId);
}

/// <summary>Công tác trước QĐ (thẻ "Giá trị cũ → mới"): đã áp dụng ⇒ từ lịch sử công tác, chưa ⇒ hồ sơ hiện tại.</summary>
public sealed record GiaTriCongTacDto(string? TenBoPhan, string? TenChucDanh, string? TenCapBac, NhomLaoDong? NhomLaoDong);

public sealed record SoLuongQuyetDinhDto(TrangThaiQuyetDinh TrangThai, int SoLuong);

/// <summary>Nhiệm kỳ chức vụ (FR-QD-08). <paramref name="DangMo"/>: chưa kết thúc tại hôm nay.</summary>
public sealed record BoNhiemChucVuDto(
    int Id, int NhanVienId, int ChucVuId, string TenChucVu, int BoPhanId, string TenBoPhan, DateOnly TuNgay,
    DateOnly? DenNgay, bool LaKiemNhiem, int QuyetDinhBoNhiemId, string? SoQuyetDinhBoNhiem,
    int? QuyetDinhMienNhiemId, string? SoQuyetDinhMienNhiem, bool DangMo);

/// <summary>Gợi ý gán vai trò sau bổ nhiệm (02 §7.2) – null khi không cần / không có quyền quản lý tài khoản.</summary>
public sealed record GoiYGanVaiTroDto(
    int TaiKhoanId, string TenDangNhap, int VaiTroId, string TenVaiTro, IReadOnlyList<int> VaiTroHienTaiIds);

public sealed record KetQuaApDungLoDto(int SoThanhCong, int SoLoi);
