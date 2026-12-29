using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong;

/// <summary>
/// Quy tắc dùng chung về trạng thái kỳ / bảng lương cho cấu hình và biến động (module-6/02 §2–§3):
/// khóa tài nguyên <c>BangLuong:{kyLuongId}</c>, chặn ghi khi bảng đã trình, bật cờ <c>CanTinhLai</c>.
/// </summary>
public sealed class TrangThaiKyLuongLuong(IAppDbContext db)
{
    public static string TaiNguyenKhoa(int kyLuongId) => $"BangLuong:{kyLuongId}";

    /// <summary>Kỳ cho phép nhập biến động / SVC / hệ số: kỳ chưa khóa và bảng lương (nếu có) còn Nháp.</summary>
    public async Task<KyLuong> DamBaoNhapLieuAsync(int kyLuongId, CancellationToken ct)
    {
        var ky = await db.KyLuong.FirstOrDefaultAsync(k => k.Id == kyLuongId, ct)
            ?? throw new LoiNghiepVuException(MaLoiLuong.KhongTimThay, "Kỳ lương không tồn tại.");
        var bang = await db.BangLuong.AsNoTracking().Where(b => b.KyLuongId == kyLuongId)
            .Select(b => (TrangThaiBangLuong?)b.TrangThai).FirstOrDefaultAsync(ct);
        if (ky.TrangThai == TrangThaiKyLuong.DaKhoa || bang is not null and not TrangThaiBangLuong.Nhap)
            throw new LoiNghiepVuException(MaLoiLuong.BangLuongDaTrinh,
                "Bảng lương của kỳ đã trình duyệt hoặc đã khóa – không sửa đầu vào.");
        return ky;
    }

    /// <summary>Bảng Nháp của kỳ ⇒ cần tính lại (không lưu – gọi trước SaveChanges của thao tác).</summary>
    public async Task DanhDauTinhLaiAsync(int kyLuongId, CancellationToken ct)
    {
        var bang = await db.BangLuong.FirstOrDefaultAsync(b => b.KyLuongId == kyLuongId && b.TrangThai == TrangThaiBangLuong.Nhap, ct);
        if (bang is not null) bang.CanTinhLai = true;
    }

    /// <summary>Cấu hình có hiệu lực từ <paramref name="tuNgay"/> ⇒ mọi bảng Nháp của kỳ kết thúc từ ngày đó cần tính lại.</summary>
    public async Task DanhDauTinhLaiTuNgayAsync(DateOnly tuNgay, CancellationToken ct)
    {
        var ds = await db.BangLuong.Where(b => b.TrangThai == TrangThaiBangLuong.Nhap && b.KyLuong.DenNgay >= tuNgay).ToListAsync(ct);
        foreach (var b in ds) b.CanTinhLai = true;
    }

    /// <summary>
    /// Ngày cuối của kỳ đã khóa gần nhất; null = chưa khóa kỳ nào. Giá trị cấu hình mới phải hiệu lực SAU ngày này
    /// để kỳ đã khóa không đổi cách áp dụng (FR-CH-03, FR-CH-04).
    /// </summary>
    public async Task<DateOnly?> NgayCuoiKyDaKhoaAsync(CancellationToken ct) =>
        await db.KyLuong.AsNoTracking().Where(k => k.TrangThai == TrangThaiKyLuong.DaKhoa)
            .OrderByDescending(k => k.DenNgay).Select(k => (DateOnly?)k.DenNgay).FirstOrDefaultAsync(ct);

    /// <summary>
    /// Tài nguyên khóa chung cho ghi cấu hình lương theo ngày hiệu lực (biểu thuế, tham số). Thao tác khóa kỳ lương (6C)
    /// phải lấy cùng khóa này để giá trị mới không lọt vào kỳ vừa khóa.
    /// </summary>
    public const string TaiNguyenKhoaCauHinh = "CauHinhLuong";

    /// <summary>
    /// Gọi TRONG transaction: lấy khóa cấu hình rồi mới kiểm tra ngày hiệu lực phải sau kỳ đã khóa gần nhất
    /// (FR-CH-03, FR-CH-04). Trả về ngày cuối kỳ đã khóa (null = chưa khóa kỳ nào).
    /// </summary>
    public async Task<DateOnly?> KhoaCauHinhAsync(DateOnly ngayHieuLuc, string thongDiep, CancellationToken ct)
    {
        await db.KhoaUngDungAsync(TaiNguyenKhoaCauHinh, ct);
        var khoa = await NgayCuoiKyDaKhoaAsync(ct);
        if (khoa is { } k && ngayHieuLuc <= k)
            throw new LoiNghiepVuException(MaLoiLuong.CauHinhDaSuDung, thongDiep);
        return khoa;
    }

    public static void DamBaoNgayDauThang(DateOnly ngay)
    {
        if (ngay.Day != 1)
            throw new LoiNghiepVuException(MaLoiLuong.NgayHieuLucKhongHopLe, "Ngày hiệu lực phải là ngày 01 của tháng.");
    }
}
