using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 5D qua API thật: quyền bảng công, trạng thái kỳ, danh sách, đối soát, lỗi nghiệp vụ qua payload.</summary>
public class BangCongGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("{ trangThaiBangCong(nam: 2031, thang: 5) { nam } }")));
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { chotBangCong(input: { nam: 2031, thang: 5 }) { ketQua { canhBao } {{LoiMa}} } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { moKhoaBangCong(input: { nam: 2031, thang: 5, lyDo: "x" }) { ketQua { nam } {{LoiMa}} } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { xacNhanBangCongBoPhan(input: { nam: 2031, thang: 5, boPhanId: 1 }) { ketQua { daXacNhan } {{LoiMa}} } }
            """, nv)));
    }

    [Fact]
    public async Task HR_xem_trang_thai_danh_sach_doi_soat_va_mo_khoa_ky_dang_mo_bao_loi()
    {
        var hr = await DangNhapAsync("hr.demo");
        var tt = Payload(await GuiAsync("""
            { trangThaiBangCong(nam: 2031, thang: 5) { nam thang trangThaiKy hanXacNhan thoiDiemTongHop
                boPhan { boPhan { id } soNhanVien daXacNhan soCanhBao } dieuKienChot { ma dat chan soLuong } } }
            """, hr), "trangThaiBangCong");
        Assert.Equal("MO", tt.GetProperty("trangThaiKy").GetString());
        Assert.True(tt.GetProperty("dieuKienChot").GetArrayLength() > 0);

        var ds = Payload(await GuiAsync("""
            { bangCongThang(nam: 2031, thang: 5, first: 5) { totalCount nodes { nhanVienId maNhanVien hoTen congChuan congThucTe canhBao } } }
            """, hr), "bangCongThang");
        Assert.True(ds.GetProperty("totalCount").GetInt32() >= 0);

        var dsoat = Payload(await GuiAsync("""
            { doiSoatBangCong(nam: 2031, thang: 5) { tongTheoMa { ma soLuong } dong(first: 5) { totalCount } } }
            """, hr), "doiSoatBangCong");
        Assert.Equal(JsonValueKind.Array, dsoat.GetProperty("tongTheoMa").ValueKind);

        var mo = Payload(await GuiAsync($$"""
            mutation { moKhoaBangCong(input: { nam: 2031, thang: 5, lyDo: "Thử" }) { ketQua { nam } {{LoiMa}} } }
            """, hr), "moKhoaBangCong");
        Assert.Equal("DON_SAI_TRANG_THAI", mo.GetProperty("loi")[0].GetProperty("ma").GetString());
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", MaLoi(await GuiAsync("{ trangThaiBangCong(nam: 2031, thang: 13) { nam } }", hr)));
    }
}
