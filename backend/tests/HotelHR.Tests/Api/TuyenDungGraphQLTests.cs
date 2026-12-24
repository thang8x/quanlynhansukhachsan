using System.Text.Json;
using HotelHR.Domain.Common;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>
/// B2E chốt BE – GraphQL tuyển dụng: policy TBP / HR / GM, trọn luồng phiếu → hồ sơ → phỏng vấn → đề nghị → tiếp nhận
/// (khớp kịch bản E2E <c>tuyen-dung-tron-quy-trinh</c> – 07 §3), người phỏng vấn không thấy thông tin nhận việc.
/// </summary>
public class TuyenDungGraphQLTests(NhanVienApiFixture fx) : IClassFixture<NhanVienApiFixture>
{
    private const string LoiFrag = "loi { ... on LoiNghiepVu { ma message } }";
    private static readonly string HomNay = DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd");

    private async Task<JsonElement> KetQuaAsync(string token, string mutation, string truong, object variables)
    {
        var payload = NhanVienApiFixture.Data(await fx.GuiAsync(mutation, token, variables), truong);
        var loi = payload.GetProperty("loi");
        Assert.True(loi.ValueKind == JsonValueKind.Null || loi.GetArrayLength() == 0, loi.ToString());
        return payload.GetProperty("ketQua");
    }

    private async Task<string?> MaLoiPayloadAsync(string token, string mutation, string truong, object variables)
    {
        var json = await fx.GuiAsync(mutation, token, variables);
        if (NhanVienApiFixture.MaLoi(json) is { } maQuyen) return maQuyen;
        var loi = json.GetProperty("data").GetProperty(truong).GetProperty("loi");
        return loi.ValueKind == JsonValueKind.Array && loi.GetArrayLength() > 0 ? loi[0].GetProperty("ma").GetString() : null;
    }

    private const string TaoPhieu = $$"""
        mutation($bp: Int!, $cd: Int!) { taoPhieuNhuCauTuyenDung(input: { boPhanId: $bp, chucDanhId: $cd, soLuong: 2,
          loaiHinhLamViec: TOAN_THOI_GIAN, nhomLaoDong: XOAY_CA, lyDo: BO_SUNG_NHAN_LUC, moTaCongViec: "Lễ tân ca đêm",
          luongDuKienTu: 7000000, luongDuKienDen: 9000000, ngayCanCo: "2027-06-30" }) {
          ketQua { id soPhieu trangThai rowVersion nguoiDeXuat hanhDongDuocPhep } {{LoiFrag}} } }
        """;

    private const string XuLy = """
        mutation($id: Int!, $rv: String!) { {0}(input: { id: $id, rowVersion: $rv {1} }) {
          ketQua { id trangThai rowVersion } loi { ... on LoiNghiepVu { ma message } } } }
        """;

    private static string Mut(string ten, string them = "") => XuLy.Replace("{0}", ten).Replace("{1}", them);

