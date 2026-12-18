using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HoSoNhanVien;

// Lệnh ghi hồ sơ theo tab (module-2/04 §5, 02 §3.3). Hậu tố "Lenh" đổi thành "Input" khi đặt tên type GraphQL
// (DinhDanhNhanVienLenh → DinhDanhNhanVienInput) – xem HotelHRNamingConventions.

public sealed record DinhDanhNhanVienLenh(string HoTen, GioiTinh GioiTinh, DateOnly NgaySinh);

/// <param name="QuocTichId">null ⇒ Việt Nam (02 §3.2).</param>
/// <param name="QueQuanChiTiet">Lưu ở cột <c>QueQuan</c>.</param>
public sealed record NhanThanNhanVienLenh(
    int? QuocTichId, int? DanTocId, int? TonGiaoId, int? TrinhDoHocVanId, TinhTrangHonNhan? TinhTrangHonNhan,
    int? NoiSinhTinhThanhId, string? NoiSinhChiTiet, int? QueQuanTinhThanhId, string? QueQuanChiTiet);

public sealed record GiayToNhanVienLenh(string? SoCCCD, DateOnly? NgayCapCCCD, string? NoiCapCCCD, string? MaSoThue);

public sealed record BaoHiemThueNhanVienLenh(
    string? MaSoBHXH, string? NoiKCBMa, string? NoiKCBTen, DateOnly? NgayThamGiaBHXH, TinhTrangCuTru TinhTrangCuTru,
    bool LaDoanVienCongDoan);

public sealed record LienHeNhanVienLenh(
    string SoDienThoai, string? Email, string? DiaChiThuongTru, string? DiaChiTamTru, string? LienHeKhanCapTen,
    string? LienHeKhanCapSdt);

/// <param name="ChuTaiKhoan">Trống ⇒ họ tên không dấu viết hoa.</param>
public sealed record NganHangNhanVienLenh(int? NganHangId, string? ChiNhanhNganHang, string? SoTaiKhoan, string? ChuTaiKhoan);

/// <param name="NhomLaoDong">null ⇒ nhóm mặc định của bộ phận.</param>
public sealed record CongViecNhanVienLenh(
    int BoPhanId, int ChucDanhId, int? CapBacId, int? QuanLyTrucTiepId, DateOnly NgayVaoLam,
    LoaiHinhLamViec LoaiHinhLamViec, NhomLaoDong? NhomLaoDong);

/// <summary>Tạo trực tiếp (FR-NV-04) – chỉ dùng khởi tạo / import; NV mới thông thường đi qua tiếp nhận ứng viên (D1).</summary>
public sealed record TaoNhanVienLenh(
    DinhDanhNhanVienLenh DinhDanh, NhanThanNhanVienLenh NhanThan, GiayToNhanVienLenh? GiayTo,
    BaoHiemThueNhanVienLenh? BaoHiemThue, LienHeNhanVienLenh LienHe, NganHangNhanVienLenh? NganHang,
    CongViecNhanVienLenh CongViec, TrangThaiNhanVien TrangThaiBanDau, string LyDoKhoiTao);

/// <summary>Cập nhật từng phần theo tab – tab null = không đổi (02 §3.3).</summary>
public sealed record CapNhatNhanVienLenh(
    int Id, string RowVersion, DinhDanhNhanVienLenh? DinhDanh, NhanThanNhanVienLenh? NhanThan,
    GiayToNhanVienLenh? GiayTo, BaoHiemThueNhanVienLenh? BaoHiemThue, LienHeNhanVienLenh? LienHe,
    NganHangNhanVienLenh? NganHang, CongViecNhanVienLenh? CongViec);

/// <summary>NV tự cập nhật – chỉ 5 trường BR-13 (FR-CN-02).</summary>
public sealed record CapNhatHoSoCuaToiLenh(
    string? SoDienThoai, string? Email, string? DiaChiTamTru, string? LienHeKhanCapTen, string? LienHeKhanCapSdt,
    string RowVersion);

public sealed record ThemNguoiPhuThuocLenh(
    int NhanVienId, string HoTen, int QuanHeId, DateOnly? NgaySinh, string? MaSoThue, string? SoCCCD,
    DateOnly GiamTruTuNgay, DateOnly? GiamTruDenNgay);

public sealed record CapNhatNguoiPhuThuocLenh(
    int Id, string HoTen, int QuanHeId, DateOnly? NgaySinh, string? MaSoThue, string? SoCCCD,
    DateOnly GiamTruTuNgay, DateOnly? GiamTruDenNgay, string RowVersion);
