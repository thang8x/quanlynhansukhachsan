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
    [InlineData("admin", SqliteTestHost.AdminMatKhau, "QUAN_TRI", "TOAN_KHACH_SAN", null, false)]
    [InlineData("hr.demo", TaiKhoanDemo.MatKhau, "QUAN_TRI", "TOAN_KHACH_SAN", "CAN_TOI_DUYET", true)]
    [InlineData("tbp.demo", TaiKhoanDemo.MatKhau, "QUAN_LY", "BO_PHAN", "CAN_TOI_DUYET", false)]
    [InlineData("kt.demo", TaiKhoanDemo.MatKhau, "QUAN_LY", "TOAN_KHACH_SAN", null, false)]
    [InlineData("gm.demo", TaiKhoanDemo.MatKhau, "QUAN_LY", "TOAN_KHACH_SAN", "CAN_TOI_DUYET", true)]
    [InlineData("nv.demo", TaiKhoanDemo.MatKhau, "NHAN_VIEN", "CA_NHAN", "DON_CUA_TOI", false)]
    public async Task Moi_tai_khoan_thay_dung_nhom_va_dashboard_theo_pham_vi(
        string ten, string matKhau, string nhom, string phamVi, string? cheDoHangCho, bool hangChoDaTrienKhai)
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
        var hangCho = d.GetProperty("hangChoDuyet");
        if (cheDoHangCho is null)
            Assert.Equal(JsonValueKind.Null, hangCho.ValueKind);
        else
        {
            Assert.Equal(cheDoHangCho, hangCho.GetProperty("cheDo").GetString());
            Assert.Equal(hangChoDaTrienKhai, hangCho.GetProperty("daTrienKhai").GetBoolean());
        }
        Assert.Equal(30, d.GetProperty("canhBaoHopDong").GetProperty("soNgayCanhBao").GetInt32());

        var laCaNhan = phamVi == "CA_NHAN";
        Assert.Equal(laCaNhan, d.GetProperty("kpiNhanSu").ValueKind == JsonValueKind.Null);
        Assert.Equal(laCaNhan, d.GetProperty("theCaNhan").ValueKind != JsonValueKind.Null);
        Assert.True(d.GetProperty("canhBaoHopDong").GetProperty("daTrienKhai").GetBoolean());
        if (!laCaNhan)
            Assert.True(d.GetProperty("kpiNhanSu").GetProperty("daTrienKhai").GetBoolean());
    }

    [Fact]
    public async Task Toi_tra_quyen_trong_token_va_ho_so_hien_thi()
    {
        var (token, _) = await DangNhapAsync("tbp.demo", TaiKhoanDemo.MatKhau);
        var json = await GuiAsync("""
            { toi { vaiTro vaiTroHienThi batBuocDoiMatKhau nhanVienId tenBoPhan quyen { ma phamVi } } }
            """, token);
        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());

        var toi = json.GetProperty("data").GetProperty("toi");
        Assert.Equal("Trưởng bộ phận", toi.GetProperty("vaiTroHienThi")[0].GetString());
        Assert.False(toi.GetProperty("batBuocDoiMatKhau").GetBoolean());
        Assert.Equal(JsonValueKind.Null, toi.GetProperty("nhanVienId").ValueKind); // demo chưa liên kết NV (M2.1)
        Assert.Contains(toi.GetProperty("quyen").EnumerateArray(), q =>
            q.GetProperty("ma").GetString() == "DASHBOARD.XEM" && q.GetProperty("phamVi").GetString() == "BO_PHAN");
    }

    [Fact]
    public async Task Toi_cua_tai_khoan_bat_buoc_doi_mat_khau_khong_co_quyen()
    {
        var (token, _) = await DangNhapAsync("moi.demo", TaiKhoanDemo.MatKhau);
        var json = await GuiAsync("{ toi { batBuocDoiMatKhau quyen { ma } } }", token);
        var toi = json.GetProperty("data").GetProperty("toi");
        Assert.True(toi.GetProperty("batBuocDoiMatKhau").GetBoolean());
        Assert.Equal(0, toi.GetProperty("quyen").GetArrayLength());
    }

    [Fact]
    public async Task Tai_khoan_bat_buoc_doi_mat_khau_khong_xem_duoc_dashboard_nhung_van_goi_duoc_toi()
    {
        var (token, _) = await DangNhapAsync("moi.demo", TaiKhoanDemo.MatKhau);

        var dashboard = await GuiAsync("{ tongQuanDashboard { phamVi } }", token);
        Assert.Equal("AUTH_NOT_AUTHORIZED",
            dashboard.GetProperty("errors")[0].GetProperty("extensions").GetProperty("code").GetString());

        var toi = await GuiAsync("{ toi { tenDangNhap } }", token);
        Assert.False(toi.TryGetProperty("errors", out var errors), errors.ToString());
        Assert.Equal("moi.demo", toi.GetProperty("data").GetProperty("toi").GetProperty("tenDangNhap").GetString());
    }

    [Fact]
    public async Task Dashboard_yeu_cau_dang_nhap()
    {
        var json = await GuiAsync("{ tongQuanDashboard { phamVi } }");
        Assert.Equal("AUTH_NOT_AUTHENTICATED",
            json.GetProperty("errors")[0].GetProperty("extensions").GetProperty("code").GetString());
    }
}