    [Fact]
    public async Task Tron_quy_trinh_tbp_hr_gm_tiep_nhan()
    {
        var (tbp, hr, gm, nv) = (await fx.DangNhapAsync("tbp.demo"), await fx.DangNhapAsync("hr.demo"),
            await fx.DangNhapAsync("gm.demo"), await fx.DangNhapAsync("nv.demo"));
        var ids = await IdAsync();

        // TBP lập phiếu bộ phận mình; bộ phận khác ⇒ KHONG_DU_QUYEN.
        Assert.Equal("KHONG_DU_QUYEN", await MaLoiPayloadAsync(tbp, TaoPhieu, "taoPhieuNhuCauTuyenDung", new { bp = ids.Buong, cd = ids.NvBuong }));
        var p = await KetQuaAsync(tbp, TaoPhieu, "taoPhieuNhuCauTuyenDung", new { bp = ids.LeTan, cd = ids.NvLeTan });
        Assert.StartsWith($"YCTD-{DateTime.Now.Year}-", p.GetProperty("soPhieu").GetString());
        p = await KetQuaAsync(tbp, Mut("guiPhieuNhuCauTuyenDung"), "guiPhieuNhuCauTuyenDung", Rv(p));
        Assert.Equal("CHO_THAM_DINH", p.GetProperty("trangThai").GetString());

        // HR thẩm định đạt; HR không có quyền duyệt (policy).
        p = await KetQuaAsync(hr, Mut("thamDinhPhieuNhuCauTuyenDung", ", ketQua: DAT"), "thamDinhPhieuNhuCauTuyenDung", Rv(p));
        Assert.Equal("CHO_DUYET", p.GetProperty("trangThai").GetString());
        Assert.Equal("AUTH_NOT_AUTHORIZED", await MaLoiPayloadAsync(hr, Mut("duyetPhieuNhuCauTuyenDung"), "duyetPhieuNhuCauTuyenDung", Rv(p)));

        // GM thấy trong "cần tôi xử lý" rồi duyệt.
        var dem = NhanVienApiFixture.Data(await fx.GuiAsync("{ soLuongPhieuNhuCauTuyenDung { canToiXuLy } }", gm), "soLuongPhieuNhuCauTuyenDung");
        Assert.True(dem.GetProperty("canToiXuLy").GetInt32() >= 1);
        p = await KetQuaAsync(gm, Mut("duyetPhieuNhuCauTuyenDung"), "duyetPhieuNhuCauTuyenDung", Rv(p));
        Assert.Equal("DANG_TUYEN", p.GetProperty("trangThai").GetString());

        // HR lập hồ sơ (kèm chứng chỉ), đặt lịch PV cho nv.demo.
        var h = await KetQuaAsync(hr, $$"""
            mutation($p: Int!, $nguon: Int!, $hue: Int!, $vn: Int!) { taoHoSoTuyenDung(input: { phieuNhuCauTuyenDungId: $p,
              nguonUngTuyenId: $nguon, ngayNop: "{{HomNay}}", dongYXuLyDuLieu: true, hoTen: "hoàng thị e", gioiTinh: NU,
              ngaySinh: "2001-02-03", noiSinhTinhThanhId: $hue, quocTichId: $vn, soDienThoai: "0935000111",
              chungChi: [{ loai: NGOAI_NGU, ten: "TOEIC 700", ngayCap: "2024-05-01" }] }) {
              ketQua { id maHoSo hoTen trangThai rowVersion } {{LoiFrag}} } }
            """, "taoHoSoTuyenDung", new { p = Id(p), nguon = ids.Web, hue = ids.Hue, vn = ids.Vn });
        Assert.Equal("Hoàng Thị E", h.GetProperty("hoTen").GetString());
        var trung = NhanVienApiFixture.Data(await fx.GuiAsync("""{ kiemTraTrungUngVien(soDienThoai: "0935000111") { chan hoSoTrung { maHoSo } } }""", hr), "kiemTraTrungUngVien");
        Assert.False(trung.GetProperty("chan").GetBoolean());
        Assert.Equal(1, trung.GetProperty("hoSoTrung").GetArrayLength());

        var pv = await KetQuaAsync(hr, $$"""
            mutation($h: Int!, $nv: Int!) { datLichPhongVan(input: { hoSoTuyenDungId: $h, vong: 1, thoiGian: "2027-01-05T02:00:00Z",
              hinhThuc: TRUC_TIEP, nguoiPhongVanId: $nv }) { ketQua { id trangThai } {{LoiFrag}} } }
            """, "datLichPhongVan", new { h = Id(h), nv = fx.LeTan });

        // Người phỏng vấn: thấy lịch, xem hồ sơ (không có thông tin nhận việc), chấm điểm.
        var lich = NhanVienApiFixture.Data(await fx.GuiAsync("{ lichPhongVanCuaToi(tuNgay: \"2027-01-01\") { id laCuaToi hoSo { maHoSo } } }", nv), "lichPhongVanCuaToi");
        Assert.True(lich[0].GetProperty("laCuaToi").GetBoolean());
        var hoSoPv = NhanVienApiFixture.Data(await fx.GuiAsync(
            "query($id: Int!) { chiTietHoSoTuyenDung(id: $id) { maHoSo thongTinNhanViec { soCCCD } } }", nv, new { id = Id(h) }), "chiTietHoSoTuyenDung");
        Assert.Equal(JsonValueKind.Null, hoSoPv.GetProperty("thongTinNhanViec").ValueKind);
        pv = await KetQuaAsync(nv, $$"""
            mutation($id: Int!, $tc: Int!) { ghiKetQuaPhongVan(input: { phongVanId: $id, ketQua: DAT,
              danhGia: [{ tieuChiId: $tc, diem: 4 }], nhanXet: "Tốt" }) { ketQua { trangThai diemTrungBinh } {{LoiFrag}} } }
            """, "ghiKetQuaPhongVan", new { id = Id(pv), tc = ids.TieuChi });
        Assert.Equal(4m, pv.GetProperty("diemTrungBinh").GetDecimal());

        // Đề nghị → gửi → ứng viên đồng ý → thông tin nhận việc → tiếp nhận.
        var dn = await KetQuaAsync(hr, $$"""
            mutation($h: Int!, $bp: Int!, $cd: Int!) { taoDeNghiTuyenDung(input: { hoSoTuyenDungId: $h, boPhanId: $bp, chucDanhId: $cd,
              loaiHinhLamViec: TOAN_THOI_GIAN, nhomLaoDong: XOAY_CA, luongThuViec: 7000000, luongChinhThuc: 8000000,
              soNgayThuViec: 30, ngayVaoLamDuKien: "2027-06-01", hanPhanHoi: "2027-06-01" }) {
              ketQua { id trangThai canDuyet lyDoCanDuyet rowVersion } {{LoiFrag}} } }
            """, "taoDeNghiTuyenDung", new { h = Id(h), bp = ids.LeTan, cd = ids.NvLeTan });
        dn = await KetQuaAsync(hr, Mut("guiDeNghiTuyenDung"), "guiDeNghiTuyenDung", Rv(dn));
        Assert.Equal("DA_GUI", dn.GetProperty("trangThai").GetString());
        await KetQuaAsync(hr, Mut("ghiNhanPhanHoiDeNghi", ", dongY: true"), "ghiNhanPhanHoiDeNghi", Rv(dn));

        var chiTiet = await ChiTietHoSoAsync(hr, Id(h));
        Assert.Equal("NHAN_VIEC", chiTiet.GetProperty("trangThai").GetString());
        Assert.Contains("SO_CCCD", chiTiet.GetProperty("truongConThieuDeTiepNhan").EnumerateArray().Select(x => x.GetString()));
        await KetQuaAsync(hr, $$"""
            mutation($id: Int!, $rv: String!, $dt: Int!) { capNhatThongTinNhanViec(input: { id: $id, rowVersion: $rv,
              soCCCD: "046301009999", ngayCapCCCD: "2022-01-10", noiCapCCCD: "Cục CS QLHC", danTocId: $dt,
              diaChiThuongTru: "5 Hùng Vương, Huế" }) { ketQua { id } {{LoiFrag}} } }
            """, "capNhatThongTinNhanViec", new { id = Id(h), rv = chiTiet.GetProperty("rowVersion").GetString(), dt = ids.Kinh });
        chiTiet = await ChiTietHoSoAsync(hr, Id(h));
        Assert.Equal(0, chiTiet.GetProperty("truongConThieuDeTiepNhan").GetArrayLength());

        var phieu = NhanVienApiFixture.Data(await fx.GuiAsync(
            "query($id: Int!) { chiTietPhieuNhuCauTuyenDung(id: $id) { rowVersion } }", hr, new { id = Id(p) }), "chiTietPhieuNhuCauTuyenDung");
        var kq = await KetQuaAsync(hr, $$"""
            mutation($h: Int!, $bp: Int!, $cd: Int!, $rvh: String!, $rvp: String!) { tiepNhanUngVien(input: { hoSoTuyenDungId: $h,
              boPhanId: $bp, chucDanhId: $cd, ngayVaoLam: "{{HomNay}}", loaiHinhLamViec: TOAN_THOI_GIAN, nhomLaoDong: XOAY_CA,
              rowVersionHoSo: $rvh, rowVersionPhieu: $rvp }) {
              ketQua { laTaiTuyen goiYTaoTaiKhoan nhanVien { id maNhanVien hoTen } quyetDinhTiepNhan { loai trangThai } } {{LoiFrag}} } }
            """, "tiepNhanUngVien", new { h = Id(h), bp = ids.LeTan, cd = ids.NvLeTan,
                rvh = chiTiet.GetProperty("rowVersion").GetString(), rvp = phieu.GetProperty("rowVersion").GetString() });
        Assert.Equal(("TIEP_NHAN", "NHAP"), (kq.GetProperty("quyetDinhTiepNhan").GetProperty("loai").GetString(),
            kq.GetProperty("quyetDinhTiepNhan").GetProperty("trangThai").GetString()));
        Assert.StartsWith("NV", kq.GetProperty("nhanVien").GetProperty("maNhanVien").GetString());

        var hoSoNv = NhanVienApiFixture.Data(await fx.GuiAsync(
            "query($id: Int!) { chiTietNhanVien(id: $id) { soCCCD noiSinhTinhThanhId nguonTuyenDung { maHoSo nguonUngTuyen { ma } } } }",
            hr, new { id = kq.GetProperty("nhanVien").GetProperty("id").GetInt32() }), "chiTietNhanVien");
        Assert.Equal("046301009999", hoSoNv.GetProperty("soCCCD").GetString());
        Assert.Equal(ids.Hue, hoSoNv.GetProperty("noiSinhTinhThanhId").GetInt32());
        Assert.Equal(h.GetProperty("maHoSo").GetString(), hoSoNv.GetProperty("nguonTuyenDung").GetProperty("maHoSo").GetString());

        var bc = NhanVienApiFixture.Data(await fx.GuiAsync(
            $$"""{ baoCaoTuyenDung(tuNgay: "2026-01-01", denNgay: "{{HomNay}}") { phieuDangTuyen { soPhieu soConThieu } pheu { soNhanViec } } }""", hr),
            "baoCaoTuyenDung");
        Assert.Contains(bc.GetProperty("phieuDangTuyen").EnumerateArray(), x => x.GetProperty("soConThieu").GetInt32() == 1);
    }

