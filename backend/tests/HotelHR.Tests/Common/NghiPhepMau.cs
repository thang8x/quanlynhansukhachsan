using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu Module 4: ngày lễ, kỳ đã chốt, khai báo ngày nghỉ tuần (ghi thẳng DB test).</summary>
public static class NghiPhepMau
{
    public static Task ThemNgayLeAsync(SqliteTestHost host, DateOnly ngay, LoaiNgayLe loai = LoaiNgayLe.TheoLuat,
        string ten = "Ngày lễ thử") =>
        GhiAsync(host, db => db.NgayLe.Add(new NgayLe { Ngay = ngay, Ten = ten, Loai = loai }));

    /// <summary>Kỳ tháng <paramref name="thang"/> ở trạng thái đã chốt công.</summary>
    public static Task ChotKyAsync(SqliteTestHost host, int nam, int thang) =>
        GhiAsync(host, db => db.KyLuong.Add(new KyLuong
        {
            Nam = nam, Thang = thang, TuNgay = new DateOnly(nam, thang, 1),
            DenNgay = new DateOnly(nam, thang, DateTime.DaysInMonth(nam, thang)), TrangThai = TrangThaiKyLuong.DaChotCong,
        }));

    public static Task KhaiBaoAsync(SqliteTestHost host, int nhanVienId, DateOnly ngay, bool laNgayNghi) =>
        GhiAsync(host, db => db.NgayNghiTuanKhaiBao.Add(new NgayNghiTuanKhaiBao
        {
            NhanVienId = nhanVienId, Ngay = ngay, LaNgayNghi = laNgayNghi,
        }));

    /// <summary>Ghi thẳng một bút toán sổ cái (phép: năm phép bắt buộc; nghỉ bù: hạn).</summary>
    public static async Task<SoDuNghi> ThemButToanAsync(SqliteTestHost host, int nhanVienId, LoaiQuyNghi quy,
        LoaiButToanNghi loai, decimal soLuong, DateOnly ngayHieuLuc, int? namPhep = null, DateOnly? ngayHetHan = null,
        int? donTuId = null, int? butToanGocId = null)
    {
        var bt = new SoDuNghi
        {
            NhanVienId = nhanVienId, LoaiQuy = quy, LoaiButToan = loai, SoLuong = soLuong, NamPhep = namPhep,
            NgayHieuLuc = ngayHieuLuc, NgayHetHan = ngayHetHan, DonTuId = donTuId, ButToanGocId = butToanGocId,
        };
        await GhiAsync(host, db => db.SoDuNghi.Add(bt));
        return bt;
    }

    /// <summary>Kỳ phép năm ở trạng thái cho trước (hạn tồn mặc định 31/03 năm sau).</summary>
    public static async Task<KyPhepNam> ThemKyPhepAsync(SqliteTestHost host, int nam,
        TrangThaiKyPhep trangThai = TrangThaiKyPhep.Mo, DateOnly? hanTon = null, int? kyLuongQuyDoiId = null)
    {
        var ky = new KyPhepNam
        {
            Nam = nam, TrangThai = trangThai, HanTon = hanTon ?? new DateOnly(nam + 1, 3, 31), KyLuongQuyDoiId = kyLuongQuyDoiId,
        };
        await GhiAsync(host, db => db.KyPhepNam.Add(ky));
        return ky;
    }

    /// <summary>Kỳ lương tháng ở trạng thái cho trước.</summary>
    public static async Task<KyLuong> ThemKyLuongAsync(SqliteTestHost host, int nam, int thang, TrangThaiKyLuong trangThai)
    {
        var ky = new KyLuong
        {
            Nam = nam, Thang = thang, TuNgay = new DateOnly(nam, thang, 1),
            DenNgay = new DateOnly(nam, thang, DateTime.DaysInMonth(nam, thang)), TrangThai = trangThai,
        };
        await GhiAsync(host, db => db.KyLuong.Add(ky));
        return ky;
    }

    /// <summary>Đơn nghỉ phép năm tối thiểu (để gắn bút toán – nghiệp vụ đơn thuộc đợt 4C).</summary>
    public static async Task<int> ThemDonNghiAsync(SqliteTestHost host, int nhanVienId, DateOnly tuNgay, DateOnly denNgay)
    {
        var don = new DonNghiPhep
        {
            Loai = LoaiDon.NghiPhep, NhanVienId = nhanVienId, NgayGui = DateTime.UtcNow, LoaiNghi = LoaiNghi.PhepNam,
            TuNgay = tuNgay, DenNgay = denNgay, SoNgay = denNgay.DayNumber - tuNgay.DayNumber + 1,
        };
        await GhiAsync(host, db => db.DonNghiPhep.Add(don));
        return don.Id;
    }

    /// <summary>Đặt "hôm nay" của host (08:00 UTC = 15:00 giờ VN cùng ngày).</summary>
    public static void DatHomNay(this SqliteTestHost host, DateOnly ngay) =>
        host.Time.Now = new DateTimeOffset(ngay.Year, ngay.Month, ngay.Day, 8, 0, 0, TimeSpan.Zero);

    private static async Task GhiAsync(SqliteTestHost host, Action<AppDbContext> thaoTac)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        thaoTac(db);
        await db.SaveChangesAsync();
    }
}
