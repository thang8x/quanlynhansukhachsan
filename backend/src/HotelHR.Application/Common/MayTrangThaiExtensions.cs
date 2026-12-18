using HotelHR.Domain.Common;

namespace HotelHR.Application.Common;

public static class MayTrangThaiExtensions
{
    public const string MaLoiChuyenTrangThai = "CHUYEN_TRANG_THAI_KHONG_HOP_LE";

    /// <summary>Chuyển trạng thái hoặc ném lỗi nghiệp vụ <c>CHUYEN_TRANG_THAI_KHONG_HOP_LE</c>.</summary>
    public static TTrangThai Chuyen<TTrangThai, THanhDong>(
        this MayTrangThai<TTrangThai, THanhDong> may, TTrangThai hienTai, THanhDong hanhDong)
        where TTrangThai : struct, Enum
        where THanhDong : struct, Enum
        => may.ThuChuyen(hienTai, hanhDong, out var moi)
            ? moi
            : throw new LoiNghiepVuException(MaLoiChuyenTrangThai, "Thao tác không thực hiện được ở trạng thái hiện tại.");
}