    [Fact]
    public async Task Nhan_vien_khong_co_quyen_xem_tuyen_dung()
    {
        var nv = await fx.DangNhapAsync("nv.demo");
        Assert.Equal("AUTH_NOT_AUTHORIZED", NhanVienApiFixture.MaLoi(
            await fx.GuiAsync("{ danhSachPhieuNhuCauTuyenDung { totalCount } }", nv)));
        Assert.Equal("AUTH_NOT_AUTHORIZED", NhanVienApiFixture.MaLoi(
            await fx.GuiAsync("{ kiemTraTrungUngVien(soDienThoai: \"0900000000\") { chan } }", nv)));
    }

    [Fact]
    public async Task Danh_sach_phieu_va_dem_tab_khong_vuot_gioi_han_field_cost()
    {
        var json = await fx.GuiAsync("""
            query DanhSachPhieuNhuCau(
              $timKiem: String
              $trangThai: [TrangThaiPhieuNhuCau!]
              $boPhanId: Int
              $canToiXuLy: Boolean
              $first: Int
              $after: String
            ) {
              danhSachPhieuNhuCauTuyenDung(
                timKiem: $timKiem
                trangThai: $trangThai
                boPhanId: $boPhanId
                canToiXuLy: $canToiXuLy
                first: $first
                after: $after
              ) {
                nodes {
                  id soPhieu ngayLap nguoiDeXuat nguoiDeXuatId boPhanId chucDanhId capBacId
                  soLuong soDaTiepNhan loaiHinhLamViec nhomLaoDong lyDo nhanVienThayTheId
                  thoiVuTuNgay thoiVuDenNgay moTaCongViec trinhDoToiThieuId yeuCauKinhNghiem
                  yeuCauNgoaiNgu yeuCauChungChi luongDuKienTu luongDuKienDen ngayCanCo
                  trangThai ngayDuyet rowVersion hanhDongDuocPhep
                  boPhan { id ten }
                  chucDanh { id ten }
                }
                pageInfo { hasNextPage endCursor }
                totalCount
              }
              soLuongPhieuNhuCauTuyenDung(timKiem: $timKiem, boPhanId: $boPhanId) {
                canToiXuLy
                theoTrangThai { trangThai soLuong }
              }
            }
            """, await fx.DangNhapAsync("hr.demo"), new
            {
                timKiem = (string?)null,
                trangThai = new[] { "DANG_TUYEN", "TAM_DUNG" },
                boPhanId = (int?)null,
                canToiXuLy = false,
                first = 25,
                after = (string?)null,
            });

        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
    }

