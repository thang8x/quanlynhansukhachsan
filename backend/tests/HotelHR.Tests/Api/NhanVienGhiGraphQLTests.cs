using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>B2B.3–B2B.6 qua API thật: quyền ghi theo tài khoản demo, input lồng theo tab, upload multipart, tải tệp có kiểm quyền.</summary>
public class NhanVienGhiGraphQLTests(NhanVienApiFixture f) : IClassFixture<NhanVienApiFixture>
{
    private async Task<IdSeed> IdAsync()
    {
        await using var scope = f.Factory.Services.CreateAsyncScope();
        return await IdSeed.DocAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static string? MaLoiPayload(JsonElement json, string truong) =>
        NhanVienApiFixture.Data(json, truong).GetProperty("loi") is { ValueKind: JsonValueKind.Array } loi && loi.GetArrayLength() > 0
            ? loi[0].GetProperty("ma").GetString()
            : null;

    private async Task<HttpClient> ClientAsync(string taiKhoan)
    {
        var client = f.Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await f.DangNhapAsync(taiKhoan));
        return client;
    }

    /// <summary>GraphQL multipart request spec – một tệp tại biến <c>tep</c>.</summary>
    private async Task<JsonElement> TaiLenAsync(string taiKhoan, string mutation, object bien, string tenFile, byte[] noiDung)
    {
        var client = await ClientAsync(taiKhoan);
        client.DefaultRequestHeaders.Add("GraphQL-preflight", "1");
        using var form = new MultipartFormDataContent
        {
            { new StringContent(JsonSerializer.Serialize(new { query = mutation, variables = bien })), "operations" },
            { new StringContent("""{ "0": ["variables.tep"] }"""), "map" },
            { new ByteArrayContent(noiDung), "0", tenFile },
        };
        var res = await client.PostAsync("/graphql", form);
        return JsonDocument.Parse(await res.Content.ReadAsStringAsync()).RootElement;
    }

    [Fact]
    public async Task Hr_tao_truc_tiep_qua_input_long_theo_tab()
    {
        var id = await IdAsync();
        var json = await f.GuiAsync("""
            mutation($dt: DinhDanhNhanVienInput!, $nt: NhanThanNhanVienInput!, $gt: GiayToNhanVienInput,
                     $lh: LienHeNhanVienInput!, $cv: CongViecNhanVienInput!) {
              taoNhanVien(input: { dinhDanh: $dt, nhanThan: $nt, giayTo: $gt, lienHe: $lh, congViec: $cv,
                                   trangThaiBanDau: THU_VIEC, lyDoKhoiTao: "Khởi tạo dữ liệu" }) {
                ketQua { maNhanVien hoTen quocTich { ma } noiSinhTinhThanh { ten sapNhapVao { ten } } boPhan { ma } }
                loi { ... on LoiNghiepVu { ma message } }
              }
            }
            """, await f.DangNhapAsync("hr.demo"), new
        {
            dt = new { hoTen = "vũ thị hoa", gioiTinh = "NU", ngaySinh = "1998-07-20" },
            nt = new { danTocId = id.Kinh, noiSinhTinhThanhId = id.HaGiangCu },
            gt = new { soCCCD = "002098007777", ngayCapCCCD = "2022-01-10", noiCapCCCD = "Cục CS QLHC" },
            lh = new { soDienThoai = "0977000111" },
            cv = new { boPhanId = id.BoPhanLeTan, chucDanhId = id.ChucDanhLeTan, ngayVaoLam = "2026-12-01", loaiHinhLamViec = "TOAN_THOI_GIAN" },
        });

        var kq = NhanVienApiFixture.Data(json, "taoNhanVien").GetProperty("ketQua");
        Assert.StartsWith("NV", kq.GetProperty("maNhanVien").GetString());
        Assert.Equal("Vũ Thị Hoa", kq.GetProperty("hoTen").GetString());
        Assert.Equal("VN", kq.GetProperty("quocTich").GetProperty("ma").GetString());
        Assert.Equal("Tuyên Quang", kq.GetProperty("noiSinhTinhThanh").GetProperty("sapNhapVao").GetProperty("ten").GetString());
    }

    [Theory]
    [InlineData("tbp.demo")]
    [InlineData("gm.demo")]
    [InlineData("kt.demo")]
    public async Task Vai_tro_khong_co_quyen_ghi_bi_tu_choi(string taiKhoan)
    {
        var json = await f.GuiAsync($$"""
            mutation { capNhatNhanVien(input: { id: {{f.LeTan}}, rowVersion: "", lienHe: { soDienThoai: "0900000000" } }) { ketQua { id } } }
            """, await f.DangNhapAsync(taiKhoan));
        Assert.Equal("AUTH_NOT_AUTHORIZED", NhanVienApiFixture.MaLoi(json));
    }

