using System.Text.Json;

namespace HotelHR.Tests.Api;

/// <summary>
/// B2B.2 + B2B.6 – đọc hồ sơ NV qua API thật: phạm vi theo tài khoản demo (FR-PV-01…03), che trường (FR-NV-08),
/// tìm không dấu, lọc, sắp xếp, phân trang (FR-NV-01), hồ sơ của tôi (FR-CN-01).
/// </summary>
public class NhanVienGraphQLTests(NhanVienApiFixture f) : IClassFixture<NhanVienApiFixture>
{
    private const string TruongDs = "totalCount nodes { id hoTen soCCCD soTaiKhoan daCheThongTinNhayCam }";

    private async Task<JsonElement> DanhSachAsync(string taiKhoan, string thamSo = "")
    {
        var args = thamSo.Length > 0 ? $"({thamSo})" : "";
        return await f.GuiAsync($"{{ danhSachNhanVien{args} {{ {TruongDs} }} }}", await f.DangNhapAsync(taiKhoan));
    }

    private static List<int> DsId(JsonElement json) =>
        [.. NhanVienApiFixture.Data(json, "danhSachNhanVien").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("id").GetInt32())];

    private static JsonElement Node(JsonElement json, int id) =>
        NhanVienApiFixture.Data(json, "danhSachNhanVien").GetProperty("nodes").EnumerateArray()
            .Single(n => n.GetProperty("id").GetInt32() == id);

    [Theory]
    [InlineData("hr.demo")]
    [InlineData("kt.demo")]
    [InlineData("gm.demo")]
    public async Task Pham_vi_toan_khach_san_thay_tat_ca_khong_che(string taiKhoan)
    {
        var json = await DanhSachAsync(taiKhoan);

        Assert.Superset(new HashSet<int> { f.TruongFo, f.LeTan, f.Buong, f.NhanSu }, DsId(json).ToHashSet());
        var leTan = Node(json, f.LeTan);
        Assert.Equal(NhanVienApiFixture.CccdLeTan, leTan.GetProperty("soCCCD").GetString());
        Assert.Equal(NhanVienApiFixture.StkLeTan, leTan.GetProperty("soTaiKhoan").GetString());
        Assert.False(leTan.GetProperty("daCheThongTinNhayCam").GetBoolean());
    }

    [Fact]
    public async Task Danh_sach_100_nhan_vien_khong_vuot_gioi_han_field_cost()
    {
        var json = await f.GuiAsync("""
            query(
              $first: Int
              $after: String
              $where: NhanVienFilterInput
              $order: [NhanVienSortInput!]
              $timKiem: String
              $boPhanId: Int
              $gomBoPhanCon: Boolean! = true
            ) {
              danhSachNhanVien(
                first: $first
                after: $after
                where: $where
                order: $order
                timKiem: $timKiem
                boPhanId: $boPhanId
                gomBoPhanCon: $gomBoPhanCon
              ) {
                totalCount
                pageInfo { hasNextPage endCursor }
                nodes {
                  id maNhanVien hoTen gioiTinh anhDaiDienUrl ngayVaoLam trangThai nhomLaoDong soDienThoai
                  boPhan { id ten }
                  chucDanh { id ten }
                }
              }
            }
            """, await f.DangNhapAsync("hr.demo"), new
            {
                first = 100,
                after = (string?)null,
                where = (object?)null,
                order = (object?)null,
                timKiem = (string?)null,
                boPhanId = (int?)null,
                gomBoPhanCon = true,
            });

        Assert.Equal(4, NhanVienApiFixture.Data(json, "danhSachNhanVien").GetProperty("nodes").GetArrayLength());
    }

    [Fact]
    public async Task Truong_bo_phan_chi_thay_bo_phan_minh_gom_con_va_bi_che()
    {
        var json = await DanhSachAsync("tbp.demo");

        Assert.Equal([f.TruongFo, f.LeTan], DsId(json).Order());
        var leTan = Node(json, f.LeTan);
        Assert.Equal("••••••••1234", leTan.GetProperty("soCCCD").GetString());
        Assert.Equal("••••••6789", leTan.GetProperty("soTaiKhoan").GetString());
        Assert.True(leTan.GetProperty("daCheThongTinNhayCam").GetBoolean());
        // Hồ sơ của chính TBP không bị che.
        Assert.False(Node(json, f.TruongFo).GetProperty("daCheThongTinNhayCam").GetBoolean());
    }

    [Fact]
    public async Task Nhan_vien_chi_thay_chinh_minh_khong_che()
    {
        var json = await DanhSachAsync("nv.demo");

        Assert.Equal([f.LeTan], DsId(json));
        Assert.Equal(NhanVienApiFixture.CccdLeTan, Node(json, f.LeTan).GetProperty("soCCCD").GetString());
    }

    [Fact]
    public async Task Tai_khoan_bat_buoc_doi_mat_khau_khong_co_quyen()
    {
        var json = await DanhSachAsync("moi.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", NhanVienApiFixture.MaLoi(json));
    }

    [Fact]
    public async Task Chi_tiet_ngoai_pham_vi_bao_khong_du_quyen()
    {
        var token = await f.DangNhapAsync("tbp.demo");

        var trong = await f.GuiAsync($"{{ chiTietNhanVien(id: {f.LeTan}) {{ hoTen boPhan {{ ma }} chucDanh {{ ma }} }} }}", token);
        Assert.Equal("FO-LT", NhanVienApiFixture.Data(trong, "chiTietNhanVien").GetProperty("boPhan").GetProperty("ma").GetString());

        var ngoai = await f.GuiAsync($"{{ chiTietNhanVien(id: {f.Buong}) {{ hoTen }} }}", token);
        Assert.Equal("KHONG_DU_QUYEN", NhanVienApiFixture.MaLoi(ngoai));
        var khongTonTai = await f.GuiAsync("{ chiTietNhanVien(id: 999999) { hoTen } }", token);
        Assert.Equal("KHONG_DU_QUYEN", NhanVienApiFixture.MaLoi(khongTonTai));
    }

    [Fact]
    public async Task Tim_khong_dau_theo_ten_va_so_dien_thoai()
    {
        Assert.Equal([f.LeTan], DsId(await DanhSachAsync("hr.demo", "timKiem: \"nguyen thi le\"")));
        Assert.Equal([f.LeTan], DsId(await DanhSachAsync("hr.demo", "timKiem: \"NGUYỄN Thị  Lễ\"")));
        Assert.Equal([f.LeTan], DsId(await DanhSachAsync("hr.demo", "timKiem: \"0911222\"")));
        Assert.Equal([f.Buong], DsId(await DanhSachAsync("hr.demo", $"timKiem: \"{NhanVienApiFixture.CccdBuong}\"")));
        // TBP bị che CCCD ⇒ không dò được NV theo số CCCD.
        Assert.Empty(DsId(await DanhSachAsync("tbp.demo", "timKiem: \"001095001234\"")));
    }

    [Fact]
    public async Task Loc_bo_phan_gom_con_va_where_trang_thai()
    {
        var token = await f.DangNhapAsync("hr.demo");
        var cay = NhanVienApiFixture.Data(await f.GuiAsync("{ cayBoPhan { id ma } }", token), "cayBoPhan");
        var fo = cay.EnumerateArray().Single(b => b.GetProperty("ma").GetString() == "FO").GetProperty("id").GetInt32();

        Assert.Equal([f.TruongFo, f.LeTan], DsId(await DanhSachAsync("hr.demo", $"boPhanId: {fo}")).Order());
        Assert.Equal([f.TruongFo], DsId(await DanhSachAsync("hr.demo", $"boPhanId: {fo}, gomBoPhanCon: false")));
        Assert.Empty(DsId(await DanhSachAsync("hr.demo", "where: { trangThai: { eq: DA_NGHI_VIEC } }")));
    }

    [Fact]
    public async Task Sap_xep_theo_ho_ten_va_phan_trang()
    {
        var json = await DanhSachAsync("hr.demo", "first: 2, order: [{ hoTen: ASC }]");
        var ds = NhanVienApiFixture.Data(json, "danhSachNhanVien");
        var ten = ds.GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("hoTen").GetString()).ToList();

        Assert.Equal(2, ten.Count);
        Assert.True(ds.GetProperty("totalCount").GetInt32() >= 4);
        Assert.Equal(["Lê Nhân Sự", "Nguyễn Thị Lễ Tân"], ten); // "le" < "nguyen" < "pham" < "tran"
    }

    [Fact]
    public async Task Ho_so_cua_toi_khong_che_va_null_khi_chua_lien_ket()
    {
        var cuaToi = await f.GuiAsync("{ hoSoCuaToi { id soCCCD daCheThongTinNhayCam duocSuaTruongCongViec rowVersion } }",
            await f.DangNhapAsync("nv.demo"));
        var hs = NhanVienApiFixture.Data(cuaToi, "hoSoCuaToi");
        Assert.Equal(f.LeTan, hs.GetProperty("id").GetInt32());
        Assert.Equal(NhanVienApiFixture.CccdLeTan, hs.GetProperty("soCCCD").GetString());
        Assert.True(hs.GetProperty("duocSuaTruongCongViec").GetBoolean());

        var chuaLienKet = await f.GuiAsync("{ hoSoCuaToi { id } }", await f.DangNhapAsync("gm.demo"));
        Assert.Equal(JsonValueKind.Null, NhanVienApiFixture.Data(chuaLienKet, "hoSoCuaToi").ValueKind);
    }

    [Fact]
    public async Task Lich_su_cong_tac_theo_pham_vi()
    {
        var token = await f.DangNhapAsync("nv.demo");
        Assert.Equal(0, NhanVienApiFixture.Data(
            await f.GuiAsync($"{{ lichSuCongTac(nhanVienId: {f.LeTan}) {{ id }} }}", token), "lichSuCongTac").GetArrayLength());
        Assert.Equal("KHONG_DU_QUYEN", NhanVienApiFixture.MaLoi(
            await f.GuiAsync($"{{ lichSuCongTac(nhanVienId: {f.Buong}) {{ id }} }}", token)));
    }
}
