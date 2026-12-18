using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Tài liệu đính kèm hồ sơ (FR-NV-10, D5, BR-11). Tải xuống qua <see cref="NguonTepTaiLieu"/>.</summary>
public interface ITaiLieuService
{
    Task<TaiLieuDto> TaiLenAsync(
        int nhanVienId, LoaiTaiLieu loai, string tenFile, long kichThuoc, string? kieuNoiDung, Stream noiDung, string? moTa,
        CancellationToken ct = default);

    /// <summary>Xóa mềm bản ghi; tệp giữ lại tới job dọn rác (02 §4).</summary>
    Task<int> XoaAsync(int id, CancellationToken ct = default);
}

public sealed class TaiLieuService(
    IAppDbContext db, IPhamViDuLieuService phamVi, IKiemTraTepService kiemTraTep, ILuuTruTep luuTru) : ITaiLieuService
{
    public const int DoDaiTenFile = 255;
    public const int DoDaiKieuNoiDung = 100;

    public async Task<TaiLieuDto> TaiLenAsync(
        int nhanVienId, LoaiTaiLieu loai, string tenFile, long kichThuoc, string? kieuNoiDung, Stream noiDung, string? moTa,
        CancellationToken ct = default)
    {
        await phamVi.DamBaoDuocSuaHoSoAsync(nhanVienId, ct);
        await kiemTraTep.KiemTraAsync(tenFile, kichThuoc, ct: ct);
        var tenGoc = Path.GetFileName(tenFile);
        if (tenGoc.Length > DoDaiTenFile) tenGoc = tenGoc[^DoDaiTenFile..];

        var tl = new TaiLieu
        {
            NhanVienId = nhanVienId,
            Loai = loai,
            TenFile = tenGoc,
            DuongDan = string.Empty,
            KieuNoiDung = kieuNoiDung is { Length: > 0 and <= DoDaiKieuNoiDung } ? kieuNoiDung : null,
            KichThuoc = kichThuoc,
            MoTa = KiemTra.TuyChon(moTa, "mô tả", DinhDangNhanVien.DoDaiDiaChi),
        };

        // Ghi tệp trước, lưu DB sau; DB lỗi ⇒ xóa tệp vừa ghi (02 §4).
        tl.DuongDan = await luuTru.LuuAsync(NguonTepTaiLieu.MaLoai, tenGoc, noiDung, ct);
        try
        {
            db.TaiLieu.Add(tl);
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            await luuTru.XoaAsync(tl.DuongDan, CancellationToken.None);
            throw;
        }
        return TaiLieuDto.Tu(tl);
    }

    public async Task<int> XoaAsync(int id, CancellationToken ct = default)
    {
        var tl = await db.TaiLieu.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException("TEP_KHONG_TON_TAI", "Tệp không tồn tại hoặc đã bị xóa.");
        await phamVi.DamBaoDuocSuaHoSoAsync(tl.NhanVienId, ct);
        db.TaiLieu.Remove(tl);
        await db.SaveChangesAsync(ct);
        return id;
    }
}
