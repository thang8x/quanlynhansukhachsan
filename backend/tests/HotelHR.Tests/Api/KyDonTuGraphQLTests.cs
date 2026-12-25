using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 4E qua API thật: quyền chốt / mở khóa kỳ, đổi nghỉ bù, lỗi qua payload, truy vấn tổng hợp tháng của FE.</summary>
public class KyDonTuGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private const string LoiMa = "loi { ... on LoiNghiepVu { ma chiTiet } }";

    private async Task<JsonElement> GuiAsync(string query, string? token = null)
    {
        var client = factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await client.PostAsJsonAsync("/graphql", new { query });
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<string> DangNhapAsync(string ten)
    {
        var json = await GuiAsync($$"""
            mutation { dangNhap(input: { tenDangNhap: "{{ten}}", matKhau: "{{TaiKhoanDemo.MatKhau}}" }) { ketQua { accessToken } } }
            """);
        return json.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua").GetProperty("accessToken").GetString()!;
    }

    private static string? MaLoi(JsonElement json) =>
        json.TryGetProperty("errors", out var e) ? e[0].GetProperty("extensions").GetProperty("code").GetString() : null;

    private static JsonElement Payload(JsonElement json, string ten)
    {
        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
        return json.GetProperty("data").GetProperty(ten);
    }

    [Fact]
    public async Task Chua_dang_nhap_va_nhan_vien_bi_chan()
    {
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("{ trangThaiKyDonTu(nam: 2027, thang: 3) { trangThai } }")));
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { chotKyDonTu(input: { nam: 2027, thang: 3 }) { ketQua { canhBao } {{LoiMa}} } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { moKhoaKyDonTu(input: { nam: 2027, thang: 3, lyDo: "x" }) { ketQua { trangThai } {{LoiMa}} } }
            """, nv)));
        Assert.Equal("KHONG_TIM_THAY", Payload(await GuiAsync($$"""
            mutation { quyDoiOTSangNghiBu(input: { id: 999999, rowVersion: "AAAAAAAAAAA=" }) { ketQua { phieu { id } } {{LoiMa}} } }
            """, nv), "quyDoiOTSangNghiBu").GetProperty("loi")[0].GetProperty("ma").GetString());
    }

    [Fact]
    public async Task HR_xem_trang_thai_mo_khoa_ky_dang_mo_bao_loi_va_tong_hop()
    {
        var hr = await DangNhapAsync("hr.demo");
        var tt = Payload(await GuiAsync("""
            { trangThaiKyDonTu(nam: 2031, thang: 5) { nam thang tuNgay denNgay trangThai thoiDiemChot donChoDuyet phieuChuaXacNhan donThieuGiayTo } }
            """, hr), "trangThaiKyDonTu");
        Assert.Equal(("MO", "2031-05-31"), (tt.GetProperty("trangThai").GetString(), tt.GetProperty("denNgay").GetString()));

        var mo = Payload(await GuiAsync($$"""
            mutation { moKhoaKyDonTu(input: { nam: 2031, thang: 5, lyDo: "Thử" }) { ketQua { trangThai } {{LoiMa}} } }
            """, hr), "moKhoaKyDonTu");
        Assert.Equal("DON_SAI_TRANG_THAI", mo.GetProperty("loi")[0].GetProperty("ma").GetString());

        var th = Payload(await GuiAsync("""
            { tongHopNghiVaOTThang(nam: 2031, thang: 5, first: 50) { totalCount nodes {
                nhanVien { id maNhanVien hoTen } ngayNghiTheoLoai { ma soLuong } gioOT { loaiNgay laDem soGio gioQuyDoi }
                gioNghiBuQuyDoi gioPhanChenh gioHetHanChuyenTien ngayPhepThanhToan gioBuThanhToan ngayPhepTonQuyDoi thieuGiayTo } } }
            """, hr), "tongHopNghiVaOTThang");
        Assert.Equal(0, th.GetProperty("totalCount").GetInt32());
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", MaLoi(await GuiAsync("{ trangThaiKyDonTu(nam: 2027, thang: 13) { nam } }", hr)));
    }
}
