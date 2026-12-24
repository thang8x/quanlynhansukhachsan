using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>B3B.1 qua API thật: policy HOP_DONG.QUAN_LY, payload ketQua / loi, gợi ý → tạo → sửa → xóa (TC-HD-10 dạng policy).</summary>
public class HopDongGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private const string TruongHd = "id soHopDong trangThai nguonTao luongCoBan luongHieuQua luongThoaThuan anLuong rowVersion " +
                                    "nhanVien { id } chucDanh { id } boPhan { id } phuCap { loaiPhuCapId soTien }";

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

    private async Task<int> ThemNhanVienAsync()
    {
        using var _ = factory.CreateClient();
        await using var scope = factory.Services.CreateAsyncScope();
        return (await NhanVienMau.ThemAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), "FO-LT", "LT-NV")).Id;
    }

    private static string Tao(string truong) => $$"""
        mutation($nv: Int!, $cd: Int!, $bp: Int!, $bh: Decimal!) {
          taoHopDongLaoDong(input: { nhanVienId: $nv, loai: XAC_DINH_THOI_HAN, ngayKy: "2027-01-01", ngayHieuLuc: "2027-01-01",
            ngayHetHan: "2027-12-31", chucDanhId: $cd, boPhanId: $bp, hinhThucTraLuong: THEO_THANG, luongCoBan: 10000000,
            luongHieuQua: 2500000, luongDongBaoHiem: $bh, phuCap: [{ loaiPhuCapId: 1, soTien: 730000 }] }) {
            ketQua { {{truong}} } loi { __typename ... on LoiNghiepVu { ma } } } }
        """;

    [Fact]
    public async Task GM_va_nhan_vien_khong_lap_duoc_hop_dong()
    {
        var nv = await ThemNhanVienAsync();
        foreach (var ten in new[] { "gm.demo", "nv.demo" })
        {
            var json = await GuiAsync(Tao("hopDong { id }"), await DangNhapAsync(ten), new { nv, cd = 1, bp = 1, bh = 10_000_000 });
            Assert.Equal("AUTH_NOT_AUTHORIZED", NhanVienApiFixture.MaLoi(json));
        }
    }

    [Fact]
    public async Task HR_goi_y_tao_sua_xoa_hop_dong_nhap()
    {
        var hr = await DangNhapAsync("hr.demo");
        var nv = await ThemNhanVienAsync();

        var goiY = NhanVienApiFixture.Data(await GuiAsync("""
            query($nv: Int!) { goiYHopDong(nhanVienId: $nv) { loaiGoiY loaiBiKhoa lyDo ngayHieuLucGoiY chucDanhId boPhanId
              luongToiThieuVung mucGioToiThieuVung soNgayThuViecToiDa phuCapGoiY { loaiPhuCapId } } }
            """, hr, new { nv }), "goiYHopDong");
        var (cd, bp) = (goiY.GetProperty("chucDanhId").GetInt32(), goiY.GetProperty("boPhanId").GetInt32());
        Assert.Equal(30, goiY.GetProperty("soNgayThuViecToiDa").GetInt32());

        // Lỗi nghiệp vụ trong payload loi.
        var loi = NhanVienApiFixture.Data(await GuiAsync(Tao("hopDong { id }"), hr, new { nv, cd, bp, bh = 1_000_000 }), "taoHopDongLaoDong");
        Assert.Equal("LUONG_DONG_BH_DUOI_TOI_THIEU_VUNG", loi.GetProperty("loi")[0].GetProperty("ma").GetString());

        var kq = NhanVienApiFixture.Data(await GuiAsync(Tao($"hopDong {{ {TruongHd} }} canhBao"), hr,
            new { nv, cd, bp, bh = 11_000_000 }), "taoHopDongLaoDong").GetProperty("ketQua");
        var hd = kq.GetProperty("hopDong");
        Assert.Equal("NHAP", hd.GetProperty("trangThai").GetString());
        Assert.Equal("THU_CONG", hd.GetProperty("nguonTao").GetString());
        Assert.Equal(12_500_000m, hd.GetProperty("luongThoaThuan").GetDecimal());
        Assert.StartsWith("HD-", hd.GetProperty("soHopDong").GetString());
        Assert.Equal("LUONG_DONG_BH_VUOT_LUONG_CO_BAN", kq.GetProperty("canhBao")[0].GetString());

        var sua = NhanVienApiFixture.Data(await GuiAsync("""
            mutation($id: Int!, $rv: String!, $cd: Int!, $bp: Int!) {
              capNhatHopDong(input: { id: $id, rowVersion: $rv, loai: KHONG_XAC_DINH_THOI_HAN, ngayKy: "2027-01-01",
                ngayHieuLuc: "2027-01-01", chucDanhId: $cd, boPhanId: $bp, hinhThucTraLuong: THEO_THANG, luongCoBan: 9000000,
                luongDongBaoHiem: 9000000, phuCap: [] }) {
                ketQua { hopDong { id loai luongHieuQua phuCap { loaiPhuCapId } rowVersion } } loi { ... on LoiNghiepVu { ma } } } }
            """, hr, new { id = hd.GetProperty("id").GetInt32(), rv = hd.GetProperty("rowVersion").GetString(), cd, bp }),
            "capNhatHopDong").GetProperty("ketQua").GetProperty("hopDong");
        Assert.Equal("KHONG_XAC_DINH_THOI_HAN", sua.GetProperty("loai").GetString());
        Assert.Equal(0m, sua.GetProperty("luongHieuQua").GetDecimal());
        Assert.Equal(0, sua.GetProperty("phuCap").GetArrayLength());

        var xoa = NhanVienApiFixture.Data(await GuiAsync("""
            mutation($id: Int!, $rv: String!) { xoaHopDong(input: { id: $id, rowVersion: $rv }) { ketQua loi { ... on LoiNghiepVu { ma } } } }
            """, hr, new { id = sua.GetProperty("id").GetInt32(), rv = sua.GetProperty("rowVersion").GetString() }), "xoaHopDong");
        Assert.True(xoa.GetProperty("ketQua").GetBoolean());
    }

    [Fact] // 3E – xuatDanhSachHopDong: cần đăng nhập + HOP_DONG.XEM; trả link tải .xlsx
    public async Task Xuat_danh_sach_hop_dong_can_quyen_va_tra_link_tai()
    {
        const string query = """
            query { xuatDanhSachHopDong(trangThai: [HIEU_LUC], sapHetHanTrongNgay: 30) { duongDanTai tenFile hetHanLuc } }
            """;
        Assert.Equal("AUTH_NOT_AUTHENTICATED", NhanVienApiFixture.MaLoi(await GuiAsync(query, null)));

        var tep = NhanVienApiFixture.Data(await GuiAsync(query, await DangNhapAsync("hr.demo")), "xuatDanhSachHopDong");
        Assert.StartsWith("hop-dong-", tep.GetProperty("tenFile").GetString());
        Assert.Contains("/tep/xuat/", tep.GetProperty("duongDanTai").GetString());
    }
}
