using HotelHR.Application.Common;

namespace HotelHR.Tests.Application;

public class ChuoiTiengVietTests
{
    [Theory]
    [InlineData("Nguyễn Đức Ánh", "Nguyen Duc Anh")]
    [InlineData("Lê Thị Hà", "Le Thi Ha")]
    [InlineData("TRƯƠNG QUỐC BẢO", "TRUONG QUOC BAO")]
    [InlineData("Phạm Văn Đạt", "Pham Van Dat")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void Bo_dau_giu_hoa_thuong(string? vao, string ra) => Assert.Equal(ra, ChuoiTiengViet.BoDau(vao));

    [Theory]
    [InlineData("  Lê   Thị Hà ", "le thi ha")]
    [InlineData("Đoàn Ngọc Ưng", "doan ngoc ung")]
    // Chuỗi tổ hợp (NFD – gõ từ một số bộ gõ) phải cho cùng kết quả với dựng sẵn (NFC).
    [InlineData("Nguye\u0302\u0303n", "nguyen")]
    public void Khoa_tim_kiem_chu_thuong_gop_khoang_trang(string vao, string ra) =>
        Assert.Equal(ra, ChuoiTiengViet.TaoKhoaTimKiem(vao));
}
