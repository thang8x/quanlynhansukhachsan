using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

public class DashboardGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private async Task<JsonElement> GuiAsync(string query, string? token = null)
    {
        var client = factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await client.PostAsJsonAsync("/graphql", new { query });
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<(string Token, JsonElement NguoiDung)> DangNhapAsync(string ten, string matKhau)
    {
        var json = await GuiAsync($$"""
            mutation { dangNhap(input: { tenDangNhap: "{{ten}}", matKhau: "{{matKhau}}" }) {
              ketQua { accessToken nguoiDung { nhomGiaoDien } } } }
            """);
        var kq = json.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua");
        return (kq.GetProperty("accessToken").GetString()!, kq.GetProperty("nguoiDung"));
    }

    private const string QueryDashboard = """
        { toi { nhomGiaoDien }
          tongQuanDashboard {
            phamVi nhomGiaoDien
            kpiNhanSu { daTrienKhai tongNhanVienDangLam }
            theCaNhan { daTrienKhai }
            canhBaoHopDong { daTrienKhai soNgayCanhBao danhSach { loai } }
            hangChoDuyet { daTrienKhai cheDo tongSo } } }
        """;

    [Theory]
    [InlineData("admin", SqliteTestHost.AdminMatKhau, "QUAN_TRI", "TOAN_KHACH_SAN", "CAN_TOI_DUYET")]
    [InlineData("hr.demo", TaiKhoanDemo.MatKhau, "QUAN_TRI", "TOAN_KHACH_SAN", "CAN_TOI_DUYET")]
    [InlineData("tbp.demo", TaiKhoanDemo.MatKhau, "QUAN_LY", "BO_PHAN", "CAN_TOI_DUYET")]
    [InlineData("nv.demo", TaiKhoanDemo.MatKhau, "NHAN_VIEN", "CA_NHAN", "DON_CUA_TOI")]
    public async Task Moi_tai_khoan_thay_dung_nhom_va_dashboard_theo_pham_vi(
        string ten, string matKhau, string nhom, string phamVi, string cheDoHangCho)
    {
        var (token, nguoiDung) = await DangNhapAsync(ten, matKhau);
        Assert.Equal(nhom, nguoiDung.GetProperty("nhomGiaoDien").GetString());

        var json = await GuiAsync(QueryDashboard, token);
        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());

        var data = json.GetProperty("data");
        Assert.Equal(nhom, data.GetProperty("toi").GetProperty("nhomGiaoDien").GetString());

        var d = data.GetProperty("tongQuanDashboard");
        Assert.Equal(phamVi, d.GetProperty("phamVi").GetString());
        Assert.Equal(nhom, d.GetProperty("nhomGiaoDien").GetString());
        Assert.Equal(cheDoHangCho, d.GetProperty("hangChoDuyet").GetProperty("cheDo").GetString());
        Assert.Equal(30, d.GetProperty("canhBaoHopDong").GetProperty("soNgayCanhBao").GetInt32());

        var laCaNhan = phamVi == "CA_NHAN";
        Assert.Equal(laCaNhan, d.GetProperty("kpiNhanSu").ValueKind == JsonValueKind.Null);
        Assert.Equal(laCaNhan, d.GetProperty("theCaNhan").ValueKind != JsonValueKind.Null);

        // M1: mọi khối báo chưa triển khai.
        Assert.False(d.GetProperty("canhBaoHopDong").GetProperty("daTrienKhai").GetBoolean());
        Assert.False(d.GetProperty("hangChoDuyet").GetProperty("daTrienKhai").GetBoolean());
    }

    [Fact]
    public async Task Dashboard_yeu_cau_dang_nhap()
    {
        var json = await GuiAsync("{ tongQuanDashboard { phamVi } }");
        Assert.Equal("AUTH_NOT_AUTHENTICATED",
            json.GetProperty("errors")[0].GetProperty("extensions").GetProperty("code").GetString());
    }
}
