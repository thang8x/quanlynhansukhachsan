using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.DinhBienMua;

/// <summary>Định mức năng suất bộ phận (BR-MUA-04, API-DB-05): bản hiệu lực mới nhất; lưu cùng ngày hiệu lực ⇒ thay thế.</summary>
public interface IDinhMucNangSuatService
{
    Task<DinhMucNangSuatDto?> LayAsync(int boPhanId, DateOnly? ngay = null, CancellationToken ct = default);
    Task<DinhMucNangSuatDto> LuuAsync(LuuDinhMucLenh lenh, CancellationToken ct = default);
}

public sealed class DinhMucNangSuatService(IAppDbContext db, PhamViCaLich phamVi) : IDinhMucNangSuatService
{
    public const decimal NangSuatToiDa = 9999;

    public async Task<DinhMucNangSuatDto?> LayAsync(int boPhanId, DateOnly? ngay = null, CancellationToken ct = default)
    {
        if (!PhamViCaLich.XemDuoc(await phamVi.BoPhanXemAsync(ct), boPhanId)) return null;
        return await TaiAsync(db, boPhanId, ngay, ct);
    }

    public async Task<DinhMucNangSuatDto> LuuAsync(LuuDinhMucLenh l, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(l.BoPhanId, ct);
        if (!Enum.IsDefined(l.ChiSoDan)) throw new LoiNghiepVuException(KiemTra.MaLoi, "Chỉ số dẫn không hợp lệ.");
        if (l.NangSuatMoiNguoiCa is <= 0 or > NangSuatToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Năng suất từ 0 đến {NangSuatToiDa}.");
        if ((l.GhiChu?.Length ?? 0) > 500) throw new LoiNghiepVuException(KiemTra.MaLoi, "Ghi chú tối đa 500 ký tự.");
        var ca = l.Ca ?? [];
        if (ca.Count == 0 || ca.GroupBy(c => c.CaId).Any(g => g.Count() > 1)
            || ca.Any(c => c.TyLePhanBo is < 0 or > 100 || c.SanToiThieu is < 0 or > DinhBienService.SoNguoiToiDa))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mỗi ca khai báo một lần, tỉ lệ 0–100 %, sàn 0–999.");
        if (ca.Sum(c => c.TyLePhanBo) != 100m)
            throw new LoiNghiepVuException(MaLoiDinhBienMua.TyLePhanBoKhongDu, "Tổng tỉ lệ phân bổ ca phải bằng 100 %.");
        var caIds = ca.Select(c => c.CaId).ToList();
        var hopLe = await db.Ca.CountAsync(c => caIds.Contains(c.Id) && !c.LaCaNghi && !c.LaCaHanhChinh
            && (c.BoPhanId == null || c.BoPhanId == l.BoPhanId), ct);
        if (hopLe != caIds.Count)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Ca không tồn tại, là ca nghỉ / hành chính hoặc thuộc bộ phận khác.");

        var x = await db.DinhMucNangSuat.Include(d => d.Ca).FirstOrDefaultAsync(d => d.BoPhanId == l.BoPhanId && d.HieuLucTu == l.HieuLucTu, ct);
        if (x is null)
        {
            x = new DinhMucNangSuat { BoPhanId = l.BoPhanId, HieuLucTu = l.HieuLucTu };
            db.DinhMucNangSuat.Add(x);
        }
        (x.ChiSoDan, x.NangSuatMoiNguoiCa, x.GhiChu) = (l.ChiSoDan, l.NangSuatMoiNguoiCa, string.IsNullOrWhiteSpace(l.GhiChu) ? null : l.GhiChu.Trim());
        var cu = x.Ca.ToDictionary(c => c.CaId);
        foreach (var c in ca)
        {
            if (cu.Remove(c.CaId, out var dong)) (dong.TyLePhanBo, dong.SanToiThieu) = (c.TyLePhanBo, c.SanToiThieu);
            else x.Ca.Add(new DinhMucNangSuatCa { CaId = c.CaId, TyLePhanBo = c.TyLePhanBo, SanToiThieu = c.SanToiThieu });
        }
        foreach (var thua in cu.Values) db.DinhMucNangSuatCa.Remove(thua);
        await db.LuuCoKiemTraAsync(ct);
        return (await TaiAsync(db, l.BoPhanId, l.HieuLucTu, ct))!;
    }

    /// <summary>Bản có <c>HieuLucTu</c> ≤ ngày lớn nhất (ngày null ⇒ bản mới nhất).</summary>
    public static async Task<DinhMucNangSuatDto?> TaiAsync(IAppDbContext db, int boPhanId, DateOnly? ngay, CancellationToken ct)
    {
        var x = await db.DinhMucNangSuat.AsNoTracking().Include(d => d.Ca).ThenInclude(c => c.Ca)
            .Where(d => d.BoPhanId == boPhanId && (ngay == null || d.HieuLucTu <= ngay))
            .OrderByDescending(d => d.HieuLucTu).FirstOrDefaultAsync(ct);
        return x is null ? null : new DinhMucNangSuatDto(x.Id, x.BoPhanId, x.ChiSoDan, x.NangSuatMoiNguoiCa, x.HieuLucTu, x.GhiChu,
            [.. x.Ca.OrderBy(c => c.Ca.Ma).Select(c => new DinhMucCaDto(CaTomTatDto.Tu(c.Ca), c.TyLePhanBo, c.SanToiThieu))]);
    }
}
