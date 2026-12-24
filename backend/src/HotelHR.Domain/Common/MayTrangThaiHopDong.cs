using T = HotelHR.Domain.Enums.TrangThaiHopDong;
using A = HotelHR.Domain.Enums.HanhDongHopDong;

namespace HotelHR.Domain.Common;

/// <summary>
/// Hợp đồng / phụ lục (module-3/02 §2). Bảng tất định: <see cref="A.XacNhanDaKy"/> luôn về <see cref="T.DaKy"/>,
/// service gọi tiếp <see cref="A.KichHoat"/> khi đã tới ngày hiệu lực. <see cref="A.InTrinhKy"/> / <see cref="A.TaiKy"/>
/// giữ nguyên trạng thái (tái ký tạo HĐ mới). Nhập HĐ đã ký (FR-HD-10) tạo thẳng bản ghi HieuLuc – không qua bảng.
/// </summary>
public static class MayTrangThaiHopDong
{
    public static readonly MayTrangThai<T, A> May = new(
    [
        (T.Nhap, A.CapNhat, T.Nhap),
        (T.Nhap, A.TrinhDuyet, T.ChoDuyet),
        (T.Nhap, A.Huy, T.DaHuy),
        (T.ChoDuyet, A.Duyet, T.ChoKy),
        (T.ChoDuyet, A.TraLai, T.Nhap),
        (T.ChoDuyet, A.Huy, T.DaHuy),
        (T.ChoKy, A.ThuHoi, T.Nhap),
        (T.ChoKy, A.InTrinhKy, T.ChoKy),
        (T.ChoKy, A.XacNhanDaKy, T.DaKy),
        (T.ChoKy, A.Huy, T.DaHuy),
        (T.DaKy, A.InTrinhKy, T.DaKy),
        (T.DaKy, A.KichHoat, T.HieuLuc),
        (T.DaKy, A.Huy, T.DaHuy),
        (T.HieuLuc, A.InTrinhKy, T.HieuLuc),
        (T.HieuLuc, A.HetHan, T.HetHan),
        (T.HieuLuc, A.ChamDut, T.ChamDut),
        (T.HieuLuc, A.TaiKy, T.HieuLuc),
        (T.HetHan, A.TaiKy, T.HetHan),
    ]);

    /// <summary>BR-38: chỉ sửa / xóa khi nháp.</summary>
    public static bool DuocSua(T trangThai) => trangThai == T.Nhap;

    /// <summary>BR-42: HĐ đã hiệu lực / hết hạn / chấm dứt là hồ sơ lưu trữ – không xóa, không hủy.</summary>
    public static bool LaLuuTru(T trangThai) => trangThai is T.HieuLuc or T.HetHan or T.ChamDut;
}
