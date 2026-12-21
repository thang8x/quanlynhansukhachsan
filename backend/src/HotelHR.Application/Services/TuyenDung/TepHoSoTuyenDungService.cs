using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Tệp đính kèm hồ sơ ứng viên (CV…) – BR-11; tải về qua <c>GET /tep/ho-so-tuyen-dung/{id}</c>.</summary>
public interface ITepHoSoTuyenDungService
{
    Task<HoSoTuyenDungTepDto> TaiLenAsync(
        int hoSoId, LoaiTaiLieu loai, string tenFile, long kichThuoc, string? kieuNoiDung, Stream noiDung,
        CancellationToken ct = default);

    /// <summary>Xóa mềm bản ghi; tệp vật lý giữ lại (có thể đang dùng chung với hồ sơ sao chép / tài liệu NV).</summary>
    Task<int> XoaAsync(int id, CancellationToken ct = default);
}

public sealed class TepHoSoTuyenDungService(
    IAppDbContext db, IKiemTraTepService kiemTraTep, ILuuTruTep luuTru) : ITepHoSoTuyenDungService
{
    private const int DoDaiTenFile = 255;
    private const int DoDaiKieuNoiDung = 100;

    public async Task<HoSoTuyenDungTepDto> TaiLenAsync(
        int hoSoId, LoaiTaiLieu loai, string tenFile, long kichThuoc, string? kieuNoiDung, Stream noiDung,
        CancellationToken ct = default)
    {
        await DamBaoDuocSuaAsync(hoSoId, ct);
        await kiemTraTep.KiemTraAsync(tenFile, kichThuoc, ct: ct);
        var tenGoc = Path.GetFileName(tenFile);
        if (tenGoc.Length > DoDaiTenFile) tenGoc = tenGoc[^DoDaiTenFile..];

        var tep = new HoSoTuyenDungTep
        {
            HoSoTuyenDungId = hoSoId, Loai = loai, TenFile = tenGoc, KichThuoc = kichThuoc,
            KieuNoiDung = kieuNoiDung is { Length: > 0 and <= DoDaiKieuNoiDung } ? kieuNoiDung : null,
            DuongDan = await luuTru.LuuAsync(NguonTepHoSoTuyenDung.MaLoai, tenGoc, noiDung, ct),
        };
        try
        {
            db.HoSoTuyenDungTep.Add(tep);
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            await luuTru.XoaAsync(tep.DuongDan, CancellationToken.None);
            throw;
        }
        return new HoSoTuyenDungTepDto(tep.Id, tep.Loai, tep.TenFile, tep.KieuNoiDung, tep.KichThuoc, tep.NgayTao);
    }

    public async Task<int> XoaAsync(int id, CancellationToken ct = default)
    {
        var tep = await db.HoSoTuyenDungTep.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new LoiNghiepVuException("TEP_KHONG_TON_TAI", "Tệp không tồn tại hoặc đã bị xóa.");
        await DamBaoDuocSuaAsync(tep.HoSoTuyenDungId, ct);
        db.HoSoTuyenDungTep.Remove(tep);
        await db.SaveChangesAsync(ct);
        return id;
    }

    private async Task DamBaoDuocSuaAsync(int hoSoId, CancellationToken ct)
    {
        var h = await db.HoSoTuyenDung.AsNoTracking().Where(x => x.Id == hoSoId)
            .Select(x => new { x.TrangThai, x.DaAnDanh }).FirstOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoKhongTonTai, "Hồ sơ tuyển dụng không tồn tại.");
        if (!MayTrangThaiHoSoTuyenDung.DuocSua(h.TrangThai, h.DaAnDanh))
            throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoDaKhoa, "Hồ sơ đã tiếp nhận, không sửa được.");
    }
}

/// <summary>
/// Tải tệp hồ sơ ứng viên (id = Id <c>HoSoTuyenDungTep</c>): người xem được hồ sơ (phạm vi <c>TUYEN_DUNG.XEM</c>
/// theo bộ phận của phiếu, hoặc người phỏng vấn được phân công).
/// </summary>
public sealed class NguonTepHoSoTuyenDung(IAppDbContext db, IHoSoTuyenDungTruyVanService truyVan) : INguonTep
{
    public const string MaLoai = "ho-so-tuyen-dung";

    public string Loai => MaLoai;

    public async Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default)
    {
        var tep = await db.HoSoTuyenDungTep.AsNoTracking().Where(t => t.Id == id)
            .Select(t => new { t.HoSoTuyenDungId, t.DuongDan, t.TenFile, t.KieuNoiDung }).FirstOrDefaultAsync(ct);
        if (tep is null) return null;
        await truyVan.DamBaoXemDuocAsync(tep.HoSoTuyenDungId, ct);
        return new ThongTinTep(tep.DuongDan, tep.TenFile, tep.KieuNoiDung);
    }
}

/// <summary>Xóa tệp vật lý khi không còn bản ghi (tệp hồ sơ / tài liệu NV) nào trỏ tới – dùng cho ẩn danh (BR-26).</summary>
public static class TepDungChung
{
    public static async Task XoaNeuKhongConDungAsync(
        IAppDbContext db, ILuuTruTep luuTru, IReadOnlyCollection<string> dsDuongDan, CancellationToken ct)
    {
        foreach (var duongDan in dsDuongDan.Distinct())
        {
            var conDung = await db.HoSoTuyenDungTep.AnyAsync(t => t.DuongDan == duongDan, ct)
                || await db.TaiLieu.AnyAsync(t => t.DuongDan == duongDan, ct)
                || await db.HoSoTuyenDung.AnyAsync(h => h.AnhDaiDien == duongDan, ct)
                || await db.NhanVien.AnyAsync(n => n.AnhDaiDien == duongDan, ct);
            if (!conDung) await luuTru.XoaAsync(duongDan, CancellationToken.None);
        }
    }
}
