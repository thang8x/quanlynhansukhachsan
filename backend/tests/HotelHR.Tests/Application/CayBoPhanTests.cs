using HotelHR.Application.Services.ToChuc;

namespace HotelHR.Tests.Application;

public class CayBoPhanTests
{
    // 1 Tiền sảnh ─┬─ 2 Lễ tân ── 4 Ca đêm
    //              └─ 3 Concierge
    // 5 Bếp
    private static readonly Dictionary<int, int?> Cay = new() { [1] = null, [2] = 1, [3] = 1, [4] = 2, [5] = null };

    [Fact]
    public void To_tien_tu_gan_den_xa_gom_chinh_no() =>
        Assert.Equal([4, 2, 1], CayBoPhan.ToTienVaChinhNo(4, Cay));

    [Fact]
    public void Hau_due_gom_moi_cap() =>
        Assert.Equal(new HashSet<int> { 1, 2, 3, 4 }, CayBoPhan.HauDueVaChinhNo(1, Cay).ToHashSet());

    [Theory]
    [InlineData(1, 4, true)]  // cha mới là cháu ⇒ vòng
    [InlineData(1, 1, true)]  // tự làm cha
    [InlineData(2, 3, false)] // chuyển sang nhánh anh em
    [InlineData(4, 5, false)]
    public void Phat_hien_vong_lap(int boPhan, int chaMoi, bool vong) =>
        Assert.Equal(vong, CayBoPhan.TaoVongLap(boPhan, chaMoi, Cay));

    [Fact]
    public void Du_lieu_loi_co_vong_khong_treo()
    {
        var loi = new Dictionary<int, int?> { [1] = 2, [2] = 1 };
        Assert.Equal([1, 2], CayBoPhan.ToTienVaChinhNo(1, loi));
    }
}
