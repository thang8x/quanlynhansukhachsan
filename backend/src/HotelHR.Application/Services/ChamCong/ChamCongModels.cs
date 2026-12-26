using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Log chấm công hiển thị (04 §1 <c>LogChamCong</c>).</summary>
public sealed record LogChamCongDto(int Id, DateTime ThoiDiem, NguonChamCong Nguon, DateOnly? NgayGhiNhan, string? LyDo, string? NguoiTao);

/// <summary>Nút thao tác trên một ngày công (04 §1 <c>ThaoTacNgayCong</c>).</summary>
public sealed record ThaoTacNgayCongDto(bool GiaiTrinh, bool NhapTay, bool LapPhieuOTLe);

/// <summary>Tóm tắt giải trình gần nhất của ngày công (đủ cho drawer / Công của tôi).</summary>
public sealed record GiaiTrinhTomTatDto(int Id, TrangThaiDon TrangThai, DateTime? GioVaoDeNghi, DateTime? GioRaDeNghi, string? LyDo);

/// <summary>
/// Ngày công (04 §1 <c>NgayCong</c>). Ca và NV trả dạng phẳng (mã / màu / khung giờ, mã NV / họ tên) để NV xem
/// được mà không cần <c>CA.XEM</c> / <c>NHAN_VIEN.XEM</c> – cùng cách <c>OLich</c> ở 5B.
/// </summary>
public sealed record NgayCongDto(
    int Id, int NhanVienId, string MaNhanVien, string HoTen, DateOnly Ngay, int CaId, string MaCa, string? MauCa, string GioCa,
    DateTime? GioVaoThucTe, DateTime? GioRaThucTe, int PhutDiMuon, int PhutVeSom, decimal GioLamThucTe, decimal GioDem,
    decimal GioOTPhatSinh, decimal GioOTCongNhan, decimal SoCong, decimal SoCongNghi, TrangThaiNgayCong TrangThai,
    bool LaNhapTay, string? LyDoDieuChinh, IReadOnlyList<string> CanhBao, IReadOnlyList<LogChamCongDto> Log,
    GiaiTrinhTomTatDto? GiaiTrinh, ThaoTacNgayCongDto ThaoTac, DateTime ThoiDiemTinh);

/// <summary>Số ngày công theo trạng thái (thanh lọc của bảng ngày).</summary>
public sealed record SoLuongTrangThaiDto(TrangThaiNgayCong TrangThai, int SoLuong);

/// <summary>NV có log nhưng không có ca làm trong ngày (W8041 – dòng ảo, không lưu).</summary>
public sealed record CoMatNgayNghiDto(int NhanVienId, string MaNhanVien, string HoTen, DateTime VaoDauTien, DateTime? RaCuoiCung);

/// <summary>Bảng chấm công một ngày (04 §2.3 <c>bangChamCongNgay</c>).</summary>
public sealed record BangChamCongNgayDto(
    IReadOnlyList<NgayCongDto> Dong, IReadOnlyList<SoLuongTrangThaiDto> TongTheoTrangThai, IReadOnlyList<CoMatNgayNghiDto> CoMatNgayNghi,
    int SoDangTrongCa);

/// <summary>Tổng tháng của tôi (rút gọn – dòng bảng công đầy đủ ở 5D).</summary>
public sealed record TongCongThangDto(decimal SoCong, decimal SoCongNghi, int TongPhutDiMuon, int TongPhutVeSom, int SoNgayThieuCham,
    int SoNgayVang, decimal GioOTCongNhan, decimal GioOTPhatSinh);

/// <summary>Công tháng của tôi (04 §2.3 <c>congCuaToi</c>).</summary>
public sealed record CongThangCuaToiDto(int Nam, int Thang, IReadOnlyList<NgayCongDto> Ngay, TongCongThangDto Tong);

/// <summary>Lệnh nhập tay (04 §5 <c>nhapChamCongThuCong</c>): giờ UTC.</summary>
public sealed record NhapChamCongLenh(int NhanVienId, DateOnly Ngay, DateTime? GioVao, DateTime? GioRa, string? LyDo);

/// <summary>Lệnh tính lại (04 §5 <c>tinhLaiNgayCong</c>): bộ phận (null = toàn KS) × khoảng ≤ 31 ngày.</summary>
public sealed record TinhLaiNgayCongLenh(int? BoPhanId, DateOnly TuNgay, DateOnly DenNgay);
