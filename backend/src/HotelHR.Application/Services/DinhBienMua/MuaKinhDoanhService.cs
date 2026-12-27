using System.Text.RegularExpressions;
using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.DinhBienMua;

/// <summary>Mùa kinh doanh (BR-MUA-01, API-DB-01/02): xem theo <c>CA.XEM</c>; tạo / sửa / ngừng chỉ <c>CA.QUAN_LY</c> toàn KS.</summary>
public interface IMuaKinhDoanhService
{
    Task<IReadOnlyList<MuaKinhDoanhDto>> DanhSachAsync(bool baoGomNgung, CancellationToken ct = default);
    Task<MuaKinhDoanhDto> TaoAsync(ThongTinMuaLenh lenh, CancellationToken ct = default);
    Task<MuaKinhDoanhDto> CapNhatAsync(int id, string rowVersion, ThongTinMuaLenh lenh, CancellationToken ct = default);
    Task<MuaKinhDoanhDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default);
}

public sealed partial class MuaKinhDoanhService(IAppDbContext db, PhamViCaLich phamVi) : IMuaKinhDoanhService
{
    public async Task<IReadOnlyList<MuaKinhDoanhDto>> DanhSachAsync(bool baoGomNgung, CancellationToken ct = default)
    {
        var ds = await db.MuaKinhDoanh.AsNoTracking().Where(m => baoGomNgung || m.DangHoatDong)
            .OrderByDescending(m => m.UuTien).ThenBy(m => m.TuNgay).ToListAsync(ct);
        return [.. ds.Select(SangDto)];
    }

    public async Task<MuaKinhDoanhDto> TaoAsync(ThongTinMuaLenh lenh, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(null, ct);
        var x = new MuaKinhDoanh { Ma = "", Ten = "" };
        await GanAsync(x, lenh, ct);
        db.MuaKinhDoanh.Add(x);
        await db.LuuCoKiemTraAsync(ct);
        return SangDto(x);
    }

    public async Task<MuaKinhDoanhDto> CapNhatAsync(int id, string rowVersion, ThongTinMuaLenh lenh, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(null, ct);
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        await GanAsync(x, lenh, ct);
        await db.LuuCoKiemTraAsync(ct);
        return SangDto(x);
    }

    public async Task<MuaKinhDoanhDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(null, ct);
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        if (dangHoatDong && !x.DangHoatDong) await KiemChongAsync(x.Id, SangTra(x), ct);
        x.DangHoatDong = dangHoatDong;
        await db.LuuCoKiemTraAsync(ct);
        return SangDto(x);
    }

    private async Task GanAsync(MuaKinhDoanh x, ThongTinMuaLenh l, CancellationToken ct)
    {
        var ma = (l.Ma ?? "").Trim().ToUpperInvariant();
        var ten = (l.Ten ?? "").Trim();
        if (!MaHopLe().IsMatch(ma)) throw new LoiNghiepVuException(KiemTra.MaLoi, "Mã mùa gồm 1–20 ký tự chữ in hoa, số hoặc gạch dưới.");
        if (ten.Length is 0 or > 100) throw new LoiNghiepVuException(KiemTra.MaLoi, "Tên mùa bắt buộc, tối đa 100 ký tự.");
        if (!l.LapHangNam && l.TuNgay > l.DenNgay) throw new LoiNghiepVuException(KiemTra.MaLoi, "Từ ngày phải trước hoặc bằng đến ngày.");
        if (!l.LapHangNam && l.DenNgay.DayNumber - l.TuNgay.DayNumber > 365)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mùa riêng năm tối đa 366 ngày.");
        if (l.UuTien is < 0 or > 99) throw new LoiNghiepVuException(KiemTra.MaLoi, "Ưu tiên từ 0 đến 99.");
        if (l.MauHienThi is { Length: > 0 } mau && !MauHopLe().IsMatch(mau))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Màu dạng #RRGGBB.");
        if (await db.MuaKinhDoanh.AnyAsync(m => m.Ma == ma && m.Id != x.Id, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mã mùa đã tồn tại.");
        (x.Ma, x.Ten, x.TuNgay, x.DenNgay, x.UuTien, x.LapHangNam) = (ma, ten, l.TuNgay, l.DenNgay, l.UuTien, l.LapHangNam);
        x.MauHienThi = string.IsNullOrWhiteSpace(l.MauHienThi) ? null : l.MauHienThi.ToUpperInvariant();
        if (x.DangHoatDong) await KiemChongAsync(x.Id, SangTra(x), ct);
    }

    /// <summary>BR-MUA-01: mùa đang hoạt động cùng ưu tiên không được chồng ngày (E8060, <c>chiTiet</c> = mã mùa chồng).</summary>
    private async Task KiemChongAsync(int id, MuaTra moi, CancellationToken ct)
    {
        var khac = await db.MuaKinhDoanh.AsNoTracking().Where(m => m.Id != id && m.DangHoatDong && m.UuTien == moi.UuTien).ToListAsync(ct);
        var chong = khac.Where(m => TinhDinhBienMua.ChongNhau(moi, SangTra(m))).Select(m => m.Ma).ToList();
        if (chong.Count > 0)
            throw new LoiNghiepVuException(MaLoiDinhBienMua.MuaChongNgay, "Mùa cùng ưu tiên bị chồng ngày.", chong);
    }

    private async Task<MuaKinhDoanh> TimAsync(int id, CancellationToken ct) =>
        await db.MuaKinhDoanh.FirstOrDefaultAsync(m => m.Id == id, ct)
        ?? throw new LoiNghiepVuException(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");

    private static MuaTra SangTra(MuaKinhDoanh m) => new(m.Id, m.TuNgay, m.DenNgay, m.UuTien, m.LapHangNam);

    private static MuaKinhDoanhDto SangDto(MuaKinhDoanh m) => new(m.Id, m.Ma, m.Ten, m.TuNgay, m.DenNgay, m.UuTien, m.LapHangNam,
        m.DangHoatDong, m.MauHienThi, DongThoi.MaHoa(m.RowVersion));

    [GeneratedRegex("^[A-Z0-9_]{1,20}$")]
    private static partial Regex MaHopLe();

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex MauHopLe();
}
