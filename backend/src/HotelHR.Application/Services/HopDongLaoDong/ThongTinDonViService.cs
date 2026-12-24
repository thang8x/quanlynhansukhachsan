using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>Thông tin pháp nhân dùng cho mẫu in (FR-DV-01) – bảng một dòng Id = 1 (seed).</summary>
public interface IThongTinDonViService
{
    Task<ThongTinDonViDto> LayAsync(CancellationToken ct = default);
    Task<ThongTinDonViDto> CapNhatAsync(CapNhatThongTinDonViLenh lenh, CancellationToken ct = default);
}

public sealed class ThongTinDonViService(IAppDbContext db) : IThongTinDonViService
{
    public async Task<ThongTinDonViDto> LayAsync(CancellationToken ct = default) =>
        ThongTinDonViDto.Tu(await TimAsync(ct, theoDoi: false));

    public async Task<ThongTinDonViDto> CapNhatAsync(CapNhatThongTinDonViLenh lenh, CancellationToken ct = default)
    {
        var x = await TimAsync(ct, theoDoi: true);
        db.KiemTra(x, lenh.RowVersion);
        if (!Enum.IsDefined(lenh.Vung))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Vùng lương tối thiểu không hợp lệ.");

        x.TenPhapNhan = KiemTra.BatBuoc(lenh.TenPhapNhan, "tên pháp nhân", 300);
        x.TenVietTat = KiemTra.TuyChon(lenh.TenVietTat, "tên viết tắt", 100);
        x.MaSoThue = ChiSo(KiemTra.TuyChon(lenh.MaSoThue, "mã số thuế", 20), "Mã số thuế");
        x.DiaChi = KiemTra.TuyChon(lenh.DiaChi, "địa chỉ", 500);
        x.DienThoai = KiemTra.TuyChon(lenh.DienThoai, "điện thoại", 30);
        x.Email = KiemTra.TuyChon(lenh.Email, "email", 150);
        x.SoTaiKhoan = ChiSo(KiemTra.TuyChon(lenh.SoTaiKhoan, "số tài khoản", 30), "Số tài khoản");
        x.NganHang = KiemTra.TuyChon(lenh.NganHang, "ngân hàng", 200);
        x.Vung = lenh.Vung;
        x.DiaDiemLamViecMacDinh = KiemTra.TuyChon(lenh.DiaDiemLamViecMacDinh, "địa điểm làm việc mặc định", 300);
        x.ThoiGioLamViecBo = KiemTra.TuyChon(lenh.ThoiGioLamViecBo, "thời giờ làm việc nhóm hành chính", 300);
        x.ThoiGioLamViecXoayCa = KiemTra.TuyChon(lenh.ThoiGioLamViecXoayCa, "thời giờ làm việc nhóm xoay ca", 300);
        await db.LuuCoKiemTraAsync(ct);
        return ThongTinDonViDto.Tu(x);
    }

    /// <summary>MST "0101234567-001" cho phép dấu gạch chi nhánh; số tài khoản chỉ gồm chữ số.</summary>
    private static string? ChiSo(string? s, string tenTruong) =>
        s is null || s.All(c => char.IsAsciiDigit(c) || c == '-')
            ? s
            : throw new LoiNghiepVuException(KiemTra.MaLoi, $"{tenTruong} chỉ gồm chữ số.");

    private async Task<ThongTinDonVi> TimAsync(CancellationToken ct, bool theoDoi)
    {
        var q = theoDoi ? db.ThongTinDonVi : db.ThongTinDonVi.AsNoTracking();
        return await q.FirstOrDefaultAsync(x => x.Id == ThongTinDonVi.IdDuyNhat, ct)
            ?? throw new InvalidOperationException("Thiếu dòng ThongTinDonVi (seed Id = 1).");
    }
}
