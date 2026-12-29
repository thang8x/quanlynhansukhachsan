using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>TL-04 <c>xuatBangLuong</c>: sheet chi tiết (cột khoản động theo thứ tự hiển thị) + sheet tổng bộ phận. Cùng phạm vi màn hình.</summary>
public interface IXuatBangLuongService
{
    Task<TepXuatDto> XuatAsync(int kyLuongId, CancellationToken ct = default);
}

public sealed class XuatBangLuongService(IAppDbContext db, ICurrentUser user, IBangLuongTruyVanService truyVan, KhoTepXuat kho)
    : IXuatBangLuongService
{
    public async Task<TepXuatDto> XuatAsync(int kyLuongId, CancellationToken ct = default)
    {
        var nguoiDung = user.Id ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Chưa đăng nhập.");
        var ky = await db.KyLuong.AsNoTracking().FirstOrDefaultAsync(k => k.Id == kyLuongId, ct)
            ?? throw new LoiNghiepVuException(MaLoiLuong.KhongTimThay, "Kỳ lương không tồn tại.");
        var bang = await truyVan.BangLuongAsync(kyLuongId, ct)
            ?? throw new LoiNghiepVuException(MaLoiLuong.KhongTimThay, "Kỳ lương chưa có bảng lương.");
        var dong = await truyVan.DongAsync(bang.Id, new LocBangLuong(null, null, false), ct);

        var ids = dong.Select(d => d.Id).ToList();
        var khoan = await db.KhoanLuongDong.AsNoTracking().Where(k => ids.Contains(k.BangLuongChiTietId))
            .Select(k => new { k.BangLuongChiTietId, k.KhoanLuongId, k.KhoanLuong.Ma, k.KhoanLuong.Ten, k.KhoanLuong.ThuTuHienThi, k.SoTien })
            .ToListAsync(ct);
        var cot = khoan.Select(k => (k.KhoanLuongId, k.Ma, k.Ten, k.ThuTuHienThi)).Distinct()
            .OrderBy(k => k.ThuTuHienThi).ThenBy(k => k.Ma, StringComparer.Ordinal).ToList();
        var tien = khoan.GroupBy(k => (k.BangLuongChiTietId, k.KhoanLuongId)).ToDictionary(g => g.Key, g => g.Sum(x => x.SoTien));
        var tk = await db.BangLuongChiTiet.AsNoTracking().Where(c => c.BangLuongId == bang.Id)
            .Select(c => new { c.Id, c.NganHang, c.SoTaiKhoan }).ToDictionaryAsync(c => c.Id, ct);

        IReadOnlyList<string> tieuDe = [
            "Mã NV", "Họ tên", "Bộ phận", "Nhóm", "Công chuẩn", "Công hưởng lương",
            .. cot.Select(c => $"{c.Ten} ({c.Ma})"),
            "Tổng thu nhập", "BH người lao động", "Thuế TNCN", "Đoàn phí", "Khấu trừ khác", "Thực lĩnh",
            "SVC chi riêng", "Thực lĩnh lương", "Ngân hàng", "Số tài khoản", "Cảnh báo chặn", "Số cảnh báo"];
        var sheetChiTiet = new SheetXlsx($"BangLuong{ky.Thang:D2}-{ky.Nam}", tieuDe, dong.Select(d => (IReadOnlyList<string?>)[
            d.MaNhanVien, d.HoTen, d.TenBoPhan, d.NhomLaoDong == NhomLaoDong.BO ? "BO" : "Xoay ca", S(d.CongChuan), S(d.CongHuongLuong),
            .. cot.Select(c => tien.TryGetValue((d.Id, c.KhoanLuongId), out var v) ? T(v) : ""),
            T(d.TongThuNhap), T(d.KhauTruBaoHiem), T(d.ThueTNCN), T(d.DoanPhi), T(d.TongKhauTruKhac), T(d.ThucLinh),
            T(d.TienSVCChiRieng), T(d.ThucLinhLuong), tk.GetValueOrDefault(d.Id)?.NganHang, tk.GetValueOrDefault(d.Id)?.SoTaiKhoan,
            d.CoCanhBaoChan ? "x" : "", d.SoCanhBao.ToString(CultureInfo.InvariantCulture)]));
        var sheetTong = new SheetXlsx("TongBoPhan", ["Bộ phận", "Số nhân viên", "Tổng thu nhập", "Tổng thực lĩnh"], [
            .. bang.TongTheoBoPhan.Select(t => (IReadOnlyList<string?>)[
                t.TenBoPhan, t.SoNhanVien.ToString(CultureInfo.InvariantCulture), T(t.TongThuNhap), T(t.TongThucLinh)]),
            ["Tổng cộng", bang.SoNhanVien.ToString(CultureInfo.InvariantCulture), T(bang.TongThuNhap), T(bang.TongThucLinh)]]);

        var bytes = XlsxDonGian.TaoNhieuSheet([sheetChiTiet, sheetTong]);
        return kho.Luu(nguoiDung, $"BangLuong_{ky.Nam}-{ky.Thang:D2}.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    private static string S(decimal v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    private static string T(decimal v) => v.ToString("0", CultureInfo.InvariantCulture);
}
