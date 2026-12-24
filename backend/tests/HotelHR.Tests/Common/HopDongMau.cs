using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu & tiện ích test hợp đồng (3B) – dùng với <c>using static</c>.</summary>
public static class HopDongMau
{
    /// <summary>Ngày hiệu lực mặc định; đồng hồ host 17/12/2026 ⇒ số HĐ năm 2026.</summary>
    public static readonly DateOnly D = new(2027, 1, 1);

    /// <summary>Host đăng nhập HR: quản lý + xem + xem lương toàn KS.</summary>
    public static async Task<SqliteTestHost> TaoHostAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        await DangNhapAsync(host,
            (DanhSachQuyen.HopDongQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.HopDongXemLuong, PhamViDuLieu.ToanKhachSan));
        return host;
    }

    /// <summary>Lịch sử xử lý có FK tới NguoiDung ⇒ người dùng test phải là tài khoản thật (khuôn TuyenDungMau).</summary>
    public static async Task DangNhapAsync(
        SqliteTestHost host, params (string Ma, PhamViDuLieu PhamVi)[] quyen) =>
        await DangNhapAsync(host, "hr.test", null, quyen);

    public static async Task DangNhapAsync(
        SqliteTestHost host, string tenDangNhap, int? nhanVienId, params (string Ma, PhamViDuLieu PhamVi)[] quyen)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var id = await db.Users.Where(u => u.UserName == tenDangNhap).Select(u => (int?)u.Id).FirstOrDefaultAsync();
        if (id is null)
        {
            var u = new HotelHR.Infrastructure.Identity.NguoiDung
            {
                UserName = tenDangNhap, NormalizedUserName = tenDangNhap.ToUpperInvariant(), HoTen = tenDangNhap.ToUpperInvariant(),
                SecurityStamp = Guid.NewGuid().ToString(),
            };
            db.Users.Add(u);
            await db.SaveChangesAsync();
            id = u.Id;
        }
        host.CurrentUser.DangNhap(nhanVienId, quyen);
        host.CurrentUser.Id = id;
    }

    public static async Task<T> DungAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    public static Task<KetQuaLuuHopDongDto> TaoAsync(SqliteTestHost host, int nvId, ThongTinHopDongLenh lenh) =>
        DungAsync<IHopDongService, KetQuaLuuHopDongDto>(host, s => s.TaoAsync(nvId, lenh));

    public static async Task<string> LoiAsync(Func<Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac)).Ma;

    public static string Rv(HopDongDto hd) => DongThoi.MaHoa(hd.RowVersionGoc);

    public static ThongTinHopDongLenh Lenh(NhanVien nv, LoaiHopDong loai = LoaiHopDong.XacDinhThoiHan,
        DateOnly? hieuLuc = null, IReadOnlyList<PhuCapLenh>? phuCap = null, int? truoc = null)
    {
        var tu = hieuLuc ?? D;
        DateOnly? den = loai switch
        {
            LoaiHopDong.ThuViec => tu.AddDays(29),
            LoaiHopDong.KhongXacDinhThoiHan => null,
            _ => tu.AddMonths(12).AddDays(-1),
        };
        var thuViec = loai == LoaiHopDong.ThuViec; // thử việc 85% của 12.000.000 + 2.500.000 chính thức
        return new(loai, truoc, tu, tu, den, nv.ChucDanhId, nv.BoPhanId, null, HinhThucTraLuong.TheoThang,
            10_000_000m, 2_500_000m, thuViec ? 85m : null, thuViec ? 12_000_000m : null, thuViec ? 2_500_000m : null,
            10_000_000m, phuCap ?? [], "Hà Nội", null, null);
    }

    /// <summary>Thêm HĐ đã có ở trạng thái bất kỳ (bỏ qua quy trình) để dựng chuỗi lịch sử.</summary>
    public static async Task<int> ThemHopDongAsync(SqliteTestHost host, NhanVien nv, LoaiHopDong loai, DateOnly tu,
        DateOnly? den, TrangThaiHopDong tt, int? truoc = null, decimal coBan = 9_000_000m)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hd = new HopDong
        {
            SoHopDong = $"CU-{Guid.NewGuid():N}"[..20], NhanVienId = nv.Id, Loai = loai, NgayKy = tu, NgayHieuLuc = tu,
            NgayHetHan = den, ChucDanhId = nv.ChucDanhId, BoPhanId = nv.BoPhanId, LuongCoBan = coBan, LuongHieuQua = 1_000_000m,
            LuongDongBaoHiem = coBan, LuongChinhThucDuKien = loai == LoaiHopDong.ThuViec ? coBan : null, TrangThai = tt,
            LuongCoBanChinhThuc = loai == LoaiHopDong.ThuViec ? coBan : null,
            TyLeLuongThuViec = loai == LoaiHopDong.ThuViec ? 100m : null,
            HopDongTruocId = truoc,
        };
        var anCa = await db.LoaiPhuCap.Where(l => l.Ma == "AN_CA").Select(l => l.Id).SingleAsync();
        hd.PhuCap.Add(new HopDongPhuCap { LoaiPhuCapId = anCa, SoTien = 730_000m, NgayHieuLuc = tu });
        db.HopDong.Add(hd);
        await db.SaveChangesAsync();
        return hd.Id;
    }

    public static async Task<int> LoaiPhuCapAsync(SqliteTestHost host, string ma)
    {
        await using var scope = host.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().LoaiPhuCap
            .Where(l => l.Ma == ma).Select(l => l.Id).SingleAsync();
    }

    /// <summary>Phụ cấp gốc của HĐ qua service tra cứu (dữ liệu DataLoader).</summary>
    public static async Task<IReadOnlyList<HopDongPhuCapDto>> PhuCapAsync(SqliteTestHost host, int hopDongId) =>
        [.. (await DungAsync<IHopDongTruyVanService, ILookup<int, HopDongPhuCapDto>>(
            host, s => s.PhuCapTheoHopDongAsync([hopDongId])))[hopDongId]];
}
