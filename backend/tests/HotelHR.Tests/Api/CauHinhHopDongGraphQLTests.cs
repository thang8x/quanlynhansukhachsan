using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 3A qua API thật: quyền, payload lỗi nghiệp vụ, luồng người ký mặc định.</summary>
public class CauHinhHopDongGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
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

    [Fact]
    public async Task Nhan_vien_khong_tao_duoc_phu_cap()
    {
        var json = await GuiAsync("""
            mutation { taoLoaiPhuCap(input: { ma: "X1", ten: "X", chiuThue: true, tinhBaoHiem: false, cachTinh: THEO_THANG }) { ketQua { id } } }
            """, await DangNhapAsync("nv.demo"));
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(json));
    }

    [Fact]
    public async Task HR_tao_phu_cap_trung_ma_tra_loi_nghiep_vu()
    {
        var hr = await DangNhapAsync("hr.demo");
        var json = await GuiAsync("""
            mutation { taoLoaiPhuCap(input: { ma: "AN_CA", ten: "Ăn ca 2", chiuThue: true, tinhBaoHiem: false, cachTinh: THEO_THANG }) {
              ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, hr);
        Assert.Equal("MA_PHU_CAP_DA_TON_TAI", Payload(json, "taoLoaiPhuCap").GetProperty("loi")[0].GetProperty("ma").GetString());

        var ds = Payload(await GuiAsync("{ danhSachLoaiPhuCap(dangHoatDong: true) { ma } }", hr), "danhSachLoaiPhuCap");
        Assert.True(ds.GetArrayLength() >= 6);
    }

    [Fact]
    public async Task HR_tao_nguoi_ky_thieu_uy_quyen_roi_tao_dung_va_doc_danh_sach()
    {
        var hr = await DangNhapAsync("hr.demo");
        var loi = await GuiAsync("""
            mutation { taoNguoiKyDaiDien(input: { hoTen: "Lê Thu Hà", chucVu: "Phó TGĐ", laDaiDienPhapLuat: false, hieuLucTu: "2026-01-01" }) {
              ketQua { id } loi { ... on LoiNghiepVu { ma } } } }
            """, hr);
        Assert.Equal("THIEU_GIAY_UY_QUYEN", Payload(loi, "taoNguoiKyDaiDien").GetProperty("loi")[0].GetProperty("ma").GetString());

        var ok = await GuiAsync("""
            mutation { taoNguoiKyDaiDien(input: { hoTen: "Phạm Quốc Huy", chucVu: "Tổng Giám đốc", laDaiDienPhapLuat: true, hieuLucTu: "2026-01-01" }) {
              ketQua { id laMacDinh nhanVien { id } } } }
            """, hr);
        Assert.True(Payload(ok, "taoNguoiKyDaiDien").GetProperty("ketQua").GetProperty("laMacDinh").GetBoolean());

        var ds = Payload(await GuiAsync("{ danhSachNguoiKyDaiDien(conHieuLucNgay: \"2026-12-01\") { hoTen laMacDinh } }", hr), "danhSachNguoiKyDaiDien");
        Assert.Contains(ds.EnumerateArray(), x => x.GetProperty("hoTen").GetString() == "Phạm Quốc Huy");
    }

    [Fact]
    public async Task Ke_toan_xem_duoc_luong_toi_thieu_nhung_khong_sua_thong_tin_don_vi()
    {
        var kt = await DangNhapAsync("kt.demo");
        var ds = Payload(await GuiAsync("{ danhSachLuongToiThieuVung { vung mucThang ngayHieuLuc } thongTinDonVi { vung rowVersion } }", kt),
            "danhSachLuongToiThieuVung");
        Assert.Equal(8, ds.GetArrayLength());

        var json = await GuiAsync("""
            mutation { capNhatThongTinDonVi(input: { tenPhapNhan: "X", vung: I, rowVersion: "AA==" }) { ketQua { vung } } }
            """, kt);
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoiXacThuc(json));
    }

    [Fact]
    public async Task Nhan_vien_khong_doc_duoc_danh_sach_nguoi_ky()
    {
        var json = await GuiAsync("{ danhSachNguoiKyDaiDien { id } }", await DangNhapAsync("nv.demo"));
        Assert.True(json.TryGetProperty("errors", out var e));
        Assert.Equal("KHONG_DU_QUYEN", e[0].GetProperty("extensions").GetProperty("code").GetString());
    }
}
