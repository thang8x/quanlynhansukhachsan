using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.ChotKy;

/// <summary>Trạng thái kỳ đơn từ tháng (module-4/04 <c>TrangThaiKyDonTu</c>); kỳ chưa có <c>KyLuong</c> ⇒ coi như mở.</summary>
public sealed record TrangThaiKyDonTuDto(
    int Nam, int Thang, DateOnly TuNgay, DateOnly DenNgay, TrangThaiKyLuong TrangThai, DateTime? ThoiDiemChot,
    int DonChoDuyet, int PhieuChuaXacNhan, int DonThieuGiayTo);

/// <summary>Kết quả chốt kỳ: trạng thái mới + cảnh báo không chặn (W7004).</summary>
public sealed record KetQuaChotKyDonTuDto(TrangThaiKyDonTuDto Ky, IReadOnlyList<string> CanhBao);

/// <summary>Số lượng theo mã (VD số ngày theo mã loại nghỉ).</summary>
public sealed record SoLuongTheoMaDto(string Ma, decimal SoLuong);

/// <summary>Giờ OT theo (loại ngày × đêm): giờ và giờ × hệ số.</summary>
public sealed record GioOTTheoLoaiDto(LoaiOT LoaiNgay, bool LaDem, decimal SoGio, decimal GioQuyDoi);

/// <summary>Một dòng tổng hợp nghỉ & OT tháng của NV (module-4/04 <c>DongTongHopThang</c>, BR-KY-04).</summary>
public sealed record DongTongHopThangDto(
    int NhanVienId, IReadOnlyList<SoLuongTheoMaDto> NgayNghiTheoLoai, IReadOnlyList<GioOTTheoLoaiDto> GioOT,
    decimal GioNghiBuQuyDoi, decimal GioPhanChenh, decimal GioHetHanChuyenTien, decimal NgayPhepThanhToan,
    decimal GioBuThanhToan, decimal NgayPhepTonQuyDoi, int ThieuGiayTo);
