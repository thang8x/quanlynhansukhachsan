using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 4C qua API thật: quyền DON.TAO / DON.XEM / DON.DUYET, payload lỗi nghiệp vụ, đơn của tôi, lịch nghỉ.</summary>
public class DonNghiGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private const string LoiMa = "loi { ... on LoiNghiepVu { ma } }";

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

    private static string MaLoiPayload(JsonElement json, string ten) =>
        Payload(json, ten).GetProperty("loi")[0].GetProperty("ma").GetString()!;

    [Fact]
    public async Task Chua_dang_nhap_bi_chan()
    {
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("{ donCuaToi(first: 1) { totalCount } }")));
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("""
            { tinhSoNgayNghi(input: { loaiNghiPhepId: 1, tuNgay: "2027-03-08", denNgay: "2027-03-08",
              buoiBatDau: CA_NGAY, buoiKetThuc: CA_NGAY }) { tongNgay } }
            """)));
    }

    [Fact]
    public async Task Nhan_vien_khong_co_quyen_duyet_rut_ngan_va_xem_toan_bo()
    {
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { rutNganDonNghi(input: { id: 1, rowVersion: "AAAAAAAAAAA=", denNgayMoi: "2027-03-08", buoiKetThucMoi: CA_NGAY, lyDo: "x" })
              { ketQua { don { id } } {{LoiMa}} } }
            """, nv)));

        // Tài khoản demo trên CSDL test chưa liên kết hồ sơ ⇒ danh sách rỗng, không lỗi.
        var cuaToi = Payload(await GuiAsync("{ donCuaToi(first: 5) { totalCount } }", nv), "donCuaToi");
        Assert.Equal(0, cuaToi.GetProperty("totalCount").GetInt32());
        var cho = Payload(await GuiAsync("{ donChoDuyet(first: 5) { totalCount } }", nv), "donChoDuyet");
        Assert.Equal(0, cho.GetProperty("totalCount").GetInt32());

        // Duyệt đơn không tồn tại ⇒ lỗi nghiệp vụ trong payload, không lộ exception.
        Assert.Equal("KHONG_TIM_THAY", MaLoiPayload(await GuiAsync($$"""
            mutation { duyetDon(input: { id: 999999, rowVersion: "AAAAAAAAAAA=" }) { ketQua { don { id } } {{LoiMa}} } }
            """, nv), "duyetDon"));
    }

    [Fact]
    public async Task HR_loi_nghiep_vu_qua_payload_va_xem_truoc()
    {
        var hr = await DangNhapAsync("hr.demo");

        // Xem trước: lỗi trả trong danh sách loi (không ném).
        var xt = Payload(await GuiAsync("""
            { tinhSoNgayNghi(input: { nhanVienId: 999999, loaiNghiPhepId: 1, tuNgay: "2027-03-08", denNgay: "2027-03-08",
              buoiBatDau: CA_NGAY, buoiKetThuc: CA_NGAY }) { tongNgay loi { ma } } }
            """, hr), "tinhSoNgayNghi");
        Assert.NotEmpty(xt.GetProperty("loi").EnumerateArray());

        Assert.Equal("KHONG_TIM_THAY", MaLoiPayload(await GuiAsync($$"""
            mutation { guiDonNghiPhep(input: { nhanVienId: 999999, loaiNghiPhepId: 1, tuNgay: "2027-03-08", denNgay: "2027-03-08",
              buoiBatDau: CA_NGAY, buoiKetThuc: CA_NGAY, lyDo: "x" }) { ketQua { don { id } } {{LoiMa}} } }
            """, hr), "guiDonNghiPhep"));

        Assert.Equal("KHONG_TIM_THAY", MaLoiPayload(await GuiAsync($$"""
            mutation { tuChoiDon(input: { id: 999999, rowVersion: "AAAAAAAAAAA=", lyDo: "x" }) { ketQua { don { id } } {{LoiMa}} } }
            """, hr), "tuChoiDon"));

        var nhieu = Payload(await GuiAsync("""
            mutation { duyetNhieuDon(input: { ds: [{ id: 999998, rowVersion: "AAAAAAAAAAA=" }] })
              { ketQua { id thanhCong loi { ma } } } }
            """, hr), "duyetNhieuDon").GetProperty("ketQua")[0];
        Assert.False(nhieu.GetProperty("thanhCong").GetBoolean());
        Assert.Equal("KHONG_TIM_THAY", nhieu.GetProperty("loi").GetProperty("ma").GetString());

        Assert.Equal(JsonValueKind.Null, Payload(await GuiAsync("{ chiTietDonNghi(id: 999999) { id } }", hr), "chiTietDonNghi").ValueKind);
        var ds = Payload(await GuiAsync("{ danhSachDonNghi(first: 3) { totalCount } }", hr), "danhSachDonNghi");
        Assert.True(ds.GetProperty("totalCount").GetInt32() >= 0);
    }

    /// <summary>Hồi quy HC0047: câu truy vấn danh sách / hàng chờ / đơn của tôi của FE (trang 25, đủ quan hệ) không vượt trần chi phí.</summary>
    [Fact]
    public async Task Truy_van_danh_sach_cua_FE_khong_vuot_tran_chi_phi()
    {
        const string truong = """
            id trangThai ngayGui lyDo canDuyetCap2 tuNgay denNgay buoiBatDau buoiKetThuc soNgay soGio rowVersion
            nhanVien { id maNhanVien hoTen tenBoPhan tenChucDanh } nguoiLap { id hoTen }
            loaiNghiPhep { id ma ten nhom donViToiThieu canGiayTo quyTru } giayTo { id tenFile duongDanTai }
            thaoTac { duyet tuChoi huy rutNgan doiThoiGian boSungGiayTo }
            """;
        var hr = await DangNhapAsync("hr.demo");
        Payload(await GuiAsync($$"""{ danhSachDonNghi(first: 25) { totalCount pageInfo { hasNextPage endCursor } nodes { {{truong}} } } }""", hr),
            "danhSachDonNghi");
        Payload(await GuiAsync($$"""{ donChoDuyet(loaiDon: [NGHI_PHEP], first: 25) { totalCount nodes { ... on DonNghiPhep { {{truong}} } } } }""", hr),
            "donChoDuyet");
        Payload(await GuiAsync($$"""{ donCuaToi(loaiDon: [NGHI_PHEP], first: 25) { totalCount nodes { ... on DonNghiPhep { {{truong}} } } } }""", hr),
            "donCuaToi");
        Payload(await GuiAsync("""
            { lichNghiPhep(tuNgay: "2027-03-01", denNgay: "2027-05-31") { hang(first: 50) { totalCount nodes {
              nhanVien { id maNhanVien hoTen tenBoPhan } nhomLaoDong phepConLai ngayKhongLamViec { ngay loai }
              don { id tuNgay denNgay buoiBatDau buoiKetThuc soNgay soGio trangThai doiThoiGian rowVersion
                loaiNghiPhep { id ma ten nhom donViToiThieu } } } }
              tongNghiTheoNgay { ngay soNguoi vuotNguong } ngayLe { id ngay ten loai } } }
            """, hr), "lichNghiPhep");
    }

    [Fact]
    public async Task Lich_nghi_phep_gioi_han_khoang_ngay()
    {
        var hr = await DangNhapAsync("hr.demo");
        var lich = Payload(await GuiAsync("""
            { lichNghiPhep(tuNgay: "2027-03-01", denNgay: "2027-03-31") { hang(first: 5) { totalCount }
              tongNghiTheoNgay { ngay soNguoi } ngayLe { ngay } } }
            """, hr), "lichNghiPhep");
        Assert.True(lich.GetProperty("hang").GetProperty("totalCount").GetInt32() >= 0);

        Assert.Equal("DU_LIEU_KHONG_HOP_LE", MaLoi(await GuiAsync(
            "{ lichNghiPhep(tuNgay: \"2027-01-01\", denNgay: \"2027-06-30\") { ngayLe { ngay } } }", hr)));
    }
}
