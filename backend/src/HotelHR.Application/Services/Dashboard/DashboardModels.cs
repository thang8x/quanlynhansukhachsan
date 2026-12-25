using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.Dashboard;

/// <summary>
/// Gốc của Dashboard: phạm vi dữ liệu và nhóm giao diện của người xem (PRD §2.3).
/// <see cref="CheDoHangCho"/> nội bộ (null ⇒ ẩn khối hàng chờ), lộ ra qua <c>hangChoDuyet.cheDo</c>.
/// </summary>
public sealed record TongQuanDashboard(
    int? NguoiDungId, PhamViDuLieu PhamVi, NhomGiaoDien NhomGiaoDien, CheDoHangCho? CheDoHangCho);

/// <summary>
/// Mọi khối Dashboard có cờ <c>DaTrienKhai</c>: false khi phân hệ cung cấp dữ liệu chưa được triển khai
/// (frontend hiển thị trạng thái rỗng thay vì số 0 gây hiểu nhầm).
/// </summary>
public sealed record KpiNhanSu(
    bool DaTrienKhai,
    int TongNhanVienDangLam,
    int NhanVienMoiTrongThang,
    int NghiViecTrongThang,
    decimal TyLeNghiViec,
    int DangThuViec,
    IReadOnlyList<SoLuongTheoNhom> TheoBoPhan,
    IReadOnlyList<SoLuongTheoNhom> TheoNhomLaoDong);

public sealed record SoLuongTheoNhom(string Ten, int SoLuong);

/// <summary>Thẻ cá nhân thay cho KPI khi phạm vi là cá nhân.</summary>
public sealed record TheCaNhan(
    bool DaTrienKhai,
    string? BoPhan,
    string? ChucDanh,
    DateOnly? NgayVaoLam,
    decimal? SoNgayPhepConLai,
    decimal? SoGioNghiBuConLai,
    decimal? SoGioNghiBuSapHetHan = null);

/// <summary>Nhắc HR chốt tồn kỳ phép năm (W7010) – tính khi đọc, không lưu.</summary>
public sealed record CanhBaoKyPhep(int Nam, DateOnly HanTon, TrangThaiKyPhep TrangThai, string Ma = "W7010");

public enum LoaiCanhBao
{
    HopDongSapHetHan = 1,
    ThuViecSapKetThuc = 2,
    HopDongQuaHan = 3,
    ChungChiSapHetHan = 4,
}

public enum MucDoCanhBao
{
    SapHetHan = 1,
    DaHetHan = 2,
}

public sealed record CanhBaoHopDong(bool DaTrienKhai, int SoNgayCanhBao, IReadOnlyList<MucCanhBao> DanhSach);

public sealed record MucCanhBao(
    LoaiCanhBao Loai,
    MucDoCanhBao MucDo,
    int NhanVienId,
    string HoTen,
    string? BoPhan,
    string NoiDung,
    DateOnly NgayHetHan,
    int? HopDongId = null);

public enum LoaiYeuCauDuyet
{
    NghiPhep = 1,
    TangCa = 2,
    DoiCa = 3,
    GiaiTrinhChamCong = 4,
    BangCong = 5,
    BangLuong = 6,
    // Module 2 (04 §9) – dữ liệu thật ở B2F.1.
    QuyetDinhChoKy = 7,
    PhieuNhuCauChoThamDinh = 8,
    PhieuNhuCauChoDuyet = 9,
    DeNghiTuyenDungChoDuyet = 10,
    // Module 3 (analyze/quy-trinh-duyet API-HD-106): HĐ chờ GM duyệt. Phụ lục (12) ở 3D.
    HopDong = 11,
    /// <summary>Phụ lục HĐ chờ GM duyệt (đợt 3D).</summary>
    PhuLucHopDong = 12,
}

/// <summary>CanToiDuyet: người có quyền duyệt; DonCuaToi: nhân viên xem đơn mình đã gửi.</summary>
public enum CheDoHangCho
{
    CanToiDuyet = 1,
    DonCuaToi = 2,
}

public sealed record HangChoDuyet(
    bool DaTrienKhai,
    CheDoHangCho CheDo,
    int TongSo,
    IReadOnlyList<SoLuongChoDuyet> TheoLoai,
    IReadOnlyList<MucChoDuyet> DanhSach);

public sealed record SoLuongChoDuyet(LoaiYeuCauDuyet Loai, int SoLuong);

public sealed record MucChoDuyet(
    int Id,
    LoaiYeuCauDuyet Loai,
    string TieuDe,
    string NguoiGui,
    DateTime NgayGui,
    DateOnly? HanDuyet,
    string TrangThai);
