using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>Mẫu văn bản (04 §1) – <c>soLanDaIn</c> đếm mọi lần in dùng phiên bản của mẫu.</summary>
public sealed record MauVanBanDto(
    int Id, string Ten, LoaiVanBan LoaiVanBan, LoaiHopDong? LoaiHopDong, bool LaMacDinh, bool DangHoatDong,
    int PhienBanHienTai, string? GhiChu, int SoLanDaIn, DateTime NgayTao, string RowVersion);

/// <param name="DuongDanTai">Endpoint tải tệp mẫu của phiên bản (<c>/tep/mau-van-ban/{id}</c>).</param>
public sealed record MauVanBanPhienBanDto(
    int Id, int PhienBan, string TenFile, long KichThuoc, DateTime NgayTao, string? NguoiTao,
    IReadOnlyList<string> TruongHopLe, IReadOnlyList<string> TruongKhongNhanDien, string? GhiChuThayDoi,
    string DuongDanTai);

public sealed record ChiTietMauVanBanDto(MauVanBanDto MauVanBan, IReadOnlyList<MauVanBanPhienBanDto> PhienBan);

/// <param name="LoaiHopDong">null = áp dụng mọi loại HĐ; phải null với mẫu phụ lục.</param>
public sealed record ThongTinMauVanBanLenh(
    string Ten, LoaiVanBan LoaiVanBan, LoaiHopDong? LoaiHopDong, bool LaMacDinh, string? GhiChu);

/// <summary>Tệp người dùng tải lên (tầng Api mở stream).</summary>
public sealed record TepTaiLen(string TenFile, long KichThuoc, Stream NoiDung);

/// <summary>Kết quả tải mẫu / phiên bản: <c>canhBao</c> chứa <c>TRUONG_KHONG_NHAN_DIEN</c> khi có trường lạ.</summary>
public sealed record KetQuaLuuMauVanBanDto(
    MauVanBanDto MauVanBan, int PhienBan, IReadOnlyList<string> TruongKhongNhanDien, IReadOnlyList<string> CanhBao);

/// <summary>Một lần in trình ký (04 §1 <c>LichSuInVanBan</c>); <c>duongDanTai</c> = tải lại bản đã lưu.</summary>
public sealed record LichSuInVanBanDto(
    int Id, int? HopDongId, int LanIn, string MaTraCuu, DinhDangIn DinhDang, string TenFile, long KichThuoc,
    bool ConHieuLuc, bool DaXacNhanKy, string TenMau, int PhienBanMau, string TenNguoiKy, string ChucVuNguoiKy,
    DateTime NgayTao, string? NguoiIn, string DuongDanTai);

/// <summary>Dữ liệu chuẩn bị trang in (API-IN-301).</summary>
/// <param name="TruongThieu">Mã trường bắt buộc có trong mẫu nhưng chưa có dữ liệu (với mẫu + người ký đang chọn).</param>
public sealed record ThongTinInDto(
    int HopDongId, IReadOnlyList<MauVanBanDto> DsMau, int? MauMacDinhId, int? NguoiKyMacDinhId,
    IReadOnlyList<string> TruongThieu, bool CoXuatPdf, IReadOnlyList<string> CanhBao);

public sealed record InTrinhKyLenh(int HopDongId, int MauVanBanId, int NguoiKyDaiDienId, DinhDangIn DinhDang);

/// <param name="DuongDanTai">Link tải một lần (<c>/tep/xuat/{id}</c>, 10 phút, chỉ người in – Q-3C-03).</param>
public sealed record KetQuaInVanBanDto(
    LichSuInVanBanDto LichSuIn, string DuongDanTai, string TenFile, IReadOnlyList<string> CanhBao);

/// <summary>Kết quả xác nhận đã ký: <c>daKichHoat</c> = HĐ đã hiệu lực ngay; <c>canhBao</c> có mã lỗi kích hoạt nếu có (Q-3C-07).</summary>
public sealed record KetQuaXacNhanKyDto(HopDongDto HopDong, bool DaKichHoat, IReadOnlyList<string> CanhBao);

/// <summary>Kết quả một lượt job kích hoạt.</summary>
public sealed record KetQuaKichHoatLoDto(int SoThanhCong, int SoLoi);
