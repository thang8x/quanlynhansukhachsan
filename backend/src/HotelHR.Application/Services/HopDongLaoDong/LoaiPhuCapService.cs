using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>Danh mục loại phụ cấp (FR-PC-01…02). Không xóa cứng – chỉ ngừng; HĐ cũ vẫn hiển thị tên.</summary>
public interface ILoaiPhuCapService
{
    /// <param name="dangHoatDong">null = tất cả; true = chỉ loại còn dùng (ô chọn của HĐ mới).</param>
    Task<IReadOnlyList<LoaiPhuCapDto>> DanhSachAsync(bool? dangHoatDong, CancellationToken ct = default);
    Task<LoaiPhuCapDto> TaoAsync(ThongTinLoaiPhuCapLenh lenh, CancellationToken ct = default);
    Task<LoaiPhuCapDto> CapNhatAsync(int id, string rowVersion, ThongTinLoaiPhuCapLenh lenh, CancellationToken ct = default);
    Task<LoaiPhuCapDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default);
}

public sealed class LoaiPhuCapService(IAppDbContext db) : ILoaiPhuCapService
{
    public const int DoDaiMa = 20;
    public const int DoDaiTen = 200;

    public async Task<IReadOnlyList<LoaiPhuCapDto>> DanhSachAsync(bool? dangHoatDong, CancellationToken ct = default)
    {
        var q = db.LoaiPhuCap.AsNoTracking();
        if (dangHoatDong is { } dang) q = q.Where(x => x.DangHoatDong == dang);
        var ds = await q.OrderBy(x => x.Ma).ToListAsync(ct);
        return [.. ds.Select(LoaiPhuCapDto.Tu)];
    }

    public async Task<LoaiPhuCapDto> TaoAsync(ThongTinLoaiPhuCapLenh lenh, CancellationToken ct = default)
    {
        var x = new LoaiPhuCap { Ma = "", Ten = "" };
        await GanAsync(x, lenh, ct);
        db.LoaiPhuCap.Add(x);
        await LuuAsync(ct);
        return LoaiPhuCapDto.Tu(x);
    }

    public async Task<LoaiPhuCapDto> CapNhatAsync(int id, string rowVersion, ThongTinLoaiPhuCapLenh lenh, CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        await GanAsync(x, lenh, ct);
        await LuuAsync(ct);
        return LoaiPhuCapDto.Tu(x);
    }

    public async Task<LoaiPhuCapDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        x.DangHoatDong = dangHoatDong;
        await db.LuuCoKiemTraAsync(ct);
        return LoaiPhuCapDto.Tu(x);
    }

    private async Task GanAsync(LoaiPhuCap x, ThongTinLoaiPhuCapLenh lenh, CancellationToken ct)
    {
        var ma = KiemTra.BatBuoc(lenh.Ma, "mã phụ cấp", DoDaiMa).ToUpperInvariant();
        if (lenh.MucMienThue is < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mức miễn thuế không được âm.");
        if (!Enum.IsDefined(lenh.CachTinh))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Cách tính phụ cấp không hợp lệ.");
        if (!Enum.IsDefined(lenh.DonViTinh)
            || (lenh.DonViTinh == DonViTinhPhuCap.TyLe) != lenh.CoSoTinh.HasValue
            || lenh.CoSoTinh is { } coSo && !Enum.IsDefined(coSo))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Phụ cấp tỷ lệ phải chọn cơ sở tính; phụ cấp số tiền thì không.");
        if (await db.LoaiPhuCap.AnyAsync(p => p.Ma == ma && p.Id != x.Id, ct))
            throw LoiTrungMa();
        // Q9: loại đã dùng trong HĐ không đổi đơn vị / cơ sở tính – HĐ cũ vẫn tính theo giá trị đã ghi.
        var doiCachTinh = x.Id != 0 && (x.DonViTinh != lenh.DonViTinh || x.CoSoTinh != lenh.CoSoTinh);
        if (doiCachTinh && await db.HopDongPhuCap.AnyAsync(p => p.LoaiPhuCapId == x.Id, ct))
            throw new LoiNghiepVuException(MaLoiHopDong.LoaiPhuCapDaSuDung,
                "Loại phụ cấp đã dùng trong hợp đồng – không đổi đơn vị hoặc cơ sở tính.");

        x.Ma = ma;
        x.Ten = KiemTra.BatBuoc(lenh.Ten, "tên phụ cấp", DoDaiTen);
        x.ChiuThue = lenh.ChiuThue;
        x.TinhBaoHiem = lenh.TinhBaoHiem;
        x.CachTinh = lenh.CachTinh;
        x.MucMienThue = lenh.MucMienThue;
        x.DonViTinh = lenh.DonViTinh;
        x.CoSoTinh = lenh.CoSoTinh;
    }

    private async Task<LoaiPhuCap> TimAsync(int id, CancellationToken ct) =>
        await db.LoaiPhuCap.FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Loại phụ cấp không tồn tại.");

    private async Task LuuAsync(CancellationToken ct)
    {
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrungMa();
        }
    }

    private static LoiNghiepVuException LoiTrungMa() => new(MaLoiHopDong.MaPhuCapDaTonTai, "Mã phụ cấp đã tồn tại.");
}
