using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>Mã lỗi nghiệp vụ bảng công (module-5/04 §8) – FE ánh xạ trong <c>maThongBao.ts</c>.</summary>
public static class MaLoiBangCong
{
    /// <summary>E8050 – còn đơn đổi ca / giải trình chờ trong kỳ (`chiTiet` = [số đổi ca, số giải trình]).</summary>
    public const string ConDonCaChamCongCho = "CON_DON_CA_CHAM_CONG_CHO";
    /// <summary>E8051 – chốt trước hạn khi còn bộ phận chưa xác nhận (`chiTiet` = số bộ phận).</summary>
    public const string BoPhanChuaXacNhan = "BO_PHAN_CHUA_XAC_NHAN";
    /// <summary>E8053 – bộ phận đã xác nhận kỳ này.</summary>
    public const string BangCongDaXacNhan = "BANG_CONG_DA_XAC_NHAN";
    /// <summary>E8054 – đối soát ĐS-01..03 lệch (`chiTiet` = "DS-0x:số dòng").</summary>
    public const string DoiSoatLech = "DOI_SOAT_BANG_CONG_LECH";
    /// <summary>Q8002 – còn cảnh báo, gửi lại với <c>xacNhanCanhBao = true</c> (`chiTiet` = mã W).</summary>
    public const string BangCongConCanhBao = "BANG_CONG_CON_CANH_BAO";

    public const string CanhBaoChung = "W8052";
    public const string CanhBaoHanPhieuOT = "W8055";
}

/// <summary>Mã cảnh báo dòng bảng công (02 §7.1) – FE dịch theo nhãn <c>bangCong.canhBao.*</c>.</summary>
public static class CanhBaoBangCong
{
    public const string ThieuLich = "THIEU_LICH";
    public const string ThieuCham = "THIEU_CHAM";
    public const string VangKhongPhep = "VANG_KHONG_PHEP";
    public const string LamLeChuaPhieu = "LAM_LE_CHUA_PHIEU";
    public const string OTChuaPhieu = "OT_CHUA_PHIEU";
    public const string VuotCongChuan = "VUOT_CONG_CHUAN";
}

/// <summary>Kết quả tính một dòng bảng công (chưa lưu) – cùng cột với entity <c>BangCong</c>.</summary>
public sealed record SoLieuBangCong(
    decimal CongChuan, decimal CongThucTe, decimal CongPhepNam, decimal CongNghiBu, decimal CongNghiLe,
    decimal CongViecRiengCoLuong, decimal CongKhongLuong, decimal CongOmDauThaiSan, decimal CongVangKhongPhep,
    int TongPhutDiMuon, int TongPhutVeSom, decimal GioLamThucTe, decimal GioDem,
    decimal GioOT150, decimal GioOT200, decimal GioOT300, decimal GioOTDem,
    decimal GioOTPhatSinhChuaPhieu, int SoNgayThieuCham)
{
    public decimal TongNghi => CongPhepNam + CongNghiBu + CongViecRiengCoLuong + CongKhongLuong + CongOmDauThaiSan;
}

/// <summary>Một NV đã tính: số liệu + cảnh báo dòng (kèm ngày để đối soát).</summary>
public sealed record BangCongNhanVien(
    int NhanVienId, int? BoPhanId, NhomLaoDong NhomLaoDong, SoLieuBangCong SoLieu,
    IReadOnlyList<(string Ma, DateOnly? Ngay)> CanhBao);

/// <summary>Dòng bảng công trả về (04 §1 <c>DongBangCong</c>).</summary>
public sealed record DongBangCongDto(
    int NhanVienId, string MaNhanVien, string HoTen, int BoPhanId, NhomLaoDong NhomLaoDong, TrangThaiBangCong TrangThai,
    decimal CongChuan, decimal CongThucTe, decimal CongPhepNam, decimal CongNghiBu, decimal CongNghiLe,
    decimal CongViecRiengCoLuong, decimal CongKhongLuong, decimal CongOmDauThaiSan, decimal CongVangKhongPhep,
    int TongPhutDiMuon, int TongPhutVeSom, decimal GioLamThucTe, decimal GioDem,
    decimal GioOT150, decimal GioOT200, decimal GioOT300, decimal GioOTDem,
    decimal GioOTPhatSinhChuaPhieu, int SoNgayThieuCham, IReadOnlyList<string> CanhBao);

public sealed record BoPhanTomTatDto(int Id, string Ma, string Ten);

/// <summary>04 §1 <c>TrangThaiBoPhanBangCong</c>.</summary>
public sealed record TrangThaiBoPhanBangCongDto(
    BoPhanTomTatDto BoPhan, int SoNhanVien, bool DaXacNhan, string? NguoiXacNhan, DateTime? ThoiDiemXacNhan,
    string? GhiChu, int SoCanhBao, string? RowVersion);

/// <summary>04 §1 <c>DieuKienChot</c>: mã điều kiện / ĐS, đạt chưa, có chặn không, số lượng vi phạm.</summary>
public sealed record DieuKienChotDto(string Ma, bool Dat, bool Chan, int SoLuong);

/// <summary>04 §1 <c>TrangThaiBangCongKy</c>.</summary>
public sealed record TrangThaiBangCongKyDto(
    int Nam, int Thang, TrangThaiKyLuong TrangThaiKy, DateOnly? HanXacNhan, DateTime? ThoiDiemTongHop,
    IReadOnlyList<TrangThaiBoPhanBangCongDto> BoPhan, IReadOnlyList<DieuKienChotDto> DieuKienChot);

/// <summary>
/// 04 §1 <c>DongDoiSoat</c>. <c>ChiTiet</c> (bổ sung) = mã con của ĐS-07 (<see cref="CanhBaoBangCong"/>) để FE hiển thị.
/// </summary>
public sealed record DongDoiSoatDto(
    string Ma, bool Chan, int? NhanVienId, DateOnly? Ngay, decimal? GiaTriBangCong, decimal? GiaTriNguon,
    string MaThongBao, string? ChiTiet = null);

public sealed record SoLuongTheoMaDoiSoatDto(string Ma, int SoLuong);

/// <summary>Kết quả chốt bảng công: trạng thái kỳ sau chốt + cảnh báo đã xác nhận.</summary>
public sealed record KetQuaChotBangCongDto(TrangThaiBangCongKyDto Ky, IReadOnlyList<string> CanhBao);
