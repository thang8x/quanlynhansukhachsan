using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Tổng theo bộ phận (bộ phận snapshot trên dòng lương).</summary>
public sealed record TongBoPhanDto(int BoPhanId, string TenBoPhan, int SoNhanVien, decimal TongThuNhap, decimal TongThucLinh);

/// <summary>
/// TL-02 <c>bangLuong</c> (module-6/04 §1). Người trình / duyệt / khóa là tên hiển thị. Field <c>kyLuong</c> và
/// <c>dong(...)</c> do type extension phía Api resolve.
/// </summary>
/// <param name="KyLuongId">Khóa để resolve <c>kyLuong</c>.</param>
/// <param name="TongTheoBoPhan">Trong phạm vi bộ phận người xem.</param>
public sealed record BangLuongDto(
    int Id, int KyLuongId, TrangThaiBangLuong TrangThai, bool CanTinhLai, string? LyDoTraLai,
    DateTime? ThoiDiemTinh, string? NguoiTrinh, DateTime? ThoiDiemTrinh, string? NguoiDuyet, DateTime? ThoiDiemDuyet,
    string? NguoiKhoa, DateTime? ThoiDiemKhoa,
    int SoNhanVien, decimal TongThuNhap, decimal TongBaoHiemNLD, decimal TongThueTNCN, decimal TongThucLinh,
    HinhThucChiSVC HinhThucChiSVC, decimal TongSVCChiRieng,
    IReadOnlyList<TongBoPhanDto> TongTheoBoPhan, IReadOnlyList<CanhBaoLuongDto> CanhBaoCapBang,
    IReadOnlyList<HanhDongBangLuong> HanhDongDuocPhep, string RowVersion);

/// <summary>Một NV trong bảng – cột tổng nhóm (KT-08). <c>nhanVien</c> nạp theo lô qua DataLoader.</summary>
public sealed record DongBangLuongDto(
    int Id, int NhanVienId, string MaNhanVien, string HoTen, int BoPhanId, string TenBoPhan, NhomLaoDong NhomLaoDong,
    decimal CongChuan, decimal CongHuongLuong,
    decimal TongLuongThoiGian, decimal TongOT, decimal TongPhuCap, decimal TongSVC, decimal TongThuongKhac,
    decimal TongThuNhap, decimal KhauTruBaoHiem, decimal ThueTNCN, decimal DoanPhi, decimal TongKhauTruKhac,
    decimal ThucLinh, decimal TienSVCChiRieng, decimal ThucLinhLuong, bool CoCanhBaoChan, int SoCanhBao);

/// <summary>Bộ lọc lưới bảng lương.</summary>
public sealed record LocBangLuong(int? BoPhanId, string? TimKiem, bool ChiCoCanhBao);

public sealed record DongKhoanLuongDto(string Ma, string Ten, LoaiKhoanLuong Loai, decimal? SoLuong, decimal? DonGia, decimal? HeSo,
    decimal SoTien, string? GhiChu);

public sealed record DoanLuongDto(DateOnly TuNgay, DateOnly DenNgay, decimal LuongCoBan, decimal LuongHieuQua, decimal CongHuongLuong);

/// <summary>Công của NV trong kỳ (từ bảng công M5); thiếu bảng công ⇒ toàn 0.</summary>
public sealed record CongTomTatDto(decimal CongThucTe, decimal Phep, decimal NghiBu, decimal Le, decimal ViecRieng, decimal KhongLuong,
    decimal OmThaiSan, decimal GioDem, decimal GioOT150, decimal GioOT200, decimal GioOT300, decimal GioOTDem);

public sealed record CapGiaTriDto(string Ma, string GiaTri);

/// <summary>TL-03 <c>chiTietBangLuong</c>.</summary>
/// <param name="ThamSoApDung">Tham số chung kỳ (snapshot bảng) + tham số riêng của dòng (ghi đè cùng mã).</param>
public sealed record ChiTietBangLuongDto(
    int Id, DongBangLuongDto Dong, string HopDongSo, HinhThucTraLuong HinhThucTraLuong,
    decimal LuongCoBan, decimal LuongHieuQua, decimal HeSoHieuQua, decimal LuongDongBaoHiem,
    decimal DonGiaNgay, decimal DonGiaGio, int SoNguoiPhuThuoc,
    decimal ThuNhapChiuThue, decimal ThuNhapMienThue, decimal ThuNhapTinhThue,
    IReadOnlyList<DongKhoanLuongDto> Khoan, IReadOnlyList<DoanLuongDto> DoanLuong, CongTomTatDto Cong,
    IReadOnlyList<CanhBaoLuongDto> CanhBao, IReadOnlyList<CapGiaTriDto> ThamSoApDung);
