using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Tests.Common;

namespace HotelHR.Tests.Api;

/// <summary>Đợt 4D qua API thật: quyền, lỗi nghiệp vụ qua payload, xem trước, trần chi phí truy vấn danh sách của FE.</summary>
public class PhieuOTGraphQLTests(HotelHRApiFactory factory) : IClassFixture<HotelHRApiFactory>
{
    private const string LoiMa = "loi { ... on LoiNghiepVu { ma } }";
    private const string Rv = "AAAAAAAAAAA=";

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
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("{ danhSachPhieuOT(first: 1) { totalCount } }")));
        Assert.Equal("AUTH_NOT_AUTHENTICATED", MaLoi(await GuiAsync("""
            { xemTruocPhieuOT(input: { nhanVienIds: [1], ngayOT: "2027-03-09", gioBatDau: "18:00:00", gioKetThuc: "20:00:00",
              laLamLeTrongCa: false }) { nhanVienId } }
            """)));
    }

    [Fact]
    public async Task Nhan_vien_khong_xac_nhan_gio_va_loi_qua_payload()
    {
        var nv = await DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", MaLoi(await GuiAsync($$"""
            mutation { xacNhanGioOT(input: { id: 1, rowVersion: "{{Rv}}", gioBatDauThucTe: "18:00:00", gioKetThucThucTe: "20:00:00" })
              { ketQua { phieu { id } } {{LoiMa}} } }
            """, nv)));
        Assert.Equal("KHONG_TIM_THAY", MaLoiPayload(await GuiAsync($$"""
            mutation { duyetPhieuOT(input: { id: 999999, rowVersion: "{{Rv}}" }) { ketQua { phieu { id } } {{LoiMa}} } }
            """, nv), "duyetPhieuOT"));
        Assert.Equal("KHONG_TIM_THAY", MaLoiPayload(await GuiAsync($$"""
            mutation { huyPhieuOT(input: { id: 999999, rowVersion: "{{Rv}}" }) { ketQua { phieu { id } } {{LoiMa}} } }
            """, nv), "huyPhieuOT"));
    }

    [Fact]
    public async Task HR_lap_phieu_loi_nghiep_vu_va_xem_truoc()
    {
        var hr = await DangNhapAsync("hr.demo");
        var xt = Payload(await GuiAsync("""
            { xemTruocPhieuOT(input: { nhanVienIds: [999999], ngayOT: "2027-03-09", gioBatDau: "18:00:00", gioKetThuc: "20:00:00",
              laLamLeTrongCa: false }) { nhanVienId canDuyetCap2 canhBao loi { ma } tran { gioThang tranThang gioNgay { ngay gio tran } }
              phanDoan { tuLuc denLuc ngayLich loaiNgay laDem soGio heSo } } }
            """, hr), "xemTruocPhieuOT")[0];
        Assert.Equal("KHONG_DU_QUYEN", xt.GetProperty("loi")[0].GetProperty("ma").GetString());

        Assert.Equal("DU_LIEU_KHONG_HOP_LE", MaLoiPayload(await GuiAsync($$"""
            mutation { taoPhieuOT(input: { nhanVienIds: [], ngayOT: "2027-03-09", gioBatDau: "18:00:00", gioKetThuc: "20:00:00",
              hinhThucBu: TRA_TIEN, laLamLeTrongCa: false }) { ketQua { phieu { id } canhBao } {{LoiMa}} } }
            """, hr), "taoPhieuOT"));
        Assert.Equal("KHONG_TIM_THAY", MaLoiPayload(await GuiAsync($$"""
            mutation { tuChoiPhieuOT(input: { id: 999999, rowVersion: "{{Rv}}", lyDo: "x" }) { ketQua { phieu { id } } {{LoiMa}} } }
            """, hr), "tuChoiPhieuOT"));
        Assert.Equal(JsonValueKind.Null, Payload(await GuiAsync("{ chiTietPhieuOT(id: 999999) { id } }", hr), "chiTietPhieuOT").ValueKind);
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", MaLoi(await GuiAsync("{ tongHopGioOT(nam: 2027, thang: 13) { tongGio } }", hr)));
    }

    /// <summary>Hồi quy HC0047 cho câu truy vấn danh sách / hàng chờ / báo cáo phiếu OT của FE (trang 25).</summary>
    [Fact]
    public async Task Truy_van_danh_sach_cua_FE_khong_vuot_tran_chi_phi()
    {
        const string truong = """
            id trangThai ngayGui lyDo canDuyetCap2 ngayOT thoiDiemBatDau thoiDiemKetThuc thoiDiemBatDauThucTe thoiDiemKetThucThucTe
            soGio soGioDem gioCongNhan daXacNhanGio loaiOT hinhThucBu laLamLeTrongCa gioQuyDoi rowVersion
            nhanVien { id maNhanVien hoTen tenBoPhan tenChucDanh } nguoiLap { id hoTen }
            phanDoan { tuLuc denLuc ngayLich loaiNgay laDem soGio heSo }
            thaoTac { duyet tuChoi huy xacNhanGio }
            """;
        var hr = await DangNhapAsync("hr.demo");
        Payload(await GuiAsync($$"""{ danhSachPhieuOT(first: 25) { totalCount pageInfo { hasNextPage endCursor } nodes { {{truong}} } } }""", hr),
            "danhSachPhieuOT");
        Payload(await GuiAsync($$"""{ donChoDuyet(loaiDon: [DANG_KY_OT], first: 25) { totalCount nodes { ... on PhieuOT { {{truong}} } } } }""", hr),
            "donChoDuyet");
        Payload(await GuiAsync($$"""{ donCuaToi(loaiDon: [DANG_KY_OT], first: 25) { totalCount nodes { ... on PhieuOT { {{truong}} } } } }""", hr),
            "donCuaToi");
        var th = Payload(await GuiAsync("""
            { tongHopGioOT(nam: 2027, thang: 3) { nhanVien { id maNhanVien hoTen tenBoPhan } gioNgayThuong gioNghiTuan gioLe gioDem
              tongGio gioQuyDoi tran tyLeTran soPhieu } }
            """, hr), "tongHopGioOT");
        Assert.Equal(JsonValueKind.Array, th.ValueKind);
    }
}
