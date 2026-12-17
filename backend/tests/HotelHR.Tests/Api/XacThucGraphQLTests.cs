using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

public class XacThucGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private async Task<JsonElement> GuiAsync(string query, string? accessToken = null)
    {
        var client = factory.CreateClient();
        if (accessToken is not null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var res = await client.PostAsJsonAsync("/graphql", new { query });
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Fact]
    public async Task Phien_ban_he_thong_khong_can_dang_nhap()
    {
        var json = await GuiAsync("{ phienBanHeThong { tenUngDung moiTruong } }");
        Assert.Equal("Hotel HR", json.GetProperty("data").GetProperty("phienBanHeThong").GetProperty("tenUngDung").GetString());
    }

    [Fact]
    public async Task Dang_nhap_sai_tra_loi_nghiep_vu_trong_payload()
    {
        var json = await GuiAsync("""
            mutation { dangNhap(input: { tenDangNhap: "khongtontai", matKhau: "x" }) {
              ketQua { accessToken } loi { ... on LoiNghiepVu { ma message } } } }
            """);
        var payload = json.GetProperty("data").GetProperty("dangNhap");
        Assert.Equal(JsonValueKind.Null, payload.GetProperty("ketQua").ValueKind);
        Assert.Equal("DANG_NHAP_THAT_BAI", payload.GetProperty("loi")[0].GetProperty("ma").GetString());
    }

    [Fact]
    public async Task Toi_yeu_cau_dang_nhap_va_tra_dung_nguoi_dung_khi_co_token()
    {
        var chuaDangNhap = await GuiAsync("{ toi { tenDangNhap } }");
        Assert.Equal("AUTH_NOT_AUTHENTICATED",
            chuaDangNhap.GetProperty("errors")[0].GetProperty("extensions").GetProperty("code").GetString());

        var login = await GuiAsync($$"""
            mutation { dangNhap(input: { tenDangNhap: "admin", matKhau: "{{SqliteTestHost.AdminMatKhau}}" }) {
              ketQua { accessToken } loi { __typename } } }
            """);
        var token = login.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua").GetProperty("accessToken").GetString();

        var toi = await GuiAsync("{ toi { tenDangNhap vaiTro } }", token);
        var data = toi.GetProperty("data").GetProperty("toi");
        Assert.Equal("admin", data.GetProperty("tenDangNhap").GetString());
        Assert.Equal("Admin", data.GetProperty("vaiTro")[0].GetString());
    }

    [Fact]
    public async Task Health_check_tra_ve_healthy()
    {
        var res = await factory.CreateClient().GetAsync("/health");
        Assert.Equal("Healthy", await res.Content.ReadAsStringAsync());
    }
}
