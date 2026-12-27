using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

// ── Lưới lịch (module-5/04 §1, §2.2) ──

/// <summary>Một ô NV × ngày; <c>Id = null</c> khi chưa có dòng lịch. <c>MaCa / MauCa / GioCa</c> cho người không có quyền xem danh mục ca.</summary>
public sealed record OLichDto(
    int? Id, DateOnly Ngay, int? CaId, TrangThaiLich? TrangThai, NguonLich? Nguon, int? KipId, bool DaThayDoiSauCongBo,
    BuoiNghi? NghiCoDon, bool LaNgayLe, IReadOnlyList<ViPhamRangBuoc> ViPham, string? RowVersion,
    string? MaCa = null, string? MauCa = null, string? GioCa = null);

public sealed record HangLichDto(
    int NhanVienId, string MaNhanVien, string HoTen, int? KipId, string? MaKip, bool LaDieuDong, IReadOnlyList<OLichDto> O,
    NhomLaoDong NhomLaoDong = NhomLaoDong.XoayCa);

public sealed record NgayLeTomTatDto(DateOnly Ngay, string Ten);

public sealed record LuoiLichDto(
    IReadOnlyList<HangLichDto> Hang, IReadOnlyList<DinhBienNgayDto> DinhBien, IReadOnlyList<NgayLeTomTatDto> NgayLe,
    int SoChan, int SoCanhBao, int SoNhap, bool CoTheSua, IReadOnlyList<DateOnly> KyDaChot,
    /// <summary>Vi phạm cấp ngày (RB-09 thiếu định biên) – không gắn NV.</summary>
    IReadOnlyList<ViPhamRangBuoc> ViPhamNgay);

// ── Sinh / phân / công bố (04 §4) ──

public sealed record SinhLichLenh(int BoPhanId, IReadOnlyList<int>? KipIds, DateOnly TuNgay, DateOnly DenNgay, bool GhiDeNhap);

public sealed record KetQuaSinhLichDto(int SoThem, int SoCapNhat, int SoBoQua, int SoChan, int SoCanhBao);

public sealed record OLichLenh(int NhanVienId, DateOnly Ngay, int? CaId);

/// <summary>Kết quả từng ô của <c>phanCaNhanVien</c>; <c>Loi</c> là mã thông báo (E8011, E7026, E8030…).</summary>
public sealed record KetQuaOLichDto(int NhanVienId, DateOnly Ngay, bool ThanhCong, string? Loi, IReadOnlyList<ViPhamRangBuoc> ViPham);

public sealed record KetQuaCongBoDto(int SoDong, IReadOnlyList<string> CanhBao);
