using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.ChamCongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B5C.1 – import log chấm công: tệp hợp lệ / có lỗi / ghi đè theo NV + ngày, sai mẫu, phạm vi (module-5/02 §9).</summary>
public class ImportChamCongServiceTests
{
    private static async Task<(SqliteTestHost Host, NhanVien Nv, int CaS)> DungAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "NV import");
        var caS = await CaAsync(host, "S", 6, 14);
        host.CurrentUser.DangNhap(null, (DanhSachQuyen.ChamCongImport, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.ChamCongXem, PhamViDuLieu.ToanKhachSan));
        return (host, nv, caS);
    }

    private static TepChamCong Tep(params string[][] dong)
    {
        var bytes = XlsxDonGian.Tao("ChamCong", KiemTraDongChamCong.TieuDe, dong);
        return new TepChamCong("cham-cong.xlsx", bytes.Length, new MemoryStream(bytes));
    }

    private static Task<LichSuImportDto> ImportAsync(SqliteTestHost host, TepChamCong tep) =>
        GoiAsync<IImportChamCongService, LichSuImportDto>(host, s => s.ImportAsync(tep));

    [Fact]
    public async Task TC_IMP_01_hop_le_ghi_log_va_tinh_ngay_cong()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _ = host;
        await LichAsync(host, nv.Id, Ngay, caS);

        var kq = await ImportAsync(host, Tep([nv.MaNhanVien, "14/12/2026", "05:58", "14:03"]));

        Assert.Equal((1, 0), (kq.SoDongHopLe, kq.SoDongLoi));
        var log = await DbAsync(host, db => db.LogChamCong.AsNoTracking().Where(l => l.NhanVienId == nv.Id).ToListAsync());
        Assert.Equal(2, log.Count);
        Assert.All(log, l => Assert.Equal((NguonChamCong.ImportExcel, kq.Id, (DateOnly?)Ngay), (l.Nguon, l.LichSuImportId!.Value, l.NgayGhiNhan)));
        var nc = await DbAsync(host, db => db.NgayCong.AsNoTracking().SingleAsync(n => n.NhanVienId == nv.Id));
        Assert.Equal(TrangThaiNgayCong.DuCong, nc.TrangThai);
    }

    [Fact]
    public async Task TC_IMP_02_dong_loi_van_luu_lich_su_va_dong_hop_le()
    {
        var (host, nv, _) = await DungAsync();
        await using var _h = host;

        var kq = await ImportAsync(host, Tep([nv.MaNhanVien, "14/12/2026", "06:00", "14:00"], ["KHONGCO", "14/12/2026", "06:00", "14:00"]));

        Assert.Equal((1, 1), (kq.SoDongHopLe, kq.SoDongLoi));
        Assert.Equal(new LoiDongImportDto(3, "A", "L01"), Assert.Single(kq.Loi));
        var ct = await GoiAsync<IImportChamCongService, LichSuImportDto?>(host, s => s.ChiTietLichSuAsync(kq.Id));
        Assert.Equal("L01", Assert.Single(ct!.Loi).Ma);
        var ds = await GoiAsync<IImportChamCongService, IReadOnlyList<LichSuImportDto>>(host,
            s => s.DanhSachLichSuAsync(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31)));
        Assert.Single(ds);
    }

    [Fact]
    public async Task TC_IMP_03_import_lai_ghi_de_log_cung_nv_ngay_giu_nhap_tay()
    {
        var (host, nv, caS) = await DungAsync();
        await using var _h = host;
        await LichAsync(host, nv.Id, Ngay, caS);
        await LogAsync(host, nv.Id, Ngay, NguonChamCong.NhapTay, (13, 0, 0));
        await ImportAsync(host, Tep([nv.MaNhanVien, "14/12/2026", "06:30", "14:00"]));

        var lan2 = await ImportAsync(host, Tep([nv.MaNhanVien, "14/12/2026", "06:00", "14:00"]));

        var log = await DbAsync(host, db => db.LogChamCong.AsNoTracking().Where(l => l.NhanVienId == nv.Id).ToListAsync());
        Assert.Equal(3, log.Count);
        Assert.Equal(2, log.Count(l => l.LichSuImportId == lan2.Id));
        Assert.Single(log, l => l.Nguon == NguonChamCong.NhapTay);
    }

    [Fact]
    public async Task TC_IMP_04_sai_tieu_de_qua_dong_tep_hong()
    {
        var (host, _, _) = await DungAsync();
        await using var _h = host;
        var sai = XlsxDonGian.Tao("X", ["Mã", "Ngày"], [new[] { "a", "b" }]);

        Assert.Equal(MaLoiChamCong.TepSaiMau, (await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            ImportAsync(host, new TepChamCong("a.xlsx", sai.Length, new MemoryStream(sai))))).Ma);
        Assert.Equal(MaLoiChamCong.TepKhongHopLe, (await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            ImportAsync(host, new TepChamCong("a.xlsx", 3, new MemoryStream([1, 2, 3]))))).Ma);
        Assert.Equal(MaLoiChamCong.TepKhongHopLe, (await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            ImportAsync(host, new TepChamCong("a.csv", 3, new MemoryStream([1, 2, 3]))))).Ma);

        await DbAsync(host, async db =>
        {
            (await db.ThamSoHeThong.FirstAsync(t => t.Ma == MaThamSo.CcImportToiDaDong)).GiaTri = "1";
            return await db.SaveChangesAsync();
        });
        Assert.Equal(MaLoiChamCong.TepQuaNhieuDong, (await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            ImportAsync(host, Tep(["A", "14/12/2026", "06:00", ""], ["B", "14/12/2026", "06:00", ""])))).Ma);
    }

    [Fact]
    public async Task TC_IMP_05_lich_su_chi_toan_khach_san()
    {
        var (host, _, _) = await DungAsync();
        await using var _h = host;
        host.CurrentUser.DangNhap(null, (DanhSachQuyen.ChamCongXem, PhamViDuLieu.BoPhan));

        var ma = (await Assert.ThrowsAsync<LoiNghiepVuException>(() => GoiAsync<IImportChamCongService, IReadOnlyList<LichSuImportDto>>(host,
            s => s.DanhSachLichSuAsync(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31))))).Ma;
        Assert.Equal("KHONG_DU_QUYEN", ma);
    }
}
