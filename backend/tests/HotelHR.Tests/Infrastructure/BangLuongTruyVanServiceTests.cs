using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.Luong.TinhLuong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.ChamCongMau;
using static HotelHR.Tests.Common.LuongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>TC-TL-09..14 (module-6/07 §3) – đọc bảng lương, chi tiết, xuất Excel sau khi tính.</summary>
public class BangLuongTruyVanServiceTests
{
    private static async Task<(SqliteTestHost Host, NhanVien Nv, int Ky, TomTatTinhLuongDto Kq)> DaTinhAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var nv = await NhanVienCoHopDongAsync(host, "Trần Thị Lương");
        var ky = await KyAsync(host, 2026, 3, TrangThaiKyLuong.DaChotCong);
        await BangCongAsync(host, ky, nv);
        var kq = await GoiAsync<ITinhLuongService, TomTatTinhLuongDto>(host, s => s.TinhLuongThangAsync(new(ky, null)));
        return (host, nv, ky, kq);
    }

    private static Task<T> DocAsync<T>(SqliteTestHost host, Func<IBangLuongTruyVanService, Task<T>> f) =>
        GoiAsync(host, f);

    [Fact]
    public async Task TC_TL_09_Ky_chua_tinh_tra_null()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var ky = await KyAsync(host, 2026, 3, TrangThaiKyLuong.DaChotCong);
        Assert.Null(await DocAsync(host, s => s.BangLuongAsync(ky)));
    }

    [Fact]
    public async Task TC_TL_10_Bang_luong_tong_khop_dong_va_hanh_dong_theo_quyen()
    {
        var (host, nv, ky, kq) = await DaTinhAsync();
        await using var _ = host;

        var bang = await DocAsync(host, s => s.BangLuongAsync(ky));
        Assert.NotNull(bang);
        Assert.Equal(kq.BangLuongId, bang!.Id);
        Assert.Equal(1, bang.SoNhanVien);
        Assert.Equal(kq.TongThucLinh, bang.TongThucLinh);
        Assert.Equal(HinhThucChiSVC.GopKyLuong, bang.HinhThucChiSVC);
        var bp = Assert.Single(bang.TongTheoBoPhan);
        Assert.Equal(bang.TongThucLinh, bp.TongThucLinh);
        Assert.Equal([HanhDongBangLuong.Tinh, HanhDongBangLuong.Trinh], bang.HanhDongDuocPhep);
        Assert.Equal(kq.RowVersion, bang.RowVersion);

        var dong = Assert.Single(await DocAsync(host, s => s.DongAsync(bang.Id, new LocBangLuong(null, "lương", false))));
        Assert.Equal(nv.Id, dong.NhanVienId);
        Assert.Equal(bang.TongThucLinh, dong.ThucLinh);
        Assert.Empty(await DocAsync(host, s => s.DongAsync(bang.Id, new LocBangLuong(null, "không có", false))));

        // Chỉ quyền xem: không có hành động.
        host.CurrentUser.DangNhap(null, (DanhSachQuyen.BangLuongXem, PhamViDuLieu.ToanKhachSan));
        Assert.Empty((await DocAsync(host, s => s.BangLuongAsync(ky)))!.HanhDongDuocPhep);
    }

    [Fact]
    public async Task TC_TL_11_Chi_tiet_co_khoan_doan_luong_cong_va_tham_so()
    {
        var (host, _, ky, kq) = await DaTinhAsync();
        await using var _h = host;
        var id = (await DocAsync(host, s => s.DongAsync(kq.BangLuongId, new LocBangLuong(null, null, false))))[0].Id;

        var ct = await DocAsync(host, s => s.ChiTietAsync(id));
        Assert.NotNull(ct);
        Assert.Contains(ct!.Khoan, k => k.Ma == "LUONG_TG" && k.SoTien == 9_000_000);
        Assert.NotEmpty(ct.DoanLuong);
        Assert.Equal(26m, ct.Cong.CongThucTe);
        Assert.Contains(ct.ThamSoApDung, t => t.Ma == MaThamSo.LuongCoSo);
        Assert.Contains(ct.ThamSoApDung, t => t.Ma == "soNguoiPhuThuoc");
        Assert.False(string.IsNullOrEmpty(ct.HopDongSo));
        Assert.Null(await DocAsync(host, s => s.ChiTietAsync(id + 999)));
    }

    [Fact]
    public async Task TC_TL_12_Pham_vi_bo_phan_chi_thay_dong_cua_bo_phan_minh()
    {
        var (host, _, ky, kq) = await DaTinhAsync();
        await using var _h = host;
        var nvHk = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "NV buồng");
        host.CurrentUser.DangNhap(nvHk.Id, (DanhSachQuyen.BangLuongXem, PhamViDuLieu.BoPhan));

        var bang = await DocAsync(host, s => s.BangLuongAsync(ky));
        Assert.Equal(0, bang!.SoNhanVien);
        Assert.Equal(0, bang.TongThucLinh);
        Assert.Empty(await DocAsync(host, s => s.DongAsync(kq.BangLuongId, new LocBangLuong(null, null, false))));
        var id = await DbAsync(host, db => db.BangLuongChiTiet.Select(x => x.Id).SingleAsync());
        Assert.Null(await DocAsync(host, s => s.ChiTietAsync(id)));
    }

    [Fact]
    public async Task TC_TL_13_Loc_chi_co_canh_bao()
    {
        var (host, _, ky, kq) = await DaTinhAsync();
        await using var _h = host;
        await NhanVienCoHopDongAsync(host, "NV thiếu công");
        var kq2 = await GoiAsync<ITinhLuongService, TomTatTinhLuongDto>(host, s => s.TinhLuongThangAsync(new(ky, null)));

        // Cả 2 NV mẫu thiếu STK (W9033) ⇒ đều có cảnh báo; NV thứ hai thêm CHAN thiếu bảng công.
        var ds = await DocAsync(host, s => s.DongAsync(kq2.BangLuongId, new LocBangLuong(null, null, true)));
        Assert.Equal(2, ds.Count);
        Assert.All(ds, x => Assert.True(x.SoCanhBao >= 1));
        var d = Assert.Single(ds, x => x.CoCanhBaoChan);
        Assert.True(d.SoCanhBao >= 1);
        var ct = await DocAsync(host, s => s.ChiTietAsync(d.Id));
        Assert.Contains(ct!.CanhBao, c => c.Ma == MaCanhBaoLuong.ThieuBangCong && c.MaThongBao == "E9030");
    }

    [Fact]
    public async Task TC_TL_14_Xuat_excel_hai_sheet()
    {
        var (host, _, ky, _) = await DaTinhAsync();
        await using var _h = host;
        var tep = await GoiAsync<IXuatBangLuongService, TepXuatDto>(host, s => s.XuatAsync(ky));
        Assert.EndsWith(".xlsx", tep.TenFile);
        Assert.Contains("BangLuong_2026-03", tep.TenFile);
    }

    [Fact]
    public void Xlsx_nhieu_sheet_co_du_phan_tu_trong_goi()
    {
        var bytes = XlsxDonGian.TaoNhieuSheet([
            new SheetXlsx("A", ["x"], [["1"]]), new SheetXlsx("B", ["y"], [["2"]])]);
        using var zip = new System.IO.Compression.ZipArchive(new MemoryStream(bytes));
        Assert.NotNull(zip.GetEntry("xl/worksheets/sheet1.xml"));
        Assert.NotNull(zip.GetEntry("xl/worksheets/sheet2.xml"));
        using var wb = new StreamReader(zip.GetEntry("xl/workbook.xml")!.Open());
        var xml = wb.ReadToEnd();
        Assert.Contains("name=\"A\"", xml);
        Assert.Contains("name=\"B\" sheetId=\"2\" r:id=\"rId2\"", xml);
    }
}
