using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 3D qua API thật: quyền phụ lục / lương áp dụng / chấm dứt HĐ, payload lỗi nghiệp vụ <c>loi.ma</c>.</summary>
public class PhuLucGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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

    private static string? MaLoiNghiepVu(JsonElement json, string ten)
    {
        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
        return json.GetProperty("data").GetProperty(ten).GetProperty("loi")[0].GetProperty("ma").GetString();
    }

    [Fact]
    public async Task Nhan_vien_khong_lap_in_cham_dut_duoc()
    {
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("""
            mutation { taoPhuLucHopDong(input: { hopDongId: 1, ngayKy: "2027-01-01", ngayHieuLuc: "2027-01-01",
              luongCoBanMoi: 1, phuCap: [] }) { ketQua { canhBao } } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("""
            mutation { inTrinhKyPhuLuc(input: { phuLucId: 1, mauVanBanId: 1, nguoiKyDaiDienId: 1, dinhDang: DOCX }) {
              ketQua { tenFile } } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("""
            mutation { chamDutHopDong(input: { id: 1, rowVersion: "AA==", ngayChamDut: "2026-12-17", lyDoLoai: KHAC, lyDo: "x" }) {
              ketQua { id } } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("{ thongTinInPhuLuc(phuLucId: 1) { truongThieu } }", nv)));
    }

    [Fact]
    public async Task Nhan_vien_khong_xem_luong_ap_dung_cua_nguoi_khac()
    {
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("KHONG_DU_QUYEN", MaLoi(await GuiAsync(
            "{ luongApDungTheoNgay(nhanVienId: 999999, ngay: \"2026-12-17\") { luongCoBan } }", nv)));
    }

    [Fact]
    public async Task HR_thao_tac_phu_luc_khong_ton_tai_tra_loi_nghiep_vu()
    {
        var hr = await DangNhapAsync("hr.demo");
        Assert.Equal("KHONG_TIM_THAY", MaLoiNghiepVu(await GuiAsync("""
            mutation { taoPhuLucHopDong(input: { hopDongId: 999999, ngayKy: "2027-01-01", ngayHieuLuc: "2027-01-01",
              luongCoBanMoi: 12000000, phuCap: [] }) { ketQua { canhBao } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "taoPhuLucHopDong"));
        Assert.Equal("KHONG_TIM_THAY", MaLoiNghiepVu(await GuiAsync("""
            mutation { inTrinhKyPhuLuc(input: { phuLucId: 999999, mauVanBanId: 1, nguoiKyDaiDienId: 1, dinhDang: DOCX }) {
              ketQua { tenFile } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "inTrinhKyPhuLuc"));
        Assert.Equal("KHONG_TIM_THAY", MaLoiNghiepVu(await GuiAsync("""
            mutation { chamDutHopDong(input: { id: 999999, rowVersion: "AA==", ngayChamDut: "2026-12-17", lyDoLoai: KHAC,
              lyDo: "x" }) { ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "chamDutHopDong"));
        Assert.Equal("KHONG_TIM_THAY", MaLoiNghiepVu(await GuiAsync("""
            mutation { duyetPhuLuc(input: { id: 999999, rowVersion: "AA==" }) { ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, await DangNhapAsync("gm.demo")), "duyetPhuLuc"));
    }
}
