using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>
/// B3B.2–3 qua API thật: HR trình → GM thấy hàng chờ, hành động [DUYET, TRA_LAI] → duyệt; policy (TC-HD-10),
/// <c>THIEU_LY_DO</c>, tra cứu theo vai trò (TBP ẩn lương, NV không xem được HĐ người khác).
/// </summary>
public class QuyTrinhHopDongGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private async Task<JsonElement> GuiAsync(string query, string? token, object? variables = null)
    {
        var client = factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await client.PostAsJsonAsync("/graphql", new { query, variables });
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<string> DangNhapAsync(string ten)
    {
        var json = await GuiAsync($$"""
            mutation { dangNhap(input: { tenDangNhap: "{{ten}}", matKhau: "{{TaiKhoanDemo.MatKhau}}" }) { ketQua { accessToken } } }
            """, null);
        return json.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua").GetProperty("accessToken").GetString()!;
    }

    /// <summary>HR tạo HĐ nháp cho NV mới (FO-LT) – trả (id, rowVersion).</summary>
    private async Task<(int Id, string Rv)> TaoNhapAsync(string hr)
    {
        int nv, cd, bp;
        using (factory.CreateClient())
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var x = await NhanVienMau.ThemAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), "FO-LT", "LT-NV");
            (nv, cd, bp) = (x.Id, x.ChucDanhId, x.BoPhanId);
        }
        var hd = NhanVienApiFixture.Data(await GuiAsync("""
            mutation($nv: Int!, $cd: Int!, $bp: Int!) {
              taoHopDongLaoDong(input: { nhanVienId: $nv, loai: KHONG_XAC_DINH_THOI_HAN, ngayKy: "2027-01-01",
                ngayHieuLuc: "2027-01-01", chucDanhId: $cd, boPhanId: $bp, hinhThucTraLuong: THEO_THANG, luongCoBan: 10000000,
                luongDongBaoHiem: 10000000, phuCap: [] }) { ketQua { hopDong { id rowVersion } } } }
            """, hr, new { nv, cd, bp }), "taoHopDongLaoDong").GetProperty("ketQua").GetProperty("hopDong");
        return (hd.GetProperty("id").GetInt32(), hd.GetProperty("rowVersion").GetString()!);
    }

    private const string TrinhDuyet = """
        mutation($id: Int!, $rv: String!) { trinhDuyetHopDong(input: { id: $id, rowVersion: $rv }) {
          ketQua { id trangThai rowVersion } loi { ... on LoiNghiepVu { ma } } } }
        """;

    private const string Duyet = """
        mutation($id: Int!, $rv: String!) { duyetHopDong(input: { id: $id, rowVersion: $rv }) {
          ketQua { id trangThai nguoiDuyet ngayDuyet } loi { ... on LoiNghiepVu { ma } } } }
        """;

    [Fact] // TC-HD-09, TC-HD-10, TC-HD-21, API-HD-106
    public async Task HR_trinh_GM_thay_hang_cho_va_duyet()
    {
        var (hr, gm) = (await DangNhapAsync("hr.demo"), await DangNhapAsync("gm.demo"));
        var (id, rv) = await TaoNhapAsync(hr);

        var trinh = NhanVienApiFixture.Data(await GuiAsync(TrinhDuyet, hr, new { id, rv }), "trinhDuyetHopDong").GetProperty("ketQua");
        Assert.Equal("CHO_DUYET", trinh.GetProperty("trangThai").GetString());
        rv = trinh.GetProperty("rowVersion").GetString()!;

        Assert.Equal("AUTH_NOT_AUTHORIZED", NhanVienApiFixture.MaLoi(await GuiAsync(Duyet, hr, new { id, rv })));

        var hangCho = NhanVienApiFixture.Data(await GuiAsync(
            "{ tongQuanDashboard { hangChoDuyet { theoLoai { loai soLuong } danhSach { id loai } } } }", gm), "tongQuanDashboard")
            .GetProperty("hangChoDuyet");
        Assert.Contains(hangCho.GetProperty("danhSach").EnumerateArray(),
            m => m.GetProperty("loai").GetString() == "HOP_DONG" && m.GetProperty("id").GetInt32() == id);

        var chiTiet = NhanVienApiFixture.Data(await GuiAsync("""
            query($id: Int!) { chiTietHopDong(id: $id) { hanhDongDuocPhep soLanXacDinhThoiHanLienTiep
              lichSuXuLy { hanhDong denTrangThai nguoiThucHien } } }
            """, gm, new { id }), "chiTietHopDong");
        Assert.Equal(["DUYET", "TRA_LAI"], chiTiet.GetProperty("hanhDongDuocPhep").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(["CAP_NHAT", "TRINH_DUYET"],
            chiTiet.GetProperty("lichSuXuLy").EnumerateArray().Select(x => x.GetProperty("hanhDong").GetString()));

        var traLai = NhanVienApiFixture.Data(await GuiAsync("""
            mutation($id: Int!, $rv: String!) { traLaiHopDong(input: { id: $id, rowVersion: $rv }) {
              ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, gm, new { id, rv }), "traLaiHopDong");
        Assert.Equal("THIEU_LY_DO", traLai.GetProperty("loi")[0].GetProperty("ma").GetString());

        var duyet = NhanVienApiFixture.Data(await GuiAsync(Duyet, gm, new { id, rv }), "duyetHopDong").GetProperty("ketQua");
        Assert.Equal("CHO_KY", duyet.GetProperty("trangThai").GetString());
        Assert.False(string.IsNullOrEmpty(duyet.GetProperty("nguoiDuyet").GetString()));
    }

    [Fact] // TC-HD-16, TC-HD-20, TC-CN-01
    public async Task Tra_cuu_theo_vai_tro()
    {
        var hr = await DangNhapAsync("hr.demo");
        var (id, _) = await TaoNhapAsync(hr);

        var ds = NhanVienApiFixture.Data(await GuiAsync("""
            { danhSachHopDong(trangThai: [NHAP], first: 50) { totalCount nodes { id luongThoaThuan anLuong nhanVien { hoTen } } }
              demHopDongTheoTrangThai { sapHetHan theoTrangThai { trangThai soLuong } } }
            """, hr), "danhSachHopDong");
        Assert.Contains(ds.GetProperty("nodes").EnumerateArray(), x => x.GetProperty("id").GetInt32() == id);

        // TBP không thấy nháp (Q6) – danh sách trả về không chứa HĐ nháp.
        var tbp = NhanVienApiFixture.Data(await GuiAsync(
            "{ danhSachHopDong(first: 50) { nodes { id trangThai anLuong luongCoBan } } }", await DangNhapAsync("tbp.demo")),
            "danhSachHopDong");
        Assert.All(tbp.GetProperty("nodes").EnumerateArray(), x =>
        {
            Assert.NotEqual("NHAP", x.GetProperty("trangThai").GetString());
            Assert.True(x.GetProperty("anLuong").GetBoolean());
        });

        var nv = await DangNhapAsync("nv.demo");
        var loi = await GuiAsync("query($id: Int!) { chiTietHopDong(id: $id) { id } }", nv, new { id });
        Assert.Equal("KHONG_DU_QUYEN", NhanVienApiFixture.MaLoi(loi));
        Assert.Equal(JsonValueKind.Array,
            NhanVienApiFixture.Data(await GuiAsync("{ hopDongCuaToi { id } }", nv), "hopDongCuaToi").ValueKind);
    }
}