    [Fact]
    public async Task Nhan_vien_khong_sua_ho_so_qua_cap_nhat_nhan_vien_nhung_tu_sua_lien_he()
    {
        var token = await f.DangNhapAsync("nv.demo");
        var sai = await f.GuiAsync($$"""
            mutation { capNhatNhanVien(input: { id: {{f.LeTan}}, rowVersion: "", giayTo: { soCCCD: "001099999999" } }) {
              ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, token);
        Assert.Equal("TRUONG_KHONG_DUOC_TU_SUA", MaLoiPayload(sai, "capNhatNhanVien"));

        var rowVersion = NhanVienApiFixture.Data(await f.GuiAsync("{ hoSoCuaToi { rowVersion } }", token), "hoSoCuaToi")
            .GetProperty("rowVersion").GetString();
        var dung = await f.GuiAsync("""
            mutation($rv: String!) { capNhatHoSoCuaToi(input: { soDienThoai: "0911222333", diaChiTamTru: "Số 5 Hàng Bài", rowVersion: $rv }) {
              ketQua { diaChiTamTru soCCCD } loi { ... on LoiNghiepVu { ma } } } }
            """, token, new { rv = rowVersion });
        var kq = NhanVienApiFixture.Data(dung, "capNhatHoSoCuaToi").GetProperty("ketQua");
        Assert.Equal("Số 5 Hàng Bài", kq.GetProperty("diaChiTamTru").GetString());
        Assert.Equal(NhanVienApiFixture.CccdLeTan, kq.GetProperty("soCCCD").GetString());
    }

    [Fact]
    public async Task Tai_len_tai_lieu_va_tai_xuong_theo_pham_vi()
    {
        const string mutation = """
            mutation($nv: Int!, $tep: Upload!) { taiLenTaiLieuNhanVien(input: { nhanVienId: $nv, loai: BANG_CAP, tep: $tep }) {
              ketQua { id tenFile kichThuoc duongDanTai } loi { ... on LoiNghiepVu { ma } } } }
            """;
        var pdf = Encoding.UTF8.GetBytes("%PDF-1.4 bang cap");
        var leTan = NhanVienApiFixture.Data(await TaiLenAsync("hr.demo", mutation, new { nv = f.LeTan, tep = (string?)null }, "bang.pdf", pdf),
            "taiLenTaiLieuNhanVien").GetProperty("ketQua");
        var buong = NhanVienApiFixture.Data(await TaiLenAsync("hr.demo", mutation, new { nv = f.Buong, tep = (string?)null }, "bang.pdf", pdf),
            "taiLenTaiLieuNhanVien").GetProperty("ketQua");
        Assert.Equal(pdf.Length, leTan.GetProperty("kichThuoc").GetInt64());

        var saiDuoi = await TaiLenAsync("hr.demo", mutation, new { nv = f.LeTan, tep = (string?)null }, "x.exe", pdf);
        Assert.Equal("TEP_SAI_DINH_DANG", MaLoiPayload(saiDuoi, "taiLenTaiLieuNhanVien"));

        var duongDanLeTan = leTan.GetProperty("duongDanTai").GetString()!;
        var duongDanBuong = buong.GetProperty("duongDanTai").GetString()!;
        var nv = await ClientAsync("nv.demo");
        var tbp = await ClientAsync("tbp.demo");
        Assert.Equal(pdf, await (await nv.GetAsync(duongDanLeTan)).Content.ReadAsByteArrayAsync()); // hồ sơ của mình
        Assert.Equal(HttpStatusCode.OK, (await tbp.GetAsync(duongDanLeTan)).StatusCode);       // trong bộ phận
        Assert.Equal(HttpStatusCode.Forbidden, (await nv.GetAsync(duongDanBuong)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await tbp.GetAsync(duongDanBuong)).StatusCode);
    }

    [Fact]
    public async Task Anh_dai_dien_chi_nhan_jpg_png()
    {
        const string mutation = """
            mutation($nv: Int!, $tep: Upload!) { taiLenAnhDaiDien(input: { nhanVienId: $nv, tep: $tep }) {
              ketQua { anhDaiDienUrl } loi { ... on LoiNghiepVu { ma } } } }
            """;
        var png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3 };
        var pdf = await TaiLenAsync("hr.demo", mutation, new { nv = f.NhanSu, tep = (string?)null }, "anh.pdf", png);
        Assert.Equal("TEP_SAI_DINH_DANG", MaLoiPayload(pdf, "taiLenAnhDaiDien"));

        var ok = await TaiLenAsync("hr.demo", mutation, new { nv = f.NhanSu, tep = (string?)null }, "anh.png", png);
        var url = NhanVienApiFixture.Data(ok, "taiLenAnhDaiDien").GetProperty("ketQua").GetProperty("anhDaiDienUrl").GetString();
        Assert.Equal($"/tep/anh-dai-dien/{f.NhanSu}", url);
        var res = await (await ClientAsync("gm.demo")).GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("image/png", res.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Xuat_excel_tai_mot_lan_dung_nguoi_tao()
    {
        var json = await f.GuiAsync("{ xuatDanhSachNhanVien(trangThai: [CHINH_THUC]) { duongDanTai tenFile hetHanLuc } }",
            await f.DangNhapAsync("tbp.demo"));
        var duongDan = NhanVienApiFixture.Data(json, "xuatDanhSachNhanVien").GetProperty("duongDanTai").GetString()!;

        Assert.Equal(HttpStatusCode.NotFound, (await (await ClientAsync("hr.demo")).GetAsync(duongDan)).StatusCode);
        var tbp = await ClientAsync("tbp.demo");
        var res = await tbp.GetAsync(duongDan);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("PK"u8.ToArray(), (await res.Content.ReadAsByteArrayAsync())[..2]);
        Assert.Equal(HttpStatusCode.NotFound, (await tbp.GetAsync(duongDan)).StatusCode);
    }
}
