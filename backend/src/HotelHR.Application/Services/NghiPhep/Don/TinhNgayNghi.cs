using HotelHR.Application.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>Một ngày trong khoảng đơn (module-4/04 <c>NgayTrongDon</c>); <see cref="Tinh"/> = false ⇒ không tính nghỉ.</summary>
public sealed record NgayTrongDonDto(DateOnly Ngay, LoaiNgayLich LoaiNgay, BuoiNghi? Buoi, decimal SoNgay, decimal? SoGio, bool Tinh);

/// <summary>
/// Tính các ngày nghỉ của đơn từ lịch làm việc (module-4/02 §4.2 bước 3–4) – hàm thuần, không đọc CSDL.
/// Đơn vị: <c>Ngay</c> ⇒ chỉ cả ngày; <c>NuaNgay</c> ⇒ bắt đầu cả ngày / chiều, kết thúc cả ngày / sáng
/// (một ngày: cả ngày / sáng / chiều); <c>Gio</c> (nghỉ bù) ⇒ cả ngày + số giờ, giờ rải vào từng ngày làm việc theo giờ chuẩn.
/// </summary>
public static class TinhNgayNghi
{
    public static IReadOnlyList<NgayTrongDonDto> Tinh(IReadOnlyList<NgayLich> lich, DonViNghi donVi, CachDemNgayNghi cachDem,
        DateOnly tuNgay, DateOnly denNgay, BuoiNghi buoiBatDau, BuoiNghi buoiKetThuc, decimal? soGio)
    {
        KiemTraDonVi(donVi, tuNgay, denNgay, buoiBatDau, buoiKetThuc, soGio);
        var ketQua = new List<NgayTrongDonDto>();
        foreach (var d in lich.Where(x => x.Ngay >= tuNgay && x.Ngay <= denNgay).OrderBy(x => x.Ngay))
        {
            var tinh = cachDem == CachDemNgayNghi.NgayLich
                ? d.Loai != LoaiNgayLich.KhongThuocNhanSu
                : d.Loai == LoaiNgayLich.LamViec;
            if (!tinh)
            {
                ketQua.Add(new NgayTrongDonDto(d.Ngay, d.Loai, null, 0, null, false));
                continue;
            }
            var buoi = tuNgay == denNgay ? buoiBatDau
                : d.Ngay == tuNgay ? buoiBatDau
                : d.Ngay == denNgay ? buoiKetThuc
                : BuoiNghi.CaNgay;
            ketQua.Add(new NgayTrongDonDto(d.Ngay, d.Loai, buoi, buoi == BuoiNghi.CaNgay ? 1m : 0.5m, null, true));
        }
        if (donVi == DonViNghi.Gio) ketQua = RaiGio(ketQua, lich, soGio!.Value);
        if (!ketQua.Any(x => x.Tinh))
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongCoNgayNghi, "Khoảng ngày không có ngày nghỉ nào được tính.");
        return ketQua;
    }

    /// <summary>Hai đơn chồng nhau trong một ngày: cả ngày trùng mọi buổi, sáng / chiều chỉ trùng cùng buổi.</summary>
    public static bool ChongBuoi(BuoiNghi a, BuoiNghi b) => a == BuoiNghi.CaNgay || b == BuoiNghi.CaNgay || a == b;

    private static void KiemTraDonVi(DonViNghi donVi, DateOnly tuNgay, DateOnly denNgay, BuoiNghi batDau, BuoiNghi ketThuc,
        decimal? soGio)
    {
        var hopLe = donVi switch
        {
            DonViNghi.Ngay => batDau == BuoiNghi.CaNgay && ketThuc == BuoiNghi.CaNgay && soGio is null,
            DonViNghi.NuaNgay => soGio is null && (tuNgay == denNgay
                ? batDau == ketThuc
                : batDau is BuoiNghi.CaNgay or BuoiNghi.Chieu && ketThuc is BuoiNghi.CaNgay or BuoiNghi.Sang),
            DonViNghi.Gio => batDau == BuoiNghi.CaNgay && ketThuc == BuoiNghi.CaNgay && soGio is > 0 && soGio % 0.5m == 0,
            _ => false,
        };
        if (!hopLe)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DonViNghiKhongHopLe, "Buổi / số giờ không đúng đơn vị của loại nghỉ.");
    }

    /// <summary>Rải giờ nghỉ bù vào ngày làm việc theo thứ tự, mỗi ngày tối đa giờ chuẩn; ngày không nhận giờ ⇒ không tính.</summary>
    private static List<NgayTrongDonDto> RaiGio(List<NgayTrongDonDto> ngay, IReadOnlyList<NgayLich> lich, decimal soGio)
    {
        var gioChuan = lich.ToDictionary(x => x.Ngay, x => x.GioChuan);
        var con = soGio;
        var ketQua = new List<NgayTrongDonDto>(ngay.Count);
        foreach (var d in ngay)
        {
            var chuan = gioChuan.GetValueOrDefault(d.Ngay);
            if (!d.Tinh || con <= 0 || chuan <= 0)
            {
                ketQua.Add(d with { Buoi = null, SoNgay = 0, Tinh = false });
                continue;
            }
            var gio = Math.Min(con, chuan);
            con -= gio;
            ketQua.Add(d with { Buoi = BuoiNghi.CaNgay, SoGio = gio, SoNgay = gio >= chuan ? 1m : 0.5m });
        }
        if (con > 0)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DonViNghiKhongHopLe,
                "Số giờ nghỉ bù vượt tổng giờ làm việc của khoảng ngày.");
        return ketQua;
    }
}
