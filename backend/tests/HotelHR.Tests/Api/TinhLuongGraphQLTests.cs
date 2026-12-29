using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 6B qua API thật: quyền tính / xem bảng lương, hình dạng schema (module-6/04 §1), lỗi nghiệp vụ qua payload.</summary>
public class TinhLuongGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private const string LoiMa = "loi { ... on LoiNghiepVu { ma chiTiet } }";
    private const string TruongBang = """
        id trangThai canTinhLai lyDoTraLai thoiDiemTinh nguoiTrinh nguoiDuyet nguoiKhoa soNhanVien tongThuNhap tongBaoHiemNLD
        tongThueTNCN tongThucLinh hinhThucChiSVC tongSVCChiRieng hanhDongDuocPhep rowVersion
        kyLuong { id thang } tongTheoBoPhan { boPhanId tenBoPhan soNhanVien tongThuNhap tongThucLinh }
        canhBaoCapBang { ma muc maThongBao nhanVienId chiTiet }
        dong(first: 5, chiCoCanhBao: false) { totalCount nodes { id nhanVien { id hoTen } tenBoPhan nhomLaoDong thucLinh thucLinhLuong soCanhBao } }
        """;
    private const string TruongChiTiet = """
        id hopDongSo hinhThucTraLuong luongCoBan heSoHieuQua donGiaNgay donGiaGio thuNhapMienThue
        dong { id maNhanVien } khoan { ma ten loai soLuong donGia heSo soTien ghiChu }
        doanLuong { tuNgay denNgay luongCoBan luongHieuQua congHuongLuong }
        cong { congThucTe phep nghiBu le viecRieng khongLuong omThaiSan gioDem gioOT150 gioOT200 gioOT300 gioOTDem }
        canhBao { ma muc maThongBao } thamSoApDung { ma giaTri }
        """;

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

    private static string TinhLuong(int ky) =>
        $$"""mutation { tinhLuongThang(input: { kyLuongId: {{ky}} }) { ketQua { bangLuongId soNhanVien tongThucLinh soCanhBaoChan soCanhBao thoiGianMs rowVersion canhBaoCapBang { ma muc maThongBao } } {{LoiMa}} } }""";

    [Fact]
    public async Task Chua_dang_nhap_nhan_vien_va_GM_bi_chan_dung_quyen()
    {
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("{ bangLuong(kyLuongId: 1) { id } }")));
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync(TinhLuong(1))));

        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("{ bangLuong(kyLuongId: 1) { id } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("{ chiTietBangLuong(id: 1) { id } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync("{ xuatBangLuong(kyLuongId: 1) { tenFile } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync(TinhLuong(1), nv)));

        // GM xem được bảng lương nhưng không được tính.
        var gm = await DangNhapAsync("gm.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync(TinhLuong(1), gm)));
        Assert.Equal(JsonValueKind.Null, Payload(await GuiAsync("{ bangLuong(kyLuongId: 987654) { id } }", gm), "bangLuong").ValueKind);
    }

    [Fact]
    public async Task Ke_toan_doc_schema_day_du_va_nhan_loi_nghiep_vu()
    {
        var kt = await DangNhapAsync("kt.demo");
        Assert.Equal(JsonValueKind.Null,
            Payload(await GuiAsync($"{{ bangLuong(kyLuongId: 987654) {{ {TruongBang} }} }}", kt), "bangLuong").ValueKind);
        Assert.Equal(JsonValueKind.Null,
            Payload(await GuiAsync($"{{ chiTietBangLuong(id: 987654) {{ {TruongChiTiet} }} }}", kt), "chiTietBangLuong").ValueKind);

        var loi = Payload(await GuiAsync(TinhLuong(987654), kt), "tinhLuongThang");
        Assert.Equal(JsonValueKind.Null, loi.GetProperty("ketQua").ValueKind);
        Assert.Equal("KHONG_TIM_THAY", loi.GetProperty("loi")[0].GetProperty("ma").GetString());
    }
}
