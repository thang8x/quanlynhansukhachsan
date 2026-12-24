using HotelHR.Application.Common.VanBan;

namespace HotelHR.Tests.Application;

/// <summary>Số tiền bằng chữ cho bộ định dạng <c>:chu</c> (NFR-35).</summary>
public class SoTienBangChuTests
{
    [Theory]
    [InlineData(0, "Không đồng")]
    [InlineData(15, "Mười lăm đồng")]
    [InlineData(21, "Hai mươi mốt đồng")]
    [InlineData(105, "Một trăm lẻ năm đồng")]
    [InlineData(1_005, "Một nghìn không trăm lẻ năm đồng")]
    [InlineData(730_000, "Bảy trăm ba mươi nghìn đồng")]
    [InlineData(12_500_000, "Mười hai triệu năm trăm nghìn đồng")]
    [InlineData(1_000_000_000, "Một tỷ đồng")]
    [InlineData(2_000_015_000, "Hai tỷ không trăm mười lăm nghìn đồng")]
    public void Doc_dung_so_tien(long so, string mongDoi) => Assert.Equal(mongDoi, SoTienBangChu.Doc(so));
}