    [Fact]
    public async Task Danh_sach_ho_so_200_muc_khong_vuot_gioi_han_field_cost()
    {
        var json = await fx.GuiAsync("""
            query DanhSachHoSo(
              $phieuNhuCauId: Int
              $trangThai: [TrangThaiHoSoTuyenDung!]
              $timKiem: String
              $first: Int
              $after: String
            ) {
              danhSachHoSoTuyenDung(
                phieuNhuCauId: $phieuNhuCauId
                trangThai: $trangThai
                timKiem: $timKiem
                first: $first
                after: $after
              ) {
                nodes {
                  id maHoSo hoTen soDienThoai ngayNop trangThai daAnDanh
                  phieuNhuCauTuyenDungId ngayKetThuc rowVersion chuyenSangDuoc
                  nguonUngTuyen { id ten }
                  lyDoKhongTuyen { id ten }
                }
                pageInfo { hasNextPage endCursor }
                totalCount
              }
            }
            """, await fx.DangNhapAsync("hr.demo"), new
            {
                phieuNhuCauId = (int?)null,
                trangThai = (string[]?)null,
                timKiem = (string?)null,
                first = 200,
                after = (string?)null,
            });

        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
    }

    private async Task<JsonElement> ChiTietHoSoAsync(string token, int id) => NhanVienApiFixture.Data(await fx.GuiAsync(
        "query($id: Int!) { chiTietHoSoTuyenDung(id: $id) { trangThai rowVersion truongConThieuDeTiepNhan } }", token, new { id }),
        "chiTietHoSoTuyenDung");

