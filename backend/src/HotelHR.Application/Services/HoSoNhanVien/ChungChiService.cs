using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Chứng chỉ NV + cảnh báo hết hạn (FR-NV-09, FR-NV-11, BR-10).</summary>
public interface IChungChiService
{
    Task<ChungChiDto> ThemAsync(int nhanVienId, ChungChiLenh lenh, CancellationToken ct = default);
    Task<ChungChiDto> CapNhatAsync(int id, ChungChiLenh lenh, string rowVersion, CancellationToken ct = default);
    Task<int> XoaAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Chứng chỉ hết hạn trong <paramref name="soNgay"/> ngày tới (mặc định tham số <c>CHUNG_CHI_CANH_BAO_NGAY</c>)
    /// kèm chứng chỉ đã hết hạn – NV chưa nghỉ việc, theo phạm vi <c>NHAN_VIEN.XEM</c>. Sắp theo ngày hết hạn.
    /// </summary>
    Task<IReadOnlyList<ChungChiCanhBaoDto>> SapHetHanAsync(int? soNgay, CancellationToken ct = default);
}

public sealed record ChungChiLenh(
    LoaiChungChi Loai, string Ten, string? SoHieu, string? NoiCap, DateOnly NgayCap, DateOnly? NgayHetHan);

public sealed class ChungChiService(
    IAppDbContext db, IPhamViDuLieuService phamVi, IThamSoService thamSo, INhanVienTomTatService tomTat, TimeProvider time)
    : IChungChiService
{
    public const int DoDaiTen = 200;
    public const int DoDaiSoHieu = 50;

    public async Task<ChungChiDto> ThemAsync(int nhanVienId, ChungChiLenh lenh, CancellationToken ct = default)
    {
        await phamVi.DamBaoDuocSuaHoSoAsync(nhanVienId, ct);
        var cc = new ChungChi { NhanVienId = nhanVienId, Ten = string.Empty };
        Gan(cc, lenh);
        db.ChungChi.Add(cc);
        await db.SaveChangesAsync(ct);
        return ChungChiDto.Tu(cc, time.HomNay());
    }

    public async Task<ChungChiDto> CapNhatAsync(int id, ChungChiLenh lenh, string rowVersion, CancellationToken ct = default)
    {
        var cc = await TimAsync(id, ct);
        db.KiemTra(cc, rowVersion);
        Gan(cc, lenh);
        await db.LuuCoKiemTraAsync(ct);
        return ChungChiDto.Tu(cc, time.HomNay());
    }

    public async Task<int> XoaAsync(int id, CancellationToken ct = default)
    {
        db.ChungChi.Remove(await TimAsync(id, ct)); // interceptor đổi thành xóa mềm
        await db.SaveChangesAsync(ct);
        return id;
    }

    public async Task<IReadOnlyList<ChungChiCanhBaoDto>> SapHetHanAsync(int? soNgay, CancellationToken ct = default)
    {
        var n = soNgay ?? await thamSo.LaySoNguyenAsync(MaThamSo.ChungChiCanhBaoNgay, ct: ct);
        if (n < 0) throw new LoiNghiepVuException(KiemTra.MaLoi, "Số ngày cảnh báo không được âm.");
        var homNay = time.HomNay();
        var denNgay = homNay.AddDays(n);

        var nhanVien = await phamVi.LocTheoPhamViAsync(db.NhanVien, DanhSachQuyen.NhanVienXem, ct);
        var ds = await db.ChungChi.AsNoTracking()
            .Where(c => c.NgayHetHan != null && c.NgayHetHan <= denNgay)
            .Where(c => nhanVien.Any(nv => nv.Id == c.NhanVienId && nv.TrangThai != TrangThaiNhanVien.DaNghiViec))
            .OrderBy(c => c.NgayHetHan).ThenBy(c => c.Id)
            .ToListAsync(ct);

        var the = await tomTat.TheoIdAsync([.. ds.Select(c => c.NhanVienId).Distinct()], ct);
        return [.. ds.Select(c =>
        {
            var dto = ChungChiDto.Tu(c, homNay);
            var conLai = dto.SoNgayConLai!.Value;
            return new ChungChiCanhBaoDto(dto, the[c.NhanVienId], conLai, conLai < 0);
        })];
    }

    private static void Gan(ChungChi cc, ChungChiLenh l)
    {
        if (l.NgayHetHan is DateOnly het && het < l.NgayCap)
            throw new LoiNghiepVuException("KHOANG_NGAY_KHONG_HOP_LE", "Ngày kết thúc phải sau ngày bắt đầu.");
        cc.Loai = l.Loai;
        cc.Ten = KiemTra.BatBuoc(l.Ten, "tên chứng chỉ", DoDaiTen);
        cc.SoHieu = KiemTra.TuyChon(l.SoHieu, "số hiệu", DoDaiSoHieu);
        cc.NoiCap = KiemTra.TuyChon(l.NoiCap, "nơi cấp", DinhDangNhanVien.DoDaiChiTiet);
        cc.NgayCap = l.NgayCap;
        cc.NgayHetHan = l.NgayHetHan;
    }

    private async Task<ChungChi> TimAsync(int id, CancellationToken ct)
    {
        var cc = await db.ChungChi.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        await phamVi.DamBaoDuocSuaHoSoAsync(cc.NhanVienId, ct);
        return cc;
    }
}
