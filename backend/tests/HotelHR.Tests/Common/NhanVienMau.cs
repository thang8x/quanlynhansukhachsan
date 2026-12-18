using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dựng hồ sơ nhân viên mẫu trực tiếp trong DB test (trên tổ chức seed mặc định).</summary>
public static class NhanVienMau
{
    private static int _soThuTu;

    /// <summary>Thêm NV vào bộ phận <paramref name="maBoPhan"/> với chức danh <paramref name="maChucDanh"/>.</summary>
    public static async Task<NhanVien> ThemAsync(
        AppDbContext db, string maBoPhan, string maChucDanh, string hoTen = "Nguyễn Văn An",
        Action<NhanVien>? tuyChinh = null)
    {
        var boPhanId = await db.BoPhan.Where(b => b.Ma == maBoPhan).Select(b => b.Id).SingleAsync();
        var chucDanhId = await db.ChucDanh.Where(c => c.Ma == maChucDanh).Select(c => c.Id).SingleAsync();
        var so = Interlocked.Increment(ref _soThuTu);
        var nv = new NhanVien
        {
            MaNhanVien = $"T{so:D6}",
            HoTen = hoTen,
            TenKhongDau = HotelHR.Application.Common.ChuoiTiengViet.TaoKhoaTimKiem(hoTen),
            GioiTinh = GioiTinh.Nam,
            NgaySinh = new DateOnly(1995, 5, 10),
            BoPhanId = boPhanId,
            ChucDanhId = chucDanhId,
            NgayVaoLam = new DateOnly(2024, 1, 2),
            NhomLaoDong = NhomLaoDong.XoayCa,
            TrangThai = TrangThaiNhanVien.ChinhThuc,
            SoDienThoai = "0901234567",
        };
        tuyChinh?.Invoke(nv);
        db.NhanVien.Add(nv);
        await db.SaveChangesAsync();
        return nv;
    }

    /// <summary>Dùng trong scope riêng của host test.</summary>
    public static async Task<NhanVien> ThemAsync(
        SqliteTestHost host, string maBoPhan, string maChucDanh, string hoTen = "Nguyễn Văn An",
        Action<NhanVien>? tuyChinh = null)
    {
        await using var scope = host.CreateScope();
        return await ThemAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), maBoPhan, maChucDanh, hoTen, tuyChinh);
    }

    /// <summary>Đặt người dùng giả lập có một quyền với phạm vi và hồ sơ liên kết.</summary>
    public static void DangNhap(this FakeCurrentUser user, int? nhanVienId, params (string Ma, PhamViDuLieu PhamVi)[] quyen)
    {
        user.Id = 99;
        user.TenDangNhap = "test.user";
        user.NhanVienId = nhanVienId;
        user.DsQuyen.Clear();
        user.DsQuyen.AddRange(quyen.Select(q => new QuyenCuaToi(q.Ma, q.PhamVi)));
    }
}
