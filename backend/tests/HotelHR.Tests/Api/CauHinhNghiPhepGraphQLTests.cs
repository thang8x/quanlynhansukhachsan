using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 4A qua API thật: quyền PHEP.QUAN_LY / DON.DUYET, payload lỗi nghiệp vụ, cảnh báo W7008.</summary>
public class CauHinhNghiPhepGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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
    public async Task Nhan_vien_doc_duoc_loai_nghi_nhung_khong_tao_duoc()
    {
        var nv = await DangNhapAsync("nv.demo");
        var ds = Payload(await GuiAsync("{ danhSachLoaiNghi { ma nhom traLuong quyTru donViToiThieu } }", nv), "danhSachLoaiNghi");
        Assert.Equal(13, ds.GetArrayLength());
        Assert.Equal("PHEP_NAM", ds[0].GetProperty("nhom").GetString());

        var json = await GuiAsync("""
            mutation { taoLoaiNghi(input: { ma: "X_1", ten: "X", nhom: OM_DAU, traLuong: BAO_HIEM_XA_HOI, donViToiThieu: NGAY,
              cachDemNgay: NGAY_LAM_VIEC, canGiayTo: true, thuTu: 1 }) { ketQua { id } } }
            """, nv);
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(json));
    }

    [Fact]
    public async Task HR_tao_loai_trung_ma_tra_E7001()
    {
        var json = await GuiAsync("""
            mutation { taoLoaiNghi(input: { ma: "PHEP_NAM", ten: "Trùng", nhom: PHEP_NAM, traLuong: DOANH_NGHIEP, quyTru: PHEP_NAM,
              donViToiThieu: NUA_NGAY, cachDemNgay: NGAY_LAM_VIEC, canGiayTo: false, thuTu: 1 }) {
              ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, await DangNhapAsync("hr.demo"));
        Assert.Equal("LOAI_NGHI_DA_TON_TAI", MaLoiPayload(json, "taoLoaiNghi"));
    }

    [Fact]
    public async Task HR_tao_ngay_le_vao_CN_nhan_W7008_roi_trung_ngay_E7019()
    {
        var hr = await DangNhapAsync("hr.demo");
        const string tao = """
            mutation { taoNgayLe(input: { ngay: "2031-01-05", ten: "Lễ thử", loai: THEO_LUAT }) {
              ketQua { canhBao ngayLe { ngay loai goiYNgayNghiBu daChot } } loi { ... on LoiNghiepVu { ma } } } }
            """;
        var kq = Payload(await GuiAsync(tao, hr), "taoNgayLe").GetProperty("ketQua");
        Assert.Equal("W7008", kq.GetProperty("canhBao")[0].GetString());
        Assert.Equal("2031-01-06", kq.GetProperty("ngayLe").GetProperty("goiYNgayNghiBu").GetString());

        Assert.Equal("NGAY_LE_DA_TON_TAI", MaLoiPayload(await GuiAsync(tao, hr), "taoNgayLe"));

        var ds = Payload(await GuiAsync("{ danhSachNgayLe(nam: 2031) { ten loai } }", hr), "danhSachNgayLe");
        Assert.Equal("THEO_LUAT", ds[0].GetProperty("loai").GetString());
    }

    [Fact]
    public async Task Dinh_muc_phep_chi_HR_va_kiem_12_16()
    {
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(await GuiAsync("{ danhSachDinhMucPhep { chucDanhId } }", nv)));

        var hr = await DangNhapAsync("hr.demo");
        var ds = Payload(await GuiAsync("{ danhSachDinhMucPhep { chucDanhId soNgayPhepNamCoBan } }", hr), "danhSachDinhMucPhep");
        var id = ds[0].GetProperty("chucDanhId").GetInt32();
        var json = await GuiAsync($$"""
            mutation { capNhatDinhMucPhep(input: { chucDanhId: {{id}}, soNgayPhepNamCoBan: 20 }) {
              ketQua { soNgayPhepNamCoBan } loi { ... on LoiNghiepVu { ma } } } }
            """, hr);
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", MaLoiPayload(json, "capNhatDinhMucPhep"));
    }

    [Fact]
    public async Task Lich_nghi_tuan_can_DON_DUYET_va_khai_bao_ngoai_pham_vi_bi_chan()
    {
        const string luoi = """{ lichNghiTuanNhanVien(tuNgay: "2026-12-07", denNgay: "2026-12-13") { nhanVienId ngay { ngay loai daKhaiBao daChot } } }""";
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(await GuiAsync(luoi, await DangNhapAsync("nv.demo"))));

        var tbp = await DangNhapAsync("tbp.demo");
        Assert.Equal(JsonValueKind.Array, Payload(await GuiAsync(luoi, tbp), "lichNghiTuanNhanVien").ValueKind);

        var json = await GuiAsync("""
            mutation { khaiBaoNgayNghiTuan(input: { nhanVienId: 999999, dsNgay: [{ ngay: "2026-12-13", laNgayNghi: false }] }) {
              ketQua { nhanVienId } loi { ... on LoiNghiepVu { ma } } } }
            """, tbp);
        Assert.Equal("KHONG_DU_QUYEN", MaLoiPayload(json, "khaiBaoNgayNghiTuan"));
    }
}
