using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dựng phiếu nhu cầu / hồ sơ tuyển dụng mẫu trực tiếp trong DB test (cần seed mặc định).</summary>
public static class TuyenDungMau
{
    private static int _so;

    public static async Task<PhieuNhuCauTuyenDung> ThemPhieuAsync(
        AppDbContext db, string maBoPhan = "FO-LT", string maChucDanh = "LT-NV",
        TrangThaiPhieuNhuCau trangThai = TrangThaiPhieuNhuCau.DangTuyen, int soLuong = 2,
        Action<PhieuNhuCauTuyenDung>? tuyChinh = null)
    {
        var so = Interlocked.Increment(ref _so);
        var p = new PhieuNhuCauTuyenDung
        {
            SoPhieu = $"YCTD-T-{so:D4}",
            NgayLap = new DateOnly(2026, 12, 1),
            NguoiDeXuatId = await db.Users.Select(u => u.Id).FirstAsync(),
            BoPhanId = await db.BoPhan.Where(b => b.Ma == maBoPhan).Select(b => b.Id).SingleAsync(),
            ChucDanhId = await db.ChucDanh.Where(c => c.Ma == maChucDanh).Select(c => c.Id).SingleAsync(),
            SoLuong = soLuong,
            LoaiHinhLamViec = LoaiHinhLamViec.ToanThoiGian,
            NhomLaoDong = NhomLaoDong.XoayCa,
            LyDo = LyDoTuyenDung.BoSungNhanLuc,
            MoTaCongViec = "Đón tiếp khách, làm thủ tục nhận/trả phòng.",
            NgayCanCo = new DateOnly(2027, 1, 15),
            TrangThai = trangThai,
        };
        tuyChinh?.Invoke(p);
        db.PhieuNhuCauTuyenDung.Add(p);
        await db.SaveChangesAsync();
        return p;
    }

    public static async Task<HoSoTuyenDung> ThemHoSoAsync(
        AppDbContext db, int phieuId, TrangThaiHoSoTuyenDung trangThai = TrangThaiHoSoTuyenDung.Moi,
        Action<HoSoTuyenDung>? tuyChinh = null)
    {
        var so = Interlocked.Increment(ref _so);
        var h = new HoSoTuyenDung
        {
            MaHoSo = $"UT{so:D6}",
            PhieuNhuCauTuyenDungId = phieuId,
            NgayNop = new DateOnly(2026, 12, 5),
            NguonUngTuyenId = await DanhMucAsync(db, MaLoaiDanhMuc.NguonTuyenDung, "WEBSITE"),
            DongYXuLyDuLieu = true,
            NgayDongY = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc),
            HoTen = "Trần Thị Bình",
            TenKhongDau = "tran thi binh",
            NgaySinh = new DateOnly(2000, 3, 4),
            SoDienThoai = $"09{so:D8}",
            TrangThai = trangThai,
        };
        tuyChinh?.Invoke(h);
        db.HoSoTuyenDung.Add(h);
        await db.SaveChangesAsync();
        return h;
    }

    public static Task<int> DanhMucAsync(AppDbContext db, string maLoai, string ma) =>
        db.DanhMuc.Where(d => d.LoaiDanhMuc.Ma == maLoai && d.Ma == ma).Select(d => d.Id).SingleAsync();
}

/// <summary>Đăng nhập giả lập theo ma trận quyền tuyển dụng mặc định (03 §4.3) – mỗi vai trò một NguoiDung thật (FK).</summary>
public static class VaiTroTuyenDung
{
    private static readonly (string Ma, PhamViDuLieu PhamVi)[] Tbp =
    [
        (DanhSachQuyen.TuyenDungXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.TuyenDungDeXuat, PhamViDuLieu.BoPhan),
        (DanhSachQuyen.NhanVienXem, PhamViDuLieu.BoPhan),
    ];

    private static readonly (string Ma, PhamViDuLieu PhamVi)[] Hr =
    [
        (DanhSachQuyen.TuyenDungXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.TuyenDungDeXuat, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.TuyenDungQuanLy, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.QuyetDinhQuanLy, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.QuyetDinhXem, PhamViDuLieu.ToanKhachSan),
    ];

    private static readonly (string Ma, PhamViDuLieu PhamVi)[] Gm =
    [
        (DanhSachQuyen.TuyenDungXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.TuyenDungDuyet, PhamViDuLieu.ToanKhachSan),
    ];

    public static Task DangNhapTbpAsync(this SqliteTestHost host, int nhanVienId) => DangNhapAsync(host, "tbp.td", nhanVienId, Tbp);
    public static Task DangNhapHrAsync(this SqliteTestHost host) => DangNhapAsync(host, "hr.td", null, Hr);
    public static Task DangNhapGmAsync(this SqliteTestHost host) => DangNhapAsync(host, "gm.td", null, Gm);

    /// <summary>Người dùng chỉ có quyền đăng nhập (vd. người phỏng vấn) liên kết NV.</summary>
    public static Task DangNhapNhanVienAsync(this SqliteTestHost host, string ten, int nhanVienId) =>
        DangNhapAsync(host, ten, nhanVienId, []);

    private static async Task DangNhapAsync(
        SqliteTestHost host, string ten, int? nhanVienId, (string Ma, PhamViDuLieu PhamVi)[] quyen)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var id = await db.Users.Where(u => u.UserName == ten).Select(u => (int?)u.Id).FirstOrDefaultAsync();
        if (id is null)
        {
            var u = new HotelHR.Infrastructure.Identity.NguoiDung
            {
                UserName = ten, NormalizedUserName = ten.ToUpperInvariant(), HoTen = ten.ToUpperInvariant(),
                SecurityStamp = Guid.NewGuid().ToString(),
            };
            db.Users.Add(u);
            await db.SaveChangesAsync();
            id = u.Id;
        }
        host.CurrentUser.DangNhap(nhanVienId, quyen);
        host.CurrentUser.Id = id;
        host.CurrentUser.TenDangNhap = ten;
    }
}
