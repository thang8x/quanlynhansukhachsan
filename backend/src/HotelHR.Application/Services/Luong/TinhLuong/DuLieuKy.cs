using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.Luong.TinhLuong;

// Ảnh chụp đầu vào bất biến của một lần tính (module-6/02 §4, M6-AN-07 §3) – không tham chiếu entity EF.

public sealed record KyTinh(int KyLuongId, int Nam, int Thang, DateOnly TuNgay, DateOnly DenNgay, decimal QuySVC)
{
    /// <summary>Tháng cuối quý – phụ cấp <c>TheoQuy</c> chỉ chi ở tháng này (BR-L-08).</summary>
    public bool LaThangCuoiQuy => Thang % 3 == 0;
}

/// <summary>Tham số lương lấy theo ngày cuối kỳ (BR-L-19). Tỷ lệ % giữ nguyên đơn vị % (8 = 8 %).</summary>
public sealed record ThamSoKy(
    decimal GioChuanNgay, decimal PhuTroiDem, decimal LuongCoSo, decimal BhTranHeSo,
    decimal TyLeBhxh, decimal TyLeBhyt, decimal TyLeBhtn, decimal NguongTamDungBhNgay,
    decimal GiamTruBanThan, decimal GiamTruNpt, decimal ThueKhongCuTru, decimal ThueKhauTru10, decimal NguongKhauTru10,
    bool DoanPhiBat, decimal DoanPhiTyLe, decimal DoanPhiTran,
    HinhThucChiSVC HinhThucChiSVC, decimal? LuongToiThieuVung);

public sealed record BacThueTinh(int Bac, decimal Tu, decimal? Den, decimal ThueSuat);

public sealed record KhoanDinhNghia(int Id, string Ma, string Ten, LoaiKhoanLuong Loai, bool ChiuThue, bool TinhBaoHiem);

/// <summary>Bảng công đã chốt (M5).</summary>
public sealed record CongKy(
    NhomLaoDong NhomLaoDong, int? BoPhanId, decimal CongChuan, decimal CongThucTe, decimal CongPhepNam, decimal CongNghiBu,
    decimal CongNghiLe, decimal CongViecRiengCoLuong, decimal CongKhongLuong, decimal CongOmDauThaiSan,
    decimal GioLamThucTe, decimal GioDem, decimal GioOT150, decimal GioOT200, decimal GioOT300, decimal GioOTDem,
    decimal GioOTPhatSinhChuaPhieu)
{
    /// <summary>BR-L-03.</summary>
    public decimal CongHuongLuong => CongThucTe + CongPhepNam + CongNghiBu + CongNghiLe + CongViecRiengCoLuong;
    public decimal TongGioOT => GioOT150 + GioOT200 + GioOT300 + GioOTDem;
}

public sealed record HopDongTinh(
    int Id, string SoHopDong, LoaiHopDong Loai, DateOnly NgayHieuLuc, DateOnly? NgayKetThuc,
    int BoPhanId, int ChucDanhId, NhomLaoDong NhomLaoDong, HinhThucTraLuong HinhThucTraLuong,
    decimal LuongCoBan, decimal LuongHieuQua, decimal LuongDongBaoHiem);

/// <summary>Đoạn lương đã cắt theo kỳ (từ <c>vw_LuongApDung</c>); <see cref="DenNgay"/> tính cả ngày.</summary>
public sealed record DoanLuongTinh(
    DateOnly TuNgay, DateOnly DenNgay, decimal LuongCoBan, decimal LuongHieuQua, decimal LuongDongBaoHiem,
    HinhThucTraLuong HinhThucTraLuong, int ChucDanhId)
{
    public bool Chua(DateOnly ngay) => ngay >= TuNgay && ngay <= DenNgay;
}

public sealed record PhuCapTinh(
    int LoaiPhuCapId, string MaLoai, string TenLoai, CachTinhPhuCap CachTinh, DonViTinhPhuCap DonViTinh, CoSoTinhPhuCap? CoSoTinh,
    decimal? SoTien, decimal? TyLe, DateOnly NgayHieuLuc, bool ChiuThue, bool TinhBaoHiem, decimal? MucMienThue);

public sealed record DoanOTTinh(DateOnly NgayLich, LoaiOT LoaiNgay, bool LaDem, decimal SoGio, decimal HeSo, HinhThucBuOT HinhThucBu);

/// <summary>Số lượng thanh toán nghỉ trong kỳ (giá trị dương) – cùng nguồn M5 <c>TongHopThangService</c>.</summary>
public sealed record ThanhToanNghiTinh(decimal NgayPhepThanhToan, decimal GioBuThanhToan, decimal GioBuHetHan, decimal NgayPhepTonQuyDoi)
{
    public static readonly ThanhToanNghiTinh Khong = new(0, 0, 0, 0);
}

public sealed record BienDongTinh(int KhoanLuongId, decimal SoTien);

public sealed record NhanVienTinh(
    int Id, string MaNhanVien, string HoTen, TinhTrangCuTru CuTru, bool LaDoanVien, string? NganHang, string? SoTaiKhoan,
    int BoPhanId, bool BoPhanHuongSVC, decimal HeSoDiemSVC,
    HopDongTinh? HopDong, int SoHopDongTrongKy, IReadOnlyList<DoanLuongTinh> DoanLuong,
    CongKy? Cong, IReadOnlyDictionary<DateOnly, decimal>? CongTheoNgay,
    IReadOnlyList<PhuCapTinh> PhuCap, IReadOnlyList<DoanOTTinh> OT, ThanhToanNghiTinh ThanhToan,
    IReadOnlyList<BienDongTinh> BienDong, decimal HeSoHieuQua, int SoNguoiPhuThuoc, bool CamKet08);

public sealed record DuLieuKy(
    KyTinh Ky, ThamSoKy ThamSo, IReadOnlyList<BacThueTinh> BieuThue,
    IReadOnlyDictionary<string, KhoanDinhNghia> KhoanTheoMa, IReadOnlyList<NhanVienTinh> NhanVien,
    IReadOnlyDictionary<string, string> ThamSoGoc)
{
    private Dictionary<int, KhoanDinhNghia>? _theoId;

    public KhoanDinhNghia Khoan(string ma) => KhoanTheoMa[ma];
    public KhoanDinhNghia? KhoanTheoId(int id) =>
        (_theoId ??= KhoanTheoMa.Values.ToDictionary(k => k.Id)).GetValueOrDefault(id);
}
