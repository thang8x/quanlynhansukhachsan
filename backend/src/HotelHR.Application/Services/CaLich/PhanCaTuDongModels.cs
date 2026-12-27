namespace HotelHR.Application.Services.CaLich;

/// <summary>NV xoay ca tham gia bộ giải (đã sắp theo mã – BR-TD-06 tất định).</summary>
public sealed record NhanVienPhanCa(int Id, string Ma, DateOnly NgayVaoLam, DateOnly? NgayNghiViec);

/// <summary>
/// Đầu vào bộ giải phân ca tự động (M5-AN-06 §5). <c>Khoa</c> = ô giữ nguyên (phân tay, đổi ca, đã công bố, kỳ chốt);
/// <c>CaNen</c> = ca theo mẫu kíp (khi "dùng kíp làm nền").
/// </summary>
public sealed record DauVaoPhanCaTuDong(
    int BoPhanId, DateOnly TuNgay, DateOnly DenNgay,
    IReadOnlyList<NhanVienPhanCa> NhanVien,
    IReadOnlyList<int> CaLam, int CaOff,
    DuLieuRangBuoc DuLieu,
    IReadOnlySet<(int NhanVienId, DateOnly Ngay)> Khoa,
    IReadOnlyDictionary<(int NhanVienId, DateOnly Ngay), int> CaNen,
    int GioiHanMiliGiay);

public sealed record ThieuDinhBienDto(DateOnly Ngay, int CaId, int Can, int Co);

public sealed record ChiSoCongBangNVDto(int NhanVienId, int SoCaDem, int SoNgayCuoiTuan, decimal TongGio);

/// <summary>Kết quả thuần: ô do bộ giải gán (không gồm ô khóa).</summary>
public sealed record KetQuaGiaiPhanCa(
    IReadOnlyDictionary<(int NhanVienId, DateOnly Ngay), int> O,
    IReadOnlyList<ThieuDinhBienDto> Thieu,
    decimal TyLeLapDinhBien,
    IReadOnlyList<ChiSoCongBangNVDto> CongBang,
    IReadOnlyList<ViPhamRangBuoc> CanhBao);

/// <summary>Ô đề xuất trả FE (API-TD-01): <c>LaThayDoi</c> = khác ca của dòng hiện có (hoặc ô mới).</summary>
public sealed record OLichDeXuatDto(int NhanVienId, DateOnly Ngay, int CaId, bool LaThayDoi);

public sealed record KetQuaPhanCaTuDongDto(
    IReadOnlyList<OLichDeXuatDto> O,
    decimal TyLeLapDinhBien,
    IReadOnlyList<ThieuDinhBienDto> OThieu,
    IReadOnlyList<ViPhamRangBuoc> CanhBao,
    IReadOnlyList<ChiSoCongBangNVDto> CongBang,
    int SoOGhi,
    int SoOBoQua);

public sealed record PhanCaTuDongLenh(int BoPhanId, DateOnly TuNgay, DateOnly DenNgay, bool DungKipLamNen = true, bool GhiDeNhapTuDong = true);
