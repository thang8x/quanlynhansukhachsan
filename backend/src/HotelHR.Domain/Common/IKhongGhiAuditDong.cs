namespace HotelHR.Domain.Common;

/// <summary>
/// Đánh dấu entity sinh hàng loạt (dòng bảng lương, khoản lương) – interceptor vẫn điền ngày/người tạo
/// nhưng không ghi <c>AuditLog</c> từng dòng; service ghi một bản audit tổng hợp thay thế (module-6/03 KT-09).
/// </summary>
public interface IKhongGhiAuditDong;
