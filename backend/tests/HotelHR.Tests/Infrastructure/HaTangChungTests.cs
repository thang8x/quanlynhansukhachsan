using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.LuuTru;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2A.4 – sinh mã (D7), tham số theo ngày hiệu lực, kiểm tra & lưu trữ tệp (D5, BR-11).</summary>
public class HaTangChungTests
{
    private static IQueryable<string> MaBoPhan(AppDbContext db) => db.BoPhan.IgnoreQueryFilters().Select(b => b.Ma);

    [Fact]
    public async Task Sinh_ma_lien_tiep_khong_tai_su_dung_ma_da_xoa_mem()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var maTuSinh = scope.ServiceProvider.GetRequiredService<IMaTuSinhService>();

        Assert.Equal("TS001", await maTuSinh.SinhMaTiepTheoAsync(MaBoPhan(db), "TS", 3));

        db.BoPhan.Add(new BoPhan { Ma = "TS007", Ten = "Đã xóa", DaXoa = true });
        db.BoPhan.Add(new BoPhan { Ma = "TS0099", Ten = "Khác độ dài – bỏ qua" });
        await db.SaveChangesAsync();
        Assert.Equal("TS008", await maTuSinh.SinhMaTiepTheoAsync(MaBoPhan(db), "TS", 3));
    }

    [Fact]
    public async Task Hai_nguoi_lay_cung_ma_nguoi_sau_tu_sinh_lai_khi_luu()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var s1 = host.CreateScope();
        await using var s2 = host.CreateScope();
        var db1 = s1.ServiceProvider.GetRequiredService<AppDbContext>();
        var db2 = s2.ServiceProvider.GetRequiredService<AppDbContext>();
        var sinh1 = s1.ServiceProvider.GetRequiredService<IMaTuSinhService>();
        var sinh2 = s2.ServiceProvider.GetRequiredService<IMaTuSinhService>();

        // Người 2 đã lấy mã TS001 trước khi người 1 lưu (mô phỏng chạy song song).
        var maCu = await sinh2.SinhMaTiepTheoAsync(MaBoPhan(db2), "TS", 3);

        var bp1 = new BoPhan { Ma = "", Ten = "Một" };
        db1.BoPhan.Add(bp1);
        await sinh1.LuuVoiMaTuSinhAsync(async ct => bp1.Ma = await sinh1.SinhMaTiepTheoAsync(MaBoPhan(db1), "TS", 3, ct));

        var bp2 = new BoPhan { Ma = "", Ten = "Hai" };
        db2.BoPhan.Add(bp2);
        var soLan = 0;
        await sinh2.LuuVoiMaTuSinhAsync(async ct =>
        {
            soLan++;
            bp2.Ma = soLan == 1 ? maCu : await sinh2.SinhMaTiepTheoAsync(MaBoPhan(db2), "TS", 3, ct);
        });

        Assert.Equal("TS001", bp1.Ma);
        Assert.Equal(2, soLan);
        Assert.Equal("TS002", bp2.Ma);
    }

    [Fact]
    public async Task Tham_so_lay_theo_ngay_hieu_luc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.ThamSoHeThong.Add(new ThamSoHeThong
            {
                Ma = MaThamSo.TepDungLuongMB, GiaTri = "20", NgayHieuLuc = new DateOnly(2027, 1, 1),
            });
            await db.SaveChangesAsync();
        }

        await using var s = host.CreateScope();
        var thamSo = s.ServiceProvider.GetRequiredService<IThamSoService>();
        Assert.Equal(10, await thamSo.LaySoNguyenAsync(MaThamSo.TepDungLuongMB)); // hôm nay = 2026-12-17 (FakeTimeProvider)
        Assert.Equal(20, await thamSo.LaySoNguyenAsync(MaThamSo.TepDungLuongMB, new DateOnly(2027, 3, 1)));
        Assert.Null(await thamSo.LayGiaTriAsync(MaThamSo.TepDungLuongMB, new DateOnly(2025, 12, 31)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => thamSo.LaySoNguyenAsync("KHONG_CO"));
        Assert.Equal(["pdf", "jpg", "jpeg", "png", "docx", "xlsx"], await thamSo.LayDanhSachAsync(MaThamSo.TepDuoiChoPhep));
    }

    [Theory]
    [InlineData("cv.PDF", 1, false, null)]
    [InlineData("hop-dong.docx", 10, false, null)]
    [InlineData("virus.exe", 1, false, "TEP_SAI_DINH_DANG")]
    [InlineData("khong-duoi", 1, false, "TEP_SAI_DINH_DANG")]
    [InlineData("scan.pdf", 11, false, "TEP_VUOT_DUNG_LUONG")]
    [InlineData("anh.png", 2, true, null)]
    [InlineData("anh.pdf", 1, true, "TEP_SAI_DINH_DANG")]
    [InlineData("anh.jpg", 3, true, "TEP_VUOT_DUNG_LUONG")]
    public async Task Kiem_tra_tep_theo_tham_so(string tenFile, int soMB, bool laAnh, string? maLoi)
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var s = host.CreateScope();
        var kiemTra = s.ServiceProvider.GetRequiredService<IKiemTraTepService>();

        var thucHien = () => kiemTra.KiemTraAsync(tenFile, soMB * 1024L * 1024, laAnh);
        if (maLoi is null)
            await thucHien();
        else
            Assert.Equal(maLoi, (await Assert.ThrowsAsync<LoiNghiepVuException>(thucHien)).Ma);
    }

    [Fact]
    public async Task Luu_tru_cuc_bo_luu_doc_xoa_va_chan_path_traversal()
    {
        var goc = Path.Combine(Path.GetTempPath(), "hotelhr-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var luuTru = new LuuTruTepCucBo(
                Options.Create(new LuuTruTepOptions { ThuMucGoc = goc }),
                new FakeTimeProvider(new DateTimeOffset(2026, 12, 17, 8, 0, 0, TimeSpan.Zero)));

            var duongDan = await luuTru.LuuAsync("tai-lieu", "Bằng cấp.PDF", new MemoryStream([1, 2, 3]));
            Assert.Matches("^tai-lieu/2026/12/[0-9a-f]{32}\\.pdf$", duongDan);

            await using (var doc = await luuTru.MoDocAsync(duongDan))
            {
                Assert.NotNull(doc);
                var ms = new MemoryStream();
                await doc.CopyToAsync(ms);
                Assert.Equal([1, 2, 3], ms.ToArray());
            }

            await luuTru.XoaAsync(duongDan);
            Assert.Null(await luuTru.MoDocAsync(duongDan));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => luuTru.MoDocAsync("../../windows/win.ini"));
            await Assert.ThrowsAsync<ArgumentException>(() => luuTru.LuuAsync("../ngoai", "a.pdf", new MemoryStream()));
        }
        finally
        {
            if (Directory.Exists(goc)) Directory.Delete(goc, recursive: true);
        }
    }

    [Fact]
    public async Task Seed_bu_ten_khong_dau_cho_nhan_vien_cu()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.NhanVien.Add(new NhanVien
            {
                MaNhanVien = "NV000001", HoTen = "Nguyễn Đức Ánh", NgaySinh = new DateOnly(1995, 5, 1),
                NgayVaoLam = new DateOnly(2026, 1, 5), BoPhanId = 2, ChucDanhId = 1, NhomLaoDong = NhomLaoDong.XoayCa,
            });
            await db.SaveChangesAsync();
            await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync();
        }

        await using var s = host.CreateScope();
        var nv = await s.ServiceProvider.GetRequiredService<AppDbContext>().NhanVien.SingleAsync();
        Assert.Equal("nguyen duc anh", nv.TenKhongDau);
    }
}
