using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.Luong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.ChamCongMau;
using static HotelHR.Tests.Common.LuongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B6A – import biến động: tất cả hoặc không, kiểm tra trước, cảnh báo trùng, sai mẫu (module-6/07 TC-BD-IMP).</summary>
public class ImportBienDongLuongServiceTests
{
    internal static TepBienDong Tep(params string[][] dong)
    {
        var bytes = XlsxDonGian.Tao("BienDong", ImportBienDongLuongService.TieuDe, dong);
        return new TepBienDong("bien-dong.xlsx", bytes.Length, new MemoryStream(bytes));
    }

    internal static Task<KetQuaImportBienDongDto> ImportAsync(SqliteTestHost host, int ky, TepBienDong tep, bool thu = false) =>
        GoiAsync<IImportBienDongLuongService, KetQuaImportBienDongDto>(host, s => s.ImportAsync(ky, tep, thu));

    internal static async Task<(SqliteTestHost, int Ky, string MaNv)> DungAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var nv = await NhanVienCoHopDongAsync(host);
        return (host, await KyAsync(host, 2026, 12), nv.MaNhanVien);
    }

    [Fact]
    public async Task TC_IMP_01_hop_le_ghi_tat_ca_nguon_import()
    {
        var (host, ky, ma) = await DungAsync();
        await using var _ = host;
        await KyAsync(host, 2026, 10, TrangThaiKyLuong.DaKhoa);

        var kq = await ImportAsync(host, ky, Tep([ma, "thuong", "1000000", "Tết", ""], [ma, "TRUY_LINH", "250000", "", "10/2026"]));

        Assert.Equal((2, 2, true), (kq.SoDong, kq.SoDongHopLe, kq.DaGhi));
        Assert.Empty(kq.Loi);
        var ds = await DbAsync(host, db => db.BienDongLuong.AsNoTracking().ToListAsync());
        Assert.Equal(2, ds.Count);
        Assert.All(ds, b => Assert.Equal(NguonBienDong.ImportExcel, b.Nguon));
    }

    [Fact]
    public async Task TC_IMP_02_co_loi_khong_ghi_dong_nao()
    {
        var (host, ky, ma) = await DungAsync();
        await using var _ = host;

        var kq = await ImportAsync(host, ky, Tep([ma, "THUONG", "1000000", "", ""], ["KHONGCO", "LUONG_TG", "abc", "", ""],
            [ma, "TRUY_THU", "5000", "", "13/2026"]));

        Assert.False(kq.DaGhi);
        Assert.Equal(1, kq.SoDongHopLe);
        Assert.Contains(new LoiDongImportDto(3, "MaNhanVien", MaLoiLuong.DongNhanVienKhongTonTai), kq.Loi);
        Assert.Contains(new LoiDongImportDto(3, "MaKhoan", MaLoiLuong.KhoanKhongNhapTay), kq.Loi);
        Assert.Contains(new LoiDongImportDto(3, "SoTien", MaLoiLuong.SoTienKhongHopLe), kq.Loi);
        Assert.Contains(new LoiDongImportDto(4, "KyGoc", MaLoiLuong.ThieuKyGoc), kq.Loi);
        Assert.Equal(0, await DbAsync(host, db => db.BienDongLuong.CountAsync()));
    }

    [Fact]
    public async Task TC_IMP_03_kiem_tra_truoc_khong_ghi_va_canh_bao_trung()
    {
        var (host, ky, ma) = await DungAsync();
        await using var _ = host;

        var thu = await ImportAsync(host, ky, Tep([ma, "THUONG", "500000", "", ""], [ma, "THUONG", "500000", "", ""]), thu: true);
        Assert.Equal((2, false), (thu.SoDongHopLe, thu.DaGhi));
        Assert.Equal(new LoiDongImportDto(3, null, MaLoiLuong.DongTrung), Assert.Single(thu.CanhBao));
        Assert.Equal(0, await DbAsync(host, db => db.BienDongLuong.CountAsync()));

        await ImportAsync(host, ky, Tep([ma, "THUONG", "500000", "", ""]));
        var lan2 = await ImportAsync(host, ky, Tep([ma, "THUONG", "500000", "", ""]), thu: true);
        Assert.Equal(2, Assert.Single(lan2.CanhBao).Dong);
    }

    [Fact]
    public async Task TC_IMP_04_sai_mau_tep_hong_qua_dong_bang_da_trinh()
    {
        var (host, ky, ma) = await DungAsync();
        await using var _ = host;
        var sai = XlsxDonGian.Tao("X", ["Ma", "Khoan"], [new[] { "a", "b" }]);
        async Task<string> Loi(TepBienDong t) => (await Assert.ThrowsAsync<LoiNghiepVuException>(() => ImportAsync(host, ky, t))).Ma;

        Assert.Equal(MaLoiLuong.TepSaiMau, await Loi(new TepBienDong("a.xlsx", sai.Length, new MemoryStream(sai))));
        Assert.Equal(MaLoiLuong.TepKhongHopLe, await Loi(new TepBienDong("a.xlsx", 3, new MemoryStream([1, 2, 3]))));
        Assert.Equal(MaLoiLuong.TepKhongHopLe, await Loi(new TepBienDong("a.csv", 3, new MemoryStream([1, 2, 3]))));

        await DbAsync(host, async db =>
        {
            foreach (var t in db.ThamSoHeThong.Where(t => t.Ma == MaThamSo.LuongImportToiDaDong)) t.GiaTri = "1";
            return await db.SaveChangesAsync();
        });
        Assert.Equal(MaLoiLuong.TepQuaNhieuDong, await Loi(Tep([ma, "THUONG", "1", "", ""], [ma, "THUONG", "2", "", ""])));

        await BangLuongAsync(host, ky, TrangThaiBangLuong.DaDuyet);
        Assert.Equal(MaLoiLuong.BangLuongDaTrinh, await Loi(Tep([ma, "THUONG", "1", "", ""])));
    }
}
