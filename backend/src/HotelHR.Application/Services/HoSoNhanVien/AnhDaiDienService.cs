using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Ảnh đại diện jpg/png ≤ tham số dung lượng (FR-NV-07, BR-11). FE cắt vuông trước khi tải lên.</summary>
public interface IAnhDaiDienService
{
    Task<NhanVien> TaiLenAsync(int nhanVienId, string tenFile, long kichThuoc, Stream noiDung, CancellationToken ct = default);
}

public sealed class AnhDaiDienService(
    IAppDbContext db, IPhamViDuLieuService phamVi, IKiemTraTepService kiemTraTep, ILuuTruTep luuTru) : IAnhDaiDienService
{
    public async Task<NhanVien> TaiLenAsync(
        int nhanVienId, string tenFile, long kichThuoc, Stream noiDung, CancellationToken ct = default)
    {
        await phamVi.DamBaoDuocSuaHoSoAsync(nhanVienId, ct);
        await kiemTraTep.KiemTraAsync(tenFile, kichThuoc, laAnhDaiDien: true, ct);

        var nv = await db.NhanVien.FirstAsync(x => x.Id == nhanVienId, ct);
        var anhCu = nv.AnhDaiDien;
        // Ghi tệp trước, lưu DB sau; DB lỗi ⇒ xóa tệp vừa ghi (02 §4).
        var duongDan = await luuTru.LuuAsync(DuongDanTep.AnhDaiDienLoai, tenFile, noiDung, ct);
        try
        {
            nv.AnhDaiDien = duongDan;
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            await luuTru.XoaAsync(duongDan, CancellationToken.None);
            throw;
        }
        if (anhCu is not null) await luuTru.XoaAsync(anhCu, CancellationToken.None);
        return nv;
    }
}

/// <summary>
/// <c>GET /tep/anh-dai-dien/{nhanVienId}</c> – mọi người đã đăng nhập (ảnh hiển thị ở thẻ NV tóm tắt khắp các module:
/// trưởng bộ phận, quản lý trực tiếp, người phỏng vấn…). Không chứa thông tin nhạy cảm theo D4.
/// </summary>
public sealed class NguonTepAnhDaiDien(IAppDbContext db) : INguonTep
{
    public string Loai => DuongDanTep.AnhDaiDienLoai;

    public async Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default)
    {
        var duongDan = await db.NhanVien.AsNoTracking().Where(nv => nv.Id == id).Select(nv => nv.AnhDaiDien)
            .FirstOrDefaultAsync(ct);
        return duongDan is null ? null : new ThongTinTep(duongDan, Path.GetFileName(duongDan), null);
    }
}
