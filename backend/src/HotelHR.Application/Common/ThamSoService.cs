using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Common;

/// <summary>Đọc ThamSoHeThong theo ngày hiệu lực: bản ghi cùng mã có NgayHieuLuc lớn nhất ≤ ngày cần (THIET_KE_CSDL #6).</summary>
public interface IThamSoService
{
    /// <param name="ngay">Ngày áp dụng; null = hôm nay theo giờ địa phương.</param>
    /// <returns>null khi chưa có giá trị hiệu lực.</returns>
    Task<string?> LayGiaTriAsync(string ma, DateOnly? ngay = null, CancellationToken ct = default);

    /// <exception cref="InvalidOperationException">Thiếu tham số hoặc không phải số nguyên (lỗi cấu hình).</exception>
    Task<int> LaySoNguyenAsync(string ma, DateOnly? ngay = null, CancellationToken ct = default);

    /// <summary>Giá trị dạng danh sách phân tách dấu phẩy, đã trim + chữ thường, bỏ mục rỗng.</summary>
    Task<IReadOnlyList<string>> LayDanhSachAsync(string ma, DateOnly? ngay = null, CancellationToken ct = default);
}

public sealed class ThamSoService(IAppDbContext db, TimeProvider time) : IThamSoService
{
    public async Task<string?> LayGiaTriAsync(string ma, DateOnly? ngay = null, CancellationToken ct = default)
    {
        var ngayApDung = ngay ?? DateOnly.FromDateTime(time.GetLocalNow().DateTime);
        return await db.ThamSoHeThong.AsNoTracking()
            .Where(t => t.Ma == ma && t.NgayHieuLuc <= ngayApDung)
            .OrderByDescending(t => t.NgayHieuLuc)
            .Select(t => t.GiaTri)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<int> LaySoNguyenAsync(string ma, DateOnly? ngay = null, CancellationToken ct = default)
    {
        var giaTri = await LayGiaTriAsync(ma, ngay, ct)
            ?? throw new InvalidOperationException($"Chưa cấu hình tham số hệ thống '{ma}'.");
        return int.TryParse(giaTri, NumberStyles.Integer, CultureInfo.InvariantCulture, out var so)
            ? so
            : throw new InvalidOperationException($"Tham số '{ma}' = '{giaTri}' không phải số nguyên.");
    }

    public async Task<IReadOnlyList<string>> LayDanhSachAsync(string ma, DateOnly? ngay = null, CancellationToken ct = default)
    {
        var giaTri = await LayGiaTriAsync(ma, ngay, ct);
        return giaTri is null
            ? []
            : [.. giaTri.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.ToLowerInvariant())];
    }
}
