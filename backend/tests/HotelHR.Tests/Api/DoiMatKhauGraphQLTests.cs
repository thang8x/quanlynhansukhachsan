using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Lớp riêng (fixture riêng) vì test đổi mật khẩu của <c>moi.demo</c>.</summary>
public class DoiMatKhauGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private async Task<JsonElement> GuiAsync(string query, string? token = null)
    {
        var client = factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await client.PostAsJsonAsync("/graphql", new { query });
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static string DoiMatKhau(string cu, string moi) => $$"""
        mutation { doiMatKhau(input: { matKhauCu: "{{cu}}", matKhauMoi: "{{moi}}" }) {
          ketQua { accessToken }
          loi { ... on LoiNghiepVu { ma } } } }
        """;

    [Fact]
    public async Task Tai_khoan_moi_doi_mat_khau_xong_thi_xem_duoc_dashboard()
    {
        var dn = await GuiAsync($$"""
            mutation { dangNhap(input: { tenDangNhap: "moi.demo", matKhau: "{{TaiKhoanDemo.MatKhau}}" }) { ketQua { accessToken } } }
            """);
        var tokenTam = dn.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua").GetProperty("accessToken").GetString();

        // Lỗi nghiệp vụ trả trong trường `loi`.
        var loi = await GuiAsync(DoiMatKhau("SaiCu@1234", "MatKhauMoi@2026"), tokenTam);
        Assert.Equal("MAT_KHAU_CU_KHONG_DUNG",
            loi.GetProperty("data").GetProperty("doiMatKhau").GetProperty("loi")[0].GetProperty("ma").GetString());

        var ok = await GuiAsync(DoiMatKhau(TaiKhoanDemo.MatKhau, "MatKhauMoi@2026"), tokenTam);
        Assert.False(ok.TryGetProperty("errors", out var errors), errors.ToString());
        var tokenMoi = ok.GetProperty("data").GetProperty("doiMatKhau").GetProperty("ketQua").GetProperty("accessToken").GetString();

        var dashboard = await GuiAsync("{ tongQuanDashboard { phamVi } }", tokenMoi);
        Assert.False(dashboard.TryGetProperty("errors", out errors), errors.ToString());
    }

    [Fact]
    public async Task Doi_mat_khau_yeu_cau_dang_nhap()
    {
        var json = await GuiAsync(DoiMatKhau("a", "b"));
        Assert.Equal("AUTH_NOT_AUTHENTICATED",
            json.GetProperty("errors")[0].GetProperty("extensions").GetProperty("code").GetString());
    }
}
