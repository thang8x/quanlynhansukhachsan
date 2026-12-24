using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B3A.2 – loại phụ cấp, người ký, đơn vị, lương tối thiểu vùng (TC-PC-01/02, TC-KY-01/02/03).</summary>
public class CauHinhHopDongServiceTests
{
    // Đồng hồ host: 17/12/2026.
    private static readonly DateOnly DauNam = new(2026, 1, 1);

    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static Task<NguoiKyDaiDienDto> TaoNguoiKyAsync(
        SqliteTestHost host, string hoTen, bool phapLuat = true, string? uyQuyen = null, DateOnly? den = null) =>
        VoiAsync<INguoiKyDaiDienService, NguoiKyDaiDienDto>(host, s => s.TaoAsync(
            new ThongTinNguoiKyLenh(hoTen, "Tổng Giám đốc", null, phapLuat, uyQuyen, null, DauNam, den)));

    private static ThongTinLoaiPhuCapLenh PhuCap(string ma) =>
        new(ma, "Phụ cấp thử", true, false, CachTinhPhuCap.TheoThang, null);

    [Fact]
    public async Task TC_PC_01_tao_phu_cap_trung_ma_bi_tu_choi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<ILoaiPhuCapService, LoaiPhuCapDto>(host, s => s.TaoAsync(PhuCap(" an_ca "))));
        Assert.Equal(MaLoiHopDong.MaPhuCapDaTonTai, loi.Ma);

        var moi = await VoiAsync<ILoaiPhuCapService, LoaiPhuCapDto>(host, s => s.TaoAsync(PhuCap("ca_dem")));
        Assert.Equal("CA_DEM", moi.Ma);
    }

    [Fact]
    public async Task TC_PC_02_ngung_phu_cap_khong_con_trong_o_chon_nhung_van_ton_tai()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ds = await VoiAsync<ILoaiPhuCapService, IReadOnlyList<LoaiPhuCapDto>>(host, s => s.DanhSachAsync(null));
        var anCa = ds.Single(p => p.Ma == "AN_CA");

        await VoiAsync<ILoaiPhuCapService, LoaiPhuCapDto>(host, s => s.DoiTrangThaiAsync(anCa.Id, anCa.RowVersion, false));

        var dangDung = await VoiAsync<ILoaiPhuCapService, IReadOnlyList<LoaiPhuCapDto>>(host, s => s.DanhSachAsync(true));
        var tatCa = await VoiAsync<ILoaiPhuCapService, IReadOnlyList<LoaiPhuCapDto>>(host, s => s.DanhSachAsync(null));
        Assert.DoesNotContain(dangDung, p => p.Ma == "AN_CA");
        Assert.Contains(tatCa, p => p.Ma == "AN_CA" && !p.DangHoatDong);
    }

    [Fact]
    public async Task TC_KY_01_nguoi_dau_tien_mac_dinh_dat_B_thi_A_mat_co()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var a = await TaoNguoiKyAsync(host, "Phạm Quốc Huy");
        var b = await TaoNguoiKyAsync(host, "Lê Thu Hà", phapLuat: false, uyQuyen: "12/2026/UQ");
        Assert.True(a.LaMacDinh);
        Assert.False(b.LaMacDinh);

        await VoiAsync<INguoiKyDaiDienService, NguoiKyDaiDienDto>(host, s => s.DatMacDinhAsync(b.Id, b.RowVersion));

        host.CurrentUser.DsQuyen.Add(new QuyenCuaToi(DanhSachQuyen.MauVanBanQuanLy, PhamViDuLieu.ToanKhachSan));
        var ds = await VoiAsync<INguoiKyDaiDienService, IReadOnlyList<NguoiKyDaiDienDto>>(host, s => s.DanhSachAsync(null));
        Assert.Equal([b.Id], ds.Where(x => x.LaMacDinh).Select(x => x.Id));
    }

    [Fact]
    public async Task TC_KY_02_nguoi_ky_het_hieu_luc_vao_ngay_ky()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var a = await TaoNguoiKyAsync(host, "Phạm Quốc Huy", den: new DateOnly(2026, 11, 30));

        await VoiAsync<INguoiKyDaiDienService, int>(host, async s => { await s.KiemTraConHieuLucAsync(a.Id, new(2026, 11, 30)); return 0; });
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<INguoiKyDaiDienService, int>(host, async s => { await s.KiemTraConHieuLucAsync(a.Id, new(2026, 12, 1)); return 0; }));
        Assert.Equal(MaLoiHopDong.NguoiKyHetHieuLuc, loi.Ma);
    }

    [Fact]
    public async Task TC_KY_03_khong_dai_dien_phap_luat_thieu_uy_quyen()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TaoNguoiKyAsync(host, "Lê Thu Hà", phapLuat: false));
        Assert.Equal(MaLoiHopDong.ThieuGiayUyQuyen, loi.Ma);
    }

    [Fact]
    public async Task Khong_ngung_duoc_nguoi_ky_mac_dinh_va_het_hieu_luc_khong_dat_mac_dinh()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var a = await TaoNguoiKyAsync(host, "Phạm Quốc Huy");
        var cu = await TaoNguoiKyAsync(host, "Người cũ", den: new DateOnly(2026, 6, 30));

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<INguoiKyDaiDienService, NguoiKyDaiDienDto>(host, s => s.DoiTrangThaiAsync(a.Id, a.RowVersion, false)));
        Assert.Equal(MaLoiHopDong.NguoiKyDangMacDinh, loi.Ma);

        var loi2 = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<INguoiKyDaiDienService, NguoiKyDaiDienDto>(host, s => s.DatMacDinhAsync(cu.Id, cu.RowVersion)));
        Assert.Equal(MaLoiHopDong.NguoiKyHetHieuLuc, loi2.Ma);

        var ngung = await VoiAsync<INguoiKyDaiDienService, NguoiKyDaiDienDto>(host, s => s.DoiTrangThaiAsync(cu.Id, cu.RowVersion, false));
        Assert.False(ngung.DangHoatDong);
    }

    [Fact]
    public async Task Danh_sach_nguoi_ky_can_quyen_va_loc_theo_ngay()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await TaoNguoiKyAsync(host, "Phạm Quốc Huy");
        await TaoNguoiKyAsync(host, "Người cũ", den: new DateOnly(2026, 6, 30));

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<INguoiKyDaiDienService, IReadOnlyList<NguoiKyDaiDienDto>>(host, s => s.DanhSachAsync(null)));
        Assert.Equal(MaLoiHopDong.KhongDuQuyen, loi.Ma);

        host.CurrentUser.DsQuyen.Add(new QuyenCuaToi(DanhSachQuyen.HopDongQuanLy, PhamViDuLieu.ToanKhachSan));
        var ds = await VoiAsync<INguoiKyDaiDienService, IReadOnlyList<NguoiKyDaiDienDto>>(host, s => s.DanhSachAsync(new(2026, 12, 1)));
        Assert.Equal(["Phạm Quốc Huy"], ds.Select(x => x.HoTen));
    }

    [Fact]
    public async Task Luong_toi_thieu_theo_vung_don_vi_va_ngay()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var truoc = await VoiAsync<ILuongToiThieuVungService, LuongToiThieuVungDto?>(host, s => s.LayLuongToiThieuVungAsync(new(2025, 12, 31)));
        var sau = await VoiAsync<ILuongToiThieuVungService, LuongToiThieuVungDto?>(host, s => s.LayLuongToiThieuVungAsync(new(2026, 3, 1)));
        Assert.Equal(4_960_000m, truoc!.MucThang);
        Assert.Equal(5_310_000m, sau!.MucThang);
        Assert.Null(await VoiAsync<ILuongToiThieuVungService, LuongToiThieuVungDto?>(host, s => s.LayLuongToiThieuVungAsync(new(2024, 1, 1))));

        var dv = await VoiAsync<IThongTinDonViService, ThongTinDonViDto>(host, s => s.LayAsync());
        await VoiAsync<IThongTinDonViService, ThongTinDonViDto>(host, s => s.CapNhatAsync(new CapNhatThongTinDonViLenh(
            "Công ty TNHH Khách sạn Mẫu", null, "0101234567", "Hà Nội", null, null, null, null, VungLuongToiThieu.II,
            null, null, null, dv.RowVersion)));
        var vung2 = await VoiAsync<ILuongToiThieuVungService, LuongToiThieuVungDto?>(host, s => s.LayLuongToiThieuVungAsync(new(2026, 3, 1)));
        Assert.Equal(4_730_000m, vung2!.MucThang);
    }

    [Fact]
    public async Task Them_luong_toi_thieu_trung_vung_ngay_bi_tu_choi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<ILuongToiThieuVungService, LuongToiThieuVungDto>(host,
            s => s.ThemAsync(new ThongTinLuongToiThieuVungLenh(VungLuongToiThieu.I, 6_000_000m, 28_000m, new(2026, 1, 1), null))));
        Assert.Equal(MaLoiHopDong.LuongToiThieuVungDaTonTai, loi.Ma);
    }

    [Fact]
    public async Task Thong_tin_don_vi_ma_so_thue_chi_so()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var dv = await VoiAsync<IThongTinDonViService, ThongTinDonViDto>(host, s => s.LayAsync());
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<IThongTinDonViService, ThongTinDonViDto>(host,
            s => s.CapNhatAsync(new CapNhatThongTinDonViLenh("KS", null, "MST12", null, null, null, null, null,
                VungLuongToiThieu.I, null, null, null, dv.RowVersion))));
        Assert.Equal(KiemTra.MaLoi, loi.Ma);
    }
}
