using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Common;

/// <summary>
/// Vòng đời quyết định nhân sự (02 §7.1, BR-14): sửa khi nháp · ký khi nháp · áp dụng khi đã ký ·
/// hủy khi chưa áp dụng. Điều kiện ngày hiệu lực kiểm ở service.
/// </summary>
public static class MayTrangThaiQuyetDinh
{
    public static readonly MayTrangThai<TrangThaiQuyetDinh, HanhDongQuyetDinh> May = new(
    [
        (TrangThaiQuyetDinh.Nhap, HanhDongQuyetDinh.CapNhat, TrangThaiQuyetDinh.Nhap),
        (TrangThaiQuyetDinh.Nhap, HanhDongQuyetDinh.Ky, TrangThaiQuyetDinh.DaKy),
        (TrangThaiQuyetDinh.Nhap, HanhDongQuyetDinh.Huy, TrangThaiQuyetDinh.DaHuy),
        (TrangThaiQuyetDinh.DaKy, HanhDongQuyetDinh.ApDung, TrangThaiQuyetDinh.DaApDung),
        (TrangThaiQuyetDinh.DaKy, HanhDongQuyetDinh.Huy, TrangThaiQuyetDinh.DaHuy),
    ]);
}
