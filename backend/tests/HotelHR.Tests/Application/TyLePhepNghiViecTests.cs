using HotelHR.Application.Services.NghiPhep.NghiViec;

namespace HotelHR.Tests.Application;

/// <summary>B4E.2 – định mức phép tỷ lệ khi nghỉ việc (02 §7 bước 2).</summary>
public class TyLePhepNghiViecTests
{
    [Theory]
    [InlineData("2020-01-02", "2027-06-30", 6)]   // đủ 6 tháng đầu năm
    [InlineData("2020-01-02", "2027-06-14", 5)]   // 14/30 ngày tháng 6 < 1/2
    [InlineData("2020-01-02", "2027-06-15", 6)]   // 15/30 = 1/2 ⇒ đủ
    [InlineData("2027-03-20", "2027-06-30", 3)]   // tháng 3 chỉ 12/31 ngày ⇒ không tính
    [InlineData("2027-03-10", "2027-03-31", 1)]   // 22/31 ngày ⇒ đủ
    [InlineData("2028-01-01", "2028-01-01", 0)]   // năm khác
    public void So_thang_du_dieu_kien(string vao, string nghi, int ky)
    {
        var nam = DateOnly.Parse(nghi).Year == 2028 ? 2027 : DateOnly.Parse(nghi).Year;
        Assert.Equal(ky, TyLePhepNghiViec.SoThangDuDieuKien(DateOnly.Parse(vao), DateOnly.Parse(nghi), nam, 0.5m));
    }

    [Theory]
    [InlineData(12, 6, 6)]
    [InlineData(14, 5, 6)]   // 5,83 ⇒ 6
    [InlineData(13, 1, 1)]   // 1,08 ⇒ 1
    [InlineData(12, 1, 1)]
    public void Dinh_muc_ty_le_lam_tron(decimal dinhMuc, int soThang, decimal ky) =>
        Assert.Equal(ky, TyLePhepNghiViec.DinhMucTyLe(dinhMuc, soThang));

    [Theory]
    [InlineData(6, 12, 10, -6)]   // đủ khả dụng
    [InlineData(6, 12, 2, -2)]    // đã nghỉ vượt ⇒ chỉ về 0
    [InlineData(6, 12, -1, 0)]    // khả dụng âm ⇒ không trừ
    [InlineData(6, 4, 4, 2)]      // năm đầu tích lũy thiếu ⇒ cộng
    public void Dieu_chinh_khong_lam_kha_dung_am(decimal tyLe, decimal daCap, decimal khaDung, decimal ky) =>
        Assert.Equal(ky, TyLePhepNghiViec.DieuChinh(tyLe, daCap, khaDung));
}