    private static int Id(JsonElement e) => e.GetProperty("id").GetInt32();
    private static object Rv(JsonElement e) => new { id = Id(e), rv = e.GetProperty("rowVersion").GetString() };

    private sealed record Ids(int LeTan, int NvLeTan, int Buong, int NvBuong, int Web, int Hue, int Vn, int Kinh, int TieuChi);

    private async Task<Ids> IdAsync()
    {
        await using var scope = fx.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        int Bp(string ma) => db.BoPhan.Single(b => b.Ma == ma).Id;
        int Cd(string ma) => db.ChucDanh.Single(c => c.Ma == ma).Id;
        int Dm(string loai, string? ma = null) => db.DanhMuc.First(d => d.LoaiDanhMuc.Ma == loai && (ma == null || d.Ma == ma)).Id;
        return new Ids(Bp("FO-LT"), Cd("LT-NV"), Bp("HK-BP"), Cd("HK-NVB"), Dm(MaLoaiDanhMuc.NguonTuyenDung, "WEBSITE"),
            (await db.TinhThanh.FirstAsync(t => t.Ten == "Huế")).Id, Dm(MaLoaiDanhMuc.QuocTich, "VN"), Dm(MaLoaiDanhMuc.DanToc),
            Dm(MaLoaiDanhMuc.TieuChiPhongVan));
    }
}
