using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4A.3 – loại nghỉ, ngày lễ, định mức phép (TC-CH-01, TC-CH-03, TC-CH-04).</summary>
public class CauHinhNghiPhepServiceTests
{
    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static ThongTinLoaiNghiLenh Lenh(LoaiQuyNghi? quy = null, DonViNghi donVi = DonViNghi.Ngay,
        decimal? gioiHan = 2, string ten = "Nghỉ hiếu hỷ") =>
        new(ten, TraLuongNghi.DoanhNghiep, quy, donVi, gioiHan, CachDemNgayNghi.NgayLamViec, false, null, 200);

    private static async Task<string> MaLoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    [Fact]
    public async Task Seed_13_loai_nghi_va_mac_dinh_chi_tra_loai_dang_dung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ds = await VoiAsync<ILoaiNghiPhepService, IReadOnlyList<LoaiNghiPhepDto>>(host, s => s.DanhSachAsync(true));
        Assert.Equal(13, ds.Count);
        Assert.Equal("PHEP_NAM", ds[0].Ma);
        var phep = ds[0];
        Assert.Equal((LoaiQuyNghi.PhepNam, DonViNghi.NuaNgay, 5m), (phep.QuyTru!.Value, phep.DonViToiThieu, phep.NguongCap2Ngay!.Value));
        Assert.Equal(CachDemNgayNghi.NgayLich, ds.Single(x => x.Ma == "THAI_SAN_SINH_CON").CachDemNgay);
    }

    [Fact]
    public async Task TC_CH_01_tao_loai_trung_ma_E7001_va_ma_duoc_chuan_hoa()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        Assert.Equal(MaLoiNghiPhep.LoaiNghiDaTonTai, await MaLoiAsync(() =>
            VoiAsync<ILoaiNghiPhepService, LoaiNghiPhepDto>(host, s => s.TaoAsync(" phep_nam ", LoaiNghi.PhepNam,
                Lenh(LoaiQuyNghi.PhepNam)))));

        var moi = await VoiAsync<ILoaiNghiPhepService, LoaiNghiPhepDto>(host,
            s => s.TaoAsync("hieu_hy", LoaiNghi.ViecRiengCoLuong, Lenh()));
        Assert.Equal("HIEU_HY", moi.Ma);
        Assert.True(moi.DangSuDung);
    }

    [Theory]
    [InlineData("A", LoaiNghi.ViecRiengCoLuong, null, DonViNghi.Ngay)]          // mã quá ngắn
    [InlineData("CO-GACH", LoaiNghi.ViecRiengCoLuong, null, DonViNghi.Ngay)]    // ký tự không hợp lệ
    [InlineData("OM_2", LoaiNghi.OmDau, LoaiQuyNghi.PhepNam, DonViNghi.Ngay)]   // nhóm không trừ quỹ
    [InlineData("PN_2", LoaiNghi.PhepNam, LoaiQuyNghi.NghiBu, DonViNghi.Ngay)]  // quỹ không khớp nhóm
    [InlineData("PN_3", LoaiNghi.PhepNam, LoaiQuyNghi.PhepNam, DonViNghi.Gio)]  // giờ chỉ với nghỉ bù
    public async Task Tao_loai_sai_quy_tac_bi_tu_choi(string ma, LoaiNghi nhom, LoaiQuyNghi? quy, DonViNghi donVi)
    {
        await using var host = await SqliteTestHost.CreateAsync();
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() =>
            VoiAsync<ILoaiNghiPhepService, LoaiNghiPhepDto>(host, s => s.TaoAsync(ma, nhom, Lenh(quy, donVi)))));
    }

    [Fact]
    public async Task Gioi_han_le_0_25_ngay_bi_tu_choi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() => VoiAsync<ILoaiNghiPhepService, LoaiNghiPhepDto>(host,
            s => s.TaoAsync("LE_LE", LoaiNghi.ViecRiengCoLuong, Lenh(gioiHan: 1.25m)))));
    }

    [Fact]
    public async Task Cap_nhat_giu_ma_nhom_kiem_rowversion_va_ngung()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var x = await VoiAsync<ILoaiNghiPhepService, LoaiNghiPhepDto>(host,
            s => s.TaoAsync("HIEU_HY", LoaiNghi.ViecRiengCoLuong, Lenh()));

        var sua = await VoiAsync<ILoaiNghiPhepService, LoaiNghiPhepDto>(host,
            s => s.CapNhatAsync(x.Id, x.RowVersion, Lenh(gioiHan: 3, ten: "Hiếu hỷ")));
        Assert.Equal(("HIEU_HY", LoaiNghi.ViecRiengCoLuong, 3m, "Hiếu hỷ"), (sua.Ma, sua.Nhom, sua.GioiHanNgay!.Value, sua.Ten));

        // SQLite bỏ qua cột RowVersion ⇒ kiểm qua rowVersion sai định dạng như các test khác.
        Assert.Equal(DongThoi.MaLoi, await MaLoiAsync(() => VoiAsync<ILoaiNghiPhepService, LoaiNghiPhepDto>(host,
            s => s.CapNhatAsync(x.Id, "khong-phai-base64", Lenh()))));

        await VoiAsync<ILoaiNghiPhepService, LoaiNghiPhepDto>(host, s => s.DoiTrangThaiAsync(x.Id, sua.RowVersion, false));
        var dangDung = await VoiAsync<ILoaiNghiPhepService, IReadOnlyList<LoaiNghiPhepDto>>(host, s => s.DanhSachAsync(false));
        var tatCa = await VoiAsync<ILoaiNghiPhepService, IReadOnlyList<LoaiNghiPhepDto>>(host, s => s.DanhSachAsync(true));
        Assert.DoesNotContain(dangDung, l => l.Id == x.Id);
        Assert.Contains(tatCa, l => l.Id == x.Id && !l.DangSuDung);
    }

    [Fact]
    public async Task TC_CH_03_le_theo_luat_vao_CN_canh_bao_W7008_goi_y_T2()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var cn = new DateOnly(2027, 1, 3);
        Assert.Equal(DayOfWeek.Sunday, cn.DayOfWeek);

        var kq = await VoiAsync<INgayLeService, KetQuaNgayLeDto>(host, s => s.TaoAsync(cn, "Tết Dương lịch (thử)", LoaiNgayLe.TheoLuat));

        Assert.Equal([MaLoiNghiPhep.CanhBaoLeTrungNghiTuan], kq.CanhBao);
        Assert.Equal(new DateOnly(2027, 1, 4), kq.NgayLe.GoiYNgayNghiBu);

        var thuong = await VoiAsync<INgayLeService, KetQuaNgayLeDto>(host,
            s => s.TaoAsync(new DateOnly(2027, 1, 4), "Nghỉ bù Tết", LoaiNgayLe.NghiBuLe));
        Assert.Empty(thuong.CanhBao);

        var ds = await VoiAsync<INgayLeService, IReadOnlyList<NgayLeDto>>(host, s => s.DanhSachAsync(2027));
        Assert.Equal(new DateOnly(2027, 1, 5), ds[0].GoiYNgayNghiBu); // T2 đã là ngày lễ ⇒ gợi ý T3
    }

    [Fact]
    public async Task Trung_ngay_le_E7019_cap_nhat_va_xoa_mem()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ngay = new DateOnly(2027, 4, 30);
        var kq = await VoiAsync<INgayLeService, KetQuaNgayLeDto>(host, s => s.TaoAsync(ngay, "Giải phóng miền Nam", LoaiNgayLe.TheoLuat));
        Assert.Equal(MaLoiNghiPhep.NgayLeDaTonTai, await MaLoiAsync(() =>
            VoiAsync<INgayLeService, KetQuaNgayLeDto>(host, s => s.TaoAsync(ngay, "Trùng", LoaiNgayLe.CongTy))));

        var sua = await VoiAsync<INgayLeService, KetQuaNgayLeDto>(host,
            s => s.CapNhatAsync(kq.NgayLe.Id, kq.NgayLe.RowVersion, "30/4", LoaiNgayLe.TheoLuat));
        await VoiAsync<INgayLeService, int>(host, s => s.XoaAsync(sua.NgayLe.Id, sua.NgayLe.RowVersion));

        Assert.Empty(await VoiAsync<INgayLeService, IReadOnlyList<NgayLeDto>>(host, s => s.DanhSachAsync(2027)));
        // Sau khi xóa mềm, thêm lại cùng ngày được (unique lọc DaXoa).
        await VoiAsync<INgayLeService, KetQuaNgayLeDto>(host, s => s.TaoAsync(ngay, "30/4", LoaiNgayLe.TheoLuat));
    }

    [Fact]
    public async Task TC_CH_04_ngay_le_thuoc_ky_da_chot_E7005()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ngay = new DateOnly(2026, 11, 20);
        var kq = await VoiAsync<INgayLeService, KetQuaNgayLeDto>(host, s => s.TaoAsync(ngay, "Ngày công ty", LoaiNgayLe.CongTy));
        await NghiPhepMau.ChotKyAsync(host, 2026, 11);

        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot, await MaLoiAsync(() =>
            VoiAsync<INgayLeService, int>(host, s => s.XoaAsync(kq.NgayLe.Id, kq.NgayLe.RowVersion))));
        Assert.Equal(MaLoiNghiPhep.KyDonTuDaChot, await MaLoiAsync(() =>
            VoiAsync<INgayLeService, KetQuaNgayLeDto>(host, s => s.TaoAsync(ngay.AddDays(1), "X", LoaiNgayLe.CongTy))));
        var ds = await VoiAsync<INgayLeService, IReadOnlyList<NgayLeDto>>(host, s => s.DanhSachAsync(2026));
        Assert.True(ds.Single().DaChot);
    }

    [Fact]
    public async Task Dinh_muc_phep_12_den_16_va_ghi_de_nhan_vien()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ds = await VoiAsync<IDinhMucPhepService, IReadOnlyList<DinhMucPhepDto>>(host, s => s.DanhSachAsync());
        Assert.All(ds, d => Assert.Equal(12, d.SoNgayPhepNamCoBan));
        var cd = ds.First(d => d.Ma != "LT-NV");

        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() =>
            VoiAsync<IDinhMucPhepService, DinhMucPhepDto>(host, s => s.CapNhatChucDanhAsync(cd.ChucDanhId, 17))));
        var moi = await VoiAsync<IDinhMucPhepService, DinhMucPhepDto>(host, s => s.CapNhatChucDanhAsync(cd.ChucDanhId, 14));
        Assert.Equal(14, moi.SoNgayPhepNamCoBan);

        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var rieng = await VoiAsync<IDinhMucPhepService, DinhMucPhepNhanVienDto>(host, s => s.CapNhatNhanVienAsync(nv.Id, 16));
        Assert.Equal((12, 16), (rieng.SoNgayTheoChucDanh, rieng.SoNgayPhepNamRieng!.Value));
        var bo = await VoiAsync<IDinhMucPhepService, DinhMucPhepNhanVienDto>(host, s => s.CapNhatNhanVienAsync(nv.Id, null));
        Assert.Null(bo.SoNgayPhepNamRieng);
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(() =>
            VoiAsync<IDinhMucPhepService, DinhMucPhepNhanVienDto>(host, s => s.CapNhatNhanVienAsync(nv.Id, 11))));
    }
}
