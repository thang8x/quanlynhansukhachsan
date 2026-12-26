using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep;

/// <summary>
/// Lịch ngày lễ (FR-CH-01, BR-CH-01). Ngày thuộc kỳ đơn từ đã chốt không thêm / sửa / xóa (E7005).
/// Xóa ngày lễ đã có đoạn OT loại ngày lễ của phiếu còn hiệu lực ⇒ E7025 (4D).
/// </summary>
public interface INgayLeService
{
    Task<IReadOnlyList<NgayLeDto>> DanhSachAsync(int nam, CancellationToken ct = default);
    Task<KetQuaNgayLeDto> TaoAsync(DateOnly ngay, string ten, LoaiNgayLe loai, CancellationToken ct = default);
    Task<KetQuaNgayLeDto> CapNhatAsync(int id, string rowVersion, string ten, LoaiNgayLe loai, CancellationToken ct = default);
    Task<int> XoaAsync(int id, string rowVersion, CancellationToken ct = default);
}

/// <remarks>Thêm / sửa / xóa ⇒ báo M5 tính lại ngày công mọi NV của ngày đó (module-5/02 §4.6).</remarks>
public sealed class NgayLeService(IAppDbContext db, INgayCongThayDoi ngayCong) : INgayLeService
{
    public const int DoDaiTen = 200;

    public async Task<IReadOnlyList<NgayLeDto>> DanhSachAsync(int nam, CancellationToken ct = default)
    {
        if (nam is < 2000 or > 2100) throw new LoiNghiepVuException(KiemTra.MaLoi, "Năm không hợp lệ.");
        var tu = new DateOnly(nam, 1, 1);
        var den = new DateOnly(nam, 12, 31);
        var ds = await db.NgayLe.AsNoTracking().Where(x => x.Ngay >= tu && x.Ngay <= den).OrderBy(x => x.Ngay)
            .ToListAsync(ct);
        // Gợi ý nghỉ bù có thể rơi sang đầu năm sau ⇒ lấy thêm vài ngày lễ kế tiếp.
        var tapNgayLe = await TapNgayLeAsync(tu, den.AddDays(14), ct);
        var chot = await db.KhoangDaChotAsync(tu, den, ct);
        return [.. ds.Select(x => TaoDto(x, chot.ThuocKhoang(x.Ngay), tapNgayLe))];
    }

    public async Task<KetQuaNgayLeDto> TaoAsync(DateOnly ngay, string ten, LoaiNgayLe loai, CancellationToken ct = default)
    {
        KiemTraLoai(loai);
        await db.DamBaoKyMoAsync(ngay, ngay, ct);
        if (await db.NgayLe.AnyAsync(x => x.Ngay == ngay, ct)) throw LoiTrung();

        var x = new NgayLe { Ngay = ngay, Ten = KiemTra.BatBuoc(ten, "tên ngày lễ", DoDaiTen), Loai = loai };
        db.NgayLe.Add(x);
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrung();
        }
        await ngayCong.DanhDauTatCaAsync(ngay, ct);
        return await KetQuaAsync(x, ct);
    }

    public async Task<KetQuaNgayLeDto> CapNhatAsync(int id, string rowVersion, string ten, LoaiNgayLe loai,
        CancellationToken ct = default)
    {
        KiemTraLoai(loai);
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        await db.DamBaoKyMoAsync(x.Ngay, x.Ngay, ct);
        x.Ten = KiemTra.BatBuoc(ten, "tên ngày lễ", DoDaiTen);
        x.Loai = loai;
        await db.LuuCoKiemTraAsync(ct);
        await ngayCong.DanhDauTatCaAsync(x.Ngay, ct);
        return await KetQuaAsync(x, ct);
    }

    public async Task<int> XoaAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        await db.DamBaoKyMoAsync(x.Ngay, x.Ngay, ct);
        if (await db.PhieuOTPhanDoan.AnyAsync(d => d.NgayLich == x.Ngay && d.LoaiNgay == LoaiOT.NgayLe
                && TangCa.TinhPhieuOT.ConHieuLuc.Contains(d.PhieuOT.TrangThai), ct))
            throw new LoiNghiepVuException(MaLoiNghiPhep.NgayLeDaDuocDung, "Ngày lễ đã có phiếu OT tính hệ số lễ.");
        db.NgayLe.Remove(x); // xóa mềm (interceptor)
        await db.LuuCoKiemTraAsync(ct);
        await ngayCong.DanhDauTatCaAsync(x.Ngay, ct);
        return x.Id;
    }

    /// <summary>
    /// Lễ theo luật rơi vào T7 / CN ⇒ gợi ý ngày làm việc (T2–T6) kế tiếp chưa là ngày lễ (BLLĐ Đ.111 khoản 3; W7008).
    /// </summary>
    public static DateOnly? GoiYNgayNghiBu(DateOnly ngay, LoaiNgayLe loai, IReadOnlySet<DateOnly> ngayLe)
    {
        if (loai != LoaiNgayLe.TheoLuat || ngay.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) return null;
        var d = ngay.AddDays(1);
        while (d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || ngayLe.Contains(d)) d = d.AddDays(1);
        return d;
    }

    private async Task<KetQuaNgayLeDto> KetQuaAsync(NgayLe x, CancellationToken ct)
    {
        var tapNgayLe = await TapNgayLeAsync(x.Ngay, x.Ngay.AddDays(14), ct);
        var dto = TaoDto(x, daChot: false, tapNgayLe);
        IReadOnlyList<string> canhBao = dto.GoiYNgayNghiBu is null ? [] : [MaLoiNghiPhep.CanhBaoLeTrungNghiTuan];
        return new KetQuaNgayLeDto(dto, canhBao);
    }

    private async Task<HashSet<DateOnly>> TapNgayLeAsync(DateOnly tu, DateOnly den, CancellationToken ct) =>
        [.. await db.NgayLe.AsNoTracking().Where(x => x.Ngay >= tu && x.Ngay <= den).Select(x => x.Ngay).ToListAsync(ct)];

    private static NgayLeDto TaoDto(NgayLe x, bool daChot, IReadOnlySet<DateOnly> ngayLe) =>
        new(x.Id, x.Ngay, x.Ten, x.Loai, daChot, GoiYNgayNghiBu(x.Ngay, x.Loai, ngayLe), DongThoi.MaHoa(x.RowVersion));

    private static void KiemTraLoai(LoaiNgayLe loai)
    {
        if (!Enum.IsDefined(loai)) throw new LoiNghiepVuException(KiemTra.MaLoi, "Loại ngày lễ không hợp lệ.");
    }

    private async Task<NgayLe> TimAsync(int id, CancellationToken ct) =>
        await db.NgayLe.FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Ngày lễ không tồn tại.");

    private static LoiNghiepVuException LoiTrung() => new(MaLoiNghiPhep.NgayLeDaTonTai, "Ngày lễ đã tồn tại.");
}
