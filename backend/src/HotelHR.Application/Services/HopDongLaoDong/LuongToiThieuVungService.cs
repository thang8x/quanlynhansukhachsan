using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>Lương tối thiểu vùng theo ngày hiệu lực (BR-36, D13).</summary>
public interface ILuongToiThieuVungService
{
    Task<IReadOnlyList<LuongToiThieuVungDto>> DanhSachAsync(CancellationToken ct = default);
    Task<LuongToiThieuVungDto> ThemAsync(ThongTinLuongToiThieuVungLenh lenh, CancellationToken ct = default);
    Task<LuongToiThieuVungDto> CapNhatAsync(int id, string rowVersion, ThongTinLuongToiThieuVungLenh lenh, CancellationToken ct = default);

    /// <summary>Mức tháng của vùng đơn vị (<see cref="ThongTinDonVi.Vung"/>) hiệu lực tại <paramref name="ngay"/>; null = chưa cấu hình.</summary>
    Task<LuongToiThieuVungDto?> LayLuongToiThieuVungAsync(DateOnly ngay, CancellationToken ct = default);
}

public sealed class LuongToiThieuVungService(IAppDbContext db) : ILuongToiThieuVungService
{
    public async Task<IReadOnlyList<LuongToiThieuVungDto>> DanhSachAsync(CancellationToken ct = default)
    {
        var ds = await db.LuongToiThieuVung.AsNoTracking()
            .OrderByDescending(x => x.NgayHieuLuc).ThenBy(x => x.Vung).ToListAsync(ct);
        return [.. ds.Select(LuongToiThieuVungDto.Tu)];
    }

    public async Task<LuongToiThieuVungDto> ThemAsync(ThongTinLuongToiThieuVungLenh lenh, CancellationToken ct = default)
    {
        var x = new LuongToiThieuVung();
        await GanAsync(x, lenh, ct);
        db.LuongToiThieuVung.Add(x);
        await LuuAsync(ct);
        return LuongToiThieuVungDto.Tu(x);
    }

    public async Task<LuongToiThieuVungDto> CapNhatAsync(
        int id, string rowVersion, ThongTinLuongToiThieuVungLenh lenh, CancellationToken ct = default)
    {
        var x = await db.LuongToiThieuVung.FirstOrDefaultAsync(l => l.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Mức lương tối thiểu vùng không tồn tại.");
        db.KiemTra(x, rowVersion);
        await GanAsync(x, lenh, ct);
        await LuuAsync(ct);
        return LuongToiThieuVungDto.Tu(x);
    }

    public async Task<LuongToiThieuVungDto?> LayLuongToiThieuVungAsync(DateOnly ngay, CancellationToken ct = default)
    {
        var vung = await db.ThongTinDonVi.AsNoTracking()
            .Where(d => d.Id == ThongTinDonVi.IdDuyNhat).Select(d => d.Vung).FirstOrDefaultAsync(ct);
        var muc = await db.LuongToiThieuVung.AsNoTracking()
            .Where(l => l.Vung == vung && l.NgayHieuLuc <= ngay)
            .OrderByDescending(l => l.NgayHieuLuc).FirstOrDefaultAsync(ct);
        return muc is null ? null : LuongToiThieuVungDto.Tu(muc);
    }

    private async Task GanAsync(LuongToiThieuVung x, ThongTinLuongToiThieuVungLenh lenh, CancellationToken ct)
    {
        if (!Enum.IsDefined(lenh.Vung))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Vùng lương tối thiểu không hợp lệ.");
        if (lenh.MucThang <= 0 || lenh.MucGio <= 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mức lương tối thiểu phải lớn hơn 0.");
        if (await db.LuongToiThieuVung.AnyAsync(l => l.Vung == lenh.Vung && l.NgayHieuLuc == lenh.NgayHieuLuc && l.Id != x.Id, ct))
            throw LoiTrung();

        x.Vung = lenh.Vung;
        x.MucThang = lenh.MucThang;
        x.MucGio = lenh.MucGio;
        x.NgayHieuLuc = lenh.NgayHieuLuc;
        x.CanCu = KiemTra.TuyChon(lenh.CanCu, "căn cứ", 200);
    }

    private async Task LuuAsync(CancellationToken ct)
    {
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrung();
        }
    }

    private static LoiNghiepVuException LoiTrung() =>
        new(MaLoiHopDong.LuongToiThieuVungDaTonTai, "Đã có mức lương tối thiểu của vùng này tại ngày hiệu lực đã chọn.");
}
