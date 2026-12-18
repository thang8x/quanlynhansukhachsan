using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Common;

/// <summary>Sinh mã tuần tự dạng tiền tố + số (D7): max + 1, unique index chặn trùng, xung đột ⇒ thử lại.</summary>
public interface IMaTuSinhService
{
    /// <summary>
    /// Mã kế tiếp sau mã lớn nhất cùng tiền tố & độ dài trong <paramref name="maDaDung"/>.
    /// Truyền nguồn đã <c>IgnoreQueryFilters()</c> để không tái sử dụng mã của bản ghi xóa mềm (BR-01).
    /// </summary>
    Task<string> SinhMaTiepTheoAsync(IQueryable<string> maDaDung, string tienTo, int soChuSo, CancellationToken ct = default);

    /// <summary>
    /// Gọi <paramref name="ganMa"/> (sinh mã + gán vào entity đang thêm) rồi lưu; trùng khóa do người khác vừa lấy
    /// cùng mã ⇒ sinh lại và lưu thêm một lần (D7).
    /// </summary>
    Task LuuVoiMaTuSinhAsync(Func<CancellationToken, Task> ganMa, CancellationToken ct = default);
}

public sealed class MaTuSinhService(IAppDbContext db) : IMaTuSinhService
{
    /// <summary>Lần lưu đầu + 1 lần thử lại (D7).</summary>
    private const int SoLanLuuToiDa = 2;

    public async Task<string> SinhMaTiepTheoAsync(
        IQueryable<string> maDaDung, string tienTo, int soChuSo, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(soChuSo, 1);
        var doDai = tienTo.Length + soChuSo;

        // Mã cùng độ dài, đệm 0 ⇒ so sánh chuỗi trùng thứ tự số.
        var maLonNhat = await maDaDung
            .Where(m => m.StartsWith(tienTo) && m.Length == doDai)
            .OrderByDescending(m => m)
            .FirstOrDefaultAsync(ct);

        var so = maLonNhat is not null
                 && long.TryParse(maLonNhat.AsSpan(tienTo.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var n)
            ? n + 1
            : 1;
        var gioiHan = (long)Math.Pow(10, soChuSo);
        if (so >= gioiHan)
            throw new InvalidOperationException($"Đã hết dải mã '{tienTo}' ({soChuSo} chữ số).");

        return tienTo + so.ToString(CultureInfo.InvariantCulture).PadLeft(soChuSo, '0');
    }

    public async Task LuuVoiMaTuSinhAsync(Func<CancellationToken, Task> ganMa, CancellationToken ct = default)
    {
        for (var lan = 1; ; lan++)
        {
            await ganMa(ct);
            try
            {
                await db.SaveChangesAsync(ct);
                return;
            }
            catch (DbUpdateException ex) when (lan < SoLanLuuToiDa && db.LaLoiTrungKhoa(ex))
            {
                // Người khác vừa dùng mã này – vòng sau sinh lại từ dữ liệu mới nhất.
            }
        }
    }
}
