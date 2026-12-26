using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 5A qua API thật: quyền CA.XEM / CA.QUAN_LY, phạm vi TBP, payload lỗi nghiệp vụ, cảnh báo W8001.</summary>
public class CaLichGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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

    private static string TaoCa(string ma, string doan, string cong = "1") => $$"""
        mutation { taoCa(input: { ma: "{{ma}}", ten: "Ca {{ma}}", laCaNghi: false, soCongQuyDoi: {{cong}}, doanGio: [{{doan}}],
          phutNghiGiuaCa: 0, nghiGiuaCaTinhCong: true, dungSaiDiMuonPhut: 5, dungSaiVeSomPhut: 5, mauHienThi: "#0067C0" }) {
          ketQua { canhBao ca { id ma gioChuan gioDemChuan rowVersion doanGio { quaNuaDem } } } loi { ... on LoiNghiepVu { ma } } } }
        """;

    [Fact]
    public async Task Nhan_vien_khong_xem_duoc_danh_muc_ca()
    {
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(await GuiAsync("{ danhSachCa { ma } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(await GuiAsync(TaoCa("NVX", """{ gioBatDau: "06:00:00", gioKetThuc: "14:00:00" }"""), nv)));
    }

    [Fact]
    public async Task HR_tao_ca_dem_canh_bao_va_trung_ma()
    {
        var hr = await DangNhapAsync("hr.demo");
        var kq = Payload(await GuiAsync(TaoCa("DQL", """{ gioBatDau: "22:00:00", gioKetThuc: "06:00:00" }"""), hr), "taoCa")
            .GetProperty("ketQua");
        var ca = kq.GetProperty("ca");
        Assert.Equal(8m, ca.GetProperty("gioChuan").GetDecimal());
        Assert.Equal(8m, ca.GetProperty("gioDemChuan").GetDecimal());
        Assert.True(ca.GetProperty("doanGio")[0].GetProperty("quaNuaDem").GetBoolean());
        Assert.Equal(0, kq.GetProperty("canhBao").GetArrayLength());

        Assert.Equal("CA_DA_TON_TAI", MaLoiPayload(
            await GuiAsync(TaoCa("DQL", """{ gioBatDau: "22:00:00", gioKetThuc: "06:00:00" }"""), hr), "taoCa"));
        Assert.Equal("DOAN_GIO_CHONG_NHAU", MaLoiPayload(await GuiAsync(TaoCa("CHO",
            """{ gioBatDau: "06:00:00", gioKetThuc: "10:00:00" }, { gioBatDau: "09:00:00", gioKetThuc: "12:00:00" }"""), hr), "taoCa"));

        var lech = Payload(await GuiAsync(TaoCa("C9H", """{ gioBatDau: "08:00:00", gioKetThuc: "17:00:00" }"""), hr), "taoCa");
        Assert.Equal("W8001", lech.GetProperty("ketQua").GetProperty("canhBao")[0].GetString());
    }

    [Fact]
    public async Task TBP_khong_tao_duoc_ca_dung_chung()
    {
        var tbp = await DangNhapAsync("tbp.demo");
        Assert.Equal("KHONG_DU_QUYEN", MaLoiPayload(
            await GuiAsync(TaoCa("TBPX", """{ gioBatDau: "06:00:00", gioKetThuc: "14:00:00" }"""), tbp), "taoCa"));
        var ds = Payload(await GuiAsync("{ danhSachCa { ma } }", tbp), "danhSachCa");
        Assert.Contains(ds.EnumerateArray(), c => c.GetProperty("ma").GetString() == "HC");
    }

    [Fact]
    public async Task HR_tao_mau_kip_dinh_bien_va_kiem_tra()
    {
        var hr = await DangNhapAsync("hr.demo");
        var caId = Payload(await GuiAsync(TaoCa("SMK", """{ gioBatDau: "06:00:00", gioKetThuc: "14:00:00" }"""), hr), "taoCa")
            .GetProperty("ketQua").GetProperty("ca").GetProperty("id").GetInt32();
        var boPhanId = Payload(await GuiAsync("{ danhSachBoPhan { id } }", hr), "danhSachBoPhan")[0].GetProperty("id").GetInt32();

        var mau = Payload(await GuiAsync($$"""
            mutation { taoMauXoayVong(input: { ma: "MK-2", ten: "Mẫu 2 ngày", soNgayChuKy: 2,
              chiTiet: [{ ngayThu: 1, caId: {{caId}} }, { ngayThu: 2, caId: 2 }] }) {
              ketQua { mau { id soNgayChuKy chiTiet { ngayThu ca { ma laCaNghi } } } } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "taoMauXoayVong").GetProperty("ketQua").GetProperty("mau");
        Assert.Equal("OFF", mau.GetProperty("chiTiet")[1].GetProperty("ca").GetProperty("ma").GetString());

        var kip = Payload(await GuiAsync($$"""
            mutation { taoKip(input: { ma: "KMK", ten: "Kíp MK", boPhanId: {{boPhanId}}, mauXoayVongId: {{mau.GetProperty("id").GetInt32()}},
              ngayBatDauChuKy: "2027-01-01" }) { ketQua { id ma soNgayChuKy nhanVien { id } } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "taoKip").GetProperty("ketQua");
        Assert.Equal(2, kip.GetProperty("soNgayChuKy").GetInt32());

        var dinhBien = Payload(await GuiAsync($$"""
            mutation { luuDinhBien(input: { boPhanId: {{boPhanId}}, dong: [{ caId: {{caId}}, loaiNgay: NGAY_THUONG, soNguoiToiThieu: 1 }] }) {
              ketQua { soNguoiToiThieu ca { ma } } loi { ... on LoiNghiepVu { ma } } } }
            """, hr), "luuDinhBien").GetProperty("ketQua");
        Assert.Equal(1, dinhBien.GetArrayLength());

        var thieu = Payload(await GuiAsync($$"""
            { kiemTraDinhBien(boPhanId: {{boPhanId}}, tuNgay: "2027-01-04", denNgay: "2027-01-08") { ngay caId soNguoi toiThieu } }
            """, hr), "kiemTraDinhBien");
        Assert.Equal(5, thieu.GetArrayLength());
        Assert.Equal("KHOANG_NGAY_QUA_DAI", MaLoiXacThuc(await GuiAsync($$"""
            { kiemTraDinhBien(boPhanId: {{boPhanId}}, tuNgay: "2027-01-01", denNgay: "2027-12-31") { ngay } }
            """, hr)));
    }
}
