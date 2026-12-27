using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.DinhBienMua;

/// <summary>Mã lỗi / cảnh báo đợt 5F – định biên theo mùa (M5-AN-05 §7). FE ánh xạ trong <c>maThongBao.ts</c>.</summary>
public static class MaLoiDinhBienMua
{
    /// <summary>E8060 – hai mùa cùng ưu tiên chồng ngày.</summary>
    public const string MuaChongNgay = "MUA_CHONG_NGAY";
    /// <summary>E8061 – tổng tỉ lệ phân bổ ca khác 100 %.</summary>
    public const string TyLePhanBoKhongDu = "TY_LE_PHAN_BO_KHONG_DU";
    /// <summary>E8062 – chưa có kế hoạch công suất / định mức cho khoảng tính.</summary>
    public const string ThieuKeHoachCongSuat = "THIEU_KE_HOACH_CONG_SUAT";
    /// <summary>W8060 – định biên đề xuất vượt khả năng nhân sự.</summary>
    public const string CanhBaoVuotKhaNang = "W8060";
}

/// <summary>Mã lỗi dòng import kế hoạch công suất (mã báo cáo, FE dịch qua <c>dinhBien.loiDong.*</c>).</summary>
public static class MaLoiDongKeHoach
{
    public const string NgaySai = "K01";
    public const string SoSai = "K02";
    public const string TrungDong = "K03";
    public const string LoaiSai = "K04";
}

public sealed record MuaKinhDoanhDto(int Id, string Ma, string Ten, DateOnly TuNgay, DateOnly DenNgay, int UuTien, bool LapHangNam,
    bool DangHoatDong, string? MauHienThi, string RowVersion);

public sealed record ThongTinMuaLenh(string Ma, string Ten, DateOnly TuNgay, DateOnly DenNgay, int UuTien, bool LapHangNam, string? MauHienThi);

public sealed record KeHoachCongSuatNgayDto(DateOnly Ngay, bool LaThucTe, int SoPhongBan, int? SoPhongTra, int? SoKhach, int? SoSuatAn,
    NguonKeHoachCongSuat Nguon);

public sealed record DongKeHoachLenh(DateOnly Ngay, bool LaThucTe, int SoPhongBan, int? SoPhongTra, int? SoKhach, int? SoSuatAn);

public sealed record KetQuaImportKeHoachDto(int SoDongHopLe, int SoDongLoi, IReadOnlyList<ChamCong.LoiDongImportDto> Loi);

public sealed record DinhMucCaDto(CaTomTatDto Ca, decimal TyLePhanBo, int SanToiThieu);

public sealed record DinhMucNangSuatDto(int Id, int BoPhanId, ChiSoDan ChiSoDan, decimal NangSuatMoiNguoiCa, DateOnly HieuLucTu,
    string? GhiChu, IReadOnlyList<DinhMucCaDto> Ca);

public sealed record DinhMucCaLenh(int CaId, decimal TyLePhanBo, int SanToiThieu);

public sealed record LuuDinhMucLenh(int BoPhanId, ChiSoDan ChiSoDan, decimal NangSuatMoiNguoiCa, DateOnly HieuLucTu, string? GhiChu,
    IReadOnlyList<DinhMucCaLenh> Ca);

/// <summary>Một ô ma trận đề xuất: ca × loại ngày (BR-DX-02).</summary>
public sealed record ODeXuatDinhBienDto(int CaId, LoaiNgay LoaiNgay, int? HienHanh, int DeXuat, int SoNgay);

/// <summary>Đề xuất của một ngày × ca (BR-DX-01) – chuỗi để vẽ biểu đồ.</summary>
public sealed record DeXuatNgayDto(DateOnly Ngay, LoaiNgay LoaiNgay, int ChiSo, int CaId, int SoNguoi);

/// <summary>Khả năng nhân sự (BR-DX-04): người-ca / tuần cần theo đề xuất ↔ có (NV xoay ca × 6 ngày).</summary>
public sealed record KhaNangNhanSuDto(decimal CanMoiTuan, decimal CoMoiTuan, decimal ThieuMoiTuan, decimal TyLeThieu, int SoNhanVien);

public sealed record KetQuaDeXuatDinhBienDto(int BoPhanId, int? MuaKinhDoanhId, int Nam, IReadOnlyList<CaTomTatDto> Ca,
    IReadOnlyList<ODeXuatDinhBienDto> O, IReadOnlyList<DeXuatNgayDto> Ngay, KhaNangNhanSuDto KhaNang, IReadOnlyList<string> CanhBao);

public sealed record DongApDungLenh(int CaId, LoaiNgay LoaiNgay, int SoNguoi);

/// <summary>Năng suất thực một ngày × ca (BR-DM-01).</summary>
public sealed record DiemNangSuatDto(DateOnly Ngay, int CaId, int ChiSo, int SoNguoi, decimal NangSuat);

public sealed record BaoCaoHieuChinhDto(int BoPhanId, DateOnly TuNgay, DateOnly DenNgay, decimal? NangSuatHienHanh, decimal? NangSuatTrungVi,
    int SoNgayDuLieu, decimal? HeSoA, decimal? HeSoB, decimal? R2, IReadOnlyList<DiemNangSuatDto> Diem);
