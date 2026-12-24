using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>HR xác nhận lại công việc trên form tiếp nhận (điền sẵn từ đề nghị đã đồng ý – 02 §8.4).</summary>
public sealed record TiepNhanUngVienLenh(
    int HoSoTuyenDungId, int BoPhanId, int ChucDanhId, int? CapBacId, int? QuanLyTrucTiepId, DateOnly NgayVaoLam,
    LoaiHinhLamViec LoaiHinhLamViec, NhomLaoDong NhomLaoDong, string RowVersionHoSo, string RowVersionPhieu);

public sealed record HuyTiepNhanUngVienLenh(int HoSoTuyenDungId, string LyDo, string RowVersion);

/// <param name="TaiKhoanCanMoLaiId">Tái tuyển: tài khoản cũ (đang khóa) của NV – FE gợi ý mở lại.</param>
/// <param name="GoiYTaoTaiKhoan">NV chưa có tài khoản – FE gợi ý tạo.</param>
public sealed record KetQuaTiepNhanDto(
    int NhanVienId, int QuyetDinhTiepNhanId, bool LaTaiTuyen, int? TaiKhoanCanMoLaiId, bool GoiYTaoTaiKhoan,
    int? HopDongNhapId = null);

/// <summary>Mã trường còn thiếu để tiếp nhận (module-2/01 §5.3 cột "bắt buộc trước tiếp nhận") – FE dịch & đánh dấu ô.</summary>
public static class TruongTiepNhan
{
    public const string DeNghiDongY = "DE_NGHI_DONG_Y";
    public const string GioiTinh = "GIOI_TINH";
    public const string QuocTich = "QUOC_TICH";
    public const string NoiSinh = "NOI_SINH";
    public const string SoCccd = "SO_CCCD";
    public const string NgayCapCccd = "NGAY_CAP_CCCD";
    public const string NoiCapCccd = "NOI_CAP_CCCD";
    public const string DanToc = "DAN_TOC";
    public const string DiaChiThuongTru = "DIA_CHI_THUONG_TRU";
    // GIAY_KHAM_SUC_KHOE (khối Bếp / F&B) hoãn – không thuộc giai đoạn này.
}

/// <summary>Trạng thái NV cũ trước tái tuyển – lưu JSON ở <c>LichSuCongTac.GhiChu</c> để hủy tiếp nhận khôi phục (BR-25).</summary>
public sealed record SnapshotTaiTuyen(
    TrangThaiNhanVien TrangThai, DateOnly NgayVaoLam, DateOnly? NgayNghiViec, int? LyDoNghiViecId, string? GhiChuNghiViec,
    int BoPhanId, int ChucDanhId, int? CapBacId, NhomLaoDong NhomLaoDong, LoaiHinhLamViec LoaiHinhLamViec,
    int? QuanLyTrucTiepId, int? HoSoTuyenDungId);

/// <summary>Nguồn tuyển dụng hiển thị trên hồ sơ NV (PRD §3.3 – chỉ đọc).</summary>
public sealed record NguonTuyenDungNhanVienDto(
    int HoSoTuyenDungId, string MaHoSo, int NguonUngTuyenId, int PhieuNhuCauTuyenDungId, string SoPhieu);
