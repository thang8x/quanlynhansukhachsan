using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 5B qua API thật: lưới lịch, phân ca theo lô, công bố, đơn đổi ca trong DonTuChung, quyền.</summary>
public class LichLamViecGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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

    private async Task<(int BoPhanId, int NhanVienId)> NhanVienAsync(string _)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var nv = await NhanVienMau.ThemAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), "FO-LT", "LT-NV");
        return (nv.BoPhanId, nv.Id);
    }

    [Fact]
    public async Task HR_phan_ca_lo_xem_luoi_va_cong_bo()
    {
        var hr = await DangNhapAsync("hr.demo");
        var (bp, nv) = await NhanVienAsync(hr);

        var kq = Payload(await GuiAsync($$"""
            mutation { phanCaNhanVien(input: { o: [{ nhanVienId: {{nv}}, ngay: "2031-03-03", caId: 2 }] }) {
              ketQua { nhanVienId thanhCong loi viPham { ma maThongBao } } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "phanCaNhanVien").GetProperty("ketQua")[0];
        Assert.True(kq.GetProperty("thanhCong").GetBoolean(), kq.ToString());

        var luoi = Payload(await GuiAsync($$"""
            { lichLamViecBoPhan(boPhanId: {{bp}}, tuNgay: "2031-03-01", denNgay: "2031-03-07") {
              soNhap coTheSua hang { nhanVienId o { ngay caId trangThai nguon } } dinhBien { ngay } } }
            """, hr), "lichLamViecBoPhan");
        Assert.True(luoi.GetProperty("coTheSua").GetBoolean());
        Assert.Equal(1, luoi.GetProperty("soNhap").GetInt32());
        var hang = luoi.GetProperty("hang").EnumerateArray().Single(h => h.GetProperty("nhanVienId").GetInt32() == nv);
        Assert.Equal(7, hang.GetProperty("o").GetArrayLength());
        Assert.Equal("PHAN_TAY", hang.GetProperty("o")[2].GetProperty("nguon").GetString());

        var cb = Payload(await GuiAsync($$"""
            mutation { congBoLich(input: { boPhanId: {{bp}}, tuNgay: "2031-03-01", denNgay: "2031-03-07", xacNhanCanhBao: true }) {
              ketQua { soDong canhBao } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "congBoLich");
        Assert.Equal(1, cb.GetProperty("ketQua").GetProperty("soDong").GetInt32());
    }

    [Fact]
    public async Task Khoang_qua_dai_va_nhan_vien_khong_sinh_duoc_lich()
    {
        var hr = await DangNhapAsync("hr.demo");
        var (bp, _) = await NhanVienAsync(hr);
        Assert.Equal("KHOANG_NGAY_QUA_DAI", MaLoiXacThuc(await GuiAsync($$"""
            { lichLamViecBoPhan(boPhanId: {{bp}}, tuNgay: "2031-01-01", denNgay: "2031-06-01") { soNhap } }
            """, hr)));

        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(await GuiAsync($$"""
            mutation { sinhLichTheoMau(input: { boPhanId: {{bp}}, tuNgay: "2031-01-01", denNgay: "2031-01-31", ghiDeNhap: false }) {
              ketQua { soThem } } }
            """, nv)));
    }

    [Fact]
    public async Task NV_chua_lien_ket_khong_gui_doi_ca_va_don_cua_toi_nhan_loai_doi_ca()
    {
        var nv = await DangNhapAsync("nv.demo");
        var json = await GuiAsync("""
            mutation { deNghiDoiCa(input: { lichLamViecId: 999999, nhanVienNhanId: 1 }) {
              ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, nv);
        // nv.demo trong DB test chưa liên kết hồ sơ NV ⇒ không gửi được (BE chặn, không lộ dữ liệu).
        Assert.Equal("KHONG_DU_QUYEN", Payload(json, "deNghiDoiCa").GetProperty("loi")[0].GetProperty("ma").GetString());

        var ds = Payload(await GuiAsync("{ donCuaToi(loaiDon: [DOI_CA]) { nodes { id loaiDon } } }", nv), "donCuaToi");
        Assert.Equal(0, ds.GetProperty("nodes").GetArrayLength());
        Assert.Equal(0, Payload(await GuiAsync("{ doiCaChoToiDongY { id } }", nv), "doiCaChoToiDongY").GetArrayLength());
    }
}
