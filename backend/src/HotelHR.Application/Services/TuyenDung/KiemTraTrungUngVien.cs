using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>
/// BR-22 (module-2/02 §8.2): CCCD trùng NV đang làm ⇒ chặn; trùng NV đã nghỉ ⇒ gợi ý tái tuyển;
/// SĐT / email trùng NV hoặc hồ sơ khác ⇒ cảnh báo kèm danh sách. Chạy khi lập, khi sửa và lại lúc tiếp nhận.
/// </summary>
public interface IKiemTraTrungUngVien
{
    Task<KetQuaKiemTraTrungDto> KiemTraAsync(
        string? soCCCD, string? soDienThoai, string? email, int? boQuaHoSoId, CancellationToken ct = default);

    /// <summary>Kiểm tra rồi ném <c>UNG_VIEN_DANG_LA_NHAN_VIEN</c> khi bị chặn; trả kết quả để gán gợi ý tái tuyển.</summary>
    Task<KetQuaKiemTraTrungDto> DamBaoKhongChanAsync(
        string? soCCCD, string? soDienThoai, string? email, int? boQuaHoSoId, CancellationToken ct = default);
}

public sealed class KiemTraTrungUngVien(IAppDbContext db) : IKiemTraTrungUngVien
{
    private const int SoDongToiDa = 20;

    public async Task<KetQuaKiemTraTrungDto> KiemTraAsync(
        string? soCCCD, string? soDienThoai, string? email, int? boQuaHoSoId, CancellationToken ct = default)
    {
        var cccd = string.IsNullOrWhiteSpace(soCCCD) ? null : soCCCD.Trim();
        var sdt = DinhDangNhanVien.SoDienThoai(soDienThoai);
        var mail = string.IsNullOrWhiteSpace(email) ? null : email.Trim();

        var nvCccd = cccd is null ? null : await db.NhanVien.AsNoTracking().Where(n => n.SoCCCD == cccd)
            .Select(n => new { n.Id, n.TrangThai }).FirstOrDefaultAsync(ct);
        var chan = nvCccd is not null && nvCccd.TrangThai != TrangThaiNhanVien.DaNghiViec;
        var taiTuyen = nvCccd is not null && !chan;

        var nvTrung = await db.NhanVien.AsNoTracking()
            .Where(n => (sdt != null && n.SoDienThoai == sdt) || (mail != null && n.Email == mail)
                || (cccd != null && n.SoCCCD == cccd))
            .OrderBy(n => n.MaNhanVien).Select(n => n.Id).Take(SoDongToiDa).ToListAsync(ct);

        var hoSoTrung = await db.HoSoTuyenDung.AsNoTracking()
            .Where(h => h.Id != boQuaHoSoId && !h.DaAnDanh
                && ((sdt != null && h.SoDienThoai == sdt) || (mail != null && h.Email == mail)
                    || (cccd != null && h.SoCCCD == cccd)))
            .OrderByDescending(h => h.NgayNop).Take(SoDongToiDa)
            .Select(h => new HoSoTuyenDungTomTatDto(h.Id, h.MaHoSo, h.HoTen, h.PhieuNhuCauTuyenDungId,
                h.PhieuNhuCauTuyenDung.SoPhieu, h.TrangThai, h.NgayNop))
            .ToListAsync(ct);

        return new KetQuaKiemTraTrungDto(chan, chan ? MaLoiTuyenDung.UngVienDangLaNhanVien : null, nvTrung, hoSoTrung,
            taiTuyen, taiTuyen ? nvCccd!.Id : null);
    }

    public async Task<KetQuaKiemTraTrungDto> DamBaoKhongChanAsync(
        string? soCCCD, string? soDienThoai, string? email, int? boQuaHoSoId, CancellationToken ct = default)
    {
        var kq = await KiemTraAsync(soCCCD, soDienThoai, email, boQuaHoSoId, ct);
        return kq.Chan
            ? throw new LoiNghiepVuException(MaLoiTuyenDung.UngVienDangLaNhanVien, "Ứng viên đang là nhân viên của khách sạn.")
            : kq;
    }
}
