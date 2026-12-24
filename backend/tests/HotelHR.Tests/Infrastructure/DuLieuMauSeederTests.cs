using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Application.Services.HopDongLaoDong.LuongApDung;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Jobs;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B3F.1 – seed dữ liệu mẫu: chỉ khi bật cờ + không Production, chạy lặp không nhân bản, dữ liệu nhất quán.</summary>
public class DuLieuMauSeederTests
{
    private static Task<SqliteTestHost> HostAsync(bool batCo = true)
    {
        var cfg = TaiKhoanDemo.CauHinh();
        cfg["Seed:DuLieuMau"] = batCo.ToString();
        return SqliteTestHost.CreateAsync(cauHinhThem: cfg); // lần seed khởi tạo: choPhepDuLieuMau = false
    }

    private static async Task SeedAsync(SqliteTestHost host, bool choPhep = true)
    {
        await using var scope = host.CreateScope();
        await scope.ServiceProvider.GetRequiredService<DbInitializer>().SeedAsync(choPhep);
    }

    private static async Task<T> DocAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static Task<int> SoNvMauAsync(SqliteTestHost host) =>
        DocAsync(host, db => db.NhanVien.IgnoreQueryFilters().CountAsync(n => n.MaNhanVien.StartsWith("DEMO")));

    [Fact]
    public async Task Production_hoac_tat_co_thi_khong_ghi_du_lieu_mau()
    {
        await using var host = await HostAsync();
        await SeedAsync(host, choPhep: false); // như Production
        Assert.Equal(0, await SoNvMauAsync(host));

        await using var tat = await HostAsync(batCo: false);
        await SeedAsync(tat);
        Assert.Equal(0, await SoNvMauAsync(tat));
        Assert.Equal(0, await DocAsync(tat, db => db.MauVanBan.CountAsync()));
    }

    [Fact]
    public async Task Seed_hai_lan_khong_nhan_ban_va_gan_tai_khoan_demo()
    {
        await using var host = await HostAsync();
        await SeedAsync(host);
        await SeedAsync(host);

        Assert.Equal(10, await SoNvMauAsync(host));
        Assert.Equal(11, await DocAsync(host, db => db.HopDong.CountAsync(h => h.SoHopDong.StartsWith("DEMO"))));
        Assert.Equal(2, await DocAsync(host, db => db.PhuLucHopDong.CountAsync()));
        Assert.Equal(2, await DocAsync(host, db => db.NguoiKyDaiDien.CountAsync()));
        Assert.Equal(4, await DocAsync(host, db => db.MauVanBan.CountAsync(m => m.DangHoatDong && m.LaMacDinh)));
        Assert.False(string.IsNullOrWhiteSpace(await DocAsync(host, db => db.ThongTinDonVi.Select(d => d.TenPhapNhan).SingleAsync())));

        var lienKet = await DocAsync(host, db => db.Users.Where(u => u.UserName == "nv.demo" || u.UserName == "tbp.demo")
            .Select(u => new { u.UserName, Ma = db.NhanVien.Where(n => n.Id == u.NhanVienId).Select(n => n.MaNhanVien).FirstOrDefault() })
            .ToDictionaryAsync(x => x.UserName!, x => x.Ma));
        Assert.Equal(("DEMO01", "DEMO07"), (lienKet["nv.demo"], lienKet["tbp.demo"]));
    }

    [Fact]
    public async Task Du_lieu_mau_nhat_quan_voi_nghiep_vu()
    {
        await using var host = await HostAsync();
        await SeedAsync(host);

        // Không có HĐ nào đến hạn kích hoạt / hết hạn ⇒ trạng thái seed khớp ngày tương đối.
        Assert.Equal(new KetQuaKichHoatLoDto(0, 0),
            await HopDongHangNgayJob.ChayAsync(host.Services.GetRequiredService<IServiceScopeFactory>(), default));
        Assert.Equal(0, await DocAsync(host, db => db.BienDongBaoHiem.CountAsync()));

        // Mỗi NV tối đa một HĐ hiệu lực; NV nghỉ việc không còn HĐ hiệu lực.
        var hieuLuc = await DocAsync(host, db => db.HopDong.Where(h => h.TrangThai == TrangThaiHopDong.HieuLuc)
            .GroupBy(h => h.NhanVienId).Select(g => g.Count()).ToListAsync());
        Assert.All(hieuLuc, n => Assert.Equal(1, n));

        // Thử việc mẫu không vượt thời hạn tối đa theo trình độ chức danh (cùng quy tắc form lập / sửa HĐ).
        var thuViec = await DocAsync(host, db => db.HopDong.Where(h => h.Loai == LoaiHopDong.ThuViec)
            .Select(h => new { h.SoHopDong, h.NgayHieuLuc, Den = h.NgayHetHan!.Value, h.ChucDanh.TrinhDoYeuCau }).ToListAsync());
        Assert.NotEmpty(thuViec);
        Assert.All(thuViec, h => Assert.True(
            KiemTraHopDong.SoNgayLich(h.NgayHieuLuc, h.Den) <= HotelHR.Domain.Common.ThoiHanThuViec.SoNgayToiDa(h.TrinhDoYeuCau),
            h.SoHopDong));

        // Phụ lục tăng lương có hiệu lực trong lương áp dụng (dòng thời gian lương – E2E-35).
        var nv4 = await DocAsync(host, db => db.NhanVien.Where(n => n.MaNhanVien == "DEMO04").Select(n => n.Id).SingleAsync());
        await using var scope = host.CreateScope();
        var luong = await scope.ServiceProvider.GetRequiredService<ILuongApDungService>()
            .TinhTheoNgayAsync(nv4, new DateOnly(2026, 12, 17));
        Assert.Equal(7_800_000m, luong!.LuongCoBan);
    }
}
