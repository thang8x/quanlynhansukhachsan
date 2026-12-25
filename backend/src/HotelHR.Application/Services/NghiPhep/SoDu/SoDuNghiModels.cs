using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.SoDu;

/// <summary>
/// Số dư nghỉ của NV trong năm phép (module-4/04 <c>SoDuNghi</c>). Phép: ngày; nghỉ bù: giờ.
/// <see cref="NghiBuDuKien"/> = Σ giờ phiếu OT đã duyệt chọn nghỉ bù chưa xác nhận × hệ số (đợt 4E, không ghi sổ).
/// </summary>
public sealed record SoDuNghiDto(
    int NhanVienId, int NamPhep, decimal DinhMuc, decimal DaCap, decimal DaDung, decimal ChoDuyet, decimal ConLai,
    decimal TonNamTruoc, DateOnly? HanTon, decimal NghiBuConLai, decimal NghiBuDuKien, decimal NghiBuSapHetHan,
    IReadOnlyList<NguonBu> NguonNghiBu);

/// <summary>Một bút toán sổ cái (module-4/04 <c>ButToanNghi</c>).</summary>
public sealed record ButToanNghiDto(
    int Id, LoaiQuyNghi LoaiQuy, LoaiButToanNghi LoaiButToan, decimal SoLuong, int? NamPhep, DateOnly NgayHieuLuc,
    DateOnly? NgayHetHan, int? DonTuId, int? ButToanGocId, string? GhiChu, DateTime NgayTao, string? NguoiTao);

/// <summary>Bộ lọc danh sách số dư (FR-SD-02).</summary>
public sealed record BoLocSoDuNghi(int Nam, int? BoPhanId, string? TimKiem, bool? SapMatTon, bool? NghiBuSapHetHan);

/// <summary>Lệnh điều chỉnh số dư tay (FR-SD-03). Phép: <see cref="NamPhep"/> bắt buộc; nghỉ bù: cộng cần hạn.</summary>
public sealed record DieuChinhSoDuLenh(
    int NhanVienId, LoaiQuyNghi LoaiQuy, decimal SoLuong, int? NamPhep, DateOnly NgayHieuLuc, DateOnly? NgayHetHan,
    string? LyDo);

/// <summary>Kết quả nhập số dư đầu kỳ: số dòng / số bút toán ghi mới (dòng đã nhập trước bị bỏ qua nhờ khóa nguồn).</summary>
public sealed record KetQuaNhapSoDuDto(int SoDong, int SoButToanMoi);
