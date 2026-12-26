using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 5C qua API thật: bảng chấm công ngày, nhập tay, tính lại, tệp mẫu import, giải trình trong DonTuChung, quyền.</summary>
public class ChamCongGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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

    private static string MaLoi(JsonElement payload) => payload.GetProperty("loi")[0].GetProperty("ma").GetString()!;

    private async Task<int> NhanVienAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        return (await NhanVienMau.ThemAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), "FO-LT", "LT-NV")).Id;
    }

    [Fact]
    public async Task HR_bang_ngay_tep_mau_va_loi_nghiep_vu()
    {
        var hr = await DangNhapAsync("hr.demo");
        var nv = await NhanVienAsync();

        var bang = Payload(await GuiAsync("""
            { bangChamCongNgay(ngay: "2026-12-14") { soDangTrongCa dong { id trangThai thaoTac { nhapTay } }
              tongTheoTrangThai { trangThai soLuong } coMatNgayNghi { nhanVienId } } }
            """, hr), "bangChamCongNgay");
        Assert.Equal(JsonValueKind.Array, bang.GetProperty("dong").ValueKind);

        var tep = Payload(await GuiAsync("{ tepMauImportChamCong { tenFile duongDanTai } }", hr), "tepMauImportChamCong");
        Assert.EndsWith(".xlsx", tep.GetProperty("tenFile").GetString());

        Assert.Equal("KHOANG_NGAY_QUA_DAI", MaLoi(Payload(await GuiAsync("""
            mutation { tinhLaiNgayCong(input: { tuNgay: "2026-10-01", denNgay: "2026-12-01" }) {
              ketQua { soNgayCong } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "tinhLaiNgayCong")));

        Assert.Equal("NGAY_KHONG_CO_CA", MaLoi(Payload(await GuiAsync($$"""
            mutation { nhapChamCongThuCong(input: { nhanVienId: {{nv}}, ngay: "2026-12-14", gioVao: "2026-12-14T01:00:00Z",
              lyDo: "Máy hỏng" }) { ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "nhapChamCongThuCong")));
    }

    [Fact]
    public async Task NV_khong_xem_bang_ngay_khong_nhap_tay_va_giai_trinh_ngay_cong_la()
    {
        var nv = await DangNhapAsync("nv.demo");
        // nv.demo có CHAM_CONG.XEM phạm vi cá nhân ⇒ qua policy, service chặn (bảng ngày cần ≥ bộ phận).
        Assert.Equal("KHONG_DU_QUYEN", MaLoiXacThuc(await GuiAsync("""
            { bangChamCongNgay(ngay: "2026-12-14") { soDangTrongCa } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(await GuiAsync("""
            mutation { nhapChamCongThuCong(input: { nhanVienId: 1, ngay: "2026-12-14", lyDo: "x" }) { ketQua { id } } }
            """, nv)));

        Assert.Equal("KHONG_DU_QUYEN", MaLoi(Payload(await GuiAsync("""
            mutation { guiGiaiTrinhChamCong(input: { ngayCongId: 999999, gioRaDeNghi: "2026-12-14T07:00:00Z", lyDo: "Quên quét" }) {
              ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, nv), "guiGiaiTrinhChamCong")));

        var thang = Payload(await GuiAsync("{ congCuaToi(nam: 2026, thang: 12) { nam ngay { id } tong { soCong } } }", nv), "congCuaToi");
        Assert.Equal(0, thang.GetProperty("ngay").GetArrayLength());
        var ds = Payload(await GuiAsync("{ donCuaToi(loaiDon: [GIAI_TRINH_CHAM_CONG]) { nodes { id loaiDon } } }", nv), "donCuaToi");
        Assert.Equal(0, ds.GetProperty("nodes").GetArrayLength());
        Assert.Equal(JsonValueKind.Null,
            Payload(await GuiAsync("{ chiTietDonGiaiTrinh(id: 999999) { id } }", nv), "chiTietDonGiaiTrinh").ValueKind);
    }
}
