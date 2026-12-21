using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>
/// B2D.5 – GraphQL quyết định: policy (HR lập/áp dụng, GM ký), luồng bổ nhiệm TBP trọn vẹn + gợi ý vai trò,
/// thôi việc khóa tài khoản (FR-QD-07: đăng nhập sau áp dụng ⇒ DANG_NHAP_THAT_BAI). Factory riêng cho lớp.
/// </summary>
public class QuyetDinhGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private const string TruongQd = "id trangThai soQuyetDinh rowVersion hanhDongDuocPhep";

    private async Task<(HttpStatusCode Status, JsonElement Json)> GuiAsync(string query, string? token, object? variables = null)
    {
        var client = factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await client.PostAsJsonAsync("/graphql", new { query, variables });
        return (res.StatusCode, res.Content.Headers.ContentLength == 0 ? default : await res.Content.ReadFromJsonAsync<JsonElement>());
    }

    private async Task<JsonElement> DataAsync(string query, string token, string truong, object? variables = null)
    {
        var (_, json) = await GuiAsync(query, token, variables);
        var kq = NhanVienApiFixture.Data(json, truong);
        if (kq.ValueKind == JsonValueKind.Object && kq.TryGetProperty("loi", out var loi) && loi.ValueKind == JsonValueKind.Array)
            Assert.True(loi.GetArrayLength() == 0, loi.ToString());
        return kq.ValueKind == JsonValueKind.Object && kq.TryGetProperty("ketQua", out var k) ? k : kq;
    }

    private async Task<string> DangNhapAsync(string ten)
    {
        var (_, json) = await GuiAsync($$"""
            mutation { dangNhap(input: { tenDangNhap: "{{ten}}", matKhau: "{{TaiKhoanDemo.MatKhau}}" }) {
              ketQua { accessToken } loi { ... on LoiNghiepVu { ma } } } }
            """, null);
        var dn = json.GetProperty("data").GetProperty("dangNhap");
        return dn.GetProperty("ketQua").ValueKind == JsonValueKind.Null
            ? "LOI:" + dn.GetProperty("loi")[0].GetProperty("ma").GetString()
            : dn.GetProperty("ketQua").GetProperty("accessToken").GetString()!;
    }

    private async Task<(int NhanVienId, int BoPhanId, int ChucVuTbp, int LyDo)> ChuanBiAsync(
        string maBoPhan, string maChucDanh, string hoTen, string? lienKetTaiKhoan = null)
    {
        using var _ = factory.CreateClient();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var nv = await NhanVienMau.ThemAsync(db, maBoPhan, maChucDanh, hoTen);
        if (lienKetTaiKhoan is not null)
        {
            var u = await db.Users.SingleAsync(x => x.UserName == lienKetTaiKhoan);
            u.NhanVienId = nv.Id;
            await db.SaveChangesAsync();
        }
        return (nv.Id, nv.BoPhanId,
            await db.ChucVu.Where(c => c.Ma == "TRUONG_BO_PHAN").Select(c => c.Id).SingleAsync(),
            await db.DanhMuc.Where(d => d.LoaiDanhMuc.Ma == "LY_DO_NGHI_VIEC").Select(d => d.Id).FirstAsync());
    }

    private Task<JsonElement> KyAsync(string gm, JsonElement qd, string so) => DataAsync($$"""
        mutation($id: Int!, $rv: String!, $so: String!) { kyQuyetDinh(input: { id: $id, soQuyetDinh: $so, ngayKy: "2026-01-02",
          nguoiKy: "Demo GM", chucVuNguoiKy: "Tổng quản lý", rowVersion: $rv }) {
          ketQua { {{TruongQd}} } loi { ... on LoiNghiepVu { ma message } } } }
        """, gm, "kyQuyetDinh", new { id = qd.GetProperty("id").GetInt32(), rv = qd.GetProperty("rowVersion").GetString(), so });

    private Task<JsonElement> ApDungAsync(string hr, JsonElement qd) => DataAsync($$"""
        mutation($id: Int!, $rv: String!) { apDungQuyetDinh(input: { id: $id, rowVersion: $rv }) {
          ketQua { {{TruongQd}} thoiDiemApDung } loi { ... on LoiNghiepVu { ma message } } } }
        """, hr, "apDungQuyetDinh", new { id = qd.GetProperty("id").GetInt32(), rv = qd.GetProperty("rowVersion").GetString() });

    [Fact]
    public async Task Policy_hr_lap_gm_ky_nv_khong_lap_duoc()
    {
        var (nvId, _, _, _) = await ChuanBiAsync("FO-LT", "LT-NV", "Trần Policy");
        var (hr, nv) = (await DangNhapAsync("hr.demo"), await DangNhapAsync("nv.demo"));
        const string tao = """
            mutation($nv: Int!) { taoQuyetDinh(input: { loai: KHEN_THUONG, nhanVienId: $nv, ngayHieuLuc: "2026-01-02", noiDung: "Khen" }) {
              ketQua { id rowVersion } loi { ... on LoiNghiepVu { ma } } } }
            """;
        var (_, json) = await GuiAsync(tao, nv, new { nv = nvId });
        Assert.Equal("AUTH_NOT_AUTHORIZED", NhanVienApiFixture.MaLoi(json));

        var qd = await DataAsync(tao, hr, "taoQuyetDinh", new { nv = nvId });
        (_, json) = await GuiAsync("""
            mutation($id: Int!, $rv: String!) { kyQuyetDinh(input: { id: $id, soQuyetDinh: "P-1", ngayKy: "2026-01-02",
              nguoiKy: "x", chucVuNguoiKy: "y", rowVersion: $rv }) { ketQua { id } } }
            """, hr, new { id = qd.GetProperty("id").GetInt32(), rv = qd.GetProperty("rowVersion").GetString() });
        Assert.Equal("AUTH_NOT_AUTHORIZED", NhanVienApiFixture.MaLoi(json)); // HR không có QUYET_DINH.KY
    }

    [Fact]
    public async Task Bo_nhiem_tbp_chay_tron_va_cap_nhat_truong_bo_phan()
    {
        var (nvId, boPhanId, cvTbp, _) = await ChuanBiAsync("HK-GL", "HK-GL", "Lê Giặt Là", "moi.demo");
        var (hr, gm) = (await DangNhapAsync("hr.demo"), await DangNhapAsync("gm.demo"));

        var qd = await DataAsync($$"""
            mutation($nv: Int!, $cv: Int!, $bp: Int!) { taoQuyetDinh(input: { loai: BO_NHIEM, nhanVienId: $nv, ngayHieuLuc: "2026-01-02",
              chucVuId: $cv, boPhanChucVuId: $bp }) { ketQua { {{TruongQd}} } loi { ... on LoiNghiepVu { ma message } } } }
            """, hr, "taoQuyetDinh", new { nv = nvId, cv = cvTbp, bp = boPhanId });
        Assert.Equal("NHAP", qd.GetProperty("trangThai").GetString());
        Assert.DoesNotContain("KY", qd.GetProperty("hanhDongDuocPhep").EnumerateArray().Select(x => x.GetString())); // HR không ký

        qd = await KyAsync(gm, qd, "BN-01/2026");
        qd = await ApDungAsync(hr, qd);
        Assert.Equal("DA_AP_DUNG", qd.GetProperty("trangThai").GetString());

        var bp = await DataAsync("{ danhSachBoPhan { id truongBoPhan { id } } }", hr, "danhSachBoPhan");
        Assert.Equal(nvId, bp.EnumerateArray().Single(b => b.GetProperty("id").GetInt32() == boPhanId)
            .GetProperty("truongBoPhan").GetProperty("id").GetInt32());
        var nk = await DataAsync("query($nv: Int!) { nhiemKyChucVu(nhanVienId: $nv) { tenChucVu dangMo soQuyetDinhBoNhiem } }",
            hr, "nhiemKyChucVu", new { nv = nvId });
        Assert.Equal("BN-01/2026", nk[0].GetProperty("soQuyetDinhBoNhiem").GetString());
        var nvJson = await DataAsync("query($id: Int!) { chiTietNhanVien(id: $id) { chucVuHienTai { tenChucVu } } }",
            hr, "chiTietNhanVien", new { id = nvId });
        Assert.Equal("Trưởng bộ phận", nvJson.GetProperty("chucVuHienTai").GetProperty("tenChucVu").GetString());
    }

    [Fact]
    public async Task Thoi_viec_ap_dung_xong_khong_dang_nhap_duoc()
    {
        var (nvId, _, _, lyDo) = await ChuanBiAsync("FB-NH", "FB-PV", "Phạm Nghỉ Việc", "kt.demo");
        var (hr, gm, kt) = (await DangNhapAsync("hr.demo"), await DangNhapAsync("gm.demo"), await DangNhapAsync("kt.demo"));

        var qd = await DataAsync($$"""
            mutation($nv: Int!, $ld: Int!) { choNghiViec(input: { nhanVienId: $nv, ngayNghiViec: "2026-01-02", lyDoNghiViecId: $ld,
              ghiChu: "Nghỉ theo nguyện vọng" }) { ketQua { {{TruongQd}} } loi { ... on LoiNghiepVu { ma message } } } }
            """, hr, "choNghiViec", new { nv = nvId, ld = lyDo });
        Assert.Equal(JsonValueKind.Null, qd.GetProperty("soQuyetDinh").ValueKind);
        qd = await KyAsync(gm, qd, "TV-01/2026");
        await ApDungAsync(hr, qd);

        Assert.Equal("LOI:DANG_NHAP_THAT_BAI", await DangNhapAsync("kt.demo"));
        var (status, json) = await GuiAsync("{ hoSoCuaToi { id } }", kt);
        Assert.True(status == HttpStatusCode.Unauthorized || NhanVienApiFixture.MaLoi(json) == "AUTH_NOT_AUTHENTICATED");
    }
}
