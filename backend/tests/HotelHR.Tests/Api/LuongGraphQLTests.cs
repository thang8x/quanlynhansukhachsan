using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 6A qua API thật: quyền cấu hình lương / biến động, đọc cấu hình seed, lỗi nghiệp vụ qua payload.</summary>
public class LuongGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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

    private static string LoiPayload(JsonElement json, string ten) =>
        Payload(json, ten).GetProperty("loi")[0].GetProperty("ma").GetString()!;

    [Fact]
    public async Task Chua_dang_nhap_va_nhan_vien_bi_chan()
    {
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("{ danhSachKhoanLuong { id } }")));
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("{ danhSachKyLuong { id } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("{ chiTietKyLuong(id: 1) { id } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { capNhatThamSoLuong(input: { ma: "LUONG_CO_SO", giaTri: "1", ngayHieuLuc: "2031-01-01" }) { ketQua { ma } {{LoiMa}} } }
            """, nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { nhapBienDongLuong(input: { kyLuongId: 1, nhanVienId: 1, khoanLuongId: 1, soTien: 1 }) { ketQua { id } {{LoiMa}} } }
            """, nv)));
        // HR xem cấu hình nhưng không sửa cấu hình lương / không nhập biến động.
        var hr = await DangNhapAsync("hr.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { taoKhoanLuong(input: { ma: "X_Y", loai: THU_NHAP, ten: "x", chiuThue: true, tinhBaoHiem: false, thuTuHienThi: 1 }) { ketQua { id } {{LoiMa}} } }
            """, hr)));
    }

    [Fact]
    public async Task Ke_toan_doc_cau_hinh_seed_va_nhan_loi_nghiep_vu()
    {
        var kt = await DangNhapAsync("kt.demo");
        var khoan = Payload(await GuiAsync("{ danhSachKhoanLuong { ma loai nhapTay laHeThong daSuDung rowVersion } }", kt), "danhSachKhoanLuong");
        Assert.True(khoan.GetArrayLength() >= 28);

        var thue = Payload(await GuiAsync("{ bieuThueTNCN { ngayHieuLuc daSuDung bac { bac thuNhapTu thuNhapDen thueSuat } } }", kt), "bieuThueTNCN");
        Assert.True(thue.GetArrayLength() >= 1);

        var ts = Payload(await GuiAsync("{ thamSoLuong { ma ten kieu luaChon giaTriHienHanh lichSu { giaTri ngayHieuLuc daSuDung } } }", kt), "thamSoLuong");
        Assert.Contains(ts.EnumerateArray(), t => t.GetProperty("ma").GetString() == "SVC_HINH_THUC_CHI_TRA");

        Assert.Equal(JsonValueKind.Array, Payload(await GuiAsync("{ danhSachKyLuong(nam: 2031) { id hinhThucChiSVC choPhepNhapLieu } }", kt),
            "danhSachKyLuong").ValueKind);
        Assert.Equal(0, Payload(await GuiAsync("{ danhSachKyLuong(nam: 2031, trangThai: DA_KHOA) { id } }", kt),
            "danhSachKyLuong").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, Payload(await GuiAsync("{ chiTietKyLuong(id: 987654) { id } }", kt), "chiTietKyLuong").ValueKind);
        Assert.Equal(0, Payload(await GuiAsync("{ bienDongLuong(kyLuongId: 987654, first: 5) { totalCount nodes { id } } }", kt),
            "bienDongLuong").GetProperty("totalCount").GetInt32());
        Assert.False(string.IsNullOrEmpty(Payload(await GuiAsync("{ tepMauBienDongLuong { duongDanTai tenFile } }", kt),
            "tepMauBienDongLuong").GetProperty("duongDanTai").GetString()));

        Assert.Equal("THAM_SO_KHONG_THUOC_NHOM_LUONG", LoiPayload(await GuiAsync($$"""
            mutation { capNhatThamSoLuong(input: { ma: "CC_IMPORT_TOI_DA_DONG", giaTri: "1", ngayHieuLuc: "2031-01-01" }) { ketQua { ma } {{LoiMa}} } }
            """, kt), "capNhatThamSoLuong"));
        Assert.Equal("KHONG_TIM_THAY", LoiPayload(await GuiAsync($$"""
            mutation { nhapBienDongLuong(input: { kyLuongId: 987654, nhanVienId: 1, khoanLuongId: 1, soTien: 1 }) { ketQua { id } {{LoiMa}} } }
            """, kt), "nhapBienDongLuong"));
        Assert.Equal("BIEU_THUE_KHONG_LIEN_TUC", LoiPayload(await GuiAsync($$"""
            mutation { capNhatBieuThue(input: { ngayHieuLuc: "2031-01-01", bac: [{ bac: 1, thuNhapTu: 5, thueSuat: 5 }] }) { ketQua { ngayHieuLuc } {{LoiMa}} } }
            """, kt), "capNhatBieuThue"));
    }
}
