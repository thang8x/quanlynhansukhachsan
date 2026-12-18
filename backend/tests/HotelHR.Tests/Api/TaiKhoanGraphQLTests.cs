using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>
/// B2C.4 – GraphQL tài khoản & phân quyền: policy, mật khẩu tạm, NK-03 (token cũ bị từ chối ngay sau khóa / đổi vai trò).
/// Thao tác phá trạng thái chỉ dùng tài khoản do chính test tạo (fixture dùng chung trong lớp).
/// </summary>
public class TaiKhoanGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private async Task<JsonElement> GuiAsync(string query, string? token = null, object? variables = null)
    {
        var client = factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await client.PostAsJsonAsync("/graphql", new { query, variables });
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<(string Access, string Refresh)> DangNhapAsync(string ten, string matKhau)
    {
        var json = await GuiAsync("""
            mutation($t: String!, $m: String!) { dangNhap(input: { tenDangNhap: $t, matKhau: $m }) {
              ketQua { accessToken refreshToken } loi { ... on LoiNghiepVu { ma } } } }
            """, variables: new { t = ten, m = matKhau });
        var kq = json.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua");
        return (kq.GetProperty("accessToken").GetString()!, kq.GetProperty("refreshToken").GetString()!);
    }

    private Task<(string Access, string Refresh)> AdminAsync() => DangNhapAsync("admin", SqliteTestHost.AdminMatKhau);

    private static string? MaLoiTop(JsonElement json) =>
        json.TryGetProperty("errors", out var e) ? e[0].GetProperty("extensions").GetProperty("code").GetString() : null;

    private static string? MaLoiPayload(JsonElement json, string truong) =>
        json.GetProperty("data").GetProperty(truong).GetProperty("loi") is { ValueKind: JsonValueKind.Array } loi && loi.GetArrayLength() > 0
            ? loi[0].GetProperty("ma").GetString() : null;

    private async Task<int> VaiTroIdAsync(string token, string ma)
    {
        var json = await GuiAsync("{ danhSachVaiTro { id ma } }", token);
        return json.GetProperty("data").GetProperty("danhSachVaiTro").EnumerateArray()
            .First(v => v.GetProperty("ma").GetString() == ma).GetProperty("id").GetInt32();
    }

    private async Task<(int Id, string MatKhau)> TaoTaiKhoanAsync(string token, string ten, int vaiTroId)
    {
        var json = await GuiAsync("""
            mutation($t: String!, $v: [Int!]!) { taoTaiKhoan(input: { tenDangNhap: $t, hoTen: "Tài khoản test", vaiTroIds: $v }) {
              ketQua { matKhauTam taiKhoan { id tenDangNhap batBuocDoiMatKhau vaiTro { ma } } }
              loi { ... on LoiNghiepVu { ma message } } } }
            """, token, new { t = ten, v = new[] { vaiTroId } });
        var kq = json.GetProperty("data").GetProperty("taoTaiKhoan").GetProperty("ketQua");
        Assert.True(kq.GetProperty("taiKhoan").GetProperty("batBuocDoiMatKhau").GetBoolean());
        return (kq.GetProperty("taiKhoan").GetProperty("id").GetInt32(), kq.GetProperty("matKhauTam").GetString()!);
    }

    [Fact]
    public async Task Policy_tai_khoan_va_vai_tro()
    {
        var (tbp, _) = await DangNhapAsync("tbp.demo", TaiKhoanDemo.MatKhau);
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiTop(await GuiAsync("{ danhSachTaiKhoan { totalCount } }", tbp)));

        var (hr, _) = await DangNhapAsync("hr.demo", TaiKhoanDemo.MatKhau);
        var ds = await GuiAsync("{ danhSachTaiKhoan(first: 25) { totalCount nodes { tenDangNhap vaiTro { ma } nhanVien { id } } } }", hr);
        Assert.False(ds.TryGetProperty("errors", out _), ds.ToString());
        Assert.True(ds.GetProperty("data").GetProperty("danhSachTaiKhoan").GetProperty("totalCount").GetInt32() >= 7);
        // Ma trận quyền chỉ Admin (VAI_TRO.QUAN_LY).
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiTop(await GuiAsync("{ danhSachQuyen { ma } }", hr)));
    }

    [Fact]
    public async Task Tao_tai_khoan_mat_khau_tam_dang_nhap_phai_doi_mat_khau_va_trung_ten_bao_loi()
    {
        var (admin, _) = await AdminAsync();
        var vaiTroNv = await VaiTroIdAsync(admin, "NhanVien");
        var (_, matKhau) = await TaoTaiKhoanAsync(admin, "api.moi", vaiTroNv);

        var (tokenMoi, _) = await DangNhapAsync("api.moi", matKhau);
        var toi = await GuiAsync("{ toi { batBuocDoiMatKhau } }", tokenMoi);
        Assert.True(toi.GetProperty("data").GetProperty("toi").GetProperty("batBuocDoiMatKhau").GetBoolean());

        var trung = await GuiAsync("""
            mutation { taoTaiKhoan(input: { tenDangNhap: "api.moi", hoTen: "X", vaiTroIds: [6] }) {
              loi { ... on LoiNghiepVu { ma } } } }
            """, admin);
        Assert.Equal("TEN_DANG_NHAP_DA_TON_TAI", MaLoiPayload(trung, "taoTaiKhoan"));
    }

    [Fact]
    public async Task Khoa_tai_khoan_lam_access_token_cu_mat_hieu_luc_ngay()
    {
        var (admin, _) = await AdminAsync();
        var (id, matKhau) = await TaoTaiKhoanAsync(admin, "api.khoa", await VaiTroIdAsync(admin, "NhanVien"));
        var (token, refresh) = await DangNhapAsync("api.khoa", matKhau);
        Assert.Null(MaLoiTop(await GuiAsync("{ toi { tenDangNhap } }", token)));

        var khoa = await GuiAsync($"mutation {{ khoaTaiKhoan(input: {{ id: {id} }}) {{ ketQua {{ dangHoatDong }} }} }}", admin);
        Assert.False(khoa.GetProperty("data").GetProperty("khoaTaiKhoan").GetProperty("ketQua").GetProperty("dangHoatDong").GetBoolean());

        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoiTop(await GuiAsync("{ toi { tenDangNhap } }", token)));
        var lamMoi = await GuiAsync("""
            mutation($r: String!) { lamMoiToken(input: { refreshToken: $r }) { loi { ... on LoiNghiepVu { ma } } } }
            """, variables: new { r = refresh });
        Assert.Equal("REFRESH_TOKEN_KHONG_HOP_LE", MaLoiPayload(lamMoi, "lamMoiToken"));
    }

    [Fact]
    public async Task Gan_vai_tro_token_cu_bi_tu_choi_lam_moi_nhan_quyen_moi()
    {
        var (admin, _) = await AdminAsync();
        var vaiTroNv = await VaiTroIdAsync(admin, "NhanVien");
        var vaiTroHr = await VaiTroIdAsync(admin, "HR");
        var (id, matKhau) = await TaoTaiKhoanAsync(admin, "api.vaitro", vaiTroNv);
        var (token, refresh) = await DangNhapAsync("api.vaitro", matKhau);

        var gan = await GuiAsync($"mutation {{ ganVaiTro(input: {{ id: {id}, vaiTroIds: [{vaiTroHr}] }}) {{ ketQua {{ vaiTro {{ ma }} }} }} }}", admin);
        Assert.Equal("HR", gan.GetProperty("data").GetProperty("ganVaiTro").GetProperty("ketQua").GetProperty("vaiTro")[0].GetProperty("ma").GetString());

        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoiTop(await GuiAsync("{ toi { tenDangNhap } }", token)));
        var lamMoi = await GuiAsync("""
            mutation($r: String!) { lamMoiToken(input: { refreshToken: $r }) { ketQua { nguoiDung { vaiTro } } } }
            """, variables: new { r = refresh });
        Assert.Equal("HR", lamMoi.GetProperty("data").GetProperty("lamMoiToken").GetProperty("ketQua")
            .GetProperty("nguoiDung").GetProperty("vaiTro")[0].GetString());
    }

    [Fact]
    public async Task Ma_tran_quyen_va_nhat_ky_dang_nhap()
    {
        var (admin, _) = await AdminAsync();
        var vaiTroAdmin = await VaiTroIdAsync(admin, "Admin");
        var maTran = await GuiAsync($"{{ maTranQuyen(vaiTroId: {vaiTroAdmin}) {{ quyen {{ ma coPhamVi phanHe }} duocCap phamVi khoaKhongGo }} }}", admin);
        var khoa = maTran.GetProperty("data").GetProperty("maTranQuyen").EnumerateArray()
            .Where(q => q.GetProperty("khoaKhongGo").GetBoolean()).Select(q => q.GetProperty("quyen").GetProperty("ma").GetString()).Order();
        Assert.Equal(["TAI_KHOAN.QUAN_LY", "VAI_TRO.QUAN_LY"], khoa);

        var goAdmin = await GuiAsync($$"""
            mutation { capNhatQuyenVaiTro(input: { vaiTroId: {{vaiTroAdmin}}, quyen: [] }) { loi { ... on LoiNghiepVu { ma } } } }
            """, admin);
        Assert.Equal("KHONG_THE_GO_QUYEN_QUAN_TRI", MaLoiPayload(goAdmin, "capNhatQuyenVaiTro"));

        var nhatKy = await GuiAsync("{ nhatKyDangNhap(first: 5, thanhCong: true) { totalCount nodes { tenDangNhap thanhCong thoiDiem } } }", admin);
        Assert.Null(MaLoiTop(nhatKy));
        Assert.All(nhatKy.GetProperty("data").GetProperty("nhatKyDangNhap").GetProperty("nodes").EnumerateArray(),
            n => Assert.True(n.GetProperty("thanhCong").GetBoolean()));
    }
}
