using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 5F.1 qua API thật: quyền mùa / kế hoạch / đề xuất, lỗi nghiệp vụ qua payload.</summary>
public class DinhBienMuaGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("{ danhSachMuaKinhDoanh { id } }")));
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { taoMuaKinhDoanh(input: { ma: "X", ten: "X", tuNgay: "2031-01-01", denNgay: "2031-01-02", uuTien: 1,
                lapHangNam: false }) { ketQua { id } {{LoiMa}} } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("{ deXuatDinhBien(boPhanId: 1, nam: 2031) { nam } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { luuKeHoachCongSuat(input: { dong: [{ ngay: "2031-01-01", laThucTe: false, soPhongBan: 1 }] }) { ketQua {{LoiMa}} } }
            """, nv)));
    }

    [Fact]
    public async Task HR_tao_mua_chong_ngay_luu_ke_hoach_va_de_xuat_thieu_du_lieu()
    {
        var hr = await DangNhapAsync("hr.demo");
        const string tao = """
            mutation { taoMuaKinhDoanh(input: { ma: "{0}", ten: "Mùa thử", tuNgay: "2031-07-01", denNgay: "2031-07-31", uuTien: 3,
                lapHangNam: false, mauHienThi: "#D97706" }) { ketQua { id ma dangHoatDong rowVersion } loi { ... on LoiNghiepVu { ma chiTiet } } } }
            """;
        var mua = Payload(await GuiAsync(tao.Replace("{0}", "GQ1"), hr), "taoMuaKinhDoanh");
        Assert.Equal("GQ1", mua.GetProperty("ketQua").GetProperty("ma").GetString());
        var chong = Payload(await GuiAsync(tao.Replace("{0}", "GQ2"), hr), "taoMuaKinhDoanh");
        Assert.Equal("MUA_CHONG_NGAY", chong.GetProperty("loi")[0].GetProperty("ma").GetString());

        var luu = Payload(await GuiAsync($$"""
            mutation { luuKeHoachCongSuat(input: { dong: [{ ngay: "2031-07-01", laThucTe: false, soPhongBan: 80, soKhach: 150 }] }) { ketQua {{LoiMa}} } }
            """, hr), "luuKeHoachCongSuat");
        Assert.Equal(1, luu.GetProperty("ketQua").GetInt32());
        var kh = Payload(await GuiAsync("""{ keHoachCongSuat(tuNgay: "2031-07-01", denNgay: "2031-07-31") { ngay soPhongBan soKhach nguon } }""", hr),
            "keHoachCongSuat");
        Assert.Equal("NHAP_TAY", kh[0].GetProperty("nguon").GetString());

        var bp = Payload(await GuiAsync("{ danhSachBoPhan { id } }", hr), "danhSachBoPhan")[0].GetProperty("id").GetInt32();
        Assert.Equal("THIEU_KE_HOACH_CONG_SUAT", MaLoi(await GuiAsync($"{{ deXuatDinhBien(boPhanId: {bp}, nam: 2031) {{ nam }} }}", hr)));
        Assert.Equal(JsonValueKind.Null, Payload(await GuiAsync($"{{ dinhMucNangSuat(boPhanId: {bp}) {{ id }} }}", hr), "dinhMucNangSuat").ValueKind);
        var tep = Payload(await GuiAsync("{ tepMauKeHoachCongSuat { tenFile } }", hr), "tepMauKeHoachCongSuat");
        Assert.EndsWith(".xlsx", tep.GetProperty("tenFile").GetString());
    }

    [Fact]
    public async Task Phan_ca_tu_dong_quyen_va_loi_nghiep_vu()
    {
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("""{ xemTruocPhanCaTuDong(boPhanId: 1, tuNgay: "2031-01-01", denNgay: "2031-01-31") { tyLeLapDinhBien } }""")));
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { phanCaTuDong(input: { boPhanId: 1, tuNgay: "2031-01-01", denNgay: "2031-01-31" }) { ketQua { soOGhi } {{LoiMa}} } }
            """, nv)));
        var hr = await DangNhapAsync("hr.demo");
        var bp = Payload(await GuiAsync("{ danhSachBoPhan { id } }", hr), "danhSachBoPhan")[0].GetProperty("id").GetInt32();
        var kq = Payload(await GuiAsync($$"""
            mutation { phanCaTuDong(input: { boPhanId: {{bp}}, tuNgay: "2031-01-01", denNgay: "2031-03-31" }) { ketQua { soOGhi } {{LoiMa}} } }
            """, hr), "phanCaTuDong");
        Assert.Equal("KHOANG_NGAY_QUA_DAI", kq.GetProperty("loi")[0].GetProperty("ma").GetString());
    }
}
