using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.ChamCongMau;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu Module 6 (6A): kỳ lương, bảng lương, NV có HĐ hiệu lực, đăng nhập Kế toán.</summary>
public static class LuongMau
{
    public static Task<int> KyAsync(SqliteTestHost host, int nam, int thang, TrangThaiKyLuong tt = TrangThaiKyLuong.Mo) =>
        DbAsync(host, async db =>
        {
            var tu = new DateOnly(nam, thang, 1);
            var ky = new KyLuong { Nam = nam, Thang = thang, TuNgay = tu, DenNgay = tu.AddMonths(1).AddDays(-1), TrangThai = tt };
            db.KyLuong.Add(ky);
            await db.SaveChangesAsync();
            return ky.Id;
        });

    public static Task<int> BangLuongAsync(SqliteTestHost host, int kyLuongId, TrangThaiBangLuong tt = TrangThaiBangLuong.Nhap) =>
        DbAsync(host, async db =>
        {
            var b = new BangLuong { KyLuongId = kyLuongId, TrangThai = tt };
            db.BangLuong.Add(b);
            await db.SaveChangesAsync();
            return b.Id;
        });

    public static Task<int> KhoanIdAsync(SqliteTestHost host, string ma) =>
        DbAsync(host, db => db.KhoanLuong.Where(k => k.Ma == ma).Select(k => k.Id).SingleAsync());

    public static Task<bool> CanTinhLaiAsync(SqliteTestHost host, int bangLuongId) =>
        DbAsync(host, db => db.BangLuong.Where(b => b.Id == bangLuongId).Select(b => b.CanTinhLai).SingleAsync());

    /// <summary>NV FO-LT có HĐ hiệu lực từ 01/01/2026 (lương hiệu quả 1.000.000).</summary>
    public static async Task<NhanVien> NhanVienCoHopDongAsync(SqliteTestHost host, string hoTen = "NV lương")
    {
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", hoTen);
        await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.KhongXacDinhThoiHan, new DateOnly(2026, 1, 1), null, TrangThaiHopDong.HieuLuc);
        return nv;
    }

    /// <summary>Bảng công đã chốt của NV trong kỳ (6B – đầu vào engine).</summary>
    public static Task<int> BangCongAsync(SqliteTestHost host, int kyLuongId, NhanVien nv, decimal congChuan = 26m, decimal congThucTe = 26m) =>
        DbAsync(host, async db =>
        {
            var bc = new BangCong
            {
                KyLuongId = kyLuongId, NhanVienId = nv.Id, NhomLaoDong = nv.NhomLaoDong, TrangThai = TrangThaiBangCong.DaChot,
                CongChuan = congChuan, CongThucTe = congThucTe, GioLamThucTe = congThucTe * 8, BoPhanId = nv.BoPhanId,
            };
            db.BangCong.Add(bc);
            await db.SaveChangesAsync();
            return bc.Id;
        });

    /// <summary>Kế toán: toàn quyền bảng lương + sửa cấu hình lương.</summary>
    public static void DangNhapKeToan(this FakeCurrentUser user) =>
        user.DangNhap(null, (DanhSachQuyen.BangLuongXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.BangLuongTinh, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.CauHinhXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.CauHinhSuaLuong, PhamViDuLieu.ToanKhachSan));
}
