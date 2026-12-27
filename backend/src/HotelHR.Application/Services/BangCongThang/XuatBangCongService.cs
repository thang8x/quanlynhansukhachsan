using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>Xuất Excel bảng công tháng (03 §3.9 – đủ cột) và đối soát (04 §2.4). Cùng số liệu với màn hình.</summary>
public interface IXuatBangCongService
{
    Task<TepXuatDto> XuatBangCongAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default);
    /// <summary><c>BANG_CONG.XEM</c> phạm vi toàn KS.</summary>
    Task<TepXuatDto> XuatDoiSoatAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default);
}

public sealed class XuatBangCongService(
    IAppDbContext db, ICurrentUser user, IBangCongTruyVanService truyVan, KhoTepXuat kho) : IXuatBangCongService
{
    public async Task<TepXuatDto> XuatBangCongAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default)
    {
        var ds = await truyVan.DanhSachAsync(nam, thang, boPhanId, null, false, ct);
        IReadOnlyList<string> tieuDe = [
            "Mã NV", "Họ tên", "Nhóm", "Trạng thái", "Công chuẩn", "Công thực tế", "Phép năm", "Nghỉ bù", "Nghỉ lễ",
            "Việc riêng có lương", "Không lương", "Ốm đau / thai sản", "Vắng không phép", "Phút đi muộn", "Phút về sớm",
            "Giờ làm thực tế", "Giờ đêm", "OT 150 (giờ)", "OT 200 (giờ)", "OT 300 (giờ)", "OT đêm (giờ)",
            "OT phát sinh chưa phiếu (giờ)", "Ngày thiếu chấm", "Cảnh báo"];
        var bytes = XlsxDonGian.Tao($"BangCong{thang:D2}-{nam}", tieuDe, ds.Select(d => (IReadOnlyList<string?>)[
            d.MaNhanVien, d.HoTen, d.NhomLaoDong == NhomLaoDong.BO ? "BO" : "Xoay ca", d.TrangThai.ToString(),
            S(d.CongChuan), S(d.CongThucTe), S(d.CongPhepNam), S(d.CongNghiBu), S(d.CongNghiLe), S(d.CongViecRiengCoLuong),
            S(d.CongKhongLuong), S(d.CongOmDauThaiSan), S(d.CongVangKhongPhep), N(d.TongPhutDiMuon), N(d.TongPhutVeSom),
            S(d.GioLamThucTe), S(d.GioDem), S(d.GioOT150), S(d.GioOT200), S(d.GioOT300), S(d.GioOTDem),
            S(d.GioOTPhatSinhChuaPhieu), N(d.SoNgayThieuCham), string.Join(", ", d.CanhBao)]));
        return kho.Luu(NguoiDung(), $"BangCong_{nam}-{thang:D2}.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    public async Task<TepXuatDto> XuatDoiSoatAsync(int nam, int thang, int? boPhanId, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.BangCongXem, PhamViDuLieu.ToanKhachSan))
            throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Cần quyền xem bảng công toàn khách sạn.");
        var ds = await truyVan.DoiSoatAsync(nam, thang, boPhanId, false, ct);
        var ids = ds.Where(x => x.NhanVienId != null).Select(x => x.NhanVienId!.Value).Distinct().ToList();
        var nv = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, n => (n.MaNhanVien, n.HoTen), ct);
        IReadOnlyList<string> tieuDe = ["Mã ĐS", "Chặn", "Mã NV", "Họ tên", "Ngày", "Bảng công", "Nguồn", "Mã thông báo", "Chi tiết"];
        var bytes = XlsxDonGian.Tao($"DoiSoat{thang:D2}-{nam}", tieuDe, ds.Select(d => (IReadOnlyList<string?>)[
            d.Ma, d.Chan ? "x" : "",
            d.NhanVienId is int id ? nv.GetValueOrDefault(id).MaNhanVien : "", d.NhanVienId is int i2 ? nv.GetValueOrDefault(i2).HoTen : "",
            d.Ngay?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), d.GiaTriBangCong is decimal a ? S(a) : "",
            d.GiaTriNguon is decimal b ? S(b) : "", d.MaThongBao, d.ChiTiet]));
        return kho.Luu(NguoiDung(), $"DoiSoatBangCong_{nam}-{thang:D2}.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    private int NguoiDung() =>
        user.Id ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Chưa đăng nhập.");

    private static string S(decimal v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    private static string N(int v) => v.ToString(CultureInfo.InvariantCulture);
}
