using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>
/// Seed nền tảng hợp đồng (module-3/03 §3.4–3.5, FR-PC-03). Id cố định – CHỈ THÊM VÀO CUỐI.
/// Mức lương tối thiểu vùng theo NĐ hiện hành – HR xác nhận khi UAT (PRD §11.2 #16).
/// </summary>
internal static class CauHinhHopDongMacDinh
{
    public static IEnumerable<LoaiPhuCap> LoaiPhuCap() =>
    [
        PhuCap(1, "AN_CA", "Phụ cấp ăn ca", tinhBaoHiem: false, CachTinhPhuCap.TheoNgayCong, 730_000m),
        PhuCap(2, "XANG_XE", "Phụ cấp xăng xe", tinhBaoHiem: false, CachTinhPhuCap.TheoThang, null),
        PhuCap(3, "DIEN_THOAI", "Phụ cấp điện thoại", tinhBaoHiem: false, CachTinhPhuCap.TheoThang, null),
        PhuCap(4, "TRACH_NHIEM", "Phụ cấp trách nhiệm", tinhBaoHiem: true, CachTinhPhuCap.TheoThang, null),
        PhuCap(5, "DOC_HAI", "Phụ cấp độc hại", tinhBaoHiem: true, CachTinhPhuCap.TheoThang, null),
        PhuCap(6, "NGOAI_NGU", "Phụ cấp ngoại ngữ", tinhBaoHiem: false, CachTinhPhuCap.TheoThang, null),
    ];

    public static IEnumerable<ThongTinDonVi> ThongTinDonVi() =>
    [
        new() { Id = Domain.Entities.ThongTinDonVi.IdDuyNhat, TenPhapNhan = "", Vung = VungLuongToiThieu.I, NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed" },
    ];

    private const string Nd74 = "Nghị định 74/2024/NĐ-CP";
    private const string Nd293 = "Nghị định 293/2025/NĐ-CP";

    public static IEnumerable<LuongToiThieuVung> LuongToiThieuVung() =>
    [
        Muc(1, VungLuongToiThieu.I, 4_960_000m, 23_800m, new(2024, 7, 1), Nd74),
        Muc(2, VungLuongToiThieu.II, 4_410_000m, 21_200m, new(2024, 7, 1), Nd74),
        Muc(3, VungLuongToiThieu.III, 3_860_000m, 18_600m, new(2024, 7, 1), Nd74),
        Muc(4, VungLuongToiThieu.IV, 3_450_000m, 16_600m, new(2024, 7, 1), Nd74),
        Muc(5, VungLuongToiThieu.I, 5_310_000m, 25_500m, new(2026, 1, 1), Nd293),
        Muc(6, VungLuongToiThieu.II, 4_730_000m, 22_700m, new(2026, 1, 1), Nd293),
        Muc(7, VungLuongToiThieu.III, 4_140_000m, 20_000m, new(2026, 1, 1), Nd293),
        Muc(8, VungLuongToiThieu.IV, 3_700_000m, 17_800m, new(2026, 1, 1), Nd293),
    ];

    private static LoaiPhuCap PhuCap(int id, string ma, string ten, bool tinhBaoHiem, CachTinhPhuCap cachTinh, decimal? mucMienThue) => new()
    {
        Id = id, Ma = ma, Ten = ten, ChiuThue = true, TinhBaoHiem = tinhBaoHiem, CachTinh = cachTinh, MucMienThue = mucMienThue,
        DangHoatDong = true, NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    };

    private static LuongToiThieuVung Muc(int id, VungLuongToiThieu vung, decimal thang, decimal gio, DateOnly ngay, string canCu) => new()
    {
        Id = id, Vung = vung, MucThang = thang, MucGio = gio, NgayHieuLuc = ngay, CanCu = canCu,
        NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    };
}
