using HotelHR.Application.Services.ChamCong;

namespace HotelHR.Tests.Application;

/// <summary>B5C.1 – kiểm dòng tệp import chấm công (module-5/02 §9): L01..L07, giờ qua đêm, định dạng Excel số.</summary>
public class KiemTraDongChamCongTests
{
    private static readonly DateOnly HomNay = new(2026, 12, 17);
    private static readonly Dictionary<string, NhanVienImport> Nv = new()
    {
        ["NV1"] = new(1, new DateOnly(2024, 1, 1), null),
        ["NV2"] = new(2, new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 15)),
    };
    private static readonly (DateOnly, DateOnly)[] KyChot = [(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30))];

    private static (IReadOnlyList<DongChamCongHopLe> HopLe, IReadOnlyList<LoiDongImportDto> Loi) Kiem(params string[][] dong) =>
        KiemTraDongChamCong.Kiem(dong, Nv, KyChot, HomNay);

    [Fact]
    public void Dong_hop_le_va_gio_ra_qua_dem()
    {
        var (hopLe, loi) = Kiem(["nv1", "14/12/2026", "06:00", "14:02"], ["NV1", "13/12/2026", "21:55", "06:02"]);
        Assert.Empty(loi);
        Assert.Equal(new DateTime(2026, 12, 14, 14, 2, 0), hopLe[0].Ra);
        Assert.Equal(new DateTime(2026, 12, 14, 6, 2, 0), hopLe[1].Ra);
        Assert.Equal(3, hopLe[1].Dong);
    }

    [Theory]
    [InlineData("NVX", "14/12/2026", "06:00", "14:00", "L01")]
    [InlineData("NV1", "32/12/2026", "06:00", "14:00", "L02")]
    [InlineData("NV1", "14/12/2026", "6h", "14:00", "L03")]
    [InlineData("NV1", "14/12/2026", "", "", "L03")]
    [InlineData("NV1", "15/11/2026", "06:00", "14:00", "L05")]
    [InlineData("NV2", "16/12/2026", "06:00", "14:00", "L06")]
    [InlineData("NV1", "18/12/2026", "06:00", "14:00", "L07")]
    public void Ma_loi_dong(string ma, string ngay, string vao, string ra, string loi)
    {
        var (hopLe, ds) = Kiem([ma, ngay, vao, ra]);
        Assert.Empty(hopLe);
        Assert.Equal(loi, Assert.Single(ds).Ma);
    }

    [Fact]
    public void Trung_trong_tep_la_L04_dong_trong_bo_qua()
    {
        var (hopLe, loi) = Kiem(["NV1", "14/12/2026", "06:00", "14:00"], ["", "", "", ""], ["NV1", "14/12/2026", "06:00", "14:00"]);
        Assert.Single(hopLe);
        Assert.Equal(new LoiDongImportDto(4, null, "L04"), Assert.Single(loi));
    }

    [Fact]
    public void Chi_co_gio_vao_van_hop_le()
    {
        var (hopLe, _) = Kiem(["NV1", "14/12/2026", "06:00", ""]);
        Assert.Null(Assert.Single(hopLe).Ra);
    }

    [Fact]
    public void Doc_ngay_gio_dang_so_excel()
    {
        Assert.Equal(new DateOnly(2026, 12, 14), KiemTraDongChamCong.DocNgay("46370"));
        Assert.Equal((true, new TimeOnly(6, 0)), KiemTraDongChamCong.DocGio("0.25"));
        Assert.Equal((false, (TimeOnly?)null), KiemTraDongChamCong.DocGio("1.5"));
    }

    [Fact]
    public void Tieu_de_so_khong_dau()
    {
        Assert.True(KiemTraDongChamCong.DungTieuDe(["ma nhan vien", "NGAY", "Gio vao", "giờ ra"]));
        Assert.False(KiemTraDongChamCong.DungTieuDe(["Mã NV", "Ngày", "Giờ vào", "Giờ ra"]));
    }
}
