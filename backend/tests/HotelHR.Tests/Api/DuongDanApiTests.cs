using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>
/// Phase 3 triển khai Azure (Cách A): SWA Linked Backend chỉ proxy <c>/api/*</c> ⇒ mọi endpoint phải dùng được
/// cả có và không có tiền tố <c>/api</c>; <c>/health/live</c> là liveness không chạm DB.
/// </summary>
public class DuongDanApiTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    [Theory]
    [InlineData("/health")]
    [InlineData("/api/health")]
    [InlineData("/health/live")]
    [InlineData("/api/health/live")]
    public async Task Health_tra_Healthy_ca_co_va_khong_tien_to(string duongDan)
    {
        var res = await factory.CreateClient().GetAsync(duongDan);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("Healthy", await res.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("/graphql")]
    [InlineData("/api/graphql")]
    public async Task GraphQL_dang_nhap_duoc_qua_ca_hai_duong_dan(string duongDan)
    {
        var res = await factory.CreateClient().PostAsJsonAsync(duongDan, new
        {
            query = $$"""
                mutation { dangNhap(input: { tenDangNhap: "hr.demo", matKhau: "{{TaiKhoanDemo.MatKhau}}" }) { ketQua { accessToken } } }
                """,
        });
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();

        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
        var token = json.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua").GetProperty("accessToken").GetString();
        Assert.False(string.IsNullOrEmpty(token));
    }

    [Theory]
    [InlineData("/tep/tai-lieu/1")]
    [InlineData("/api/tep/tai-lieu/1")]
    public async Task Tai_tep_chua_dang_nhap_bi_401_ca_hai_duong_dan(string duongDan)
    {
        var res = await factory.CreateClient().GetAsync(duongDan);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Tai_tep_co_token_qua_tien_to_api_van_kiem_quyen()
    {
        var client = factory.CreateClient();
        var dangNhap = await client.PostAsJsonAsync("/api/graphql", new
        {
            query = $$"""
                mutation { dangNhap(input: { tenDangNhap: "hr.demo", matKhau: "{{TaiKhoanDemo.MatKhau}}" }) { ketQua { accessToken } } }
                """,
        });
        var token = (await dangNhap.Content.ReadFromJsonAsync<JsonElement>())
            .GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua").GetProperty("accessToken").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/tep/khong-co-loai/1")).StatusCode);
    }
}
