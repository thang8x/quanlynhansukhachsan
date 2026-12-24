using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 3C qua API thật: quyền mẫu văn bản / in / ký, payload lỗi nghiệp vụ có <c>chiTiet</c>.</summary>
public class InVanBanGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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

    private static string? MaLoi(JsonElement json) =>
        json.TryGetProperty("errors", out var e) ? e[0].GetProperty("extensions").GetProperty("code").GetString() : null;

    private static JsonElement Payload(JsonElement json, string ten)
    {
        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
        return json.GetProperty("data").GetProperty(ten);
    }

    [Fact]
    public async Task Nhan_vien_khong_xem_duoc_mau_va_khong_in_duoc()
    {
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("KHONG_DU_QUYEN", MaLoi(await GuiAsync("{ danhSachMauVanBan { id } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("""
            mutation { inTrinhKyHopDong(input: { hopDongId: 1, mauVanBanId: 1, nguoiKyDaiDienId: 1, dinhDang: DOCX }) {
              ketQua { tenFile } } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("""
            mutation { kichHoatHopDong(input: { id: 1, rowVersion: "AA==" }) { ketQua { id } } }
            """, nv)));
    }

    [Fact]
    public async Task HR_xem_danh_muc_truong_tron_va_danh_sach_mau()
    {
        var hr = await DangNhapAsync("hr.demo");
        var truong = Payload(await GuiAsync("{ truongTronMauVanBan(loaiVanBan: HOP_DONG) { ma batBuoc } }", hr),
            "truongTronMauVanBan");
        Assert.Contains(truong.EnumerateArray(), t => t.GetProperty("ma").GetString() == "HD.So"
            && t.GetProperty("batBuoc").GetBoolean());
        Assert.Equal(JsonValueKind.Array,
            Payload(await GuiAsync("{ danhSachMauVanBan { id ten laMacDinh } }", hr), "danhSachMauVanBan").ValueKind);
    }

    [Fact]
    public async Task HR_in_va_xac_nhan_hop_dong_khong_ton_tai_tra_loi_nghiep_vu()
    {
        var hr = await DangNhapAsync("hr.demo");
        var inJson = await GuiAsync("""
            mutation { inTrinhKyHopDong(input: { hopDongId: 999999, mauVanBanId: 1, nguoiKyDaiDienId: 1, dinhDang: DOCX }) {
              ketQua { tenFile } loi { ... on LoiNghiepVu { ma chiTiet } } } }
            """, hr);
        var loi = Payload(inJson, "inTrinhKyHopDong").GetProperty("loi")[0];
        Assert.Equal("KHONG_TIM_THAY", loi.GetProperty("ma").GetString());
        Assert.Equal(JsonValueKind.Null, loi.GetProperty("chiTiet").ValueKind);

        var kyJson = await GuiAsync("""
            mutation { xacNhanDaKyHopDong(input: { id: 999999, rowVersion: "AA==", ngayKyThucTe: "2026-12-17" }) {
              ketQua { daKichHoat canhBao } loi { ... on LoiNghiepVu { ma } } } }
            """, hr);
        Assert.Equal("KHONG_TIM_THAY",
            Payload(kyJson, "xacNhanDaKyHopDong").GetProperty("loi")[0].GetProperty("ma").GetString());
    }
}
