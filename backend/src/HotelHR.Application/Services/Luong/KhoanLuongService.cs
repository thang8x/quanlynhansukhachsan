using System.Text.RegularExpressions;
using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong;

/// <summary>
/// Danh mục khoản lương (FR-CH-01, FR-CH-02 – M6-AN-01 CH-01/03/04). Không xóa, không đổi mã / loại.
/// Khoản người dùng luôn nhập tay; khoản hệ thống chỉ sửa tên và thứ tự.
/// </summary>
public interface IKhoanLuongService
{
    Task<IReadOnlyList<KhoanLuongDto>> DanhSachAsync(bool baoGomNgung, CancellationToken ct = default);
    Task<KhoanLuongDto> TaoAsync(string ma, LoaiKhoanLuong loai, ThongTinKhoanLuongLenh lenh, CancellationToken ct = default);
    Task<KhoanLuongDto> CapNhatAsync(int id, string rowVersion, ThongTinKhoanLuongLenh lenh, bool dangHoatDong,
        CancellationToken ct = default);
}

public sealed partial class KhoanLuongService(IAppDbContext db, TrangThaiKyLuongLuong trangThai) : IKhoanLuongService
{
    public const int DoDaiTen = 200;
    public const int ThuTuToiDa = 9999;

    [GeneratedRegex("^[A-Z0-9_]{2,30}$")]
    private static partial Regex MaHopLe();

    public async Task<IReadOnlyList<KhoanLuongDto>> DanhSachAsync(bool baoGomNgung, CancellationToken ct = default)
    {
        var q = db.KhoanLuong.AsNoTracking();
        if (!baoGomNgung) q = q.Where(x => x.DangHoatDong);
        var ds = await q.OrderBy(x => x.ThuTuHienThi).ThenBy(x => x.Ma).ToListAsync(ct);
        var daDung = (await db.BienDongLuong.AsNoTracking().Select(b => b.KhoanLuongId).Distinct().ToListAsync(ct)).ToHashSet();
        return [.. ds.Select(x => KhoanLuongDto.Tu(x, x.LaHeThong || daDung.Contains(x.Id)))];
    }

    public async Task<KhoanLuongDto> TaoAsync(string ma, LoaiKhoanLuong loai, ThongTinKhoanLuongLenh lenh,
        CancellationToken ct = default)
    {
        var maChuan = (ma ?? "").Trim().ToUpperInvariant();
        if (!MaHopLe().IsMatch(maChuan))
            throw new LoiNghiepVuException(MaLoiLuong.MaKhoanKhongHopLe, "Mã khoản gồm 2–30 ký tự chữ in hoa, số hoặc gạch dưới.");
        if (!Enum.IsDefined(loai))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Loại khoản không hợp lệ.");
        if (await db.KhoanLuong.AnyAsync(x => x.Ma == maChuan, ct)) throw LoiTrungMa();

        var x = new KhoanLuong { Ma = maChuan, Ten = "", Loai = loai, CachTinh = CachTinhKhoanLuong.NhapTay };
        Gan(x, lenh);
        db.KhoanLuong.Add(x);
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrungMa();
        }
        return KhoanLuongDto.Tu(x);
    }

    public async Task<KhoanLuongDto> CapNhatAsync(int id, string rowVersion, ThongTinKhoanLuongLenh lenh, bool dangHoatDong,
        CancellationToken ct = default)
    {
        var x = await db.KhoanLuong.FirstOrDefaultAsync(k => k.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiLuong.KhongTimThay, "Khoản lương không tồn tại.");
        db.KiemTra(x, rowVersion);
        var doiCoTinhToan = x.ChiuThue != lenh.ChiuThue || x.TinhBaoHiem != lenh.TinhBaoHiem || x.DangHoatDong != dangHoatDong;
        if (x.LaHeThong && doiCoTinhToan)
            throw new LoiNghiepVuException(MaLoiLuong.KhoanLuongHeThong,
                "Khoản hệ thống chỉ sửa được tên hiển thị và thứ tự.");
        Gan(x, lenh);
        x.DangHoatDong = dangHoatDong;
        // Đổi cờ thuế / BH ảnh hưởng mọi bảng Nháp (module-6/02 §2.2).
        if (doiCoTinhToan) await trangThai.DanhDauTinhLaiTuNgayAsync(DateOnly.MinValue, ct);
        await db.LuuCoKiemTraAsync(ct);
        return KhoanLuongDto.Tu(x, true);
    }

    private static void Gan(KhoanLuong x, ThongTinKhoanLuongLenh lenh)
    {
        if (lenh.ThuTuHienThi is < 0 or > ThuTuToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Thứ tự hiển thị từ 0 đến {ThuTuToiDa}.");
        if (x.Loai == LoaiKhoanLuong.KhauTru && lenh.ChiuThue)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Khoản khấu trừ không chịu thuế.");
        x.Ten = KiemTra.BatBuoc(lenh.Ten, "tên khoản lương", DoDaiTen);
        x.ThuTuHienThi = lenh.ThuTuHienThi;
        if (x.LaHeThong) return;
        x.ChiuThue = lenh.ChiuThue;
        x.TinhBaoHiem = lenh.TinhBaoHiem;
    }

    private static LoiNghiepVuException LoiTrungMa() => new(MaLoiLuong.KhoanLuongDaTonTai, "Mã khoản lương đã tồn tại.");
}
