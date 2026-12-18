using HotelHR.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Common;

/// <summary>Kiểm soát đồng thời lạc quan qua RowVersion (04 §1): input sửa mang <c>rowVersion</c> dạng base64.</summary>
public static class DongThoi
{
    public const string MaLoi = "DU_LIEU_DA_THAY_DOI";
    private const string ThongDiep = "Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại.";

    public static string MaHoa(byte[] rowVersion) => Convert.ToBase64String(rowVersion);

    /// <summary>Gán RowVersion client gửi lên làm giá trị gốc của entity trước khi sửa.</summary>
    public static void KiemTra(this IAppDbContext db, BaseEntity entity, string rowVersion)
    {
        byte[] giaTri;
        try
        {
            giaTri = Convert.FromBase64String(rowVersion);
        }
        catch (FormatException)
        {
            throw new LoiNghiepVuException(MaLoi, ThongDiep);
        }
        db.DatRowVersionGoc(entity, giaTri);
    }

    /// <summary>SaveChanges, lệch RowVersion ⇒ lỗi nghiệp vụ <c>DU_LIEU_DA_THAY_DOI</c>.</summary>
    public static async Task LuuCoKiemTraAsync(this IAppDbContext db, CancellationToken ct = default)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new LoiNghiepVuException(MaLoi, ThongDiep);
        }
    }
}
