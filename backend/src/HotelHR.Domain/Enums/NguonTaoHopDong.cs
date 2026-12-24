namespace HotelHR.Domain.Enums;

/// <summary>Nguồn tạo hợp đồng / phụ lục (module-3/03 §2).</summary>
public enum NguonTaoHopDong
{
    ThuCong = 1,
    TuyenDung = 2,
    QuyetDinh = 3,
    /// <summary>Nhập HĐ đã ký trước go-live (FR-HD-10).</summary>
    NhapLieu = 4,
    TaiKy = 5,
}
