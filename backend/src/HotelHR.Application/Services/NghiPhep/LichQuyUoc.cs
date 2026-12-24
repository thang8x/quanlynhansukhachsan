using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep;

/// <summary>Một ngày trong lịch làm việc của NV.</summary>
/// <param name="GioChuan">Giờ chuẩn của ngày; 0 khi không phải ngày làm việc.</param>
public sealed record NgayLich(DateOnly Ngay, LoaiNgayLich Loai, decimal GioChuan);

/// <summary>
/// Nguồn lịch làm việc cho nghiệp vụ nghỉ phép / OT (module-4/02 §2). M4 dùng lịch quy ước
/// (<see cref="LichQuyUocService"/>); M5 thay bằng cài đặt đọc lịch phân ca đã công bố.
/// </summary>
public interface ILichLamViecNguon
{
    /// <summary>Lịch từng ngày trong [tuNgay, denNgay] (gồm hai đầu) của mỗi NV; NV không tồn tại bị bỏ qua.</summary>
    Task<IReadOnlyDictionary<int, IReadOnlyList<NgayLich>>> LayLichAsync(
        IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
}

/// <summary>Quy tắc phân loại ngày của lịch quy ước – hàm thuần (BR-CH-02, BR-CH-03).</summary>
public static class LichQuyUoc
{
    /// <param name="loaiNgayLe">Loại ngày lễ nếu <paramref name="ngay"/> là ngày lễ; null nếu không.</param>
    /// <param name="khaiBaoNghi">Khai báo của NV Xoay ca cho ngày này (true = nghỉ, false = làm); null nếu không có.</param>
    public static LoaiNgayLich PhanLoai(NhomLaoDong nhom, DateOnly ngayVaoLam, DateOnly? ngayNghiViec, DateOnly ngay,
        LoaiNgayLe? loaiNgayLe, bool? khaiBaoNghi)
    {
        if (ngay < ngayVaoLam || ngayNghiViec is DateOnly nghi && ngay > nghi)
            return LoaiNgayLich.KhongThuocNhanSu;

        // Ngày nghỉ bù lễ (Nhà nước hoán đổi) chỉ áp dụng khối hành chính; Xoay ca coi như ngày thường.
        if (loaiNgayLe is LoaiNgayLe loai && !(loai == LoaiNgayLe.NghiBuLe && nhom == NhomLaoDong.XoayCa))
            return LoaiNgayLich.Le;

        if (nhom == NhomLaoDong.BO)
            return ngay.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? LoaiNgayLich.NghiTuan : LoaiNgayLich.LamViec;

        if (khaiBaoNghi is bool laNghi)
            return laNghi ? LoaiNgayLich.NghiTuan : LoaiNgayLich.LamViec;

        return ngay.DayOfWeek == DayOfWeek.Sunday ? LoaiNgayLich.NghiTuan : LoaiNgayLich.LamViec;
    }
}
