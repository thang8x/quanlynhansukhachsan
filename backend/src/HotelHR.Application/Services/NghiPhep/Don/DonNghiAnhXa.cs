using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>Ánh xạ / tiện ích ghi đơn nghỉ dùng chung giữa gửi, duyệt và truy vấn.</summary>
public static class DonNghiAnhXa
{
    public static DonThongTin ThongTin(DonNghiPhep d) =>
        new(d.Id, d.NhanVienId, d.NguoiLapId, d.TrangThai, d.TuNgay, d.DenNgay, d.SoNgay);

    public static DonNghiPhepDto SangDto(DonNghiPhep d, ThaoTacDonDto thaoTac) => new(
        d.Id, d.NhanVienId, d.NguoiLapId, d.TrangThai, d.NgayGui, d.LyDo, d.CanDuyetCap2, d.LoaiNghiPhepId ?? 0,
        d.TuNgay, d.DenNgay, d.BuoiBatDau, d.BuoiKetThuc, d.SoNgay, d.SoGio, d.TaiLieuId, thaoTac, d.RowVersion);

    /// <summary>Ghi các ngày được tính và tổng số ngày / giờ vào đơn (thay ngày cũ – xóa mềm).</summary>
    public static void GanNgay(IAppDbContext db, DonNghiPhep don, IReadOnlyList<NgayTrongDonDto> ngay)
    {
        foreach (var cu in don.Ngay.ToList()) db.DonNghiPhepNgay.Remove(cu);
        foreach (var d in ngay.Where(x => x.Tinh))
            don.Ngay.Add(new DonNghiPhepNgay
            {
                Ngay = d.Ngay, Buoi = d.Buoi ?? BuoiNghi.CaNgay, SoNgay = d.SoNgay, SoGio = d.SoGio,
            });
        var tinh = ngay.Where(x => x.Tinh).ToList();
        don.SoNgay = tinh.Sum(x => x.SoNgay);
        don.SoGio = tinh.Any(x => x.SoGio is not null) ? tinh.Sum(x => x.SoGio ?? 0) : null;
    }

    public static void GhiLichSu(DonTu don, HanhDongDuyet hanhDong, TrangThaiDon? truoc, int nguoiThucHienId,
        DateTime thoiDiem, string? ghiChu) =>
        don.LichSu(new LichSuDuyet
        {
            HanhDong = hanhDong, TrangThaiTruoc = truoc, TrangThaiSau = don.TrangThai, NguoiThucHienId = nguoiThucHienId,
            ThoiDiem = thoiDiem, GhiChu = ghiChu,
        });

    private static void LichSu(this DonTu don, LichSuDuyet ls) => don.LichSuDuyet.Add(ls);

    /// <summary>Lượng trừ quỹ hiện có của đơn (phép: ngày; nghỉ bù: giờ).</summary>
    public static decimal LuongTru(DonNghiPhep don, LoaiQuyNghi quy) =>
        quy == LoaiQuyNghi.NghiBu ? don.SoGio ?? 0 : don.SoNgay;

    public static string KhoangNgan(DateOnly tu, DateOnly den) =>
        tu == den ? tu.ToString("dd/MM", System.Globalization.CultureInfo.InvariantCulture)
            : $"{tu:dd/MM}–{den:dd/MM}";
}
