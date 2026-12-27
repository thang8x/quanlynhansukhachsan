using HotelHR.Domain.Entities;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>Ca mặc định dùng chung (module-5/03 §5). Id cố định – CHỈ THÊM VÀO CUỐI.</summary>
internal static class CaMacDinh
{
    public const int IdHanhChinh = 1;
    public const int IdNghi = 2;

    public static IEnumerable<Ca> Ca() =>
    [
        // HC 08:00–17:00, nghỉ trưa 60' không tính công ⇒ 8 giờ chuẩn (⚖️ Q-M5-15).
        new()
        {
            Id = IdHanhChinh, Ma = "HC", Ten = "Hành chính", LaCaHanhChinh = true, SoCongQuyDoi = 1m, PhutNghiGiuaCa = 60,
            NghiGiuaCaTinhCong = false, DungSaiDiMuonPhut = 5, DungSaiVeSomPhut = 5, MauHienThi = "#0067C0",
            DangHoatDong = true, NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
        },
        new()
        {
            Id = IdNghi, Ma = "OFF", Ten = "Nghỉ", LaCaNghi = true, SoCongQuyDoi = 0m, MauHienThi = "#8A8886",
            DangHoatDong = true, NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
        },
    ];

    public static IEnumerable<CaDoanGio> DoanGio() =>
    [
        new()
        {
            Id = 1, CaId = IdHanhChinh, ThuTu = 1, GioBatDau = new TimeOnly(8, 0), GioKetThuc = new TimeOnly(17, 0),
            NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
        },
    ];
}
