using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>Chức vụ quản lý mẫu (PRD §3.6). Chỉ nối thêm vào cuối – Id cố định.</summary>
internal static class ChucVuMacDinh
{
    public static IEnumerable<ChucVu> TatCa() =>
    [
        Tao(1, "TONG_QUAN_LY", "Tổng quản lý", 1, 5),
        Tao(2, "TRUONG_BO_PHAN", "Trưởng bộ phận", 2, 3),
        Tao(3, "PHO_BO_PHAN", "Phó bộ phận", 3, null),
        Tao(4, "TRUONG_CA", "Trưởng ca", 4, null),
        Tao(5, "GIAM_SAT", "Giám sát", 4, null),
    ];

    private static ChucVu Tao(int id, string ma, string ten, int cap, int? vaiTroGoiY) => new()
    {
        Id = id, Ma = ma, Ten = ten, CapQuanLy = cap, VaiTroGoiYId = vaiTroGoiY, DangHoatDong = true,
        NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    };
}
