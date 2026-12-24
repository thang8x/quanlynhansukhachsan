using HotelHR.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep;

/// <summary>
/// Định mức phép năm cơ bản (BLLĐ Đ.113: 12 / 14 / 16 ngày theo điều kiện công việc): theo chức danh, NV có thể ghi đè
/// (module-4/03 §3.8). Thâm niên +1 ngày / 5 năm tính riêng khi cấp phép (4B).
/// </summary>
public interface IDinhMucPhepService
{
    Task<IReadOnlyList<DinhMucPhepDto>> DanhSachAsync(CancellationToken ct = default);
    Task<DinhMucPhepDto> CapNhatChucDanhAsync(int chucDanhId, int soNgay, CancellationToken ct = default);
    Task<DinhMucPhepNhanVienDto> CapNhatNhanVienAsync(int nhanVienId, int? soNgay, CancellationToken ct = default);
}

public sealed class DinhMucPhepService(IAppDbContext db) : IDinhMucPhepService
{
    public const int ToiThieu = 12;
    public const int ToiDa = 16;

    public async Task<IReadOnlyList<DinhMucPhepDto>> DanhSachAsync(CancellationToken ct = default) =>
        await db.ChucDanh.AsNoTracking()
            .OrderBy(x => x.BoPhan.Ten).ThenBy(x => x.Ten)
            .Select(x => new DinhMucPhepDto(x.Id, x.Ma, x.Ten, x.BoPhanId, x.BoPhan.Ten, x.SoNgayPhepNamCoBan,
                x.DangHoatDong))
            .ToListAsync(ct);

    public async Task<DinhMucPhepDto> CapNhatChucDanhAsync(int chucDanhId, int soNgay, CancellationToken ct = default)
    {
        KiemTraSoNgay(soNgay);
        var x = await db.ChucDanh.Include(c => c.BoPhan).FirstOrDefaultAsync(c => c.Id == chucDanhId, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Chức danh không tồn tại.");
        x.SoNgayPhepNamCoBan = (byte)soNgay;
        await db.LuuCoKiemTraAsync(ct);
        return new DinhMucPhepDto(x.Id, x.Ma, x.Ten, x.BoPhanId, x.BoPhan.Ten, x.SoNgayPhepNamCoBan, x.DangHoatDong);
    }

    public async Task<DinhMucPhepNhanVienDto> CapNhatNhanVienAsync(int nhanVienId, int? soNgay,
        CancellationToken ct = default)
    {
        if (soNgay is int so) KiemTraSoNgay(so);
        var nv = await db.NhanVien.Include(n => n.ChucDanh).FirstOrDefaultAsync(n => n.Id == nhanVienId, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Nhân viên không tồn tại.");
        nv.SoNgayPhepNamRieng = (byte?)soNgay;
        await db.LuuCoKiemTraAsync(ct);
        return new DinhMucPhepNhanVienDto(nv.Id, nv.MaNhanVien, nv.HoTen, nv.ChucDanh.SoNgayPhepNamCoBan,
            nv.SoNgayPhepNamRieng);
    }

    private static void KiemTraSoNgay(int soNgay)
    {
        if (soNgay is < ToiThieu or > ToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Số ngày phép năm cơ bản từ {ToiThieu} đến {ToiDa}.");
    }
}
