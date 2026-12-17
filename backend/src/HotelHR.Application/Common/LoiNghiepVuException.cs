namespace HotelHR.Application.Common;

/// <summary>
/// Lỗi nghiệp vụ có mã (vd. <c>DANG_NHAP_THAT_BAI</c>). Tầng GraphQL chuyển thành phần tử <c>loi</c>
/// trong payload của mutation thay vì lỗi hệ thống.
/// </summary>
public class LoiNghiepVuException(string ma, string thongDiep) : Exception(thongDiep)
{
    public string Ma { get; } = ma;
}
