using System.IO.Compression;
using System.Text;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2B.4 – chứng chỉ (FR-NV-09/11, BR-10), tài liệu (FR-NV-10, BR-11), xuất Excel (FR-NV-02).</summary>
public class HoSoDinhKemTests
{
    private static readonly DateOnly HomNay = new(2026, 12, 17); // FakeTimeProvider của SqliteTestHost

    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static void QuyenHr(SqliteTestHost host) => host.CurrentUser.DangNhap(null,
        (DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.NhanVienSua, PhamViDuLieu.ToanKhachSan));

    private static ChungChiLenh Atpp(int hetSauNgay) =>
        new(LoaiChungChi.ATTP, "Chứng nhận ATTP", "ATTP-01", "Sở Y tế", HomNay.AddYears(-1), HomNay.AddDays(hetSauNgay));

    [Fact]
    public async Task Chung_chi_ngay_het_han_truoc_ngay_cap_bi_chan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        QuyenHr(host);
        var nv = await NhanVienMau.ThemAsync(host, "BEP-NONG", "BEP-COM");

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<IChungChiService, ChungChiDto>(host,
            s => s.ThemAsync(nv.Id, Atpp(0) with { NgayHetHan = HomNay.AddYears(-2) })));
        Assert.Equal("KHOANG_NGAY_KHONG_HOP_LE", loi.Ma);

        var cc = await VoiAsync<IChungChiService, ChungChiDto>(host, s => s.ThemAsync(nv.Id, Atpp(10)));
        Assert.Equal(10, cc.SoNgayConLai);
    }

    [Fact]
    public async Task Sap_het_han_theo_tham_so_gom_da_het_han_bo_nv_nghi_viec_va_theo_pham_vi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        QuyenHr(host);
        var bep = await NhanVienMau.ThemAsync(host, "BEP-NONG", "BEP-COM", "Bếp Một");
        var leTan = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Lễ Tân Hai");
        var daNghi = await NhanVienMau.ThemAsync(host, "BEP-NONG", "BEP-COM", "Đã Nghỉ",
            nv => { nv.TrangThai = TrangThaiNhanVien.DaNghiViec; nv.NgayNghiViec = new DateOnly(2026, 6, 1); });

        await VoiAsync<IChungChiService, ChungChiDto>(host, s => s.ThemAsync(bep.Id, Atpp(10)));    // trong 30 ngày
        await VoiAsync<IChungChiService, ChungChiDto>(host, s => s.ThemAsync(bep.Id, Atpp(-3)));    // đã hết hạn
        await VoiAsync<IChungChiService, ChungChiDto>(host, s => s.ThemAsync(bep.Id, Atpp(90)));    // còn xa
        await VoiAsync<IChungChiService, ChungChiDto>(host, s => s.ThemAsync(leTan.Id, Atpp(5)));
        await VoiAsync<IChungChiService, ChungChiDto>(host, s => s.ThemAsync(daNghi.Id, Atpp(5)));
        await VoiAsync<IChungChiService, ChungChiDto>(host,
            s => s.ThemAsync(bep.Id, Atpp(0) with { NgayHetHan = null })); // không thời hạn

        var ds = await VoiAsync<IChungChiService, IReadOnlyList<ChungChiCanhBaoDto>>(host, s => s.SapHetHanAsync(null));
        Assert.Equal([-3, 5, 10], ds.Select(x => x.SoNgayConLai));
        Assert.Equal([true, false, false], ds.Select(x => x.DaHetHan));
        Assert.Equal("Lễ Tân Hai", ds[1].NhanVien.HoTen);

        // TBP bếp nóng chỉ thấy chứng chỉ NV bếp.
        host.CurrentUser.DangNhap(bep.Id, (DanhSachQuyen.NhanVienXem, PhamViDuLieu.BoPhan));
        var dsTbp = await VoiAsync<IChungChiService, IReadOnlyList<ChungChiCanhBaoDto>>(host, s => s.SapHetHanAsync(60));
        Assert.All(dsTbp, x => Assert.Equal(bep.Id, x.NhanVien.Id));
        Assert.Equal(2, dsTbp.Count);
    }

    [Fact]
    public async Task Tai_lieu_sai_duoi_bi_chan_dung_duoi_luu_tep_va_xoa_mem()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        QuyenHr(host);
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        using var noiDung = new MemoryStream(Encoding.UTF8.GetBytes("%PDF-1.4 test"));

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<ITaiLieuService, TaiLieuDto>(host,
            s => s.TaiLenAsync(nv.Id, LoaiTaiLieu.CV, "virus.exe", noiDung.Length, null, noiDung, null)));
        Assert.Equal("TEP_SAI_DINH_DANG", loi.Ma);

        var tl = await VoiAsync<ITaiLieuService, TaiLieuDto>(host,
            s => s.TaiLenAsync(nv.Id, LoaiTaiLieu.CV, @"C:\fakepath\cv.pdf", noiDung.Length, "application/pdf", noiDung, "CV 2026"));
        Assert.Equal("cv.pdf", tl.TenFile);
        Assert.Equal($"/tep/tai-lieu/{tl.Id}", tl.DuongDanTai);
        Assert.Single(Directory.GetFiles(host.ThuMucTep, "*.pdf", SearchOption.AllDirectories));

        await VoiAsync<ITaiLieuService, int>(host, s => s.XoaAsync(tl.Id));
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False(await db.TaiLieu.AnyAsync(x => x.Id == tl.Id));
        Assert.True(await db.TaiLieu.IgnoreQueryFilters().AnyAsync(x => x.Id == tl.Id && x.DaXoa));
    }

    [Fact]
    public async Task Xuat_excel_theo_pham_vi_che_cccd_va_tai_mot_lan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var truong = await NhanVienMau.ThemAsync(host, "FO", "LT-TC", "Trưởng Sảnh");
        await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Lễ Tân", nv => nv.SoCCCD = "001095001234");
        await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "Buồng Phòng");
        host.CurrentUser.DangNhap(truong.Id, (DanhSachQuyen.NhanVienXem, PhamViDuLieu.BoPhan));

        var tep = await VoiAsync<IXuatNhanVienService, TepXuatDto>(host,
            s => s.XuatAsync(new BoLocXuatNhanVien(null, null, true, null, null, null, null)));
        Assert.EndsWith(".xlsx", tep.TenFile);

        var kho = host.Services.GetRequiredService<KhoTepXuat>();
        var id = int.Parse(tep.DuongDanTai.Split('/')[^1]);
        Assert.Null(kho.LayMotLan(id, nguoiDungId: 12345)); // người khác không tải được
        var thongTin = kho.LayMotLan(id, host.CurrentUser.Id!.Value);
        Assert.NotNull(thongTin);
        Assert.Null(kho.LayMotLan(id, host.CurrentUser.Id!.Value)); // chỉ một lần

        using var zip = new ZipArchive(new MemoryStream(thongTin.NoiDung!));
        using var doc = new StreamReader(zip.GetEntry("xl/worksheets/sheet1.xml")!.Open());
        var sheet = await doc.ReadToEndAsync();
        Assert.Contains("Lễ Tân", sheet);
        Assert.Contains("••••••••1234", sheet);
        Assert.DoesNotContain("001095001234", sheet);
        Assert.DoesNotContain("Buồng Phòng", sheet); // ngoài phạm vi
    }

    [Theory]
    [InlineData(0, "A")]
    [InlineData(25, "Z")]
    [InlineData(26, "AA")]
    [InlineData(701, "ZZ")]
    public void Ten_cot_excel(int chiSo, string ten) => Assert.Equal(ten, XlsxDonGian.TenCot(chiSo));
}
