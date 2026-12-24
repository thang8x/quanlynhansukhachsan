namespace HotelHR.Application.Common;

/// <summary>
/// Lỗi nghiệp vụ có mã (vd. <c>DANG_NHAP_THAT_BAI</c>). Tầng GraphQL chuyển thành phần tử <c>loi</c>
/// trong payload của mutation thay vì lỗi hệ thống.
/// </summary>
/// <param name="chiTiet">Dữ liệu kèm mã cho FE (vd. danh sách trường thiếu của <c>THIEU_DU_LIEU_IN</c>) – không phải câu chữ.</param>
public class LoiNghiepVuException(string ma, string thongDiep, IReadOnlyList<string>? chiTiet = null) : Exception(thongDiep)
{
    public string Ma { get; } = ma;

    public IReadOnlyList<string>? ChiTiet { get; } = chiTiet;
}
