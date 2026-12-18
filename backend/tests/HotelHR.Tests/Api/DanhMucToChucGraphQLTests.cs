using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 2A qua API thật: quyền, payload lỗi, che khung lương, endpoint tải tệp.</summary>
public class DanhMucToChucGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private HttpClient TaoClient(string? token)
    {
        var client = factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private async Task<JsonElement> GuiAsync(string query, string? token = null)
    {
        var res = await TaoClient(token).PostAsJsonAsync("/graphql", new { query });
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<string> DangNhapAsync(string ten, string matKhau = TaiKhoanDemo.MatKhau)
    {
        var json = await GuiAsync($$"""
            mutation { dangNhap(input: { tenDangNhap: "{{ten}}", matKhau: "{{matKhau}}" }) { ketQua { accessToken } } }
            """);
        return json.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua").GetProperty("accessToken").GetString()!;
    }

    private static string? MaLoiXacThuc(JsonElement json) =>
        json.TryGetProperty("errors", out var e) ? e[0].GetProperty("extensions").GetProperty("code").GetString() : null;

    [Fact]
    public async Task Tinh_thanh_cho_moi_nguoi_dang_nhap_ten_cu_co_don_vi_tiep_nhan()
    {
        var token = await DangNhapAsync("nv.demo");
        var json = await GuiAsync("""
            { hienHanh: danhSachTinhThanh { id }
              tatCa: danhSachTinhThanh(baoGomDaSapNhap: true) { ten conHieuLuc ngayHetHieuLuc sapNhapVao { ten } } }
            """, token);

        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
        var data = json.GetProperty("data");
        Assert.Equal(34, data.GetProperty("hienHanh").GetArrayLength());
        var tatCa = data.GetProperty("tatCa").EnumerateArray().ToList();
        Assert.Equal(63, tatCa.Count);
        var haGiang = tatCa.Single(t => t.GetProperty("ten").GetString() == "Hà Giang");
        Assert.Equal("Tuyên Quang", haGiang.GetProperty("sapNhapVao").GetProperty("ten").GetString());
        Assert.Equal("2025-06-30", haGiang.GetProperty("ngayHetHieuLuc").GetString());
    }

    [Fact]
    public async Task Nhan_vien_khong_xem_duoc_to_chuc()
    {
        var json = await GuiAsync("{ cayBoPhan { id } }", await DangNhapAsync("nv.demo"));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(json));
    }

    [Fact]
    public async Task Cay_bo_phan_va_chuc_danh_gom_khoi_to_tien()
    {
        var token = await DangNhapAsync("tbp.demo");
        var json = await GuiAsync("""
            { cayBoPhan { id ma boPhanChaId truongBoPhan { hoTen } soNhanVienDangLam } }
            """, token);
        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
        var cay = json.GetProperty("data").GetProperty("cayBoPhan").EnumerateArray().ToList();
        Assert.Equal(23, cay.Count);
        var bepNong = cay.Single(b => b.GetProperty("ma").GetString() == "BEP-NONG").GetProperty("id").GetInt32();

        var cd = await GuiAsync($"{{ danhSachChucDanh(boPhanId: {bepNong}) {{ ma boPhan {{ ma }} }} }}", token);
        var dsMa = cd.GetProperty("data").GetProperty("danhSachChucDanh").EnumerateArray()
            .Select(c => (c.GetProperty("ma").GetString(), c.GetProperty("boPhan").GetProperty("ma").GetString())).ToList();
        Assert.Contains(("BEP-COM", "BEP"), dsMa);
    }

    [Fact]
    public async Task Tao_bo_phan_trung_ma_tra_loi_nghiep_vu_trong_payload()
    {
        var hr = await DangNhapAsync("hr.demo");
        var json = await GuiAsync("""
            mutation { taoBoPhan(input: { ma: "FO", ten: "Trùng", vanHanh24x7: false, nhomLaoDongMacDinh: BO,
                                          huongServiceCharge: false }) {
              ketQua { id } loi { ... on LoiNghiepVu { ma message } } } }
            """, hr);
        var payload = json.GetProperty("data").GetProperty("taoBoPhan");
        Assert.Equal(JsonValueKind.Null, payload.GetProperty("ketQua").ValueKind);
        Assert.Equal("MA_BO_PHAN_DA_TON_TAI", payload.GetProperty("loi")[0].GetProperty("ma").GetString());

        var tbp = await DangNhapAsync("tbp.demo");
        var khongQuyen = await GuiAsync("""
            mutation { taoBoPhan(input: { ma: "X1", ten: "X", vanHanh24x7: false, nhomLaoDongMacDinh: BO,
                                          huongServiceCharge: false }) { ketQua { id } } }
            """, tbp);
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(khongQuyen));
    }

    [Theory]
    [InlineData("tbp.demo", false)] // TO_CHUC.XEM, không xem lương
    [InlineData("kt.demo", true)]   // BANG_LUONG.XEM
    public async Task Khung_luong_cap_bac_che_theo_quyen(string ten, bool thayLuong)
    {
        var hr = await DangNhapAsync("hr.demo");
        var ds = await GuiAsync("{ danhSachCapBac { id bac rowVersion } }", hr);
        var bac1 = ds.GetProperty("data").GetProperty("danhSachCapBac")[0];
        await GuiAsync($$"""
            mutation { capNhatCapBac(input: { id: {{bac1.GetProperty("id").GetInt32()}}, ma: "CB01", ten: "Nhân viên", bac: 1,
              luongToiThieu: 5000000, luongToiDa: 9000000, heSoDiemSVC: 1, rowVersion: "{{bac1.GetProperty("rowVersion").GetString()}}" }) {
              ketQua { id } } }
            """, hr);

        var json = await GuiAsync("{ danhSachCapBac { bac luongToiDa daCauHinhKhung } }", await DangNhapAsync(ten));
        var cb = json.GetProperty("data").GetProperty("danhSachCapBac")[0];
        Assert.Equal(thayLuong ? 9_000_000m : 0m, cb.GetProperty("luongToiDa").GetDecimal());
        Assert.Equal(thayLuong, cb.GetProperty("daCauHinhKhung").GetBoolean());
    }

    [Fact]
    public async Task Danh_muc_tao_moi_va_doc_theo_loai()
    {
        var hr = await DangNhapAsync("hr.demo");
        var tao = await GuiAsync("""
            mutation { taoDanhMuc(input: { maLoai: "NGAN_HANG", ma: "API_TEST", ten: "Ngân hàng API" }) {
              ketQua { id ma thuTu dangHoatDong } loi { ... on LoiNghiepVu { ma } } } }
            """, hr);
        var kq = tao.GetProperty("data").GetProperty("taoDanhMuc").GetProperty("ketQua");
        Assert.Equal("API_TEST", kq.GetProperty("ma").GetString());

        var doc = await GuiAsync("""{ danhMucTheoLoai(maLoai: "NGAN_HANG") { ma } }""", await DangNhapAsync("nv.demo"));
        Assert.Contains(doc.GetProperty("data").GetProperty("danhMucTheoLoai").EnumerateArray(),
            d => d.GetProperty("ma").GetString() == "API_TEST");
    }

    [Fact]
    public async Task Endpoint_tep_401_403_404()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await TaoClient(null).GetAsync("/tep/tai-lieu/1")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await TaoClient(await DangNhapAsync("tbp.demo")).GetAsync("/tep/tai-lieu/1")).StatusCode);

        var hr = TaoClient(await DangNhapAsync("hr.demo"));
        Assert.Equal(HttpStatusCode.NotFound, (await hr.GetAsync("/tep/tai-lieu/999999")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await hr.GetAsync("/tep/khong-co-loai/1")).StatusCode);
    }
}
