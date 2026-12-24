using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>13 loại nghỉ mặc định (module-4/03 §3.1, PRD §6.1). Id cố định – CHỈ THÊM VÀO CUỐI.</summary>
internal static class NghiPhepMacDinh
{
    private const DonViNghi Nua = DonViNghi.NuaNgay;
    private const DonViNghi Ngay = DonViNghi.Ngay;
    private const TraLuongNghi DN = TraLuongNghi.DoanhNghiep;
    private const TraLuongNghi BH = TraLuongNghi.BaoHiemXaHoi;
    private const TraLuongNghi KL = TraLuongNghi.KhongLuong;

    public static IEnumerable<LoaiNghiPhep> LoaiNghiPhep() =>
    [
        Loai(1, "PHEP_NAM", "Nghỉ phép năm", LoaiNghi.PhepNam, DN, LoaiQuyNghi.PhepNam, Nua, nguongCap2: 5),
        Loai(2, "NGHI_BU", "Nghỉ bù", LoaiNghi.NghiBu, DN, LoaiQuyNghi.NghiBu, DonViNghi.Gio),
        Loai(3, "KET_HON", "Nghỉ kết hôn", LoaiNghi.ViecRiengCoLuong, DN, null, Ngay, gioiHan: 3, giayTo: true),
        Loai(4, "CON_KET_HON", "Con kết hôn", LoaiNghi.ViecRiengCoLuong, DN, null, Ngay, gioiHan: 1),
        Loai(5, "TU_TUAT", "Nghỉ tang (tứ thân phụ mẫu, vợ/chồng, con)", LoaiNghi.ViecRiengCoLuong, DN, null, Ngay, gioiHan: 3),
        Loai(6, "VIEC_RIENG_KHONG_LUONG", "Việc riêng không lương (người thân mất, anh chị em kết hôn)",
            LoaiNghi.KhongLuong, KL, null, Ngay, gioiHan: 1),
        Loai(7, "KHONG_LUONG", "Nghỉ không lương", LoaiNghi.KhongLuong, KL, null, Nua, nguongCap2: 5),
        Loai(8, "OM_DAU", "Nghỉ ốm đau", LoaiNghi.OmDau, BH, null, Nua, giayTo: true),
        Loai(9, "CON_OM", "Nghỉ chăm con ốm", LoaiNghi.OmDau, BH, null, Nua, giayTo: true),
        Loai(10, "THAI_SAN_SINH_CON", "Thai sản – sinh con", LoaiNghi.ThaiSan, BH, null, Ngay, giayTo: true,
            dem: CachDemNgayNghi.NgayLich),
        Loai(11, "THAI_SAN_KHAC", "Thai sản – khám thai, sảy thai, biện pháp tránh thai", LoaiNghi.ThaiSan, BH, null, Ngay,
            giayTo: true),
        Loai(12, "TNLD_BNN", "Tai nạn lao động, bệnh nghề nghiệp", LoaiNghi.OmDau, BH, null, Ngay, giayTo: true),
        Loai(13, "NGHI_LE", "Nghỉ lễ, Tết", LoaiNghi.NghiLe, DN, null, Ngay),
    ];

    private static LoaiNghiPhep Loai(int id, string ma, string ten, LoaiNghi nhom, TraLuongNghi traLuong, LoaiQuyNghi? quy,
        DonViNghi donVi, decimal? gioiHan = null, bool giayTo = false, decimal? nguongCap2 = null,
        CachDemNgayNghi dem = CachDemNgayNghi.NgayLamViec) => new()
    {
        Id = id, Ma = ma, Ten = ten, Nhom = nhom, TraLuong = traLuong, QuyTru = quy, DonViToiThieu = donVi,
        GioiHanNgay = gioiHan, CachDemNgay = dem, CanGiayTo = giayTo, NguongCap2Ngay = nguongCap2, ThuTu = id * 10,
        DangSuDung = true, NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    };
}
