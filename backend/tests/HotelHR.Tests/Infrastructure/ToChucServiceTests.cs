using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2A.2 + B2A.3 – seed tổ chức mặc định, FR-TC-01…06, BR-04…07.</summary>
public class ToChucServiceTests
{
    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static Task<IReadOnlyList<BoPhanDto>> DsBoPhanAsync(SqliteTestHost host) =>
        VoiAsync<IBoPhanService, IReadOnlyList<BoPhanDto>>(host, s => s.DanhSachAsync(false));

    private static async Task<int> IdBoPhanAsync(SqliteTestHost host, string ma) =>
        (await DsBoPhanAsync(host)).Single(b => b.Ma == ma).Id;

    private static async Task<LoiNghiepVuException> LoiAsync(Func<Task> thaoTac) =>
        await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac);

    [Fact]
    public async Task Seed_23_bo_phan_9_khoi_27_chuc_danh_6_cap_bac_khong_vong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var dsBoPhan = await DsBoPhanAsync(host);
        var dsChucDanh = await VoiAsync<IChucDanhService, IReadOnlyList<ChucDanhDto>>(host, s => s.DanhSachAsync(null, false));
        var dsCapBac = await VoiAsync<ICapBacService, IReadOnlyList<CapBacDto>>(host, s => s.DanhSachAsync());

        Assert.Equal(23, dsBoPhan.Count);
        Assert.Equal(9, dsBoPhan.Count(b => b.BoPhanChaId is null));
        Assert.Equal(27, dsChucDanh.Count);
        Assert.Equal([1, 2, 3, 4, 5, 6], dsCapBac.Select(c => c.Bac));

        var bangCha = dsBoPhan.ToDictionary(b => b.Id, b => b.BoPhanChaId);
        Assert.All(dsBoPhan, b => Assert.True(CayBoPhan.ToTienVaChinhNo(b.Id, bangCha).Count <= 2)); // tối đa 2 cấp
        Assert.All(dsChucDanh, c => Assert.Contains(c.BoPhanId, bangCha.Keys));
        Assert.Equal(6, dsChucDanh.Single(c => c.Ma == "HK-NVB").SoNgayThuViecToiDa);
        Assert.Equal(60, dsChucDanh.Single(c => c.Ma == "BEP-EXE").SoNgayThuViecToiDa);
    }

    [Fact]
    public async Task Chuc_danh_cua_bo_phan_gom_chuc_danh_khoi_to_tien()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var bepNong = await IdBoPhanAsync(host, "BEP-NONG");
        var leTan = await IdBoPhanAsync(host, "FO-LT");
        var dsBepNong = await VoiAsync<IChucDanhService, IReadOnlyList<ChucDanhDto>>(host, s => s.DanhSachAsync(bepNong, true));

        Assert.Contains(dsBepNong, c => c.Ma == "BEP-COM");
        Assert.DoesNotContain(dsBepNong, c => c.Ma == "LT-NV");

        var commis = dsBepNong.Single(c => c.Ma == "BEP-COM").Id;
        await VoiAsync<IChucDanhService, bool>(host, async s => { await s.KiemTraThuocBoPhanAsync(commis, bepNong); return true; });
        var loi = await LoiAsync(() => VoiAsync<IChucDanhService, bool>(host,
            async s => { await s.KiemTraThuocBoPhanAsync(commis, leTan); return true; }));
        Assert.Equal("CHUC_DANH_KHONG_THUOC_BO_PHAN", loi.Ma);
    }

    [Fact]
    public async Task Bo_phan_khong_tao_vong_va_cha_phai_dang_hoat_dong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ds = await DsBoPhanAsync(host);
        var tienSanh = ds.Single(b => b.Ma == "FO");
        var leTan = ds.Single(b => b.Ma == "FO-LT");

        var vong = await LoiAsync(() => VoiAsync<IBoPhanService, BoPhanDto>(host, s => s.CapNhatAsync(new CapNhatBoPhanLenh(
            tienSanh.Id, "FO", "Tiền sảnh", leTan.Id, true, NhomLaoDong.XoayCa, true, tienSanh.RowVersion))));
        Assert.Equal("BO_PHAN_VONG_LAP", vong.Ma);

        var trungMa = await LoiAsync(() => VoiAsync<IBoPhanService, BoPhanDto>(host,
            s => s.TaoAsync(new TaoBoPhanLenh("FO-LT", "Trùng", null, false, NhomLaoDong.BO, false))));
        Assert.Equal("MA_BO_PHAN_DA_TON_TAI", trungMa.Ma);

        var moi = await VoiAsync<IBoPhanService, BoPhanDto>(host,
            s => s.TaoAsync(new TaoBoPhanLenh("SPA", "Spa", null, false, NhomLaoDong.XoayCa, true)));
        await VoiAsync<IBoPhanService, BoPhanDto>(host, s => s.NgungAsync(moi.Id, true));
        var chaNgung = await LoiAsync(() => VoiAsync<IBoPhanService, BoPhanDto>(host,
            s => s.TaoAsync(new TaoBoPhanLenh("SPA-MS", "Massage", moi.Id, false, NhomLaoDong.XoayCa, true))));
        Assert.Equal("BO_PHAN_CHA_NGUNG", chaNgung.Ma);
    }

    [Fact]
    public async Task Ngung_bo_phan_con_nhan_vien_hoac_con_bo_phan_con_bi_chan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var tienSanh = await IdBoPhanAsync(host, "FO");
        var tongDai = await IdBoPhanAsync(host, "FO-TD");
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.NhanVien.Add(new NhanVien
            {
                MaNhanVien = "NV000001", HoTen = "Nguyễn Văn A", NgaySinh = new DateOnly(1995, 5, 1),
                NgayVaoLam = new DateOnly(2026, 1, 5), BoPhanId = tongDai, ChucDanhId = 5, NhomLaoDong = NhomLaoDong.XoayCa,
            });
            await db.SaveChangesAsync();
        }

        Assert.Equal("BO_PHAN_CON_BO_PHAN_CON",
            (await LoiAsync(() => VoiAsync<IBoPhanService, BoPhanDto>(host, s => s.NgungAsync(tienSanh, true)))).Ma);
        Assert.Equal("BO_PHAN_CON_NHAN_VIEN",
            (await LoiAsync(() => VoiAsync<IBoPhanService, BoPhanDto>(host, s => s.NgungAsync(tongDai, true)))).Ma);
        Assert.Equal(1, (await DsBoPhanAsync(host)).Single(b => b.Id == tongDai).SoNhanVienDangLam);
    }

    [Fact]
    public async Task Cap_bac_kiem_tra_khung_luong_va_bac_duy_nhat()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DsQuyen.Add(new QuyenCuaToi(DanhSachQuyen.ToChucQuanLy, PhamViDuLieu.ToanKhachSan));

        Assert.Equal("KHUNG_LUONG_KHONG_HOP_LE", (await LoiAsync(() => VoiAsync<ICapBacService, CapBacDto>(host,
            s => s.TaoAsync(new TaoCapBacLenh("CB07", "Thử", 7, 10_000_000, 5_000_000, 0))))).Ma);
        Assert.Equal("BAC_DA_TON_TAI", (await LoiAsync(() => VoiAsync<ICapBacService, CapBacDto>(host,
            s => s.TaoAsync(new TaoCapBacLenh("CB07", "Thử", 1, 0, 0, 0))))).Ma);

        var moi = await VoiAsync<ICapBacService, CapBacDto>(host,
            s => s.TaoAsync(new TaoCapBacLenh("CB07", "Chuyên gia", 7, 20_000_000, 40_000_000, 1.5m)));
        Assert.True(moi.DaCauHinhKhung);
        Assert.Equal(40_000_000, moi.LuongToiDa);
    }

    [Theory]
    [InlineData(DanhSachQuyen.ToChucQuanLy, true)]
    [InlineData(DanhSachQuyen.BangLuongXem, true)]
    [InlineData(DanhSachQuyen.ToChucXem, false)]
    public async Task Khung_luong_bi_che_khi_khong_duoc_xem_luong(string quyen, bool thayLuong)
    {
        await using var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DsQuyen.Add(new QuyenCuaToi(DanhSachQuyen.ToChucQuanLy, PhamViDuLieu.ToanKhachSan));
        await VoiAsync<ICapBacService, CapBacDto>(host,
            s => s.TaoAsync(new TaoCapBacLenh("CB07", "Chuyên gia", 7, 20_000_000, 40_000_000, 1.5m)));

        host.CurrentUser.DsQuyen.Clear();
        host.CurrentUser.DsQuyen.Add(new QuyenCuaToi(quyen, PhamViDuLieu.ToanKhachSan));
        var cb = (await VoiAsync<ICapBacService, IReadOnlyList<CapBacDto>>(host, s => s.DanhSachAsync())).Single(c => c.Bac == 7);

        Assert.Equal(thayLuong ? 40_000_000 : 0, cb.LuongToiDa);
        Assert.Equal(thayLuong, cb.DaCauHinhKhung);
    }
}
