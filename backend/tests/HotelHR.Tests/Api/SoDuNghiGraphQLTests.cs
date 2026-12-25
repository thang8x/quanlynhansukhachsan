using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 4B qua API thật: quyền PHEP.QUAN_LY / DON.XEM, payload lỗi, kỳ phép năm, Dashboard W7010.</summary>
public class SoDuNghiGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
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

    private static string? MaLoiXacThuc(JsonElement json) =>
        json.TryGetProperty("errors", out var e) ? e[0].GetProperty("extensions").GetProperty("code").GetString() : null;

    private static JsonElement Payload(JsonElement json, string ten)
    {
        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
        return json.GetProperty("data").GetProperty(ten);
    }

    private static string MaLoiPayload(JsonElement json, string ten) =>
        Payload(json, ten).GetProperty("loi")[0].GetProperty("ma").GetString()!;

    [Fact]
    public async Task Nhan_vien_xem_so_du_cua_minh_nhung_khong_quan_ly_ky_phep()
    {
        var nv = await DangNhapAsync("nv.demo");
        // Tài khoản demo trên CSDL test chưa liên kết hồ sơ ⇒ mã lỗi, không phải lỗi quyền.
        Assert.Equal("KHONG_TIM_THAY", MaLoiXacThuc(await GuiAsync("{ soDuNghiCuaToi { namPhep conLai } }", nv)));

        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(await GuiAsync("{ danhSachKyPhepNam { nam } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(await GuiAsync(
            "mutation { capPhepNam(input: { nam: 2026 }) { ketQua { soNhanVienDuocCap } } }", nv)));

        var dash = Payload(await GuiAsync("{ tongQuanDashboard { canhBaoKyPhep { nam } } }", nv), "tongQuanDashboard");
        Assert.Equal(JsonValueKind.Null, dash.GetProperty("canhBaoKyPhep").ValueKind);
    }

    [Fact]
    public async Task HR_cap_phep_xem_truoc_va_loi_nghiep_vu()
    {
        var hr = await DangNhapAsync("hr.demo");
        var kq = Payload(await GuiAsync(
            "mutation { capPhepNam(input: { nam: 2026 }) { ketQua { nam soNhanVienDuocCap soNhanVienBoQua } loi { ... on LoiNghiepVu { ma } } } }",
            hr), "capPhepNam").GetProperty("ketQua");
        Assert.Equal(2026, kq.GetProperty("nam").GetInt32());

        var ky = Payload(await GuiAsync("{ danhSachKyPhepNam { nam trangThai hanTon rowVersion } }", hr), "danhSachKyPhepNam");
        Assert.Contains(ky.EnumerateArray(), k => k.GetProperty("nam").GetInt32() == 2026
            && k.GetProperty("trangThai").GetString() == "MO" && k.GetProperty("hanTon").GetString() == "2027-03-31");

        var xt = Payload(await GuiAsync("""
            { xemTruocChotKyPhep(nam: 2026, buoc: CHOT_NAM) { tongCong { soNhanVien tonChuyen }
              dong(first: 5) { totalCount nodes { nhanVien { maNhanVien } daCap tonChuyen giaHanRieng } } } }
            """, hr), "xemTruocChotKyPhep");
        Assert.Equal(xt.GetProperty("tongCong").GetProperty("soNhanVien").GetInt32(),
            xt.GetProperty("dong").GetProperty("totalCount").GetInt32());

        // Trước 01/01 năm sau: E7029; sau đó (chạy test năm khác) kỳ tháng 12 chưa chốt: E7032.
        Assert.Contains(MaLoiPayload(await GuiAsync("""
            mutation { chotNamPhep(input: { nam: 2026, rowVersion: "AAAAAAAAAAA=" }) { ketQua { nam } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "chotNamPhep"), new[] { "KY_PHEP_SAI_TRANG_THAI", "KY_DON_TU_THANG_12_CHUA_CHOT" });

        Assert.Equal("LY_DO_BAT_BUOC", MaLoiPayload(await GuiAsync("""
            mutation { dieuChinhSoDuNghi(input: { nhanVienId: 1, loaiQuy: PHEP_NAM, soLuong: 1, namPhep: 2026,
              ngayHieuLuc: "2026-12-20", lyDo: "" }) { ketQua { conLai } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "dieuChinhSoDuNghi"));

        Assert.Equal("KHONG_TIM_THAY", MaLoiPayload(await GuiAsync("""
            mutation { moLaiKyPhep(input: { nam: 2099, rowVersion: "AAAAAAAAAAA=", lyDo: "x" }) { ketQua { nam } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "moLaiKyPhep"));

        var mau = Payload(await GuiAsync("{ mauNhapSoDuDauKy { tenFile duongDanTai } }", hr), "mauNhapSoDuDauKy");
        Assert.Equal("mau-nhap-so-du-dau-ky.xlsx", mau.GetProperty("tenFile").GetString());

        var ds = Payload(await GuiAsync("{ danhSachSoDuNghi(nam: 2026, first: 3) { totalCount nodes { conLai dinhMuc } } }", hr),
            "danhSachSoDuNghi");
        Assert.True(ds.GetProperty("totalCount").GetInt32() >= 0);
    }
}
